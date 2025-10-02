using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Vitalize.Wpf
{
    public class Device : INotifyPropertyChanged
    {
        public string Id { get; set; } = string.Empty;
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }
        private string _type = string.Empty;
        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }
        private string _status = "Offline";
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
        private string _lastTelemetry = "-";
        public string LastTelemetry
        {
            get => _lastTelemetry;
            set { _lastTelemetry = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
