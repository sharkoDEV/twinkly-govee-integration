using System;
using System.Collections.Generic;
using RGB.NET.Core;
using Serilog;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

public sealed class TwinklyRgbDevice : AbstractRGBDevice<TwinklyDeviceInfo>
{
    private readonly TwinklyConnection _connection;
    private readonly byte[] _frameData;
    private readonly int _bytesPerLed;
    private readonly int _ledCount;
    private readonly object _frameLock = new();
    private readonly ILogger _logger;

    public TwinklyRgbDevice(TwinklyDeviceInfo deviceInfo, TwinklyConnection connection, IDeviceUpdateTrigger updateTrigger, ILogger logger)
        : base(deviceInfo, new Services.DeviceUpdateQueue(updateTrigger))
    {
        _connection = connection;
        _bytesPerLed = connection.BytesPerLed;
        _logger = logger;

        var maxLedIdValue = (int)LedId.Unknown1024;
        var startIdValue = (int)LedId.Unknown1;
        var available = Math.Max(0, maxLedIdValue - startIdValue + 1);
        _ledCount = Math.Min(connection.LedCount, available);

        if (_ledCount < connection.LedCount)
            _logger.Warning("Twinkly LED count {LedCount} exceeds supported LED ID range, truncating to {MaxLedCount}.", connection.LedCount, _ledCount);

        _frameData = new byte[_ledCount * _bytesPerLed];

        for (var i = 0; i < _ledCount; i++)
        {
            var ledId = (LedId)(startIdValue + i);
            AddLed(ledId, new Point(i, 0), new Size(1), i);
        }
    }

    protected override void UpdateLeds(IEnumerable<Led> ledsToUpdate)
    {
        lock (_frameLock)
        {
            foreach (var led in ledsToUpdate)
            {
                if (led.CustomData is not int index || index < 0 || index >= _ledCount)
                    continue;

                var offset = index * _bytesPerLed;
                var color = led.Color;
                var r = ToByte(color.R);
                var g = ToByte(color.G);
                var b = ToByte(color.B);

                if (_bytesPerLed == 3)
                {
                    _frameData[offset] = r;
                    _frameData[offset + 1] = g;
                    _frameData[offset + 2] = b;
                }
                else
                {
                    _frameData[offset] = 0;
                    _frameData[offset + 1] = r;
                    _frameData[offset + 2] = g;
                    _frameData[offset + 3] = b;
                }
            }

            _connection.SendFrame(_frameData);
        }
    }

    private static byte ToByte(float value)
    {
        var scaled = (int)Math.Round(value * 255f);
        return (byte)Math.Clamp(scaled, 0, 255);
    }

    protected override void OnDetached()
    {
        base.OnDetached();
        _connection.Dispose();
    }
}

public sealed class TwinklyDeviceInfo : IRGBDeviceInfo
{
    public TwinklyDeviceInfo(string name, string model, object? layoutMetadata = null)
    {
        DeviceName = name;
        Model = model;
        LayoutMetadata = layoutMetadata ?? new { };
    }

    public RGBDeviceType DeviceType => RGBDeviceType.LedStripe;
    public string DeviceName { get; }
    public string Manufacturer => "Twinkly";
    public string Model { get; }
    public object? LayoutMetadata { get; set; } = new { };
}
