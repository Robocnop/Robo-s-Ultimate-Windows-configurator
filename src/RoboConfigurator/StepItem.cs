using System.ComponentModel;
using System.Runtime.CompilerServices;
using RoboConfigurator.Core;
using Wpf.Ui.Controls;

namespace RoboConfigurator
{
    public enum StepStatus { Pending, Skipped, AlreadyDone, Downloading, Running, Done, Warning, Failed }

    public sealed class StepItem : INotifyPropertyChanged
    {
        public StepItem(string key, string title, string description, SymbolRegular icon)
        {
            Key = key; Title = title; _description = description; Icon = icon;
        }

        public string Key { get; }
        public string Title { get; }
        private string _description;
        public string Description { get => _description; set => Set(ref _description, value); }
        public SymbolRegular Icon { get; }

        private bool _isSelected = true;
        public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }

        private bool _alreadyDone;
        public bool AlreadyDone { get => _alreadyDone; set => Set(ref _alreadyDone, value); }

        private string _detail = "";
        public string Detail { get => _detail; set => Set(ref _detail, value); }

        private StepStatus _status;
        public StepStatus Status
        {
            get => _status;
            set
            {
                if (!Set(ref _status, value)) return;
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusSymbol));
                OnPropertyChanged(nameof(IsBusy));
            }
        }

        public bool IsBusy => Status == StepStatus.Running || Status == StepStatus.Downloading;

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case StepStatus.Skipped: return Lang.T("Skipped", "Ignorée");
                    case StepStatus.AlreadyDone: return Lang.T("Already done", "Déjà faite");
                    case StepStatus.Downloading: return Lang.T("Downloading", "Téléchargement");
                    case StepStatus.Running: return Lang.T("In progress", "En cours");
                    case StepStatus.Done: return Lang.T("Done", "Terminée");
                    case StepStatus.Warning: return Lang.T("Check", "À vérifier");
                    case StepStatus.Failed: return Lang.T("Failed", "Échec");
                    default: return Lang.T("Waiting", "En attente");
                }
            }
        }

        public SymbolRegular StatusSymbol
        {
            get
            {
                switch (Status)
                {
                    case StepStatus.Skipped: return SymbolRegular.SubtractCircle24;
                    case StepStatus.AlreadyDone:
                    case StepStatus.Done: return SymbolRegular.CheckmarkCircle24;
                    case StepStatus.Warning: return SymbolRegular.Warning24;
                    case StepStatus.Failed: return SymbolRegular.ErrorCircle24;
                    default: return SymbolRegular.Circle24;
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private bool Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(name);
            return true;
        }
    }

    /// <summary>Une épingle proposée sur la page Barre des tâches ; sa place dans la liste est sa place dans la barre.</summary>
    public sealed class PinItem : INotifyPropertyChanged
    {
        public PinItem(TaskbarPin pin) { Pin = pin; }

        public TaskbarPin Pin { get; }
        public string Name => Pin.Name;
        private string _fileManagerHint;
        /// <summary>Remplace l'indication de l'épingle de l'Explorateur quand un autre gestionnaire de fichiers est choisi.</summary>
        public string FileManagerHint
        {
            get => _fileManagerHint;
            set
            {
                if (_fileManagerHint == value) return;
                _fileManagerHint = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Hint)));
            }
        }

        public string Hint => FileManagerHint ?? (Pin.IsStoreApp || Pin.LinkPath == null ? Lang.T("Built into Windows", "Intégré à Windows")
                            : !System.IO.File.Exists(Pin.ExpandedLinkPath) ? Lang.T("Not installed yet: pinned only if a step installs it (Ninite...)", "Pas encore installé : épinglé seulement si une étape l’installe (Ninite...)")
                            : Pin.Id.StartsWith(TaskbarPins.CustomPrefix) ? Pin.ExpandedLinkPath
                            : Lang.T("Installed", "Installé"));

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public sealed class AppItem : INotifyPropertyChanged
    {
        public AppItem(NiniteApp app) { App = app; }

        public NiniteApp App { get; }
        public string Name => App.Name;
        public string Icon => App.Icon;
        public string Category => App.Category;

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
