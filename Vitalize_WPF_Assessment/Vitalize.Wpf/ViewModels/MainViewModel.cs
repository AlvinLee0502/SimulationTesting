using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Vitalize.Wpf
{
    // MainViewModel demonstrates a simple MVVM approach using CommunityToolkit
    public class MainViewModel : ObservableObject
    {
        private readonly DeviceSimulator _simulator;
        private readonly string _logPath;

        public ObservableCollection<Device> Devices { get; } = new ObservableCollection<Device>();
        public ObservableCollection<LogEntry> Logs { get; } = new ObservableCollection<LogEntry>();
        public ObservableCollection<string> TelemetryLines { get; } = new ObservableCollection<string>();

        private Device _selectedDevice = new Device();
        public Device SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }

        public IRelayCommand AddDeviceCommand { get; }
        public IRelayCommand EditDeviceCommand { get; }
        public IRelayCommand DeleteDeviceCommand { get; }
        public IRelayCommand ToggleStatusCommand { get; }
        public IRelayCommand StartSimulationCommand { get; }
        public IRelayCommand StopSimulationCommand { get; }

        public MainViewModel()
        {
            // log file in app folder
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");

            // seed mock data
            Devices.Add(new Device { Id = Guid.NewGuid().ToString(), Name = "ESP32-01", Type = "ESP32", Status = "Offline" });
            Devices.Add(new Device { Id = Guid.NewGuid().ToString(), Name = "DHT11-Sensor", Type = "Sensor", Status = "Online" });
            Devices.Add(new Device { Id = Guid.NewGuid().ToString(), Name = "Test-Device", Type = "Simulator", Status = "Offline" });

            SelectedDevice = Devices.First();

            _simulator = new DeviceSimulator(Devices, OnTelemetryReceived, OnSimulatorLog);

            AddDeviceCommand = new RelayCommand(AddDevice);
            EditDeviceCommand = new RelayCommand(EditDevice, () => SelectedDevice != null);
            DeleteDeviceCommand = new RelayCommand(DeleteDevice, () => SelectedDevice != null);
            ToggleStatusCommand = new RelayCommand(ToggleStatus, () => SelectedDevice != null);
            StartSimulationCommand = new RelayCommand(() => _simulator.Start(), () => !_simulator.IsRunning);
            StopSimulationCommand = new RelayCommand(() => _simulator.Stop(), () => _simulator.IsRunning);
            
            _simulator.SimulationStateChanged += (s, e) =>
            {
                StartSimulationCommand.NotifyCanExecuteChanged();
                StopSimulationCommand.NotifyCanExecuteChanged();
            };
        }

        private void AppendLog(string action, string details)
        {
            var entry = new LogEntry { Timestamp = DateTime.Now, Message = $"{DateTime.Now:HH:mm:ss} | {action} | {details}" };
            Application.Current.Dispatcher.Invoke(() => Logs.Insert(0, entry));
            try
            {
                File.AppendAllText(_logPath, entry.Message + Environment.NewLine);
            }
            catch { /* ignore file issues for sample */ }
        }

        private void AddDevice()
        {
            var d = new Device { Id = Guid.NewGuid().ToString(), Name = "New Device", Type = "Unknown", Status = "Offline" };
            Devices.Add(d);
            SelectedDevice = d;
            AppendLog("Add", d.Name);
        }

        private void EditDevice()
        {
            AppendLog("Update", SelectedDevice?.Name ?? "(null)");
        }

        private void DeleteDevice()
        {
            if (SelectedDevice == null) return;
            var name = SelectedDevice.Name;
            Devices.Remove(SelectedDevice);
            SelectedDevice = Devices.FirstOrDefault() ?? new Device();
            AppendLog("Delete", name);
        }

        private void ToggleStatus()
        {
            if (SelectedDevice == null) return;
            SelectedDevice.Status = SelectedDevice.Status == "Online" ? "Offline" : "Online";
            AppendLog("ToggleStatus", SelectedDevice.Name + " -> " + SelectedDevice.Status);
        }

        private void OnTelemetryReceived(string deviceId, string payload)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                TelemetryLines.Insert(0, $"{DateTime.Now:HH:mm:ss} | {deviceId} | {payload}");
                // update device last telemetry and set online
                var dev = Devices.FirstOrDefault(d => d.Id == deviceId);
                if (dev != null)
                {
                    dev.LastTelemetry = payload;
                    dev.Status = "Online";
                }
            });
        }

        private void OnSimulatorLog(string message)
        {
            AppendLog("Simulator", message);
        }
    }
}
