using System.Collections.Generic;
using Artemis.Plugins.TwinklyGovee.Services;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Govee;

public sealed class GoveeRgbDeviceProvider : AbstractRGBDeviceProvider
{
    private readonly GoveeService _service;
    private readonly SettingsService _settings;

    public GoveeRgbDeviceProvider(GoveeService service, SettingsService settings)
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
