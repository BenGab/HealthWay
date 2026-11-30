using System.Globalization;
using Grpc.Core;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.AI;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using static Qdrant.Client.Grpc.Conditions;
using QdrantRange = Qdrant.Client.Grpc.Range;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>Complaint search on Qdrant with embeddings of the nomic-embed-text model (English).</summary>
internal sealed class ComplaintVectorRepository(
    QdrantClient client,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator) : IComplaintVectorRepository
{
    private const string CollectionName = "complaints";
    private const ulong VectorSize = 768;

    // Task prefixes the model was trained with.
    private const string DocumentPrefix = "search_document: ";
    private const string QueryPrefix = "search_query: ";

    private const string PatientIdKey = "patient_id";
    private const string HealthDataIdKey = "health_data_id";
    private const string TextKey = "clinical_text";
    private const string SeverityKey = "severity";
    private const string RecordedAtKey = "recorded_at";
    private const string SystolicKey = "systolic_mm_hg";
    private const string DiastolicKey = "diastolic_mm_hg";
    private const string HeartRateKey = "heart_rate_bpm";
    private const string GlucoseKey = "blood_glucose_mmol_per_l";

    private volatile bool _collectionReady;

    public async Task UpsertAsync(ComplaintDocument document, CancellationToken cancellationToken = default)
    {
        await EnsureCollectionAsync(cancellationToken);

        var point = new PointStruct
        {
            Id = document.ComplaintId,
            Vectors = await EmbedAsync(DocumentPrefix + document.Text, cancellationToken),
            Payload =
            {
                [PatientIdKey] = document.PatientId,
                [HealthDataIdKey] = document.HealthDataId.ToString(),
                [TextKey] = document.Text,
                [SeverityKey] = document.Severity,
                [RecordedAtKey] = document.RecordedAt.ToString("O", CultureInfo.InvariantCulture),
                [SystolicKey] = document.BloodPressure.SystolicMmHg,
                [DiastolicKey] = document.BloodPressure.DiastolicMmHg,
                [HeartRateKey] = document.HeartRateBpm,
                [GlucoseKey] = (double)document.BloodGlucoseMmolPerL
            }
        };

        await client.UpsertAsync(CollectionName, [point], cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<ComplaintMatch>> SearchAsync(
        ComplaintSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(criteria.Limit, 1, nameof(criteria));

        await EnsureCollectionAsync(cancellationToken);
        var filter = CreateFilter(criteria);

        if (string.IsNullOrWhiteSpace(criteria.Query))
        {
            var page = await client.ScrollAsync(
                CollectionName,
                filter,
                limit: (uint)criteria.Limit,
                cancellationToken: cancellationToken);

            return [.. page.Result.Select(p => new ComplaintMatch(ToDocument(p.Id, p.Payload), Score: null))];
        }

        var vector = await EmbedAsync(QueryPrefix + criteria.Query.Trim(), cancellationToken);
        var points = await client.QueryAsync(
            CollectionName,
            query: vector,
            filter: filter,
            limit: (ulong)criteria.Limit,
            cancellationToken: cancellationToken);

        return [.. points.Select(p => new ComplaintMatch(ToDocument(p.Id, p.Payload), p.Score))];
    }

    private static Filter CreateFilter(ComplaintSearchCriteria criteria)
    {
        var filter = new Filter();

        if (!string.IsNullOrWhiteSpace(criteria.PatientId))
        {
            filter.Must.Add(MatchKeyword(PatientIdKey, criteria.PatientId));
        }

        if (criteria.RecordedFrom is { } recordedFrom)
        {
            filter.Must.Add(DatetimeRange(RecordedAtKey, gte: recordedFrom.UtcDateTime));
        }

        AddRange(SystolicKey, criteria.SystolicMmHg?.Min, criteria.SystolicMmHg?.Max);
        AddRange(DiastolicKey, criteria.DiastolicMmHg?.Min, criteria.DiastolicMmHg?.Max);
        AddRange(HeartRateKey, criteria.HeartRateBpm?.Min, criteria.HeartRateBpm?.Max);
        AddRange(
            GlucoseKey,
            (double?)criteria.BloodGlucoseMmolPerL?.Min,
            (double?)criteria.BloodGlucoseMmolPerL?.Max);

        return filter;

        void AddRange(string key, double? min, double? max)
        {
            if (min is { } gte && max is { } lte)
            {
                filter.Must.Add(Range(key, new QdrantRange { Gte = gte, Lte = lte }));
            }
        }
    }

    private static ComplaintDocument ToDocument(PointId id, IReadOnlyDictionary<string, Value> payload) =>
        new(
            Guid.Parse(id.Uuid),
            payload[PatientIdKey].StringValue,
            Guid.Parse(payload[HealthDataIdKey].StringValue),
            payload[TextKey].StringValue,
            payload[SeverityKey].StringValue,
            DateTimeOffset.Parse(payload[RecordedAtKey].StringValue, CultureInfo.InvariantCulture),
            new BloodPressure(
                (int)payload[SystolicKey].IntegerValue,
                (int)payload[DiastolicKey].IntegerValue),
            (int)payload[HeartRateKey].IntegerValue,
            (decimal)payload[GlucoseKey].DoubleValue);

    private async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken)
    {
        var vector = await embeddingGenerator.GenerateVectorAsync(text, cancellationToken: cancellationToken);
        return vector.ToArray();
    }

    /// <summary>Creates the collection and its filter indexes on first use.</summary>
    private async Task EnsureCollectionAsync(CancellationToken cancellationToken)
    {
        if (_collectionReady)
        {
            return;
        }

        if (!await client.CollectionExistsAsync(CollectionName, cancellationToken))
        {
            try
            {
                await client.CreateCollectionAsync(
                    CollectionName,
                    new VectorParams { Size = VectorSize, Distance = Distance.Cosine },
                    cancellationToken: cancellationToken);
            }
            catch (RpcException exception) when (exception.StatusCode == StatusCode.AlreadyExists)
            {
                // Created concurrently.
            }
        }

        // Creating an existing index again has no effect.
        (string Key, PayloadSchemaType Type)[] indexes =
        [
            (PatientIdKey, PayloadSchemaType.Keyword),
            (RecordedAtKey, PayloadSchemaType.Datetime),
            (SystolicKey, PayloadSchemaType.Integer),
            (DiastolicKey, PayloadSchemaType.Integer),
            (HeartRateKey, PayloadSchemaType.Integer),
            (GlucoseKey, PayloadSchemaType.Float)
        ];
        foreach (var (key, type) in indexes)
        {
            await client.CreatePayloadIndexAsync(CollectionName, key, type, cancellationToken: cancellationToken);
        }

        _collectionReady = true;
    }
}
