using System;
using System.Collections.Generic;
using System.Linq;
using Artemis.Core.Services;
using Artemis.Plugins.TwinklyGovee.Services;
using RGB.NET.Core;
using Serilog;

namespace Artemis.Plugins.TwinklyGovee.Govee;

public sealed class GoveeService : IPluginService
{
    private readonly SettingsService _settingsService;
    private readonly ILogger _logger;

    public GoveeService(SettingsService settingsService, ILogger logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    public IEnumerable<IRGBDevice> CreateDevices(IDeviceUpdateTrigger updateTrigger)
    {
        var devices = _settingsService.Settings.GoveeDevices
            .Where(d => d.Enabled && !string.IsNullOrWhiteSpace(d.IpAddress))
            .ToList();

        foreach (var config in devices)
        {
            GoveeRgbDevice? device = null;
            GoveeClient? client = null;

            try
            {
                client = new GoveeClient(config.IpAddress, config.UdpPort);
                var model = config.Sku ?? "LAN";
                var deviceInfo = new GoveeDeviceInfo(config.Name, model);
                device = new GoveeRgbDevice(deviceInfo, client, updateTrigger);
            }
            catch (Exception ex)
            {
                client?.Dispose();
                _logger.Error(ex, "Failed to initialize Govee device {Name} at {IpAddress}.", config.Name, config.IpAddress);
            }

            if (device != null)
                yield return device;
        }
    }
}
