using System.Data;
using System.Diagnostics;

namespace WinFormsCalculator
{
    public partial class Form1 : Form
    {
        private double rightOperand = 0;
        private double leftOperand = 0;
        private string currentOperation = "";
        private bool clearInput = true;
        private bool memoryUsed = false;
        private bool darkTheme = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDigitClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (textBox1.Text == "0" || clearInput)
            {
                textBox1.Text = button.Text;
                clearInput = false;
            }
            else
            {
                textBox1.Text += button.Text;
            }

            rightOperand = double.Parse(textBox1.Text);
        }


        private void buttonClearClick(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            rightOperand = 0;
            leftOperand = 0;
            currentOperation = "";
            clearInput = true;
        }

        private void buttonResultClick(object sender, EventArgs e)
        {
            calculate();
            clearInput = true;
        }

        private void buttonOperationClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (!clearInput)
            {
                calculate();
            }

            currentOperation = button.Text;
            leftOperand = rightOperand;
            clearInput = true;
        }

        private void buttonMemoryPlusClick(object sender, EventArgs e)
        {
            leftOperand += rightOperand;
            memoryUsed = true;
        }

        private void buttonMemoryMinusClick(object sender, EventArgs e)
        {
            leftOperand -= rightOperand;
            memoryUsed = true;
        }

        private void buttonMemoryClearClick(object sender, EventArgs e)
        {
            memoryUsed = false;
        }

        private void buttonMemoryRecallClick(object sender, EventArgs e)
        {
            if (memoryUsed)
            {
                textBox1.Text = leftOperand.ToString();
                rightOperand = leftOperand;
                clearInput = true;
            }
        }

        private void calculate()
        {
            if (!clearInput)
            {
                if (rightOperand == 0 && currentOperation == "/")
                {
                    MessageBox.Show("На ноль делить нельзя");
                }
                var dataTable = new DataTable();
                var computedValue = dataTable.Compute(leftOperand + currentOperation + rightOperand, "").ToString();
                rightOperand = Double.Parse(computedValue);
                textBox1.Text = rightOperand.ToString();
                leftOperand = rightOperand;
            }
        }

        private void buttonChangeThemeClick(object sender, EventArgs e)
        {
            darkTheme = !darkTheme;

            if (darkTheme)
            {
                // Темная тема
                this.BackColor = Color.FromArgb(45, 45, 48);
                this.ForeColor = Color.White;

                foreach (Control control in this.Controls)
                {
                    if (control is Button)
                    {
                        control.BackColor = Color.FromArgb(70, 70, 70);
                        control.ForeColor = Color.White;
                    }
                    else if (control is TextBox)
                    {
                        control.BackColor = Color.FromArgb(30, 30, 30);
                        control.ForeColor = Color.White;
                    }
                }
            }
            else
            {
                // Светлая тема
                this.BackColor = SystemColors.Menu;
                this.ForeColor = SystemColors.ControlText;

                foreach (Control control in this.Controls)
                {
                    if (control is Button)
                    {
                        control.BackColor = SystemColors.ControlLightLight;
                        control.ForeColor = SystemColors.ControlText;
                    }
                    else if (control is TextBox)
                    {
                        control.BackColor = SystemColors.Menu;
                        control.ForeColor = SystemColors.ControlText;
                    }
                }
            }
        }
    }
}
