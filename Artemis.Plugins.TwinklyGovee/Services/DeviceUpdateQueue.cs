using System;
using RGB.NET.Core;

namespace Artemis.Plugins.TwinklyGovee.Services;

internal sealed class DeviceUpdateQueue : UpdateQueue
{
    public DeviceUpdateQueue(IDeviceUpdateTrigger updateTrigger)
        : base(updateTrigger)
    {
    }

    protected override bool Update(in ReadOnlySpan<(object key, Color color)> dataSet)
    {
        return true;
    }
}
