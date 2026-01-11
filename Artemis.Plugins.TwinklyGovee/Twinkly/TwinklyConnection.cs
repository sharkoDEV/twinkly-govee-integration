using System;
using System.Buffers;
using System.Net;
using System.Net.Sockets;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

public sealed class TwinklyConnection : IDisposable
{
    private const int MaxFragmentPayload = 900;
    private readonly UdpClient _udpClient;
    private readonly IPEndPoint _endPoint;
    private readonly byte[] _authTokenBytes;
    private readonly int _bytesPerLed;
    private readonly int _ledCount;
    private readonly int _realtimeProtocolVersion;
    private readonly object _sendLock = new();

    public TwinklyConnection(string ipAddress, int port, byte[] authTokenBytes, int ledCount, int bytesPerLed, int realtimeProtocolVersion)
    {
        _endPoint = new IPEndPoint(IPAddress.Parse(ipAddress), port);
        _udpClient = new UdpClient();
        _udpClient.Connect(_endPoint);
        _authTokenBytes = authTokenBytes;
        _ledCount = ledCount;
        _bytesPerLed = bytesPerLed;
        _realtimeProtocolVersion = realtimeProtocolVersion;
    }

    public int LedCount => _ledCount;
    public int BytesPerLed => _bytesPerLed;

    public void SendFrame(ReadOnlySpan<byte> frame)
    {
        var frameLength = _ledCount * _bytesPerLed;
        if (frame.Length < frameLength || _authTokenBytes.Length != 8)
            return;

        lock (_sendLock)
        {
            switch (_realtimeProtocolVersion)
            {
                case 1:
                    SendV1(frame.Slice(0, frameLength));
                    break;
                case 2:
                    SendV2(frame.Slice(0, frameLength));
                    break;
                default:
                    SendV3(frame.Slice(0, frameLength));
                    break;
            }
        }
    }

    private void SendV1(ReadOnlySpan<byte> frame)
    {
        var packet = ArrayPool<byte>.Shared.Rent(10 + frame.Length);
        try
        {
            packet[0] = 0x01;
            Buffer.BlockCopy(_authTokenBytes, 0, packet, 1, 8);
            packet[9] = (byte)Math.Min(_ledCount, 255);
            frame.CopyTo(packet.AsSpan(10, frame.Length));
            _udpClient.Send(packet, 10 + frame.Length);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(packet);
        }
    }

    private void SendV2(ReadOnlySpan<byte> frame)
    {
        var packet = ArrayPool<byte>.Shared.Rent(10 + frame.Length);
        try
        {
            packet[0] = 0x02;
            Buffer.BlockCopy(_authTokenBytes, 0, packet, 1, 8);
            packet[9] = 0x00;
            frame.CopyTo(packet.AsSpan(10, frame.Length));
            _udpClient.Send(packet, 10 + frame.Length);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(packet);
        }
    }

    private void SendV3(ReadOnlySpan<byte> frame)
    {
        var fragment = 0;
        var offset = 0;

        while (offset < frame.Length)
        {
            var payloadSize = Math.Min(MaxFragmentPayload, frame.Length - offset);
            var packet = ArrayPool<byte>.Shared.Rent(12 + payloadSize);
            try
            {
                packet[0] = 0x03;
                Buffer.BlockCopy(_authTokenBytes, 0, packet, 1, 8);
                packet[9] = 0x00;
                packet[10] = 0x00;
                packet[11] = (byte)fragment;
                frame.Slice(offset, payloadSize).CopyTo(packet.AsSpan(12, payloadSize));
                _udpClient.Send(packet, 12 + payloadSize);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(packet);
            }

            fragment++;
            offset += payloadSize;
        }
    }

    public void Dispose()
    {
        _udpClient.Dispose();
    }
}
