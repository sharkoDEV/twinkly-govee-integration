using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Artemis.Core.Services;
using Artemis.Plugins.TwinklyGovee.Configuration;
using Artemis.Plugins.TwinklyGovee.Services;
using RGB.NET.Core;
using Serilog;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

public sealed class TwinklyService : IPluginService
{
    private readonly SettingsService _settingsService;
    private readonly ILogger _logger;

    public TwinklyService(SettingsService settingsService, ILogger logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    public IEnumerable<IRGBDevice> CreateDevices(IDeviceUpdateTrigger updateTrigger)
    {
        var devices = _settingsService.Settings.TwinklyDevices
            .Where(d => d.Enabled && !string.IsNullOrWhiteSpace(d.IpAddress))
            .ToList();

        foreach (var config in devices)
        {
            TwinklyRgbDevice? device = null;
            TwinklyConnection? connection = null;

            try
            {
                connection = Connect(config);
                var ledProfile = config.LedProfile ?? "RGB";
                var deviceInfo = new TwinklyDeviceInfo(config.Name, ledProfile, new { ledProfile, ledCount = connection.LedCount });
                device = new TwinklyRgbDevice(deviceInfo, connection, updateTrigger, _logger);
            }
            catch (Exception ex)
            {
                connection?.Dispose();
                _logger.Error(ex, "Failed to initialize Twinkly device {Name} at {IpAddress}.", config.Name, config.IpAddress);
            }

            if (device != null)
                yield return device;
        }
    }

    private TwinklyConnection Connect(TwinklyDeviceConfig config)
    {
        using var client = new TwinklyClient(config.IpAddress, _logger);
        var session = client.LoginAsync(CancellationToken.None).GetAwaiter().GetResult();
        client.VerifyAsync(session.Token, session.ChallengeResponse, CancellationToken.None).GetAwaiter().GetResult();
        var gestalt = client.GetGestaltAsync(CancellationToken.None).GetAwaiter().GetResult();

        var ledCount = config.LedCount ?? gestalt.NumberOfLed;
        var ledProfile = (config.LedProfile ?? gestalt.LedProfile ?? "RGB").Trim().ToUpperInvariant();
        var bytesPerLed = ledProfile == "RGBW" ? 4 : 3;
        var rtVersion = config.RealtimeProtocolVersion is 1 or 2 or 3 ? config.RealtimeProtocolVersion : 3;

        client.SetModeAsync(session.Token, "rt", CancellationToken.None).GetAwaiter().GetResult();

        return new TwinklyConnection(config.IpAddress, config.UdpPort, session.TokenBytes, ledCount, bytesPerLed, rtVersion);
    }
}
