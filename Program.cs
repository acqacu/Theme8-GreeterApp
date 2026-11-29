using System;
using System.Drawing;
using System.Windows.Forms;

// git test

namespace GreeterApp
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.Run(new MyForm("Приветствие"));
        }
    }

    internal class MyForm : Form
    {
        private Label _hintLabel;
        private TextBox _nameField;
        private Button _greetButton;
        private Label _resultLabel;

        public MyForm(string title)
        {
            Text = title;
            Size = new Size(420, 220);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            _hintLabel = new Label();
            _nameField = new TextBox();
            _greetButton = new Button();
            _resultLabel = new Label();

            InitializeHintLabel();
            InitializeNameField();
            InitializeButton();
            InitializeResultLabel();

            Controls.Add(_hintLabel);
            Controls.Add(_nameField);
            Controls.Add(_greetButton);
            Controls.Add(_resultLabel);

            _greetButton.Select(); 
        }

        private void SetInitialParams(Control control, Point location, Size size, string text)
        {
            control.Location = location;
            control.Size = size;
            control.Text = text;
        }

        private void InitializeHintLabel()
        {
            SetInitialParams(_hintLabel, new Point(20, 15), new Size(360, 20),
                "Введите своё имя в поле ниже и нажмите кнопку.");
        }

        private void InitializeNameField()
        {
            SetInitialParams(_nameField, new Point(20, 60), new Size(250, 25), "Ваше имя");

            _nameField.Enter += delegate
            {
                if (_nameField.Text == "Ваше имя")
                {
                    _nameField.Clear();
                }
            };
        }

        private void InitializeButton()
        {
            SetInitialParams(_greetButton, new Point(285, 59), new Size(100, 27), "Приветствовать");

            _greetButton.Click += (sender, e) => ShowGreeting();
        }

        private void InitializeResultLabel()
        {
            SetInitialParams(_resultLabel, new Point(20, 90), new Size(360, 50), "");
            _resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            _resultLabel.Visible = false;
        }

        private void ShowGreeting()
        {
            string name = _nameField.Text.Trim();

            _resultLabel.Visible = true;

            if (name == "" || name == "Ваше имя")
            {
                _resultLabel.ForeColor = Color.Firebrick;
                _resultLabel.Text = "Пожалуйста, введите своё имя!";
                return;
            }

            _resultLabel.ForeColor = Color.DarkGreen;
            _resultLabel.Text = $"Здравствуйте, {name}!";
        }
    }
}
// test dev