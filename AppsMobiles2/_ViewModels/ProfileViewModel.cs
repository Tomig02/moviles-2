using AppsMobiles2._Models;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Xml.Linq;

namespace AppsMobiles2._ViewModels
{
    internal class ProfileViewModel : INotifyPropertyChanged
    {
        private UserProfile userProfile;

        public ICommand StartEditingCommand { get; }
        public ICommand SaveChangesCommand { get; }
        public ICommand CancelChangesCommand { get; }
        
        private bool _isEditting;
        private string _name;
        private string _description;
        private int _age;
        private string _profile;
        private string _error;

        public string Error
        {
            get => _error;
            set
            {
                if (_error != value)
                {
                    _error = value;
                    OnPropertyChanged(nameof(Error));
                }
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }
        public int Age
        {
            get => _age;
            set
            {
                if (_age != value)
                {
                    _age = value;
                    OnPropertyChanged(nameof(Age));
                }
            }
        }
        public string Profile
        {
            get => _profile;
            set
            {
                if (_profile != value)
                {
                    _profile = value;
                    OnPropertyChanged(nameof(Profile));
                }
            }
        }

        public bool IsShowing
        {
            get => _isEditting;
            set
            {
                if (_isEditting != value)
                {
                    _isEditting = value;
                    OnPropertyChanged(nameof(IsShowing));
                    OnPropertyChanged(nameof(IsEditing));
                }
            }
        }
        public bool IsEditing => !IsShowing;


        public ProfileViewModel()
        {
            userProfile = new UserProfile();
            Name = userProfile.Name;
            Age = userProfile.Age;
            Description = userProfile.Description;
            Profile = userProfile.Profile;

            IsShowing = true;

            StartEditingCommand = new Command(StartEditing);
            SaveChangesCommand = new Command(SaveChanges);
            CancelChangesCommand = new Command(CancelChanges);
        }

        private void StartEditing()
        {
            IsShowing = false;
        }
        private void CancelChanges()
        {
            Name = userProfile.Name;
            Age = userProfile.Age;
            Description = userProfile.Description;
            Profile = userProfile.Profile;
            Error = "";
            IsShowing = true;
        }
        private void SaveChanges()
        {
            if (String.IsNullOrEmpty(Name))
            {
                Error = "El nombre es invalido";
                return;
            }
            if (Age < 0 || Age > 120)
            {
                Error = "La edad es invalida";
                return;
            }
            if (String.IsNullOrEmpty(Description))
            {
                Error = "La descripcion es invalida";
                return;
            }

            userProfile.SaveUserProfileChanges(_name, _age, _description, _profile);
            Error = "";
            IsShowing = true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}


