using System.Linq.Expressions;

namespace Calculator
{
    public partial class Form1 : Form
    {

        private string express = "";
        private string op = "";
        private int opindex = -1;
        private string num1 = "";
        private string num2 = "";
        double res = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            display.Text += "%";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (display.Text.Length > 0)
            {
                display.Text = display.Text.Substring(0, display.Text.Length - 1);
            }

            if (display.Text == "")
            {
                display.Text = "0";
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "1";
            }
            else
            {
                display.Text += "1";
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "2";
            }
            else
            {
                display.Text += "2";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "3";
            }
            else
            {
                display.Text += "3";
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "4";
            }
            else
            {
                display.Text += "4";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "5";
            }
            else
            {
                display.Text += "5";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "6";
            }
            else
            {
                display.Text += "6";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "7";
            }
            else
            {
                display.Text += "7";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "8";
            }
            else
            {
                display.Text += "8";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "9";
            }
            else
            {
                display.Text += "9";
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            display.Text += "*";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            display.Text += "+";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            display.Text += "-";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            display.Text += "/";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (display.Text == "0")
            {
                display.Text = "";
            }
            else
            {
                display.Text += "0";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            express = display.Text;


            if (express.Contains("+")) { op = "+"; }
            else if (express.Contains("-")) { op = "-"; }
            else if (express.Contains("*")) { op = "*"; }
            else if (express.Contains("/")) { op = "/"; }

            opindex = express.IndexOf(op);

            num1 = express.Substring(0, opindex);
            num2 = express.Substring(opindex + 1);

            double firstNumber = Convert.ToDouble(num1);
            double secondNumber = Convert.ToDouble(num2);


            if (express.Contains("+")) { res = firstNumber + secondNumber; }
            else if (express.Contains("-")) { res = firstNumber - secondNumber; }
            else if (express.Contains("*")) { res = firstNumber * secondNumber; }
            else if (express.Contains("/")) { res = firstNumber / secondNumber; }

            display.Text = res.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            display.Text = "";
        }
    }
}
