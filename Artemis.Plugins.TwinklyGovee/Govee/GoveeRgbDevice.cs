using System;
using System.Collections.Generic;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Govee;

public sealed class GoveeRgbDevice : AbstractRGBDevice<GoveeDeviceInfo>
{
    private readonly GoveeClient _client;
    private readonly object _sendLock = new();
    private bool _isOn;
    private Color _currentColor;

    public GoveeRgbDevice(GoveeDeviceInfo deviceInfo, GoveeClient client, IDeviceUpdateTrigger updateTrigger)
        : base(deviceInfo, new Services.DeviceUpdateQueue(updateTrigger))
    {
        _client = client;
        _currentColor = default;

        AddLed(LedId.Unknown1, new Point(0, 0), new Size(1), 0);
    }

    protected override void UpdateLeds(IEnumerable<Led> ledsToUpdate)
    {
        lock (_sendLock)
        {
            foreach (var led in ledsToUpdate)
                _currentColor = led.Color;

            var r = ToByte(_currentColor.R);
            var g = ToByte(_currentColor.G);
            var b = ToByte(_currentColor.B);
            var shouldBeOn = r > 0 || g > 0 || b > 0;

            if (shouldBeOn != _isOn)
            {
                _client.SendPower(shouldBeOn);
                _isOn = shouldBeOn;
            }

            if (_isOn)
                _client.SendColor(r, g, b);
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
        _client.Dispose();
    }
}

public sealed class GoveeDeviceInfo : IRGBDeviceInfo
{
    public GoveeDeviceInfo(string name, string model, object? layoutMetadata = null)
    {
        DeviceName = name;
        Model = model;
        LayoutMetadata = layoutMetadata ?? new { };
    }

    public RGBDeviceType DeviceType => RGBDeviceType.LedStripe;
    public string DeviceName { get; }
    public string Manufacturer => "Govee";
    public string Model { get; }
    public object? LayoutMetadata { get; set; } = new { };
}
