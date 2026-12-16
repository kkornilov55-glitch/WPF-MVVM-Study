using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Lab1.Infrastructure;
using Lab1.Models;

namespace Lab1.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        // Персонализация
        public List<string> Themes { get; } = new() { "Черная тема", "Белая тема", "Своя тема" };
        public List<string> Languages { get; } = new() { "Русский", "Английский", "Китайский", "Хинди", "Испанский", "Французский" };
        public List<string> Fonts { get; } = new() { "Times New Roman", "Segoe UI", "Yu Gothic UI", "Courier New", "Arial" };

        private string _selectedTheme = "Черная тема";
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                if (SetProperty(ref _selectedTheme, value))
                    ApplyTheme(value);
            }
        }

        private string _selectedLanguage = "Русский";
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        private int _selectedFontIndex = 0;
        public int SelectedFontIndex
        {
            get => _selectedFontIndex;
            set
            {
                if (SetProperty(ref _selectedFontIndex, value))
                    OnPropertyChanged(nameof(SelectedFontFamily));
            }
        }

        public FontFamily SelectedFontFamily => new FontFamily(Fonts[SelectedFontIndex]);

        // Таблицы цветов
        public ObservableCollection<ColorItem> MainColors { get; }
        public ObservableCollection<ColorItem> SubColors { get; }
        public ObservableCollection<ColorItem> SuccessColors { get; }
        public ObservableCollection<ColorItem> ErrorColors { get; }
        public ObservableCollection<ColorItem> InfoColors { get; }

        public List<string> PaletteNames { get; } = new() { "Основной", "Акцентный", "Успех", "Ошибка", "Информация" };

        private string _targetPalette = "Основной";
        public string TargetPalette
        {
            get => _targetPalette;
            set => SetProperty(ref _targetPalette, value);
        }

        private ColorItem? _selectedColorItem;
        public ColorItem? SelectedColorItem
        {
            get => _selectedColorItem;
            set => SetProperty(ref _selectedColorItem, value);
        }

        private ColorItem? _copiedColorItem;
        public ColorItem? CopiedColorItem
        {
            get => _copiedColorItem;
            set => SetProperty(ref _copiedColorItem, value);
        }

        private string _newColorName = "Новый цвет";
        public string NewColorName
        {
            get => _newColorName;
            set => SetProperty(ref _newColorName, value);
        }

        private string _newColorCode = "#FFAA00";
        public string NewColorCode
        {
            get => _newColorCode;
            set => SetProperty(ref _newColorCode, value);
        }

        // Команды
        public ICommand AddColorCommand { get; }
        public ICommand DeleteColorCommand { get; }
        public ICommand CopyColorCommand { get; }
        public ICommand PasteColorCommand { get; }
        public ICommand UpdateExplicitBindingCommand { get; }

        // Свойства для вкладки "Привязки и режимы"
        private string _bindingDemoText = "Исходный текст";
        public string BindingDemoText
        {
            get => _bindingDemoText;
            set => SetProperty(ref _bindingDemoText, value);
        }

        private string _oneWayToSourceReceiver = "Ожидает ввода...";
        public string OneWayToSourceReceiver
        {
            get => _oneWayToSourceReceiver;
            set => SetProperty(ref _oneWayToSourceReceiver, value);
        }

        private string _triggerDemoText = "Текст для проверки триггеров";
        public string TriggerDemoText
        {
            get => _triggerDemoText;
            set => SetProperty(ref _triggerDemoText, value);
        }

        public MainViewModel()
        {
            MainColors = new ObservableCollection<ColorItem>
            {
                new("Абсолютный черный", "#000000"),
                new("Графитовый черный", "#1C1C1C"),
                new("Антрацитовый", "#2F3542"),
                new("Древесный уголь", "#4A4A4A")
            };

            SubColors = new ObservableCollection<ColorItem>
            {
                new("Полуночный синий", "#191970"),
                new("Кобальтовый синий", "#0047AB"),
                new("Королевский синий", "#4169E1"),
                new("Небесно-голубой", "#87CEEB")
            };

            SuccessColors = new ObservableCollection<ColorItem>
            {
                new("Лесной зеленый", "#228B22"),
                new("Изумрудный", "#50C878"),
                new("Лаймовый", "#32CD32")
            };

            ErrorColors = new ObservableCollection<ColorItem>
            {
                new("Бордовый", "#800000"),
                new("Багровый", "#DC143C"),
                new("Томатный", "#FF6347")
            };

            InfoColors = new ObservableCollection<ColorItem>
            {
                new("Чирковый", "#008080"),
                new("Стальной синий", "#4682B4"),
                new("Бирюзовый", "#40E0D0")
            };

            AddColorCommand = new RelayCommand(_ => AddColor(), _ => !string.IsNullOrWhiteSpace(NewColorName) && !string.IsNullOrWhiteSpace(NewColorCode));
            DeleteColorCommand = new RelayCommand(_ => DeleteSelectedColor(), _ => SelectedColorItem != null);
            CopyColorCommand = new RelayCommand(_ => CopiedColorItem = SelectedColorItem?.Clone(), _ => SelectedColorItem != null);
            PasteColorCommand = new RelayCommand(_ => PasteColor(), _ => CopiedColorItem != null);

            UpdateExplicitBindingCommand = new RelayCommand(param =>
            {
                if (param is TextBox tb)
                    tb.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            });
        }

        private ObservableCollection<ColorItem> GetPaletteByName(string name) => name switch
        {
            "Основной" => MainColors,
            "Акцентный" => SubColors,
            "Успех" => SuccessColors,
            "Ошибка" => ErrorColors,
            "Информация" => InfoColors,
            _ => MainColors
        };

        private void AddColor()
        {
            GetPaletteByName(TargetPalette).Add(new ColorItem(NewColorName, NewColorCode));
        }

        private void DeleteSelectedColor()
        {
            if (SelectedColorItem == null) return;
            var allCollections = new[] { MainColors, SubColors, SuccessColors, ErrorColors, InfoColors };
            foreach (var col in allCollections)
            {
                if (col.Remove(SelectedColorItem))
                {
                    SelectedColorItem = null;
                    break;
                }
            }
        }

        private void PasteColor()
        {
            if (CopiedColorItem == null) return;
            GetPaletteByName(TargetPalette).Add(CopiedColorItem.Clone());
        }

        private void ApplyTheme(string themeName)
        {
            string themeFile = themeName switch
            {
                "Белая тема" => "LightTheme.xaml",
                "Своя тема" => "CustomTheme.xaml",
                _ => "DarkTheme.xaml"
            };

            var themeUri = new Uri($"pack://application:,,,/Resources;component/Themes/{themeFile}");
            var stylesUri = new Uri("pack://application:,,,/Resources;component/Styles/CommonStyles.xaml");

            var merged = Application.Current.Resources.MergedDictionaries;
            merged.Clear();
            merged.Add(new ResourceDictionary { Source = themeUri });
            merged.Add(new ResourceDictionary { Source = stylesUri });
        }
    }
}