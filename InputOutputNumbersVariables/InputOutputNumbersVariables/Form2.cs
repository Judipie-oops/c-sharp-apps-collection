using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InputOutputNumbersVariables
{
    public partial class frmTip : Form
    {
        String MESSAGE = "Please enter a numeric value";
        String CAPTION = "Input Entry Error";
        bool result, TipPercent;
        double number = 0, tip = 0;
        public frmTip()
        {
            InitializeComponent();
        }
        private void txtFood_TextChanged(object sender, EventArgs e)
        {
            if (txtFood.Text.Length > 0)
            {
                result = Double.TryParse(txtFood.Text, out number);

                if (result)
                { // creates tax amount depending on food amount
                    txtTax.Text = (number * 0.0825).ToString("C");

                    // tip value in actual tip format
                    txtTipAmount.Text = ((tip / 100) * number).ToString("C");

                    // total amount calculation
                    txtTotalAmount.Text = ((number * 1.0825) + ((tip / 100) * number)).ToString("C");

                    // total per person calculation
                    txtPerPerson.Text = (((number * 1.0825) + ((tip / 100) * number)) / 6).ToString("C");
                }
                else
                {
                    MessageBox.Show(MESSAGE, CAPTION, MessageBoxButtons.OK);
                }
            }
        }

        private void txtTipPercent_TextChanged(object sender, EventArgs e)
        {
            if (txtTipPercent.Text.Length > 0)
            { // creates tip value to use in tip amount then total amount calculation
                TipPercent = Double.TryParse(txtTipPercent.Text, out tip);

                if (TipPercent)
                {// tip value in actual tip format
                    txtTipAmount.Text = ((tip / 100) * number).ToString("C");

                    // total amount calculation
                    txtTotalAmount.Text = ((number * 1.0825) + ((tip / 100) * number)).ToString("C");

                    // total per person calculation
                    txtPerPerson.Text = (((number * 1.0825) + ((tip / 100) * number)) / 6).ToString("C");
                }
                else
                {
                    MessageBox.Show(MESSAGE, CAPTION, MessageBoxButtons.OK);
                }
            }
        }
    }
}
