using System;
using System.IO;
using System.Text.Json;
using Artemis.Core;
using Artemis.Core.Services;
using Artemis.Plugins.TwinklyGovee.Configuration;
using Serilog;

namespace Artemis.Plugins.TwinklyGovee.Services;

public sealed class SettingsService : IPluginService
{
    private readonly ILogger _logger;
    private readonly string _settingsPath;
    private readonly JsonSerializerOptions _serializerOptions;

    public SettingsService(Plugin plugin, ILogger logger)
    {
        _logger = logger;
        _settingsPath = Path.Combine(plugin.Directory.FullName, "twinkly-govee.json");
        _serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        Settings = LoadSettings();
    }

    public TwinklyGoveeSettings Settings { get; }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(Settings, _serializerOptions);
            File.WriteAllText(_settingsPath, json);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to save Twinkly/Govee settings.");
        }
    }

    private TwinklyGoveeSettings LoadSettings()
    {
        if (!File.Exists(_settingsPath))
        {
            var settings = new TwinklyGoveeSettings();
            WriteDefaultSettings(settings);
            return settings;
        }

        try
        {
            var json = File.ReadAllText(_settingsPath);
            var settings = JsonSerializer.Deserialize<TwinklyGoveeSettings>(json, _serializerOptions);
            if (settings != null)
                return settings;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to load Twinkly/Govee settings, using defaults.");
        }

        var fallback = new TwinklyGoveeSettings();
        WriteDefaultSettings(fallback);
        return fallback;
    }

    private void WriteDefaultSettings(TwinklyGoveeSettings settings)
    {
        try
        {
            var json = JsonSerializer.Serialize(settings, _serializerOptions);
            File.WriteAllText(_settingsPath, json);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to write default Twinkly/Govee settings.");
        }
    }
}
