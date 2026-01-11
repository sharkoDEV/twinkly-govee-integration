using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Govee;

[PluginFeature(Name = "Govee Devices", Description = "Streams Artemis colors to Govee LAN devices.")]
public sealed class GoveeDeviceProvider : DeviceProvider
{
    private readonly GoveeRgbDeviceProvider _rgbDeviceProvider;

    public GoveeDeviceProvider(GoveeService service, Services.SettingsService settings)
    {
        _rgbDeviceProvider = new GoveeRgbDeviceProvider(service, settings);
    }

    public override IRGBDeviceProvider RgbDeviceProvider => _rgbDeviceProvider;

    public override void Enable()
    {
        _rgbDeviceProvider.Initialize(RGBDeviceType.LedStripe, false);
    }

    public override void Disable()
    {
        _rgbDeviceProvider.Dispose();
    }
}
