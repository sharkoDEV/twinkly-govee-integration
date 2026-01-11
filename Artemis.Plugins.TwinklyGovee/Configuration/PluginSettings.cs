using System.Collections.Generic;

namespace Artemis.Plugins.TwinklyGovee.Configuration;

public sealed class TwinklyGoveeSettings
{
    public int UpdateRateHz { get; set; } = 30;
    public bool AutoDiscoverTwinkly { get; set; } = true;
    public bool AutoDiscoverGovee { get; set; } = true;
    public List<TwinklyDeviceConfig> TwinklyDevices { get; set; } = new();
    public List<GoveeDeviceConfig> GoveeDevices { get; set; } = new();
}

public sealed class TwinklyDeviceConfig
{
    public string Name { get; set; } = "Twinkly";
    public string IpAddress { get; set; } = string.Empty;
    public int? LedCount { get; set; }
    public string? LedProfile { get; set; }
    public int RealtimeProtocolVersion { get; set; } = 3;
    public int UdpPort { get; set; } = 7777;
    public bool Enabled { get; set; } = true;
}

public sealed class GoveeDeviceConfig
{
    public string Name { get; set; } = "Govee";
    public string IpAddress { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public int UdpPort { get; set; } = 4003;
    public bool Enabled { get; set; } = true;
}
