using ComfortFurniture.Data;
using ComfortFurniture.Models;
using ComfortFurniture.Services;
using System.Drawing;
using System.Globalization;

namespace ComfortFurniture;

internal sealed class RawMaterialCalculatorForm : Form
{
    private static readonly Color MainBackground = Color.White;
    private static readonly Color AdditionalBackground = Color.FromArgb(210, 223, 255);
    private static readonly Color AccentColor = Color.FromArgb(53, 92, 189);

    private readonly ProductRepository _productRepository;
    private readonly RawMaterialCalculator _rawMaterialCalculator;

    private readonly ComboBox _productTypeComboBox = new();
    private readonly ComboBox _materialTypeComboBox = new();
    private readonly TextBox _quantityTextBox = new();
    private readonly TextBox _parameterOneTextBox = new();
    private readonly TextBox _parameterTwoTextBox = new();
    private readonly Label _resultLabel = new();
    private readonly Button _calculateButton = new();
    private readonly Button _backButton = new();
    private readonly TableLayoutPanel _fieldsLayout = new();

    public RawMaterialCalculatorForm(ProductRepository productRepository)
    {
        _productRepository = productRepository;
        _rawMaterialCalculator = new RawMaterialCalculator(DatabaseConnection.ConnectionString);

        Text = "Расчёт количества сырья";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(760, 610);
        Size = new Size(820, 660);
        BackColor = MainBackground;
        Font = new Font("Candara", 11F, FontStyle.Regular);

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Комфорт.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
        }

        BuildInterface();
        Shown += async (_, _) => await LoadLookupsAsync();
    }

    private void BuildInterface()
    {
        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = MainBackground,
            ColumnCount = 1,
            RowCount = 3,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(28, 12, 20, 8)
        };

        var title = new Label
        {
            Text = "Расчёт количества сырья",
            AutoSize = true,
            Location = new Point(24, 14),
            Font = new Font("Candara", 21F, FontStyle.Bold),
            ForeColor = AccentColor
        };

        var subtitle = new Label
        {
            Text = "Расчёт с учётом коэффициента продукции и потерь материала",
            AutoSize = true,
            Location = new Point(27, 56),
            Font = new Font("Candara", 11F),
            ForeColor = Color.FromArgb(45, 55, 75)
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        rootLayout.Controls.Add(header, 0, 0);

        ConfigureInputControls();
        _fieldsLayout.Dock = DockStyle.Fill;
        _fieldsLayout.BackColor = MainBackground;
        _fieldsLayout.ColumnCount = 2;
        _fieldsLayout.RowCount = 6;
        _fieldsLayout.Padding = new Padding(34, 18, 34, 10);
        _fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245));
        _fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int row = 0; row < 5; row++)
        {
            _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 57));
        }

        _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddField(_fieldsLayout, "Тип продукции:", _productTypeComboBox, 0);
        AddField(_fieldsLayout, "Тип материала:", _materialTypeComboBox, 1);
        AddField(_fieldsLayout, "Количество продукции, шт.:", _quantityTextBox, 2);
        AddField(_fieldsLayout, "Параметр продукции 1:", _parameterOneTextBox, 3);
        AddField(_fieldsLayout, "Параметр продукции 2:", _parameterTwoTextBox, 4);

        var resultPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(4, 10, 4, 4)
        };

        _resultLabel.Dock = DockStyle.Fill;
        _resultLabel.Text = "Введите данные и нажмите «Рассчитать».";
        _resultLabel.TextAlign = ContentAlignment.MiddleLeft;
        _resultLabel.Font = new Font("Candara", 12F, FontStyle.Bold);
        _resultLabel.ForeColor = AccentColor;
        resultPanel.Controls.Add(_resultLabel);
        _fieldsLayout.Controls.Add(resultPanel, 0, 5);
        _fieldsLayout.SetColumnSpan(resultPanel, 2);
        rootLayout.Controls.Add(_fieldsLayout, 0, 1);

        rootLayout.Controls.Add(BuildFooter(), 0, 2);
        Controls.Add(rootLayout);
    }

    private void ConfigureInputControls()
    {
        _productTypeComboBox.Dock = DockStyle.Fill;
        _productTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _productTypeComboBox.Font = new Font("Candara", 12F);

        _materialTypeComboBox.Dock = DockStyle.Fill;
        _materialTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _materialTypeComboBox.Font = new Font("Candara", 12F);

        ConfigureTextBox(_quantityTextBox, "Например: 10");
        ConfigureTextBox(_parameterOneTextBox, "Положительное число, например: 2,5");
        ConfigureTextBox(_parameterTwoTextBox, "Положительное число, например: 1,2");
    }

    private static void ConfigureTextBox(TextBox textBox, string placeholder)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.Font = new Font("Candara", 12F);
        textBox.PlaceholderText = placeholder;
    }

    private static void AddField(TableLayoutPanel layout, string labelText, Control input, int row)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Candara", 11F, FontStyle.Bold),
            Margin = new Padding(4, 5, 10, 5)
        };

        input.Margin = new Padding(4, 10, 4, 10);
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private Control BuildFooter()
    {
        var footer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(18, 12, 24, 12)
        };

        var buttonsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = AdditionalBackground,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        _backButton.Text = "Назад";
        _backButton.Size = new Size(125, 40);
        _backButton.FlatStyle = FlatStyle.Flat;
        _backButton.FlatAppearance.BorderColor = AccentColor;
        _backButton.BackColor = Color.White;
        _backButton.ForeColor = AccentColor;
        _backButton.Font = new Font("Candara", 11F, FontStyle.Bold);
        _backButton.Cursor = Cursors.Hand;
        _backButton.Click += (_, _) => Close();

        _calculateButton.Text = "Рассчитать";
        _calculateButton.Size = new Size(145, 40);
        _calculateButton.FlatStyle = FlatStyle.Flat;
        _calculateButton.FlatAppearance.BorderSize = 0;
        _calculateButton.BackColor = AccentColor;
        _calculateButton.ForeColor = Color.White;
        _calculateButton.Font = new Font("Candara", 11F, FontStyle.Bold);
        _calculateButton.Cursor = Cursors.Hand;
        _calculateButton.Enabled = false;
        _calculateButton.Click += async (_, _) => await CalculateAsync();

        buttonsPanel.Controls.Add(_backButton);
        buttonsPanel.Controls.Add(_calculateButton);
        footer.Controls.Add(buttonsPanel);
        return footer;
    }

    private async Task LoadLookupsAsync()
    {
        _fieldsLayout.Enabled = false;
        _calculateButton.Enabled = false;

        try
        {
            List<LookupItem> productTypes = await _productRepository.GetProductTypesAsync();
            List<LookupItem> materialTypes = await _productRepository.GetMaterialTypesAsync();

            _productTypeComboBox.DisplayMember = nameof(LookupItem.Name);
            _productTypeComboBox.ValueMember = nameof(LookupItem.Id);
            _productTypeComboBox.DataSource = productTypes;

            _materialTypeComboBox.DisplayMember = nameof(LookupItem.Name);
            _materialTypeComboBox.ValueMember = nameof(LookupItem.Id);
            _materialTypeComboBox.DataSource = materialTypes;

            if (productTypes.Count == 0 || materialTypes.Count == 0)
            {
                MessageBox.Show(
                    "В базе данных отсутствуют типы продукции или типы материалов. " +
                    "Заполните таблицы ProductTypes и MaterialTypes, затем повторите попытку.",
                    "Нет данных для расчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            _calculateButton.Enabled = true;
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Не удалось загрузить справочники для расчёта сырья. Проверьте подключение к SQL Server.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка загрузки данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }
        finally
        {
            if (!IsDisposed)
            {
                _fieldsLayout.Enabled = true;
            }
        }
    }

    private async Task CalculateAsync()
    {
        if (_productTypeComboBox.SelectedItem is not LookupItem productType)
        {
            ShowValidationMessage("Выберите тип продукции.", _productTypeComboBox);
            return;
        }

        if (_materialTypeComboBox.SelectedItem is not LookupItem materialType)
        {
            ShowValidationMessage("Выберите тип материала.", _materialTypeComboBox);
            return;
        }

        if (!int.TryParse(_quantityTextBox.Text.Trim(), NumberStyles.Integer,
                CultureInfo.CurrentCulture, out int productQuantity) || productQuantity <= 0)
        {
            ShowValidationMessage("Количество продукции должно быть целым положительным числом. Например: 10.", _quantityTextBox);
            return;
        }

        if (!TryParsePositiveDouble(_parameterOneTextBox.Text, out double parameterOne))
        {
            ShowValidationMessage("Первый параметр должен быть положительным числом. Например: 2,5.", _parameterOneTextBox);
            return;
        }

        if (!TryParsePositiveDouble(_parameterTwoTextBox.Text, out double parameterTwo))
        {
            ShowValidationMessage("Второй параметр должен быть положительным числом. Например: 1,2.", _parameterTwoTextBox);
            return;
        }

        _calculateButton.Enabled = false;
        _resultLabel.Text = "Выполняется расчёт...";

        try
        {
            int result = await Task.Run(() => _rawMaterialCalculator.CalculateRequiredMaterial(
                productType.Id,
                materialType.Id,
                productQuantity,
                parameterOne,
                parameterTwo));

            if (result == -1)
            {
                _resultLabel.Text = "Не удалось выполнить расчёт.";
                MessageBox.Show(
                    "Расчёт не выполнен. Проверьте, что выбранные типы существуют в базе данных, " +
                    "все числовые значения положительны и SQL Server доступен. " +
                    "При слишком большом результате метод также возвращает -1.",
                    "Ошибка расчёта сырья",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _resultLabel.Text = $"Необходимое количество сырья: {result.ToString("N0", CultureInfo.GetCultureInfo("ru-RU"))}";
        }
        catch (Exception exception)
        {
            _resultLabel.Text = "Не удалось выполнить расчёт.";
            MessageBox.Show(
                "Во время расчёта произошла ошибка. Проверьте подключение к базе данных и повторите попытку.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка расчёта сырья",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                _calculateButton.Enabled = true;
            }
        }
    }

    private static bool TryParsePositiveDouble(string text, out double value)
    {
        string normalizedText = text.Trim()
            .Replace("\u00A0", string.Empty, StringComparison.Ordinal)
            .Replace(" ", string.Empty, StringComparison.Ordinal);

        CultureInfo[] cultures =
        {
            CultureInfo.GetCultureInfo("ru-RU"),
            CultureInfo.CurrentCulture,
            CultureInfo.InvariantCulture
        };

        foreach (CultureInfo culture in cultures)
        {
            if (double.TryParse(normalizedText, NumberStyles.Float, culture, out value) &&
                double.IsFinite(value) && value > 0)
            {
                return true;
            }
        }

        value = 0;
        return false;
    }

    private static void ShowValidationMessage(string message, Control control)
    {
        MessageBox.Show(
            message,
            "Проверьте введённые данные",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        control.Focus();
    }
}
