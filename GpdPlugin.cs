using FanControl.Plugins;
using LibreHardwareMonitor.Hardware;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FanControl.GPDPlugin
{
    public class GpdPlugin : IPlugin
    {
        public string Name => "GPD Fan Control Plugin";

        private EcRam? _ec;
        private FanController? _controller;
        private FanSensor? _sensor;

        public void Initialize()
        {
            _ec = new EcRam();
            var smBios = new SMBios();
            var data = DeviceDb.MatchBoard(smBios.System.ManufacturerName, smBios.System.ProductName, smBios.System.Version);
            if (data == null)
                throw new InvalidOperationException("Unsupported device");
            _ec.SelectSlot(data.Slot);
            _controller = new(_ec, data);
            _sensor = new(_ec, data);
        }

        public void Load(IPluginSensorsContainer container)
        {
            if (_controller == null)
                throw new InvalidOperationException("Plugin not initialized");
            container.ControlSensors.Add(_controller);
            container.FanSensors.Add(_sensor);
        }

        public void Close()
        {
            _ec?.Close();
        }
    }
}
