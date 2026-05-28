// SPDX-License-Identifier: GPL-2.0+
//
// Original work: https://github.com/Cryolitia/gpd-fan-driver
// Copyright (c) 2024 Cryolitia PukNgae
//
// C# port version
// Copyright (c) 2025 Chenx Dust

using LibreHardwareMonitor.PawnIo;
using System;
using System.Collections.Generic;
using System.Threading;
using FanControl.Plugins;

namespace FanControl.GPDPlugin
{
    public sealed class FanSensor : IPluginSensor
    {
        private readonly EcRam _ec;
        private readonly object _lock = new();

        private const ushort GpdPwmCtrOffset = 0x1841; // for wm2

        public DeviceData Board { get; }

        public string Name => Board.BoardName + " Fan Speed";
        public string Id => "FanRPM";
        public float? Value { get; private set; }

        public void Update()
        {
            Value = ReadRpm();
        }

        public FanSensor(EcRam ec, DeviceData dev)
        {
            _ec = ec ?? throw new ArgumentNullException(nameof(ec));
            Board = dev ?? throw new ArgumentNullException(nameof(dev));
            _ec.SelectSlot(dev.Slot);
        }

        public int? ReadRpm()
        {
            lock (_lock)
            {
                return Board.Board switch
                {
                    DeviceKind.WinMini or DeviceKind.Duo => GenericReadRpm(),
                    DeviceKind.Win4_6800U => Win4ReadRpm(),
                    DeviceKind.WinMax2 => Wm2ReadRpm(),
                    _ => null
                };
            }
        }

        private bool Uses4E4F => Board.Board is DeviceKind.Duo or DeviceKind.WinMax2;

        private int GenericReadRpm()
        {
            return Uses4E4F ? _ec.ReadWord4E4F(Board.RpmRead) : _ec.ReadWord2E2F(Board.RpmRead);
        }

        private int Win4ReadRpm()
        {
            int ret = GenericReadRpm();
            if (ret == 0)
                Win4InitEc();
            return ret;
        }

        private void Win4InitEc()
        {
            byte chipId = _ec.ReadByte2E2F(0x2000);
            if (chipId == 0x55)
            {
                byte ver = _ec.ReadByte2E2F(0x1060);
                _ec.WriteByte2E2F(0x1060, (byte)(ver | 0x80));
            }
        }

        private int Wm2ReadRpm()
        {
            for (ushort offset = GpdPwmCtrOffset; offset <= GpdPwmCtrOffset + 2; offset++)
            {
                byte cur = _ec.ReadByte4E4F(offset);
                if (cur != 0xB8) _ec.WriteByte4E4F(offset, 0xB8);
            }
            return GenericReadRpm();
        }
    }
}