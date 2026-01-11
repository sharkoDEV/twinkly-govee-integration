using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Artemis.Plugins.TwinklyGovee.Govee;

public sealed class GoveeClient : IDisposable
{
    private readonly UdpClient _udpClient;
    private readonly IPEndPoint _endPoint;

    public GoveeClient(string ipAddress, int port)
    {
        _endPoint = new IPEndPoint(IPAddress.Parse(ipAddress), port);
        _udpClient = new UdpClient();
        _udpClient.Connect(_endPoint);
    }

    public void SendPower(bool isOn)
    {
        var payload = new
        {
            msg = new
            {
                cmd = "turn",
                data = new
                {
                    value = isOn ? 1 : 0
                }
            }
        };

        SendPayload(payload);
    }

    public void SendColor(byte r, byte g, byte b)
    {
        var payload = new
        {
            msg = new
            {
                cmd = "colorwc",
                data = new
                {
                    color = new { r, g, b },
                    colorTemInKelvin = 0
                }
            }
        };

        SendPayload(payload);
    }

    private void SendPayload(object payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        _udpClient.Send(bytes, bytes.Length);
    }

    public void Dispose()
    {
        _udpClient.Dispose();
    }
}
