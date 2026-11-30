using ComfortFurniture.Data;
using ComfortFurniture.Models;
using System.Drawing;

namespace ComfortFurniture;

internal sealed class ProductWorkshopsForm : Form
{
    private static readonly Color MainBackground = Color.White;
    private static readonly Color AdditionalBackground = Color.FromArgb(210, 223, 255);
    private static readonly Color AccentColor = Color.FromArgb(53, 92, 189);

    private readonly ProductRepository _productRepository;
    private readonly ProductListItem _product;
    private readonly DataGridView _workshopsGrid = new();
    private readonly ToolStripStatusLabel _statusLabel = new();
    private readonly Button _backButton = new();

    public ProductWorkshopsForm(ProductRepository productRepository, ProductListItem product)
    {
        _productRepository = productRepository;
        _product = product;

        Text = "Производственные цеха";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(900, 560);
        Size = new Size(1080, 650);
        BackColor = MainBackground;
        Font = new Font("Candara", 11F, FontStyle.Regular);

        string iconPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Комфорт.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
        }

        BuildInterface();
        Shown += async (_, _) => await LoadWorkshopsAsync();
    }

    private void BuildInterface()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = MainBackground,
            ColumnCount = 1,
            RowCount = 3,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(28, 12, 20, 8)
        };

        var title = new Label
        {
            Text = "Производственные цеха",
            AutoSize = true,
            Location = new Point(24, 12),
            Font = new Font("Candara", 21F, FontStyle.Bold),
            ForeColor = AccentColor
        };

        var productInfo = new Label
        {
            Text = $"Артикул {_product.Article}  |  {_product.ProductName}",
            AutoSize = false,
            Location = new Point(27, 54),
            Size = new Size(960, 42),
            Font = new Font("Candara", 12F, FontStyle.Regular),
            ForeColor = Color.FromArgb(45, 55, 75),
            AutoEllipsis = true
        };

        header.Controls.Add(title);
        header.Controls.Add(productInfo);
        layout.Controls.Add(header, 0, 0);

        ConfigureWorkshopsGrid();
        layout.Controls.Add(_workshopsGrid, 0, 1);
        layout.Controls.Add(BuildFooter(), 0, 2);

        Controls.Add(layout);
    }

    private void ConfigureWorkshopsGrid()
    {
        _workshopsGrid.Dock = DockStyle.Fill;
        _workshopsGrid.BackgroundColor = MainBackground;
        _workshopsGrid.BorderStyle = BorderStyle.None;
        _workshopsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _workshopsGrid.GridColor = Color.FromArgb(225, 230, 240);
        _workshopsGrid.AllowUserToAddRows = false;
        _workshopsGrid.AllowUserToDeleteRows = false;
        _workshopsGrid.AllowUserToResizeRows = false;
        _workshopsGrid.ReadOnly = true;
        _workshopsGrid.MultiSelect = false;
        _workshopsGrid.RowHeadersVisible = false;
        _workshopsGrid.AutoGenerateColumns = false;
        _workshopsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _workshopsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _workshopsGrid.ColumnHeadersHeight = 48;
        _workshopsGrid.RowTemplate.Height = 44;
        _workshopsGrid.EnableHeadersVisualStyles = false;
        _workshopsGrid.Font = new Font("Candara", 11F);

        _workshopsGrid.ColumnHeadersDefaultCellStyle.BackColor = AdditionalBackground;
        _workshopsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 40, 60);
        _workshopsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AdditionalBackground;
        _workshopsGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 40, 60);
        _workshopsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Candara", 11F, FontStyle.Bold);
        _workshopsGrid.DefaultCellStyle.BackColor = Color.White;
        _workshopsGrid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 40, 50);
        _workshopsGrid.DefaultCellStyle.SelectionBackColor = AccentColor;
        _workshopsGrid.DefaultCellStyle.SelectionForeColor = Color.White;
        _workshopsGrid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        _workshopsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

        _workshopsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductWorkshopListItem.WorkshopName),
            HeaderText = "Название цеха",
            FillWeight = 55
        });
        _workshopsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductWorkshopListItem.WorkersCount),
            HeaderText = "Количество человек для производства",
            FillWeight = 22,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });
        _workshopsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ProductWorkshopListItem.ProductionTimeHours),
            HeaderText = "Время изготовления в цехе, ч",
            FillWeight = 23,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "0.##",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            }
        });
    }

    private Control BuildFooter()
    {
        var footer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AdditionalBackground,
            Padding = new Padding(18, 12, 24, 12)
        };

        var statusStrip = new StatusStrip
        {
            Dock = DockStyle.Left,
            BackColor = AdditionalBackground,
            SizingGrip = false,
            Font = new Font("Candara", 9.5F)
        };
        _statusLabel.Text = "Загрузка производственных цехов...";
        statusStrip.Items.Add(_statusLabel);

        _backButton.Text = "Назад";
        _backButton.Size = new Size(130, 38);
        _backButton.FlatStyle = FlatStyle.Flat;
        _backButton.FlatAppearance.BorderColor = AccentColor;
        _backButton.BackColor = Color.White;
        _backButton.ForeColor = AccentColor;
        _backButton.Font = new Font("Candara", 11F, FontStyle.Bold);
        _backButton.Cursor = Cursors.Hand;
        _backButton.Click += (_, _) => Close();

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
        buttonsPanel.Controls.Add(_backButton);

        footer.Controls.Add(statusStrip);
        footer.Controls.Add(buttonsPanel);
        return footer;
    }

    private async Task LoadWorkshopsAsync()
    {
        _backButton.Enabled = false;
        _statusLabel.Text = "Загрузка производственных цехов...";

        try
        {
            List<ProductWorkshopListItem> workshops =
                await _productRepository.GetProductWorkshopsAsync(_product.ProductId);

            _workshopsGrid.DataSource = workshops;
            _statusLabel.Text = workshops.Count == 0
                ? "Для выбранной продукции производственные цеха не назначены."
                : $"Количество производственных цехов: {workshops.Count}";
        }
        catch (Exception exception)
        {
            _statusLabel.Text = "Не удалось загрузить список цехов.";

            MessageBox.Show(
                "Не удалось получить список цехов для выбранной продукции.\n\n" +
                "Проверьте подключение к SQL Server и наличие записей в таблицах ProductWorkshops и Workshops.\n\n" +
                $"Техническая информация: {exception.Message}",
                "Ошибка загрузки цехов",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _backButton.Enabled = true;
        }
    }
}
