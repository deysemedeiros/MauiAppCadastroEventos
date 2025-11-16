using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MauiAppCadastroEventos.Models;
using MauiAppCadastroEventos.Helpers;

namespace MauiAppCadastroEventos.ViewModels
{
    public class EventViewModel : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private DateTime _startDate = DateTime.Now;
        private DateTime _endDate = DateTime.Now;
        private int _participants;
        private string _location = string.Empty;
        private decimal _costPerParticipant;

        public string Name { get => _name; set => SetProperty(ref _name, value); }
        public DateTime StartDate { get => _startDate; set => SetProperty(ref _startDate, value); }
        public DateTime EndDate { get => _endDate; set => SetProperty(ref _endDate, value); }
        public int Participants { get => _participants; set => SetProperty(ref _participants, value); }
        public string Location { get => _location; set => SetProperty(ref _location, value); }
        public decimal CostPerParticipant { get => _costPerParticipant; set => SetProperty(ref _costPerParticipant, value); }

        public ObservableCollection<Event> Events { get; } = new();

        public RelayCommand SaveCommand { get; }

        public EventViewModel()
        {
            SaveCommand = new RelayCommand(SaveEvent, CanSave);
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name)
                && StartDate <= EndDate
                && Participants > 0
                && CostPerParticipant >= 0;
        }

        private void SaveEvent()
        {
            if (!CanSave())
                return;

            var ev = new Event
            {
                Name = Name,
                StartDate = StartDate,
                EndDate = EndDate,
                Participants = Participants,
                Location = Location,
                CostPerParticipant = CostPerParticipant
            };

            Events.Add(ev);

            Name = string.Empty;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            Participants = 0;
            Location = string.Empty;
            CostPerParticipant = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            SaveCommand.RaiseCanExecuteChanged();
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }
}
