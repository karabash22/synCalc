using System.Data;
using System.Diagnostics;

namespace WinFormsCalculator
{
    public partial class Form1 : Form
    {
        private string currentOperation = string.Empty;
        private string memory = "0";
        private string leftOperand = string.Empty;
        private string rightOperand = string.Empty;
        private bool clearInput = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDigitClick(object sender, EventArgs e)
        {
            var curButton = (Button)sender;
            
            if (rightOperand == "0")
            {
                rightOperand = "";
            }

            if (clearInput == true)
            {
                rightOperand = curButton.Text;
            }
            else
            {
                rightOperand += curButton.Text;
            }

            clearInput = false;

            textBox1.Text = rightOperand;
        }


        private void buttonClearClick(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            leftOperand = string.Empty;
            rightOperand = string.Empty;
            currentOperation = string.Empty;
            clearInput = true;
        }

        private void buttonResultClick(object sender, EventArgs e)
        {
            calculate();
            rightOperand = string.Empty;
        }

        private void buttonOperationClick(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            
            currentOperation = btn.Text;
            calculate();
    
        }

        private void buttonMemoryPlusClick(object sender, EventArgs e)
        {
            var dataTable = new DataTable();
            buttonResultClick(sender, e);

            var memoryNew = dataTable.Compute(memory + "+" + textBox1.Text, "").ToString();
            memory = memoryNew;
        }

        private void buttonMemoryMinusClick(object sender, EventArgs e)
        {
            var dataTable = new DataTable();
            buttonResultClick(sender, e);

            var memoryNew = dataTable.Compute(memory + "-" + textBox1.Text, "").ToString();
            memory = memoryNew;
        }

        private void buttonMemoryClearClick(object sender, EventArgs e)
        {
            memory = "0";
        }

        private void buttonMemoryRecallClick(object sender, EventArgs e)
        {
            textBox1.Text = memory;
        }

        private void calculate()
        {
            clearInput = true;
            if (rightOperand == string.Empty || leftOperand == string.Empty || currentOperation == string.Empty) {
                return;
            }

            if (currentOperation == "/" && rightOperand == "0")
            {
                MessageBox.Show("Делить на ноль нельзя");
                return;
            }

            var dataTable = new DataTable();
            textBox1.Text = dataTable.Compute(leftOperand + currentOperation + rightOperand, "").ToString();
            leftOperand = textBox1.Text;
        }
    }
}
