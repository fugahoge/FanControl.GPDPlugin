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
    public enum FanPwmEnable
    {
        Disable = 0,
        Manual = 1,
        Automatic = 2,
    }

    public sealed class FanController : IPluginControlSensor
    {
        private readonly EcRam _ec;
        private readonly object _lock = new();

        public DeviceData Board { get; }

        public string Name => Board.BoardName + " Fan Control";
        public string Id => "FanPWM";
        public FanPwmEnable Mode { get; private set; }
        public float? Value { get; private set; } // 0..100

        public void Update()
        {
            Value = GetPwm();
        }

        public void Reset()
        {
            SetMode(FanPwmEnable.Automatic);
        }

        public FanController(EcRam ec, DeviceData dev)
        {
            _ec = ec ?? throw new ArgumentNullException(nameof(ec));
            Board = dev ?? throw new ArgumentNullException(nameof(dev));
            Mode = FanPwmEnable.Automatic;
            Value = 100;
        }

        public float? GetPwm()
        {
            lock (_lock)
            {
                return Board.Board switch
                {
                    DeviceKind.WinMax2 => Wm2ReadPwm(),
                    _ => Mode switch
                    {
                        FanPwmEnable.Disable => 100f,
                        FanPwmEnable.Manual => Value,
                        FanPwmEnable.Automatic => null,
                        _ => null
                    }
                };
            }
        }

        public void SetMode(FanPwmEnable mode)
        {
            lock (_lock)
            {
                if (mode == FanPwmEnable.Manual) Value = 100f;

                switch (Board.Board)
                {
                    case DeviceKind.WinMini:
                    case DeviceKind.Win4_6800U:
                        WinMiniLikeSetEnable(mode);
                        break;
                    case DeviceKind.Duo:
                        DuoSetEnable(mode);
                        break;
                    case DeviceKind.WinMax2:
                        Wm2SetEnable(mode);
                        break;
                }

                Mode = mode;
            }
        }

        public void Set(float value)
        {
            lock (_lock)
            {
                if (Mode != FanPwmEnable.Manual)
                    SetMode(FanPwmEnable.Manual);

                Value = value;

                switch (Board.Board)
                {
                    case DeviceKind.Duo:
                        DuoWritePwm(value);
                        break;
                    case DeviceKind.WinMini:
                    case DeviceKind.Win4_6800U:
                    case DeviceKind.WinMax2:
                        GenericWritePwm(value);
                        break;
                }
            }
        }

        private static byte CastPwmRangeToEc(float hostVal, byte pwmMax)
        {
            int ec = (int)Math.Round(hostVal * (pwmMax - 1) / 100f, MidpointRounding.AwayFromZero) + 1;
            return (byte)Math.Clamp(ec, 1, pwmMax);
        }

        private void GenericWritePwm(float hostVal)
        {
            byte ecVal = CastPwmRangeToEc(hostVal, Board.PwmMax);
            _ec.WriteByte(Board.PwmWrite, ecVal);
        }

        private void DuoWritePwm(float hostVal)
        {
            byte ecVal = CastPwmRangeToEc(hostVal, Board.PwmMax);
            _ec.WriteByte(Board.PwmWrite, ecVal);
            _ec.WriteByte((ushort)(Board.PwmWrite + 1), ecVal);
        }

        private float Wm2ReadPwm()
        {
            byte ecVal = _ec.ReadByte(Board.PwmWrite);
            float host = (float)Math.Round((ecVal - 1) * 100f / (Board.PwmMax - 1), MidpointRounding.AwayFromZero);
            return Math.Clamp(host, 0, 100f);
        }

        private void WinMiniLikeSetEnable(FanPwmEnable mode)
        {
            switch (mode)
            {
                case FanPwmEnable.Disable:
                    GenericWritePwm(100f);
                    break;
                case FanPwmEnable.Manual:
                    GenericWritePwm(Value ?? 100f);
                    break;
                case FanPwmEnable.Automatic:
                    _ec.WriteByte(Board.PwmWrite, 0);
                    break;
            }
        }

        private void DuoSetEnable(FanPwmEnable mode)
        {
            switch (mode)
            {
                case FanPwmEnable.Disable:
                    DuoWritePwm(100f);
                    break;
                case FanPwmEnable.Manual:
                    DuoWritePwm(Value ?? 100f);
                    break;
                case FanPwmEnable.Automatic:
                    _ec.WriteByte(Board.PwmWrite, 0);
                    break;
            }
        }

        private void Wm2SetEnable(FanPwmEnable mode)
        {
            switch (mode)
            {
                case FanPwmEnable.Disable:
                    GenericWritePwm(100f);
                    _ec.WriteByte(Board.ManualControlEnable, 1);
                    break;
                case FanPwmEnable.Manual:
                    GenericWritePwm(Value ?? 100f);
                    _ec.WriteByte(Board.ManualControlEnable, 1);
                    break;
                case FanPwmEnable.Automatic:
                    _ec.WriteByte(Board.ManualControlEnable, 0);
                    break;
            }
        }
    }
}