using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;

namespace KeyForge
{
    public sealed partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly string _upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private readonly string _lowerCase = "abcdefghijklmnopqrstuvwxyz";
        private readonly string _numbers = "0123456789";
        private readonly string _symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private readonly int _minPasswordSize = 4;
        private readonly int _maxPasswordSize = 64;

        private int _passwordSize = 12;
        private bool _includeUppercase = true;
        private bool _includeLowercase = true;
        private bool _includeNumbers = true;
        private bool _includeSymbols = true;

        private string _generatedPassword = string.Empty;

        public int PasswordSize
        {
            get => _passwordSize;
            set => SetProperty(ref _passwordSize, value);
        }

        public bool IncludeUppercase
        {
            get => _includeUppercase;
            set => SetProperty(ref _includeUppercase, value);
        }

        public bool IncludeLowercase
        {
            get => _includeLowercase;
            set => SetProperty(ref _includeLowercase, value);
        }

        public bool IncludeNumbers
        {
            get => _includeNumbers;
            set => SetProperty(ref _includeNumbers, value);
        }

        public bool IncludeSymbols
        {
            get => _includeSymbols;
            set => SetProperty(ref _includeSymbols, value);
        }

        public string GeneratedPassword
        {
            get => _generatedPassword;
            set => SetProperty(ref _generatedPassword, value);
        }

        public int MinPasswordSize => _minPasswordSize;
        public int MaxPasswordSize => _maxPasswordSize;

        public bool CanGeneratePassword =>
            IncludeUppercase || IncludeLowercase || IncludeNumbers || IncludeSymbols;

        public MainWindow()
        {
            var windowWidth = 480;
            var windowHeight = 240;

            InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            AppWindow.Resize(new Windows.Graphics.SizeInt32(windowWidth, windowHeight));

            OverlappedPresenter presenter = OverlappedPresenter.Create();
            presenter.PreferredMinimumWidth = windowWidth;
            presenter.PreferredMinimumHeight = windowHeight;

            AppWindow.SetPresenter(presenter);
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e) =>
            GeneratedPassword = GeneratePassword();

        private string GeneratePassword()
        {
            string characterPool = BuildCharacterPool();

            if (string.IsNullOrEmpty(characterPool))
                return "Select at least one character type.";

            char[] generatedPassword = new char[PasswordSize];

            for (int i = 0; i < PasswordSize; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, characterPool.Length);
                generatedPassword[i] = characterPool[index];
            }

            return new string(generatedPassword);
        }

        private string BuildCharacterPool()
        {
            var pool = new StringBuilder();
            if (IncludeUppercase)
                pool.Append(_upperCase);
            if (IncludeLowercase)
                pool.Append(_lowerCase);
            if (IncludeNumbers)
                pool.Append(_numbers);
            if (IncludeSymbols)
                pool.Append(_symbols);

            return pool.ToString();
        }

        private void SetProperty<T>(
            ref T backingField,
            T newValue,
            [CallerMemberName] string propertyName = ""
        )
        {
            if (!Equals(backingField, newValue))
            {
                backingField = newValue;
                OnPropertyChanged(propertyName);

                if (
                    propertyName
                    is nameof(IncludeUppercase)
                        or nameof(IncludeLowercase)
                        or nameof(IncludeNumbers)
                        or nameof(IncludeSymbols)
                )
                {
                    OnPropertyChanged(nameof(CanGeneratePassword));
                }
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
