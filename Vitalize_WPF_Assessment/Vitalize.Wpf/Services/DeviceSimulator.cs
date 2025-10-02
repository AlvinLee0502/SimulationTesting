using System;
using System.Collections.ObjectModel;
using System.Threading;

namespace Vitalize.Wpf
{
    // Simulates periodic telemetry from devices and toggling connectivity.
    public class DeviceSimulator
    {
        private readonly ObservableCollection<Device> _devices;
        private readonly Action<string, string> _onTelemetry;
        private readonly Action<string> _onLog;
        private Timer? _timer;
        private readonly Random _rand = new Random();

        private bool _isRunning;
        public bool IsRunning
        {
            get => _isRunning;
            private set
            {
                if (_isRunning != value)
                {
                    _isRunning = value;
                    SimulationStateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        // Event for notifying ViewModel when running state changes
        public event EventHandler? SimulationStateChanged;

        public DeviceSimulator(ObservableCollection<Device> devices, Action<string, string> onTelemetry, Action<string> onLog)
        {
            _devices = devices;
            _onTelemetry = onTelemetry;
            _onLog = onLog;
        }

        public void Start()
        {
            if (IsRunning) return;
            _timer = new Timer(Tick, null, 500, 1500);
            IsRunning = true; // 🔽 triggers SimulationStateChanged
            _onLog("Started simulator");
        }

        public void Stop()
        {
            if (!IsRunning) return;
            _timer?.Dispose();
            IsRunning = false; // 🔽 triggers SimulationStateChanged
            _onLog("Stopped simulator");
        }

        private void Tick(object? state)
        {
            if (_devices.Count == 0) return;
            // pick a device
            var idx = _rand.Next(0, _devices.Count);
            var dev = _devices[idx];

            // simulate connectivity drop sometimes
            if (_rand.NextDouble() < 0.12)
            {
                dev.Status = "Offline";
                _onLog($"Device {dev.Name} went Offline (simulated)");
                return;
            }

            // create fake telemetry
            var temp = Math.Round(20 + _rand.NextDouble() * 12, 1);
            var hum = Math.Round(30 + _rand.NextDouble() * 50, 1);
            var payload = $"{{\"temp\":{temp},\"hum\":{hum}}}";
            _onTelemetry(dev.Id, payload);
        }
    }
}
