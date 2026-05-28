using LibreHardwareMonitor.PawnIo;
using System.Reflection;

namespace FanControl.GPDPlugin
{
    public class EcRam
    {
        private readonly PawnIo _pawnIo = typeof(PawnIo).GetMethod("LoadModuleFromResource", BindingFlags.NonPublic | BindingFlags.Static)
            .Invoke(null, [typeof(PawnIo).Assembly, $"{nameof(LibreHardwareMonitor)}.Resources.PawnIO.LpcIO.bin"]) as PawnIo;
        private readonly object _lock = new();
        public void Close() => _pawnIo.Close();

        public void SelectSlot(int slot)
        {
            _pawnIo.Execute("ioctl_select_slot", [slot], 0);
        }

        public byte ReadByte(ushort port)
        {
            return ReadByte2E2F(port);
        }

        public ushort ReadWord(ushort port)
        {
            return ReadWord2E2F(port);
        }

        public void WriteByte(ushort port, byte value)
        {
            WriteByte2E2F(port, value);
        }

        public byte ReadByte2E2F(ushort port)
        {
            lock (_lock)
            {
                SuperIoWriteByte(0x2E, 0x11);
                SuperIoWriteByte(0x2F, (byte)((port >> 8) & 0xFF));
                SuperIoWriteByte(0x2E, 0x10);
                SuperIoWriteByte(0x2F, (byte)(port & 0xFF));
                SuperIoWriteByte(0x2E, 0x12);
                return SuperIoReadByte(0x2F);
            }
        }

        public ushort ReadWord2E2F(ushort port)
        {
            byte high = ReadByte2E2F(port);
            byte low = ReadByte2E2F((ushort)(port + 1));
            return (ushort)((high << 8) | low);
        }

        public void WriteByte2E2F(ushort port, byte value)
        {
            lock (_lock)
            {
                SuperIoWriteByte(0x2E, 0x11);
                SuperIoWriteByte(0x2F, (byte)((port >> 8) & 0xFF));
                SuperIoWriteByte(0x2E, 0x10);
                SuperIoWriteByte(0x2F, (byte)(port & 0xFF));
                SuperIoWriteByte(0x2E, 0x12);
                SuperIoWriteByte(0x2F, value);
            }
        }

        public byte ReadByte4E4F(ushort port)
        {
            lock (_lock)
            {
                SuperIoWriteByte(0x4E, 0x11);
                SuperIoWriteByte(0x4F, (byte)((port >> 8) & 0xFF));
                SuperIoWriteByte(0x4E, 0x10);
                SuperIoWriteByte(0x4F, (byte)(port & 0xFF));
                SuperIoWriteByte(0x4E, 0x12);
                return SuperIoReadByte(0x4F);
            }
        }

        public ushort ReadWord4E4F(ushort port)
        {
            byte high = ReadByte4E4F(port);
            byte low = ReadByte4E4F((ushort)(port + 1));
            return (ushort)((high << 8) | low);
        }

        public void WriteByte4E4F(ushort port, byte value)
        {
            lock (_lock)
            {
                SuperIoWriteByte(0x4E, 0x11);
                SuperIoWriteByte(0x4F, (byte)((port >> 8) & 0xFF));
                SuperIoWriteByte(0x4E, 0x10);
                SuperIoWriteByte(0x4F, (byte)(port & 0xFF));
                SuperIoWriteByte(0x4E, 0x12);
                SuperIoWriteByte(0x4F, value);
            }
        }

        public byte SuperIoReadByte(byte register)
        {
            return (byte)_pawnIo.Execute("ioctl_superio_inb", [register], 1)[0];
        }

        public ushort SuperIoReadWord(byte register)
        {
            return (ushort)_pawnIo.Execute("ioctl_superio_inw", [register], 1)[0];
        }

        public void SuperIoWriteByte(byte register, byte value)
        {
            _pawnIo.Execute("ioctl_superio_outb", [register, value], 0);
        }
    }
}
