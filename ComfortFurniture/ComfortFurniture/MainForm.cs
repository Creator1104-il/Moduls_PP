using ComfortFurniture.Data;
using ComfortFurniture.Models;
using System.Drawing;

namespace ComfortFurniture;

public sealed class MainForm : Form
{
    private static readonly Color MainBackground = Color.White;
    private static readonly Color AdditionalBackground = Color.FromArgb(210, 223, 255);
    private static readonly Color AccentColor = Color.FromArgb(53, 92, 189);

    private readonly ProductRepository _productRepository = new();
    private readonly DataGridView _productsGrid = new();
    private readonly TextBox _searchTextBox = new();
    private readonly Button _refreshButton = new();
    private readonly Button _addButton = new();
    private readonly Button _editButton = new();
    private readonly Button _workshopsButton = new();
    private readonly Button _rawMaterialButton = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    private List<ProductListItem> _allProducts = new();
    private string? _sortPropertyName;
    private bool _sortAscending = true;

    public MainForm()
    {
        Text = "Продукция компании «Комфорт»";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1120, 650);
        Size = new Size(1380, 800);
        BackColor = MainBackground;
        Font = new Font("Times New Roman", 11F, FontStyle.Regular);

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Комфорт.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
        }

        BuildInterface();
        Shown += async (_, _) => await LoadProductsAsync();
    }

    private void BuildInterface()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = MainBackground,
            ColumnCount = 1,
            RowCount = 4,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        layout.Controls.Add(BuildHeader(), 0, 0);
        layout.Controls.Add(BuildToolbar(), 0, 1);
        ConfigureProductsGrid();
        layout.Controls.Add(_productsGrid, 0, 2);
        layout.Controls.Add(BuildStatusStrip(), 0, 3);

        Controls.Add(layout);
    }

    private Control BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(18, 8, 18, 8)
        };

        var logo = new PictureBox
        {
            Location = new Point(18, 8),
            Size = new Size(104, 104),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = AdditionalBackground
        };

        string logoPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Комфорт.png");
        if (File.Exists(logoPath))
        {
            using var image = Image.FromFile(logoPath);
            logo.Image = new Bitmap(image);
        }

        var title = new Label
        {
            Text = "Продукция компании «Комфорт»",
            AutoSize = true,
            Location = new Point(142, 25),
            Font = new Font("Times New Roman", 22F, FontStyle.Bold),
            ForeColor = AccentColor
        };

        var subtitle = new Label
        {
            Text = "Каталог мебели и сведения о производстве",
            AutoSize = true,
            Location = new Point(146, 70),
            Font = new Font("Times New Roman", 12F, FontStyle.Regular),
            ForeColor = Color.FromArgb(45, 55, 75)
        };

        header.Controls.Add(logo);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        return header;
    }

    private Control BuildToolbar()
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = MainBackground,
            Padding = new Padding(18, 8, 18, 8)
        };

        var searchLabel = new Label
        {
            Text = "Поиск продукции:",
            AutoSize = true,
            Location = new Point(5, 10),
            Font = new Font("Times New Roman", 11F, FontStyle.Bold)
        };

        _searchTextBox.Location = new Point(145, 10);
        _searchTextBox.Size = new Size(300, 30);
        _searchTextBox.Font = new Font("Times New Roman", 11F);
        _searchTextBox.PlaceholderText = "Артикул, название или тип";
        _searchTextBox.TextChanged += (_, _) => ApplySearchFilter();

        ConfigureActionButton(_refreshButton, "Обновить список", new Point(465, 8), new Size(145, 36));
        _refreshButton.Click += async (_, _) => await LoadProductsAsync();

        ConfigureActionButton(_addButton, "Добавить", new Point(625, 8), new Size(130, 36));
        _addButton.Click += async (_, _) => await OpenProductFormAsync(null);

        ConfigureActionButton(_editButton, "Редактировать", new Point(770, 8), new Size(150, 36));
        _editButton.Click += async (_, _) => await EditSelectedProductAsync();
        _editButton.Enabled = false;

        ConfigureActionButton(_workshopsButton, "Цеха производства", new Point(930, 8), new Size(170, 36));
        _workshopsButton.Enabled = false;
        _workshopsButton.Click += async (_, _) => await ShowSelectedProductWorkshopsAsync();

        ConfigureActionButton(_rawMaterialButton, "Расчёт сырья", new Point(145, 52), new Size(160, 34));
        _rawMaterialButton.Click += (_, _) => OpenRawMaterialCalculator();

        toolbar.Controls.Add(searchLabel);
        toolbar.Controls.Add(_searchTextBox);
        toolbar.Controls.Add(_refreshButton);
        toolbar.Controls.Add(_addButton);
        toolbar.Controls.Add(_editButton);
        toolbar.Controls.Add(_workshopsButton);
        toolbar.Controls.Add(_rawMaterialButton);
        return toolbar;
    }

    private static void ConfigureActionButton(Button button, string text, Point location, Size size)
    {
        button.Text = text;
        button.Location = location;
        button.Size = size;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = AccentColor;
        button.ForeColor = Color.White;
        button.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    private void ConfigureProductsGrid()
    {
        _productsGrid.Dock = DockStyle.Fill;
        _productsGrid.BackgroundColor = MainBackground;
        _productsGrid.BorderStyle = BorderStyle.None;
        _productsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _productsGrid.GridColor = Color.FromArgb(225, 230, 240);
        _productsGrid.AllowUserToAddRows = false;
        _productsGrid.AllowUserToDeleteRows = false;
        _productsGrid.AllowUserToResizeRows = false;
        _productsGrid.ReadOnly = true;
        _productsGrid.MultiSelect = false;
        _productsGrid.RowHeadersVisible = false;
        // Используем только вручную созданные столбцы с русскими заголовками.
        // Иначе при повторной привязке DataSource WinForms может создать автоколонки
        // с названиями свойств модели (ProductId, Article и т. д.).
        _productsGrid.AutoGenerateColumns = false;
        _productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _productsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        _productsGrid.ColumnHeadersHeight = 46;
        _productsGrid.RowTemplate.Height = 42;
        _productsGrid.EnableHeadersVisualStyles = false;
        _productsGrid.Font = new Font("Times New Roman", 10.5F);

        _productsGrid.ColumnHeadersDefaultCellStyle.BackColor = AdditionalBackground;
        _productsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 40, 60);
        _productsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AdditionalBackground;
        _productsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 40, 60);
        _productsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
        _productsGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        _productsGrid.DefaultCellStyle.BackColor = Color.White;
        _productsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 40, 50);
        _productsGrid.DefaultCellStyle.SelectionBackColor = AccentColor;
        _productsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
        _productsGrid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
        _productsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.ProductId),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "ID",
            FillWeight = 7
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.Article),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Артикул",
            FillWeight = 12
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.ProductTypeName),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Тип продукции",
            FillWeight = 15
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.ProductName),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Наименование продукции",
            FillWeight = 29
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.MinPartnerPrice),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Минимальная стоимость, ₽",
            FillWeight = 16,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N2",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.MainMaterial),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Основной материал",
            FillWeight = 18
        });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductListItem.ProductionTimeHours),
            SortMode = DataGridViewColumnSortMode.Programmatic,
            HeaderText = "Время изготовления, ч",
            FillWeight = 13,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });

        _productsGrid.ColumnHeaderMouseClick += ProductsGrid_ColumnHeaderMouseClick;
        _productsGrid.CellDoubleClick += ProductsGrid_CellDoubleClick;
        _productsGrid.KeyDown += ProductsGrid_KeyDown;
        _productsGrid.SelectionChanged += (_, _) => UpdateEditButtonState();
        UpdateSortHeaderAppearance();
    }

    private Control BuildStatusStrip()
    {
        var statusStrip = new StatusStrip
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            SizingGrip = false,
            Font = new Font("Times New Roman", 9.5F)
        };

        _statusLabel.Text = "Подготовка к загрузке данных...";
        statusStrip.Items.Add(_statusLabel);
        return statusStrip;
    }

    private async Task LoadProductsAsync()
    {
        _refreshButton.Enabled = false;
        _addButton.Enabled = false;
        _editButton.Enabled = false;
        _workshopsButton.Enabled = false;
        _statusLabel.Text = "Загрузка продукции из базы данных...";

        try
        {
            _allProducts = await _productRepository.GetProductsAsync();
            ApplySearchFilter();
            _statusLabel.Text = $"Загружено записей: {_allProducts.Count}";
        }
        catch (Exception exception)
        {
            _statusLabel.Text = "Не удалось загрузить продукцию.";

            MessageBox.Show(
                "Не удалось получить список продукции из базы данных.\n\n" +
                "Проверьте, что служба SQL Server запущена, база ComfortFurniture существует " +
                "и имя сервера в файле DatabaseConnection.cs совпадает с именем сервера в SSMS.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка загрузки продукции",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _refreshButton.Enabled = true;
            _addButton.Enabled = true;
            UpdateEditButtonState();
        }
    }

    private async Task OpenProductFormAsync(int? productId)
    {
        using var editForm = new ProductEditForm(_productRepository, productId);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            await LoadProductsAsync();
        }
    }

    private async Task EditSelectedProductAsync()
    {
        if (_productsGrid.CurrentRow?.DataBoundItem is not ProductListItem selectedProduct)
        {
            MessageBox.Show(
                "Сначала выберите продукцию в таблице, которую необходимо отредактировать.",
                "Продукция не выбрана",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        await OpenProductFormAsync(selectedProduct.ProductId);
    }

    private Task ShowSelectedProductWorkshopsAsync()
    {
        if (_productsGrid.CurrentRow?.DataBoundItem is not ProductListItem selectedProduct)
        {
            MessageBox.Show(
                "Сначала выберите продукцию в таблице, чтобы посмотреть цеха, в которых она изготавливается.",
                "Продукция не выбрана",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return Task.CompletedTask;
        }

        using var workshopsForm = new ProductWorkshopsForm(_productRepository, selectedProduct);
        workshopsForm.ShowDialog(this);
        return Task.CompletedTask;
    }

    private void OpenRawMaterialCalculator()
    {
        using var calculatorForm = new RawMaterialCalculatorForm(_productRepository);
        calculatorForm.ShowDialog(this);
    }

    private async void ProductsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 &&
            _productsGrid.Rows[e.RowIndex].DataBoundItem is ProductListItem selectedProduct)
        {
            await OpenProductFormAsync(selectedProduct.ProductId);
        }
    }

    private async void ProductsGrid_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            await EditSelectedProductAsync();
        }
    }

    private void UpdateEditButtonState()
    {
        bool hasSelectedProduct = _productsGrid.CurrentRow?.DataBoundItem is ProductListItem;
        _editButton.Enabled = hasSelectedProduct;
        _workshopsButton.Enabled = hasSelectedProduct;
    }

    private void ProductsGrid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0)
        {
            return;
        }

        DataGridViewColumn selectedColumn = _productsGrid.Columns[e.ColumnIndex];
        string propertyName = selectedColumn.DataPropertyName;

        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return;
        }

        if (_sortPropertyName == propertyName)
        {
            _sortAscending = !_sortAscending;
        }
        else
        {
            _sortPropertyName = propertyName;
            _sortAscending = true;
        }

        UpdateSortHeaderAppearance();
        ApplySearchFilter();
    }

    private void UpdateSortHeaderAppearance()
    {
        foreach (DataGridViewColumn column in _productsGrid.Columns)
        {
            bool isActiveSortColumn = column.DataPropertyName == _sortPropertyName;
            Color headerBackColor = isActiveSortColumn ? AccentColor : AdditionalBackground;
            Color headerForeColor = isActiveSortColumn ? Color.White : Color.FromArgb(30, 40, 60);

            column.HeaderCell.Style.BackColor = headerBackColor;
            column.HeaderCell.Style.ForeColor = headerForeColor;
            column.HeaderCell.Style.SelectionBackColor = headerBackColor;
            column.HeaderCell.Style.SelectionForeColor = headerForeColor;
            column.HeaderCell.SortGlyphDirection = isActiveSortColumn
                ? (_sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                : SortOrder.None;
        }
    }

    private void ApplySearchFilter()
    {
        string searchText = _searchTextBox.Text.Trim();

        List<ProductListItem> filteredProducts;
        if (string.IsNullOrWhiteSpace(searchText))
        {
            filteredProducts = _allProducts;
        }
        else
        {
            filteredProducts = _allProducts
                .Where(product =>
                    product.Article.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    product.ProductName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    product.ProductTypeName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    product.MainMaterial.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        IEnumerable<ProductListItem> sortedProducts = filteredProducts;

        if (_sortPropertyName is not null)
        {
            sortedProducts = (_sortPropertyName, _sortAscending) switch
            {
                (nameof(ProductListItem.ProductId), true) => filteredProducts.OrderBy(product => product.ProductId),
                (nameof(ProductListItem.ProductId), false) => filteredProducts.OrderByDescending(product => product.ProductId),
                (nameof(ProductListItem.Article), true) => filteredProducts.OrderBy(product => product.Article, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.Article), false) => filteredProducts.OrderByDescending(product => product.Article, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.ProductTypeName), true) => filteredProducts.OrderBy(product => product.ProductTypeName, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.ProductTypeName), false) => filteredProducts.OrderByDescending(product => product.ProductTypeName, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.ProductName), true) => filteredProducts.OrderBy(product => product.ProductName, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.ProductName), false) => filteredProducts.OrderByDescending(product => product.ProductName, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.MinPartnerPrice), true) => filteredProducts.OrderBy(product => product.MinPartnerPrice),
                (nameof(ProductListItem.MinPartnerPrice), false) => filteredProducts.OrderByDescending(product => product.MinPartnerPrice),
                (nameof(ProductListItem.MainMaterial), true) => filteredProducts.OrderBy(product => product.MainMaterial, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.MainMaterial), false) => filteredProducts.OrderByDescending(product => product.MainMaterial, StringComparer.CurrentCultureIgnoreCase),
                (nameof(ProductListItem.ProductionTimeHours), true) => filteredProducts.OrderBy(product => product.ProductionTimeHours),
                (nameof(ProductListItem.ProductionTimeHours), false) => filteredProducts.OrderByDescending(product => product.ProductionTimeHours),
                _ => filteredProducts
            };
        }

        _productsGrid.DataSource = null;
        _productsGrid.DataSource = sortedProducts.ToList();
        UpdateEditButtonState();

        _statusLabel.Text = string.IsNullOrWhiteSpace(searchText)
            ? $"Загружено записей: {_allProducts.Count}"
            : $"Найдено записей: {filteredProducts.Count} из {_allProducts.Count}";
    }
}
