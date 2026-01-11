using Artemis.Core;
using Artemis.Plugins.TwinklyGovee.Govee;
using Artemis.Plugins.TwinklyGovee.Services;
using Artemis.Plugins.TwinklyGovee.Twinkly;
using Artemis.UI.Shared;

namespace Artemis.Plugins.TwinklyGovee;

public class Bootstrapper : PluginBootstrapper
{
    public override void OnPluginLoaded(Plugin plugin)
    {
        plugin.Register<SettingsService>();
        plugin.Register<TwinklyService>();
        plugin.Register<GoveeService>();
    }

    public override void OnPluginEnabled(Plugin plugin)
    {
    }
    
    public override void OnPluginDisabled(Plugin plugin)
    {
    }
}
