using System.Collections.Generic;
using Artemis.Plugins.TwinklyGovee.Services;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

public sealed class TwinklyRgbDeviceProvider : AbstractRGBDeviceProvider
{
    private readonly TwinklyService _service;
    private readonly SettingsService _settings;

    public TwinklyRgbDeviceProvider(TwinklyService service, SettingsService settings)
        : base(settings.Settings.UpdateRateHz)
    {
        _service = service;
        _settings = settings;
    }

    protected override void InitializeSDK()
    {
    }

    protected override IEnumerable<IRGBDevice> LoadDevices()
    {
        var updateTrigger = GetUpdateTrigger(0, _settings.Settings.UpdateRateHz);
        updateTrigger.Start();
        return _service.CreateDevices(updateTrigger);
    }
}
