using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        private bool isDarkMode = false;
        private bool isDegreeMode = true;
        private CalculatorMode currentMode = CalculatorMode.Standard;

        private enum CalculatorMode { Standard, Scientific }

        private class CalculatorState
        {
            public string CurrentNumber { get; set; } = "0";
            public string PreviousNumber { get; set; } = "";
            public string Operation { get; set; } = "";
            public bool NewNumber { get; set; } = true;
            public bool EqualsPressed { get; set; } = false;
        }

        private CalculatorState standardState = new CalculatorState();
        private CalculatorState scientificState = new CalculatorState();

        private CalculatorState CurrentState => currentMode == CalculatorMode.Standard ? standardState : scientificState;
        private Entry CurrentEntry => currentMode == CalculatorMode.Standard ? StandardEntry : ScientificEntry;
        private Label CurrentLabel => currentMode == CalculatorMode.Standard ? StandardLabel : ScientificLabel;

        public MainPage()
        {
            InitializeComponent();
            ApplyTheme();
            UpdateDisplay();
        }

        #region Temalar ve Arayüz
        private void OnTabChanged(object sender, CheckedChangedEventArgs e)
        {
            currentMode = StandardTab.IsChecked ? CalculatorMode.Standard : CalculatorMode.Scientific;
            StandardCalculatorGrid.IsVisible = currentMode == CalculatorMode.Standard;
            ScientificCalculatorGrid.IsVisible = currentMode == CalculatorMode.Scientific;
            UpdateDisplay();
        }

        private void OnThemeToggleClicked(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
        }

        private void OnAngleModeChanged(object sender, CheckedChangedEventArgs e)
        {
            isDegreeMode = DegreeRadio.IsChecked;
        }

        private void ApplyTheme()
        {
            var theme = isDarkMode ? "Dark" : "Light";

            // Tema ikonu
            ThemeToggleButton.Text = ScientificThemeToggleButton.Text = isDarkMode ? "☀️" : "🌙";

            // Arkaplan rengi
            this.BackgroundColor = (Color)Resources[$"Background{theme}"];
            StandardCalculatorGrid.BackgroundColor = ScientificCalculatorGrid.BackgroundColor = (Color)Resources[$"Background{theme}"];

            // Başlangıç ve label renkleri
            StandardEntry.TextColor = ScientificEntry.TextColor = (Color)Resources[$"Text{theme}"];
            StandardLabel.TextColor = ScientificLabel.TextColor = (Color)Resources["SecondaryText"];

            // Yan menü
            if (StandardTab.Parent is VerticalStackLayout sidebar)
            {
                sidebar.BackgroundColor = (Color)Resources[$"Sidebar{theme}"];
                if (sidebar.Children[0] is Label titleLabel)
                    titleLabel.TextColor = (Color)Resources[$"Text{theme}"];
            }

            // Radyant iconu rengi
            StandardTab.TextColor = ScientificTab.TextColor = DegreeRadio.TextColor = RadianRadio.TextColor = (Color)Resources[$"Text{theme}"];

            // Güncellenen buton renkleri
            UpdateButtonColors(theme);
        }

        private void UpdateButtonColors(string theme)
        {
            var buttonColor = (Color)Resources[$"Button{theme}"];
            var textColor = (Color)Resources[$"ButtonText{theme}"];
            var operatorColor = (Color)Resources[$"Operator{theme}"];
            var operatorTextColor = (Color)Resources[$"OperatorText{theme}"];
            var functionColor = (Color)Resources["FunctionLight"];

            UpdateGridButtonColors(StandardButtonGrid, buttonColor, textColor, operatorColor, operatorTextColor, functionColor);
            UpdateGridButtonColors(ScientificButtonGrid, buttonColor, textColor, operatorColor, operatorTextColor, functionColor);
        }

        private void UpdateGridButtonColors(Grid grid, Color buttonColor, Color textColor, Color operatorColor, Color operatorTextColor, Color functionColor)
        {
            foreach (var child in grid.Children)
            {
                if (child is Button button)
                {
                    if (button.Text == "AC" || button.Text == "±" || button.Text == "%")
                    {
                        button.BackgroundColor = (Color)Resources["GrayButton"];
                        button.TextColor = Colors.White;
                    }
                    else if (button.Text == "÷" || button.Text == "×" || button.Text == "-" || button.Text == "+" || button.Text == "=")
                    {
                        button.BackgroundColor = operatorColor;
                        button.TextColor = operatorTextColor;
                    }
                    else if (IsFunctionButton(button.Text))
                    {
                        button.BackgroundColor = functionColor;
                        button.TextColor = Colors.White;
                    }
                    else
                    {
                        button.BackgroundColor = buttonColor;
                        button.TextColor = textColor;
                    }
                }
            }
        }

        private bool IsFunctionButton(string text)
        {
            return text switch
            {
                "sin" or "cos" or "tan" or "√" or "x²" or "x^y" or "log" or "ln" or "π" or "!" => true,
                _ => false
            };
        }
        #endregion

        #region Hesap Makinesi İşlevselliği
        private void UpdateDisplay()
        {
            var state = CurrentState;

            if (!string.IsNullOrEmpty(state.Operation) && !string.IsNullOrEmpty(state.PreviousNumber) && state.NewNumber)
            {
                // Operatör basıldı ama henüz yeni sayı girilmedi - ekranı boş göster
                CurrentLabel.Text = $"{state.PreviousNumber} {state.Operation}";
                CurrentEntry.Text = "";
            }
            else if (!string.IsNullOrEmpty(state.Operation) && !string.IsNullOrEmpty(state.PreviousNumber) && !state.NewNumber)
            {
                // Yeni sayı giriliyor
                CurrentLabel.Text = $"{state.PreviousNumber} {state.Operation}";
                CurrentEntry.Text = state.CurrentNumber;
            }
            else
            {
                CurrentEntry.Text = state.CurrentNumber;
                if (!state.EqualsPressed)
                {
                    CurrentLabel.Text = "";
                }
            }
        }

        private void OnNumberButtonClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var state = CurrentState;

            if (state.EqualsPressed)
            {
                state.CurrentNumber = "0";
                state.PreviousNumber = "";
                state.Operation = "";
                state.EqualsPressed = false;
                state.NewNumber = true;
            }

            if (state.NewNumber || state.CurrentNumber == "0" || state.CurrentNumber == "Error")
            {
                state.CurrentNumber = button.Text;
                state.NewNumber = false;
            }
            else if (state.CurrentNumber.Length < 15)
            {
                state.CurrentNumber += button.Text;
            }

            UpdateDisplay();
        }

        private void OnDecimalButtonClicked(object sender, EventArgs e)
        {
            var state = CurrentState;

            if (state.EqualsPressed)
            {
                state.CurrentNumber = "0";
                state.PreviousNumber = "";
                state.Operation = "";
                state.EqualsPressed = false;
                state.NewNumber = true;
            }

            if (state.NewNumber)
            {
                state.CurrentNumber = "0.";
                state.NewNumber = false;
            }
            else if (!state.CurrentNumber.Contains(".") && state.CurrentNumber.Length < 15)
            {
                state.CurrentNumber += ".";
            }
            UpdateDisplay();
        }

        private void OnPlusMinusButtonClicked(object sender, EventArgs e)
        {
            var state = CurrentState;
            if (state.CurrentNumber != "0" && state.CurrentNumber != "Error" && !string.IsNullOrEmpty(state.CurrentNumber))
            {
                state.CurrentNumber = state.CurrentNumber.StartsWith("-")
                    ? state.CurrentNumber.Substring(1)
                    : "-" + state.CurrentNumber;
                UpdateDisplay();
            }
        }

        private void OnPercentButtonClicked(object sender, EventArgs e)
        {
            var state = CurrentState;
            if (double.TryParse(state.CurrentNumber, out double value))
            {
                // Eğer bir işlem varsa (çarpma/bölme dışında), yüzdeyi önceki sayıya göre hesapla
                if (!string.IsNullOrEmpty(state.Operation) && !string.IsNullOrEmpty(state.PreviousNumber))
                {
                    if (double.TryParse(state.PreviousNumber, out double prev))
                    {
                        if (state.Operation == "+" || state.Operation == "-")
                        {
                            // Toplama/çıkarma için: yüzdeyi önceki sayının yüzdesi olarak hesapla
                            state.CurrentNumber = FormatResult((prev * value) / 100);
                        }
                        else
                        {
                            // Çarpma/bölme için: sadece 100'e böl
                            state.CurrentNumber = FormatResult(value / 100);
                        }
                    }
                }
                else
                {
                    // İşlem yoksa sadece 100'e böl
                    state.CurrentNumber = FormatResult(value / 100);
                }
                UpdateDisplay();
            }
        }

        private void OnACButtonClicked(object sender, EventArgs e)
        {
            var state = CurrentState;
            state.CurrentNumber = "0";
            state.PreviousNumber = "";
            state.Operation = "";
            state.NewNumber = true;
            state.EqualsPressed = false;
            UpdateDisplay();
        }

        private void OnOperatorButtonClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var state = CurrentState;

            // Eğer equals basıldıysa ve yeni bir operatör basılıyorsa
            if (state.EqualsPressed)
            {
                state.EqualsPressed = false;
                state.PreviousNumber = state.CurrentNumber;
                state.Operation = button.Text;
                state.NewNumber = true;
                UpdateDisplay();
                return;
            }

            // Eğer daha önce bir operasyon seçilmişse ve yeni sayı girilmişse, önce hesapla
            if (!string.IsNullOrEmpty(state.Operation) &&
                !string.IsNullOrEmpty(state.PreviousNumber) &&
                !string.IsNullOrEmpty(state.CurrentNumber) &&
                !state.NewNumber &&
                state.CurrentNumber != "Error")
            {
                Calculate(state);
                state.PreviousNumber = state.CurrentNumber;
            }
            else if (!string.IsNullOrEmpty(state.CurrentNumber) && state.CurrentNumber != "Error")
            {
                state.PreviousNumber = state.CurrentNumber;
            }

            state.Operation = button.Text;
            state.NewNumber = true;
            UpdateDisplay();
        }

        private void OnEqualsButtonClicked(object sender, EventArgs e)
        {
            var state = CurrentState;

            if (!string.IsNullOrEmpty(state.Operation) &&
                !string.IsNullOrEmpty(state.PreviousNumber) &&
                !string.IsNullOrEmpty(state.CurrentNumber) &&
                state.CurrentNumber != "Error")
            {
                string prevNum = state.PreviousNumber;
                string currNum = state.CurrentNumber;
                string operation = state.Operation;

                Calculate(state);

                CurrentLabel.Text = $"{prevNum} {operation} {currNum} =";
                state.PreviousNumber = "";
                state.Operation = "";
                state.NewNumber = true;
                state.EqualsPressed = true;

                UpdateDisplay();
            }
        }

        private void OnFunctionButtonClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var state = CurrentState;
            double value;
            string originalValue = state.CurrentNumber;

            // π için özel durum
            if (button.Text == "π")
            {
                value = Math.PI;
                state.CurrentNumber = FormatResult(Math.PI);
                CurrentLabel.Text = "π =";
                state.NewNumber = true;
                state.EqualsPressed = true;
                UpdateDisplay();
                return;
            }

            // Sayıyı parse et
            if (!double.TryParse(state.CurrentNumber, out value))
            {
                state.CurrentNumber = "Error";
                CurrentLabel.Text = "Error";
                state.NewNumber = true;
                UpdateDisplay();
                return;
            }

            double result = double.NaN;

            // x^y için özel işlem - iki sayı gerekir
            if (button.Text == "x^y")
            {
                if (string.IsNullOrEmpty(state.Operation))
                {
                    // İlk sayı girildi, şimdi üssü bekle
                    state.PreviousNumber = state.CurrentNumber;
                    state.Operation = "^";
                    state.NewNumber = true;
                    CurrentLabel.Text = $"{state.CurrentNumber} ^";
                    UpdateDisplay();
                    return;
                }
                else if (state.Operation == "^" && !string.IsNullOrEmpty(state.PreviousNumber))
                {
                    // İkinci sayı girildi, hesapla
                    if (double.TryParse(state.PreviousNumber, out double baseNum))
                    {
                        try
                        {
                            result = Math.Pow(baseNum, value);
                            CurrentLabel.Text = $"{baseNum} ^ {value} =";
                        }
                        catch
                        {
                            result = double.NaN;
                        }
                    }
                    state.Operation = "";
                    state.PreviousNumber = "";
                }
            }
            else
            {
                // Diğer fonksiyonlar
                result = button.Text switch
                {
                    "sin" => isDegreeMode ? Math.Sin(value * Math.PI / 180) : Math.Sin(value),
                    "cos" => isDegreeMode ? Math.Cos(value * Math.PI / 180) : Math.Cos(value),
                    "tan" => isDegreeMode ? Math.Tan(value * Math.PI / 180) : Math.Tan(value),
                    "√" => value >= 0 ? Math.Sqrt(value) : double.NaN,
                    "x²" => value * value,
                    "log" => value > 0 ? Math.Log10(value) : double.NaN,
                    "ln" => value > 0 ? Math.Log(value) : double.NaN,
                    "!" => (value >= 0 && value % 1 == 0 && value <= 20) ? Factorial((long)value) : double.NaN,
                    _ => value
                };

                // Label'ı güncelle
                if (button.Text != "x^y")
                {
                    CurrentLabel.Text = $"{button.Text}({originalValue}) =";
                }
            }

            // Sonucu kaydet
            if (button.Text != "x^y" || (button.Text == "x^y" && state.Operation != "^"))
            {
                state.CurrentNumber = (double.IsNaN(result) || double.IsInfinity(result)) ? "Error" : FormatResult(result);
                state.NewNumber = true;
                state.EqualsPressed = true;
                UpdateDisplay();
            }
        }

        private void Calculate(CalculatorState state)
        {
            if (!double.TryParse(state.PreviousNumber, out double prev) ||
                !double.TryParse(state.CurrentNumber, out double curr))
            {
                state.CurrentNumber = "Error";
                return;
            }

            double result = state.Operation switch
            {
                "+" => prev + curr,
                "-" => prev - curr,
                "×" => prev * curr,
                "÷" => curr != 0 ? prev / curr : double.NaN,
                "^" => Math.Pow(prev, curr),
                _ => double.NaN
            };

            state.CurrentNumber = (double.IsNaN(result) || double.IsInfinity(result)) ? "Error" : FormatResult(result);
        }

        private string FormatResult(double result)
        {
            // Çok küçük sayılar için bilimsel notasyon
            if (Math.Abs(result) < 0.000001 && result != 0)
            {
                return result.ToString("E6");
            }

            // Çok büyük sayılar için bilimsel notasyon
            if (Math.Abs(result) > 999999999999999)
            {
                return result.ToString("E6");
            }

            // Tam sayılar
            if (result % 1 == 0 && Math.Abs(result) < 1000000000000000)
            {
                return ((long)result).ToString();
            }

            // Ondalıklı sayılar - maksimum 10 anlamlı basamak
            string formatted = result.ToString("G10");

            // Gereksiz sıfırları temizle
            if (formatted.Contains("."))
            {
                formatted = formatted.TrimEnd('0').TrimEnd('.');
            }

            return formatted;
        }

        private long Factorial(long n)
        {
            if (n < 0 || n > 20) return 0;
            long res = 1;
            for (long i = 2; i <= n; i++) res *= i;
            return res;
        }
        #endregion
    }
}