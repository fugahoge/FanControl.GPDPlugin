// SPDX-License-Identifier: GPL-2.0+
// Original work: https://github.com/Cryolitia/gpd-fan-driver

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FanControl.GPDPlugin
{
    public enum DeviceKind
    {
        WinMini,
        Win4_6800U,
        WinMax2,
        Duo,
    }

    public sealed class DeviceData
    {
        public required string BoardName { get; init; }
        public required DeviceKind Board { get; init; }

        public required int Slot { get; init; }

        public required ushort ManualControlEnable { get; init; }
        public required ushort RpmRead { get; init; }
        public required ushort PwmWrite { get; init; }
        public required byte PwmMax { get; init; }
    }

    public static class DeviceDb
    {
        public static readonly DeviceData WinMini = new()
        {
            BoardName = "GPD Win Mini / Pocket 4",
            Board = DeviceKind.WinMini,
            Slot = 1,
            ManualControlEnable = 0x047A,
            RpmRead = 0x0478,
            PwmWrite = 0x047A,
            PwmMax = 244,
        };

        public static readonly DeviceData Duo = new()
        {
            BoardName = "GPD Duo",
            Board = DeviceKind.Duo,
            Slot = 1,
            ManualControlEnable = 0x047A,
            RpmRead = 0x0478,
            PwmWrite = 0x047A,
            PwmMax = 244,
        };

        public static readonly DeviceData Win4_6800U = new()
        {
            BoardName = "GPD Win 4 6800U",
            Board = DeviceKind.Win4_6800U,
            Slot = 0,
            ManualControlEnable = 0xC311,
            RpmRead = 0xC880,
            PwmWrite = 0xC311,
            PwmMax = 127,
        };

        public static readonly DeviceData WinMax2 = new()
        {
            BoardName = "GPD Win Max 2 / Win 4",
            Board = DeviceKind.WinMax2,
            Slot = 1,
            ManualControlEnable = 0x0275,
            RpmRead = 0x0218,
            PwmWrite = 0x1809,
            PwmMax = 184,
        };

        public static DeviceData? MatchBoard(string sysVendor, string productName, string boardVersion)
        {
            return (sysVendor, productName, boardVersion) switch
            {
                // ---------------- Win Mini ----------------
                ("GPD", "G1617-01", _) => DeviceDb.WinMini,
                ("GPD", "G1617-02", _) => DeviceDb.WinMini,
                ("GPD", "G1617-02-L", _) => DeviceDb.WinMini,

                // ---------------- Win 4 ----------------
                ("GPD", "G1618-04", "Default string") => DeviceDb.Win4_6800U,
                ("GPD", "G1618-04", "Ver. 1.0") => DeviceDb.WinMax2, // same as wm2 from 7840U
                ("GPD", "G1618-04", "Ver.1.0") => DeviceDb.WinMax2,

                // ---------------- Win Max 2 ----------------
                ("GPD", "G1619-04", _) => DeviceDb.WinMax2,
                ("GPD", "G1619-05", _) => DeviceDb.WinMax2,

                // ---------------- Duo ----------------
                ("GPD", "G1622-01", _) => DeviceDb.Duo,
                ("GPD", "G1622-01-L", _) => DeviceDb.Duo,

                // ---------------- Pocket 4 ----------------
                ("GPD", "G1628-04", _) => DeviceDb.WinMini,
                ("GPD", "G1628-04-L", _) => DeviceDb.WinMini,

                _ => null,
            };
        }
    }
}
