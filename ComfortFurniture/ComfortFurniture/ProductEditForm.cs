using ComfortFurniture.Data;
using ComfortFurniture.Models;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Globalization;

namespace ComfortFurniture;

internal sealed class ProductEditForm : Form
{
    private static readonly Color MainBackground = Color.White;
    private static readonly Color AdditionalBackground = Color.FromArgb(210, 223, 255);
    private static readonly Color AccentColor = Color.FromArgb(53, 92, 189);

    private readonly ProductRepository _productRepository;
    private readonly int? _productId;

    private readonly TextBox _articleTextBox = new();
    private readonly ComboBox _productTypeComboBox = new();
    private readonly TextBox _productNameTextBox = new();
    private readonly TextBox _priceTextBox = new();
    private readonly ComboBox _mainMaterialComboBox = new();
    private readonly Button _saveButton = new();
    private readonly Button _backButton = new();

    private bool _isLoading = true;
    private bool _isDirty;
    private bool _isSaved;

    public ProductEditForm(ProductRepository productRepository, int? productId = null)
    {
        _productRepository = productRepository;
        _productId = productId;

        Text = productId.HasValue ? "Редактирование продукции" : "Добавление продукции";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(720, 520);
        BackColor = MainBackground;
        Font = new Font("Candara", 11F, FontStyle.Regular);

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Комфорт.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
        }

        BuildInterface();
        ConnectChangeEvents();
        Shown += async (_, _) => await LoadFormDataAsync();
        FormClosing += ProductEditForm_FormClosing;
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

        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(28, 12, 20, 8)
        };

        var title = new Label
        {
            Text = _productId.HasValue ? "Редактирование продукции" : "Добавление продукции",
            AutoSize = true,
            Location = new Point(24, 12),
            Font = new Font("Candara", 21F, FontStyle.Bold),
            ForeColor = AccentColor
        };

        var subtitle = new Label
        {
            Text = "Укажите основные сведения об изделии",
            AutoSize = true,
            Location = new Point(27, 52),
            Font = new Font("Candara", 11F),
            ForeColor = Color.FromArgb(45, 55, 75)
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        rootLayout.Controls.Add(header, 0, 0);

        ConfigureInputControls();

        var fieldsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = MainBackground,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(34, 24, 34, 18)
        };

        fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205));
        fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        for (int row = 0; row < 5; row++)
        {
            fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        }

        AddField(fieldsLayout, "Артикул:", _articleTextBox, 0);
        AddField(fieldsLayout, "Тип продукции:", _productTypeComboBox, 1);
        AddField(fieldsLayout, "Наименование:", _productNameTextBox, 2);
        AddField(fieldsLayout, "Минимальная стоимость, ₽:", _priceTextBox, 3);
        AddField(fieldsLayout, "Основной материал:", _mainMaterialComboBox, 4);
        rootLayout.Controls.Add(fieldsLayout, 0, 1);

        var buttonsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(18, 12, 28, 12)
        };

        _backButton.Text = "Назад";
        _backButton.Size = new Size(130, 38);
        _backButton.Location = new Point(420, 14);
        _backButton.FlatStyle = FlatStyle.Flat;
        _backButton.FlatAppearance.BorderColor = AccentColor;
        _backButton.BackColor = Color.White;
        _backButton.ForeColor = AccentColor;
        _backButton.Font = new Font("Candara", 11F, FontStyle.Bold);
        _backButton.Cursor = Cursors.Hand;
        _backButton.Click += (_, _) => Close();

        _saveButton.Text = "Сохранить";
        _saveButton.Size = new Size(130, 38);
        _saveButton.Location = new Point(565, 14);
        _saveButton.FlatStyle = FlatStyle.Flat;
        _saveButton.FlatAppearance.BorderSize = 0;
        _saveButton.BackColor = AccentColor;
        _saveButton.ForeColor = Color.White;
        _saveButton.Font = new Font("Candara", 11F, FontStyle.Bold);
        _saveButton.Cursor = Cursors.Hand;
        _saveButton.Enabled = false;
        _saveButton.Click += async (_, _) => await SaveProductAsync();

        buttonsPanel.Controls.Add(_backButton);
        buttonsPanel.Controls.Add(_saveButton);
        rootLayout.Controls.Add(buttonsPanel, 0, 2);

        Controls.Add(rootLayout);
    }

    private void ConfigureInputControls()
    {
        _articleTextBox.Dock = DockStyle.Fill;
        _articleTextBox.MaxLength = 50;
        _articleTextBox.Font = new Font("Candara", 12F);

        _productTypeComboBox.Dock = DockStyle.Fill;
        _productTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _productTypeComboBox.Font = new Font("Candara", 12F);

        _productNameTextBox.Dock = DockStyle.Fill;
        _productNameTextBox.MaxLength = 200;
        _productNameTextBox.Font = new Font("Candara", 12F);

        _priceTextBox.Dock = DockStyle.Fill;
        _priceTextBox.MaxLength = 24;
        _priceTextBox.Font = new Font("Candara", 12F);
        _priceTextBox.PlaceholderText = "Например: 25990,00";

        _mainMaterialComboBox.Dock = DockStyle.Fill;
        _mainMaterialComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _mainMaterialComboBox.Font = new Font("Candara", 12F);
    }

    private static void AddField(TableLayoutPanel layout, string labelText, Control input, int row)
    {
        var label = new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Candara", 11F, FontStyle.Bold),
            Margin = new Padding(4, 8, 10, 8)
        };

        input.Margin = new Padding(4, 11, 4, 11);
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private void ConnectChangeEvents()
    {
        _articleTextBox.TextChanged += (_, _) => MarkAsChanged();
        _productTypeComboBox.SelectedIndexChanged += (_, _) => MarkAsChanged();
        _productNameTextBox.TextChanged += (_, _) => MarkAsChanged();
        _priceTextBox.TextChanged += (_, _) => MarkAsChanged();
        _mainMaterialComboBox.SelectedIndexChanged += (_, _) => MarkAsChanged();
    }

    private void MarkAsChanged()
    {
        if (!_isLoading && !_isSaved)
        {
            _isDirty = true;
        }
    }

    private async Task LoadFormDataAsync()
    {
        SetEditorEnabled(false);

        try
        {
            List<LookupItem> productTypes = await _productRepository.GetProductTypesAsync();
            List<LookupItem> materialTypes = await _productRepository.GetMaterialTypesAsync();

            _productTypeComboBox.DisplayMember = nameof(LookupItem.Name);
            _productTypeComboBox.ValueMember = nameof(LookupItem.Id);
            _productTypeComboBox.DataSource = productTypes;

            _mainMaterialComboBox.DisplayMember = nameof(LookupItem.Name);
            _mainMaterialComboBox.ValueMember = nameof(LookupItem.Id);
            _mainMaterialComboBox.DataSource = materialTypes;

            if (productTypes.Count == 0 || materialTypes.Count == 0)
            {
                MessageBox.Show(
                    "В базе данных отсутствуют типы продукции или материалы. " +
                    "Проверьте заполнение таблиц ProductTypes и MaterialTypes.",
                    "Не удалось открыть форму",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            if (_productId.HasValue)
            {
                ProductEditModel? product = await _productRepository.GetProductForEditAsync(_productId.Value);
                if (product is null)
                {
                    MessageBox.Show(
                        "Выбранная продукция не найдена в базе данных. Обновите список и выберите другую запись.",
                        "Запись не найдена",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                _articleTextBox.Text = product.Article;
                _productNameTextBox.Text = product.ProductName;
                _priceTextBox.Text = product.MinPartnerPrice.ToString("0.00", CultureInfo.CurrentCulture);
                _productTypeComboBox.SelectedValue = product.ProductTypeId;
                _mainMaterialComboBox.SelectedValue = product.MainMaterialTypeId;
            }

            _isDirty = false;
            _isLoading = false;
            SetEditorEnabled(true);
            _articleTextBox.Focus();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Не удалось загрузить справочники или сведения о продукции из базы данных.\n\n" +
                "Проверьте подключение к SQL Server и наличие таблиц ProductTypes, MaterialTypes и Products.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка загрузки формы",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }
    }

    private void SetEditorEnabled(bool enabled)
    {
        _articleTextBox.Enabled = enabled;
        _productTypeComboBox.Enabled = enabled;
        _productNameTextBox.Enabled = enabled;
        _priceTextBox.Enabled = enabled;
        _mainMaterialComboBox.Enabled = enabled;
        _saveButton.Enabled = enabled;
    }

    private async Task SaveProductAsync()
    {
        if (!TryCreateProductModel(out ProductEditModel? product, out string errorMessage, out Control? invalidControl))
        {
            MessageBox.Show(
                errorMessage,
                "Проверьте введённые данные",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            invalidControl?.Focus();
            return;
        }

        _saveButton.Enabled = false;

        try
        {
            if (_productId.HasValue)
            {
                product!.ProductId = _productId.Value;
                await _productRepository.UpdateProductAsync(product);
            }
            else
            {
                await _productRepository.InsertProductAsync(product!);
            }

            _isSaved = true;
            _isDirty = false;

            MessageBox.Show(
                _productId.HasValue
                    ? "Изменения продукции успешно сохранены."
                    : "Новая продукция успешно добавлена.",
                "Сохранение завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException exception)
        {
            string message = exception.Number switch
            {
                547 => "Не удалось сохранить продукцию: выбранный тип продукции или основной материал больше не существует. " +
                      "Закройте форму, обновите данные и повторите попытку.",
                2628 or 8152 => "Одно из текстовых значений превышает допустимую длину. " +
                                "Сократите артикул до 50 символов, а наименование до 200 символов.",
                _ => "SQL Server не смог сохранить продукцию. Проверьте подключение и повторите попытку.\n\n" +
                     $"Техническая информация: {exception.Message}"
            };

            MessageBox.Show(message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Не удалось сохранить продукцию. Проверьте введённые данные и повторите попытку.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка сохранения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed && !_isSaved)
            {
                _saveButton.Enabled = true;
            }
        }
    }

    private bool TryCreateProductModel(
        out ProductEditModel? product,
        out string errorMessage,
        out Control? invalidControl)
    {
        product = null;
        errorMessage = string.Empty;
        invalidControl = null;

        string article = _articleTextBox.Text.Trim();
        if (article.Length == 0)
        {
            errorMessage = "Укажите артикул продукции.";
            invalidControl = _articleTextBox;
            return false;
        }

        if (_productTypeComboBox.SelectedItem is not LookupItem productType)
        {
            errorMessage = "Выберите тип продукции из выпадающего списка.";
            invalidControl = _productTypeComboBox;
            return false;
        }

        string productName = _productNameTextBox.Text.Trim();
        if (productName.Length == 0)
        {
            errorMessage = "Укажите наименование продукции.";
            invalidControl = _productNameTextBox;
            return false;
        }

        if (!TryParsePrice(_priceTextBox.Text, out decimal price))
        {
            errorMessage = "Введите минимальную стоимость числом. Пример: 25990,00.";
            invalidControl = _priceTextBox;
            return false;
        }

        if (price < 0)
        {
            errorMessage = "Минимальная стоимость не может быть отрицательной.";
            invalidControl = _priceTextBox;
            return false;
        }

        if (price >= 10000000000000000m)
        {
            errorMessage = "Стоимость слишком велика. Максимальное значение для этого поля: 9 999 999 999 999 999,99 ₽.";
            invalidControl = _priceTextBox;
            return false;
        }

        if (decimal.Round(price, 2) != price)
        {
            errorMessage = "Стоимость должна содержать не более двух знаков после запятой.";
            invalidControl = _priceTextBox;
            return false;
        }

        if (_mainMaterialComboBox.SelectedItem is not LookupItem material)
        {
            errorMessage = "Выберите основной материал из выпадающего списка.";
            invalidControl = _mainMaterialComboBox;
            return false;
        }

        product = new ProductEditModel
        {
            Article = article,
            ProductTypeId = productType.Id,
            ProductName = productName,
            MinPartnerPrice = price,
            MainMaterialTypeId = material.Id
        };

        return true;
    }

    private static bool TryParsePrice(string text, out decimal price)
    {
        string normalizedText = text.Trim()
            .Replace("\u00A0", string.Empty, StringComparison.Ordinal)
            .Replace(" ", string.Empty, StringComparison.Ordinal);

        NumberStyles numberStyles = NumberStyles.AllowLeadingWhite |
                                   NumberStyles.AllowTrailingWhite |
                                   NumberStyles.AllowLeadingSign |
                                   NumberStyles.AllowDecimalPoint;
        CultureInfo[] cultures =
        {
            CultureInfo.GetCultureInfo("ru-RU"),
            CultureInfo.CurrentCulture,
            CultureInfo.InvariantCulture
        };

        foreach (CultureInfo culture in cultures)
        {
            if (decimal.TryParse(normalizedText, numberStyles, culture, out price))
            {
                return true;
            }
        }

        price = 0;
        return false;
    }

    private void ProductEditForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isDirty && !_isSaved)
        {
            DialogResult result = MessageBox.Show(
                "Есть несохранённые изменения. Закрыть форму и потерять введённые данные?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            e.Cancel = result != DialogResult.Yes;
        }
    }
}
