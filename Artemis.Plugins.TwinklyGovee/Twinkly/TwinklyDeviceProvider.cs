using Artemis.Core;
using Artemis.Core.DeviceProviders;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

[PluginFeature(Name = "Twinkly Devices", Description = "Streams Artemis colors to Twinkly devices.")]
public sealed class TwinklyDeviceProvider : DeviceProvider
{
    private readonly TwinklyRgbDeviceProvider _rgbDeviceProvider;

    public TwinklyDeviceProvider(TwinklyService service, Services.SettingsService settings)
    {
        _rgbDeviceProvider = new TwinklyRgbDeviceProvider(service, settings);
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
