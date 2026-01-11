Twinkly & Govee Artemis plugin
==============================

This plugin adds Twinkly and Govee LAN devices to Artemis as LED strip devices.

Setup
-----

1) Build the plugin with `dotnet build -p:EnablePluginCopy=true`.
2) Open Artemis and enable the plugin.
3) Edit the settings file created next to the plugin:
   `C:\ProgramData\Artemis\Plugins\Artemis.Plugins.TwinklyGovee\twinkly-govee.json`

Example configuration
---------------------

```json
{
  "updateRateHz": 30,
  "autoDiscoverTwinkly": false,
  "autoDiscoverGovee": false,
  "twinklyDevices": [
    {
      "name": "Living Room Twinkly",
      "ipAddress": "192.168.1.50",
      "realtimeProtocolVersion": 3,
      "udpPort": 7777,
      "enabled": true
    }
  ],
  "goveeDevices": [
    {
      "name": "Desk Govee",
      "ipAddress": "192.168.1.60",
      "sku": "Hxxxx",
      "udpPort": 4003,
      "enabled": true
    }
  ]
}
```

Notes
-----

- Twinkly requires LAN access. The plugin logs in, verifies, and switches to real-time mode.
- Govee LAN control must be enabled in the Govee Home app ("LAN Control" switch).
- If you change the settings file while Artemis is running, restart the plugin or Artemis to reload devices.
