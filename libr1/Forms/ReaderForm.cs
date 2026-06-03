using System;
using System.Windows.Forms;
using libr1.Controllers;
using libr1.Models;
using System.Drawing;

namespace libr1.Forms
{
    public partial class ReaderForm : Form
    {
        private ReaderController _controller;
        private Reader _reader;
        private bool _isEdit;

        private TextBox txtFirstName, txtLastName, txtMiddleName, txtPhone, txtEmail, txtAddress, txtPassport;
        private DateTimePicker dtpBirthday;
        private CheckBox chkActive;
        private Button btnSave, btnCancel;

        public ReaderForm(ReaderController controller, Reader reader = null)
        {
            _controller = controller;
            _reader = reader;
            _isEdit = reader != null;
            InitializeUI();
            if (_isEdit) LoadReaderData();
        }

        private void InitializeUI()
        {
            this.Text = _isEdit ? "Редактирование читателя" : "Добавление читателя";
            this.Size = new System.Drawing.Size(450, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainPanel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            mainPanel.ColumnCount = 2;
            mainPanel.RowCount = 10;

            for (int i = 0; i < 10; i++)
                mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            txtFirstName = new TextBox { Dock = DockStyle.Fill };
            txtLastName = new TextBox { Dock = DockStyle.Fill };
            txtMiddleName = new TextBox { Dock = DockStyle.Fill };
            dtpBirthday = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            dtpBirthday.Value = DateTime.Now.AddYears(-20);
            txtPhone = new TextBox { Dock = DockStyle.Fill };
            txtEmail = new TextBox { Dock = DockStyle.Fill };
            txtAddress = new TextBox { Dock = DockStyle.Fill };
            txtPassport = new TextBox { Dock = DockStyle.Fill };
            chkActive = new CheckBox { Text = "Активен", AutoSize = true };

            AddRow(mainPanel, 0, "Имя:", txtFirstName);
            AddRow(mainPanel, 1, "Фамилия:", txtLastName);
            AddRow(mainPanel, 2, "Отчество:", txtMiddleName);
            AddRow(mainPanel, 3, "Дата рождения:", dtpBirthday);
            AddRow(mainPanel, 4, "Телефон:", txtPhone);
            AddRow(mainPanel, 5, "Email:", txtEmail);
            AddRow(mainPanel, 6, "Адрес:", txtAddress);
            AddRow(mainPanel, 7, "Паспорт:", txtPassport);
            mainPanel.Controls.Add(chkActive, 1, 8);

            var buttonPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            btnSave = new Button { Text = "Сохранить", Size = new System.Drawing.Size(100, 30) };
            btnCancel = new Button { Text = "Отмена", Size = new System.Drawing.Size(100, 30) };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.Add(buttonPanel, 1, 9);
            mainPanel.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(mainPanel);
        }

        private void AddRow(TableLayoutPanel panel, int row, string labelText, Control control)
        {
            panel.Controls.Add(new Label { Text = labelText, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void LoadReaderData()
        {
            txtFirstName.Text = _reader.FirstName;
            txtLastName.Text = _reader.LastName;
            txtMiddleName.Text = _reader.MiddleName;
            dtpBirthday.Value = _reader.Birthday;
            txtPhone.Text = _reader.Phone;
            txtEmail.Text = _reader.Email;
            txtAddress.Text = _reader.Address;
            txtPassport.Text = _reader.PassportNumber;
            chkActive.Checked = _reader.IsActive;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Заполните имя и фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reader = new Reader
            {
                Id = _isEdit ? _reader.Id : 0,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                MiddleName = txtMiddleName.Text,
                Birthday = dtpBirthday.Value,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text,
                PassportNumber = txtPassport.Text,
                IsActive = chkActive.Checked,
                RegistrationDate = _isEdit ? _reader.RegistrationDate : DateTime.Now,
                TotalDebt = _isEdit ? _reader.TotalDebt : 0
            };

            if (_isEdit)
                _controller.UpdateReader(reader);
            else
                _controller.AddReader(reader);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}