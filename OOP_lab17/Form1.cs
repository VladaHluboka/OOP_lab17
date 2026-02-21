using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OOP_lab17.Fazzynumber;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OOP_lab17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttAdd_Click(object sender, EventArgs e)
        {
            double a1 = double.Parse(txta1.Text);
            double a2 = double.Parse(txta2.Text);
            Fazzynumber fuzzyA = new Fazzynumber { First = a1, Second = a2 };

            double b1 = double.Parse(txtb1.Text);
            double b2 = double.Parse(txtb2.Text);
            Fazzynumber fuzzyB = new Fazzynumber { First = b1, Second = b2 };

            Pair resultFuzzy = fuzzyA.Add(fuzzyB);
            txtFazzy.Text = $"({resultFuzzy.First}; {resultFuzzy.Second})";

            Complex complA = new Complex { First = a1, Second = a2 };
            Complex complB = new Complex { First = b1, Second = b2 };

            Pair resultCompl = complA.Add(complB);
            txtComplex.Text = $"{resultCompl.First} + {resultCompl.Second}i";

        }

        private void buttSub_Click(object sender, EventArgs e)
        {
            double a1 = double.Parse(txta1.Text);
            double a2 = double.Parse(txta2.Text);
            Fazzynumber fuzzyA = new Fazzynumber { First = a1, Second = a2 };

            double b1 = double.Parse(txtb1.Text);
            double b2 = double.Parse(txtb2.Text);
            Fazzynumber fuzzyB = new Fazzynumber { First = b1, Second = b2 };

            Pair resultFuzzy = fuzzyA.Subtract(fuzzyB);
            txtFazzy.Text = $"({resultFuzzy.First}; {resultFuzzy.Second})";

            Complex complA = new Complex { First = a1, Second = a2 };
            Complex complB = new Complex { First = b1, Second = b2 };

            Pair resultCompl = complA.Subtract(complB);
            txtComplex.Text = $"{resultCompl.First} + {resultCompl.Second}i";
        }

        private void buttMult_Click(object sender, EventArgs e)
        {
            double a1 = double.Parse(txta1.Text);
            double a2 = double.Parse(txta2.Text);
            Fazzynumber fuzzyA = new Fazzynumber { First = a1, Second = a2 };

            double b1 = double.Parse(txtb1.Text);
            double b2 = double.Parse(txtb2.Text);
            Fazzynumber fuzzyB = new Fazzynumber { First = b1, Second = b2 };

            Pair resultFuzzy = fuzzyA.Multiply(fuzzyB);
            txtFazzy.Text = $"({resultFuzzy.First}; {resultFuzzy.Second})";

            Complex complA = new Complex { First = a1, Second = a2 };
            Complex complB = new Complex { First = b1, Second = b2 };

            Pair resultCompl = complA.Multiply(complB);
            txtComplex.Text = $"{resultCompl.First} + {resultCompl.Second}i";
        }

        private void buttDiv_Click(object sender, EventArgs e)
        {
            double a1 = double.Parse(txta1.Text);
            double a2 = double.Parse(txta2.Text);
            Fazzynumber fuzzyA = new Fazzynumber { First = a1, Second = a2 };

            double b1 = double.Parse(txtb1.Text);
            double b2 = double.Parse(txtb2.Text);
            Fazzynumber fuzzyB = new Fazzynumber { First = b1, Second = b2 };

            Pair resultFuzzy = fuzzyA.Divide(fuzzyB);
            txtFazzy.Text = $"({resultFuzzy.First}; {resultFuzzy.Second})";

            Complex complA = new Complex { First = a1, Second = a2 };
            Complex complB = new Complex { First = b1, Second = b2 };

            Pair resultCompl = complA.Divide(complB);
            txtComplex.Text = $"{resultCompl.First} + {resultCompl.Second}i";
        }

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            System.Windows.Forms.TextBox currentTextBox = sender as System.Windows.Forms.TextBox;

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                //number
                return;
            }
            if (e.KeyChar == '.')
            {
                //крапку замінимо на кому
                e.KeyChar = ',';
            }
            if (e.KeyChar == ',')
            {
                if (currentTextBox.Text.IndexOf(',') != -1 || currentTextBox.SelectionStart != 0)
                {
                    //кома вєе є
                    e.Handled = true;
                }
                return;
            }
            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, ...
                if (e.KeyChar == (char)Keys.Enter)
                {
                    //Натиснута клавіша Ентер
                    //Встановити курсорна кнопку ОК
                    buttAdd.Focus();
                }
                return;
            }
            //інші символи заборонені
            e.Handled = true;
        }
    }
}
