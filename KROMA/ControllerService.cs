using HidSharp;

namespace KROMA;

public sealed class ControllerService : IDisposable
{
    private const int SonyVendorId = 0x054C;
    private static readonly int[] SupportedProductIds = [0x0CE6, 0x0DF2];
    private HidStream? _stream;

    public string? ControllerName { get; private set; }
    public bool IsConnected => _stream is not null;

    public bool Connect()
    {
        if (IsConnected) return true;
        Disconnect();

        foreach (int productId in SupportedProductIds)
        {
            foreach (HidDevice device in DeviceList.Local.GetHidDevices(SonyVendorId, productId))
            {
                try
                {
                    if (!device.TryOpen(out HidStream stream)) continue;
                    _stream = stream;
                    ControllerName = productId == 0x0DF2 ? "DualSense Edge" : "DualSense";
                    _stream.WriteTimeout = 1000;
                    return true;
                }
                catch
                {
                    _stream?.Dispose();
                    _stream = null;
                }
            }
        }
        return false;
    }

    public bool SetLightbar(byte red, byte green, byte blue)
    {
        if (_stream is null && !Connect()) return false;
        try
        {
            // USB output report 0x02 is 63 bytes total, including report ID.
            // Offsets follow the Linux hid-playstation DualSense output structure.
            byte[] report = new byte[63];
            report[0] = 0x02;
            report[1] = 0x00; // valid_flag0
            report[2] = 0x04; // valid_flag1: lightbar control enabled
            report[39] = 0x02; // valid_flag2: lightbar setup control enabled
            report[42] = 0x02; // lightbar_setup: light output
            report[43] = 0x00; // led_brightness: default
            report[45] = red;
            report[46] = green;
            report[47] = blue;
            _stream!.Write(report, 0, report.Length);
            return true;
        }
        catch
        {
            Disconnect();
            return false;
        }
    }

    public void Disconnect()
    {
        try { _stream?.Dispose(); } catch { }
        _stream = null;
        ControllerName = null;
    }

    public void Dispose() => Disconnect();
}
