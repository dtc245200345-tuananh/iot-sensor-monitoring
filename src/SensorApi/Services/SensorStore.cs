using System.Collections.Concurrent;
using SensorApi.Models;

namespace SensorApi.Services;

public class SensorStore
{
    private readonly ConcurrentDictionary<Guid, Sensor> _sensors = new();

    private readonly ConcurrentDictionary<Guid, ConcurrentQueue<SensorReading>>
        _readings = new();

    public Sensor Create(CreateSensorRequest request)
    {
        var sensor = new Sensor
        {
            Id = Guid.NewGuid(),
            Name = request.Name!.Trim(),
            Type = request.Type!.Trim(),
            Location = request.Location?.Trim(),
            AlertThreshold = request.AlertThreshold,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _sensors.TryAdd(sensor.Id, sensor);

        return sensor;
    }

    public IReadOnlyCollection<Sensor> GetAll()
    {
        return _sensors.Values.ToArray();
    }

    public Sensor? GetById(Guid id)
    {
        _sensors.TryGetValue(id, out var sensor);

        return sensor;
    }

    public SensorReading CreateReading(
        Guid sensorId,
        CreateReadingRequest request)
    {
        var reading = new SensorReading
        {
            Id = Guid.NewGuid(),
            SensorId = sensorId,
            Value = request.Value!.Value,
            MeasuredAtUtc = request.MeasuredAtUtc?.ToUniversalTime()
                            ?? DateTimeOffset.UtcNow
        };

        var queue = _readings.GetOrAdd(
            sensorId,
            _ => new ConcurrentQueue<SensorReading>()
        );

        queue.Enqueue(reading);

        return reading;
    }
    public SensorReading? GetLatestReading(Guid sensorId)
{
    if (!_readings.TryGetValue(sensorId, out var queue))
    {
        return null;
    }

    return queue
        .OrderByDescending(r => r.MeasuredAtUtc)
        .FirstOrDefault();
}

public IReadOnlyCollection<SensorReading> GetReadings(
    Guid sensorId,
    DateTimeOffset? from,
    DateTimeOffset? to)
{
    if (!_readings.TryGetValue(sensorId, out var queue))
    {
        return Array.Empty<SensorReading>();
    }

    var readings = queue.AsEnumerable();

    if (from.HasValue)
    {
        readings = readings.Where(
            r => r.MeasuredAtUtc >= from.Value);
    }

    if (to.HasValue)
    {
        readings = readings.Where(
            r => r.MeasuredAtUtc <= to.Value);
    }

    return readings
        .OrderBy(r => r.MeasuredAtUtc)
        .ToArray();
}
}