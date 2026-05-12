using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace LAB25
{
    public class MainForm : Form
    {
        private Database db;

        private DataGridView grid;

        private TextBox txtName;
        private TextBox txtArea;
        private TextBox txtHeight;
        private TextBox txtDescription;
        private TextBox txtSearch;

        private ComboBox cmbCountry;
        private ComboBox cmbType;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnShowAll;
        private Button btnReportCountries;
        private Button btnReportTypes;

        private Label lblStatus;

        private int selectedId = -1;

        public MainForm()
        {
            db = new Database();

            BuildForm();
            LoadLists();
            LoadObjects();
        }

        private void BuildForm()
        {
            Text = "Географічні об'єкти";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1120, 680);
            MinimumSize = new Size(1000, 620);
            BackColor = Color.FromArgb(240, 244, 255);
            Font = new Font("Segoe UI", 10F);

            Label title = new Label();
            title.Text = "Інформаційна система «Географічні об'єкти»";
            title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 55, 100);
            title.AutoSize = true;
            title.Location = new Point(20, 15);

            GroupBox inputBox = new GroupBox();
            inputBox.Text = "Дані об'єкта";
            inputBox.Location = new Point(20, 60);
            inputBox.Size = new Size(330, 405);

            Label lblName = MakeLabel("Назва:", 20, 35);
            txtName = MakeTextBox(140, 32, 160);

            Label lblCountry = MakeLabel("Країна:", 20, 80);
            cmbCountry = new ComboBox();
            cmbCountry.Location = new Point(140, 77);
            cmbCountry.Size = new Size(160, 28);
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblType = MakeLabel("Тип:", 20, 125);
            cmbType = new ComboBox();
            cmbType.Location = new Point(140, 122);
            cmbType.Size = new Size(160, 28);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblArea = MakeLabel("Площа/довжина:", 20, 170);
            txtArea = MakeTextBox(140, 167, 160);

            Label lblHeight = MakeLabel("Висота/глибина:", 20, 215);
            txtHeight = MakeTextBox(140, 212, 160);

            Label lblDesc = MakeLabel("Опис:", 20, 260);
            txtDescription = new TextBox();
            txtDescription.Location = new Point(140, 257);
            txtDescription.Size = new Size(160, 70);
            txtDescription.Multiline = true;

            btnAdd = MakeButton("Додати", 20, 345, Color.FromArgb(60, 179, 113));
            btnUpdate = MakeButton("Оновити", 120, 345, Color.FromArgb(65, 105, 225));
            btnDelete = MakeButton("Видалити", 220, 345, Color.FromArgb(220, 80, 80));

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            inputBox.Controls.Add(lblName);
            inputBox.Controls.Add(txtName);
            inputBox.Controls.Add(lblCountry);
            inputBox.Controls.Add(cmbCountry);
            inputBox.Controls.Add(lblType);
            inputBox.Controls.Add(cmbType);
            inputBox.Controls.Add(lblArea);
            inputBox.Controls.Add(txtArea);
            inputBox.Controls.Add(lblHeight);
            inputBox.Controls.Add(txtHeight);
            inputBox.Controls.Add(lblDesc);
            inputBox.Controls.Add(txtDescription);
            inputBox.Controls.Add(btnAdd);
            inputBox.Controls.Add(btnUpdate);
            inputBox.Controls.Add(btnDelete);

            GroupBox searchBox = new GroupBox();
            searchBox.Text = "Пошук";
            searchBox.Location = new Point(20, 480);
            searchBox.Size = new Size(330, 95);

            txtSearch = MakeTextBox(20, 38, 150);

            btnSearch = MakeButton("Знайти", 185, 35, Color.FromArgb(65, 105, 225));
            btnShowAll = MakeButton("Усі", 255, 35, Color.FromArgb(255, 140, 0));
            btnSearch.Width = 65;
            btnShowAll.Width = 50;

            btnSearch.Click += btnSearch_Click;
            btnShowAll.Click += btnShowAll_Click;

            searchBox.Controls.Add(txtSearch);
            searchBox.Controls.Add(btnSearch);
            searchBox.Controls.Add(btnShowAll);

            GroupBox reportBox = new GroupBox();
            reportBox.Text = "Звіти";
            reportBox.Location = new Point(20, 590);
            reportBox.Size = new Size(330, 70);

            btnReportCountries = MakeButton("Звіт за країнами", 20, 25, Color.FromArgb(106, 90, 205));
            btnReportCountries.Size = new Size(135, 32);

            btnReportTypes = MakeButton("Звіт за типами", 175, 25, Color.FromArgb(106, 90, 205));
            btnReportTypes.Size = new Size(135, 32);

            btnReportCountries.Click += btnReportCountries_Click;
            btnReportTypes.Click += btnReportTypes_Click;

            reportBox.Controls.Add(btnReportCountries);
            reportBox.Controls.Add(btnReportTypes);

            grid = new DataGridView();
            grid.Location = new Point(380, 60);
            grid.Size = new Size(710, 555);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellClick += grid_CellClick;

            lblStatus = new Label();
            lblStatus.Text = "Стан: підключення до бази даних виконано.";
            lblStatus.Location = new Point(380, 625);
            lblStatus.Size = new Size(700, 30);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = Color.FromArgb(60, 60, 60);

            Controls.Add(title);
            Controls.Add(inputBox);
            Controls.Add(searchBox);
            Controls.Add(reportBox);
            Controls.Add(grid);
            Controls.Add(lblStatus);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(120, 25);
            return label;
        }

        private TextBox MakeTextBox(int x, int y, int width)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(width, 28);
            return box;
        }

        private Button MakeButton(string text, int x, int y, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(90, 32);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            return button;
        }

        private void LoadLists()
        {
            cmbCountry.DataSource = db.GetCountries();
            cmbCountry.DisplayMember = "name";
            cmbCountry.ValueMember = "id";

            cmbType.DataSource = db.GetTypes();
            cmbType.DisplayMember = "name";
            cmbType.ValueMember = "id";
        }

        private void LoadObjects(string search = "")
        {
            grid.DataSource = db.GetObjects(search);

            if (grid.Columns.Contains("Id"))
                grid.Columns["Id"].Visible = false;

            lblStatus.Text = "Стан: дані завантажено.";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ReadInput(out string name, out int countryId, out int typeId,
                    out double area, out double height, out string description))
                    return;

                db.AddObject(name, countryId, typeId, area, height, description);

                LoadObjects();
                ClearInput();

                lblStatus.Text = "Стан: запис додано.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка додавання: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId < 0)
                {
                    MessageBox.Show("Спочатку виберіть запис у таблиці.");
                    return;
                }

                if (!ReadInput(out string name, out int countryId, out int typeId,
                    out double area, out double height, out string description))
                    return;

                db.UpdateObject(selectedId, name, countryId, typeId, area, height, description);

                LoadObjects();
                ClearInput();

                lblStatus.Text = "Стан: запис оновлено.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка оновлення: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId < 0)
                {
                    MessageBox.Show("Спочатку виберіть запис у таблиці.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Видалити вибраний запис?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                db.DeleteObject(selectedId);

                LoadObjects();
                ClearInput();

                lblStatus.Text = "Стан: запис видалено.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка видалення: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadObjects(txtSearch.Text.Trim());
            lblStatus.Text = "Стан: виконано пошук за назвою.";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadObjects();
        }

        private void btnReportCountries_Click(object sender, EventArgs e)
        {
            grid.DataSource = db.ReportByCountries();
            lblStatus.Text = "Стан: побудовано звіт за країнами.";
        }

        private void btnReportTypes_Click(object sender, EventArgs e)
        {
            grid.DataSource = db.ReportByTypes();
            lblStatus.Text = "Стан: побудовано звіт за типами об'єктів.";
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            if (!grid.Columns.Contains("Id"))
                return;

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            txtName.Text = row.Cells["Назва"].Value.ToString();
            cmbCountry.Text = row.Cells["Країна"].Value.ToString();
            cmbType.Text = row.Cells["Тип"].Value.ToString();
            txtArea.Text = row.Cells["Площа_або_довжина"].Value.ToString();
            txtHeight.Text = row.Cells["Висота_або_глибина"].Value.ToString();
            txtDescription.Text = row.Cells["Опис"].Value.ToString();
        }

        private bool ReadInput(out string name, out int countryId, out int typeId,
            out double area, out double height, out string description)
        {
            name = txtName.Text.Trim();
            description = txtDescription.Text.Trim();
            countryId = 0;
            typeId = 0;
            area = 0;
            height = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Назва об'єкта не може бути порожньою.");
                return false;
            }

            if (cmbCountry.SelectedValue == null)
            {
                MessageBox.Show("Виберіть країну.");
                return false;
            }

            if (cmbType.SelectedValue == null)
            {
                MessageBox.Show("Виберіть тип об'єкта.");
                return false;
            }

            if (!TryReadDouble(txtArea.Text, out area) || area < 0)
            {
                MessageBox.Show("Площа або довжина повинна бути невід’ємним числом.");
                return false;
            }

            if (!TryReadDouble(txtHeight.Text, out height) || height < 0)
            {
                MessageBox.Show("Висота або глибина повинна бути невід’ємним числом.");
                return false;
            }

            countryId = Convert.ToInt32(cmbCountry.SelectedValue);
            typeId = Convert.ToInt32(cmbType.SelectedValue);

            return true;
        }

        private bool TryReadDouble(string text, out double value)
        {
            text = text.Trim().Replace('.', ',');

            return double.TryParse(
                text,
                NumberStyles.Float,
                new CultureInfo("uk-UA"),
                out value);
        }

        private void ClearInput()
        {
            selectedId = -1;
            txtName.Clear();
            txtArea.Clear();
            txtHeight.Clear();
            txtDescription.Clear();

            if (cmbCountry.Items.Count > 0)
                cmbCountry.SelectedIndex = 0;

            if (cmbType.Items.Count > 0)
                cmbType.SelectedIndex = 0;
        }
    }
}