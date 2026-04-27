using System.Diagnostics.Metrics;

namespace CS__330_ContestantNumber
{
    public partial class frmMain : Form
    {
        bool result_conversion, result_counters;
        double number = 0;
        int money_amount = 0, hundred_counter = 0, fifty_counter = 0, twenty_counter = 0, ten_counter = 0, five_counter = 0, one_counter = 0;

        String MISSING_VALUE_MESSAGE = "Cannot parse the given dollars amount, make sure a valid dollar amount was typed";
        String MISSING_VALUE_CAPTION = "Missing Input Error";
        String MISSING_RDO_MESSAGE = "Please select one of the conversion options before continuing";
        String MISSING_RDO_CAPTION = "Missing Selection Error";
        public frmMain()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblFiftyBills_Click(object sender, EventArgs e)
        {

        }

        public void MissingValueBox()
        {
            MessageBox.Show(MISSING_VALUE_MESSAGE, MISSING_VALUE_CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void MissingRdoBox()
        {
            MessageBox.Show(MISSING_RDO_MESSAGE, MISSING_RDO_CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (rdoDollars.Checked)
            {
                if (txtDollars.Text.Length > 0)
                {
                    result_conversion = Double.TryParse(txtDollars.Text, out number);

                    result_counters = int.TryParse(txtDollars.Text, out money_amount);

                    if (result_conversion)
                    {
                        txtPounds.Text = (number * 0.76).ToString("N2");

                        txtEuros.Text = (number * 0.84).ToString("N2");

                        txtYen.Text = (number * 104.53).ToString("N2");
                    }

                    if (result_counters)
                    {
                        for (int i = money_amount; i >= 100; i -= 100)
                        {
                            hundred_counter += 1;
                            money_amount -= 100;
                        }

                        for (int j = money_amount; j >= 50; j -= 50)
                        {
                            fifty_counter += 1;
                            money_amount -= 50;
                        }

                        for (int k = money_amount; k >= 20; k -= 20)
                        {
                            twenty_counter += 1;
                            money_amount -= 20;
                        }

                        for (int l = money_amount; l >= 10;  l -= 10)
                        {
                            ten_counter += 1;
                            money_amount -= 10;
                        }

                        for (int m = money_amount; m >= 5; m -= 5)
                        {
                            five_counter += 1;
                            money_amount += 5; 
                        }

                        for (int m = money_amount; m >= 1;  m -= 1)
                        {
                            one_counter += 1;
                            money_amount -= 1;
                        }

                        txtHundredBills.Text = hundred_counter.ToString();

                        txtFiftyBills.Text = fifty_counter.ToString();

                        txtTwentyBills.Text = twenty_counter.ToString();

                        txtTenBills.Text = ten_counter.ToString();

                        txtFiveBills.Text = five_counter.ToString();

                        txtOneBills.Text = one_counter.ToString();
                    }
                }
                else
                {
                    MissingValueBox();
                }
            }
            else
            {
                MissingRdoBox();
            }
        }
    }
}
