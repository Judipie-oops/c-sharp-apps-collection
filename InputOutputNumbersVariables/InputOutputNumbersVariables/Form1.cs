namespace InputOutputNumbersVariables
{
    public partial class frmMain : Form
    {
        /* This space is is reserved for global variables
         * Remember that global Variables and constants are seen by every method
         * ALWAYS PUT GLOBAL VARIABLES AND CONSTANTS HERE!!!!!
         * variables in C# -> dataype name = initial_value */
        String MESSAGE = "Please enter a numeric value";
        String CAPTION = "Input Entry Error";
        bool result;
        public frmMain()
        {
            InitializeComponent();
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            /* Use TryParse for validity check
             * Step 1 - create a numeric variable
             * Step 2 - TryParse "in_string" to number
             * Step 3 - Output numeric value to the variable
             * Step 4 - set the boolean to True if no issue, False of otherwise */

            if (txtInput.Text.Length > 0)
            {
                result = Int32.TryParse(txtInput.Text, out int number);

                if (result) // same as if result == True in python
                { // input was an integer, proceed with calculations
                    txtOutput.Text = number.ToString();

                    // output the number divided by pi
                    txtMath.Text = (number / 3.14159265358979323).ToString();

                    // output a number with 2 decimal places
                    txtDec2.Text = number.ToString("N2");

                    // output the number as a currency format
                    txtCurrency.Text = number.ToString("C");

                    // output the number as a percentage
                    txtPercent.Text = number.ToString("P1");
                }
                else
                { // input was NOT an integer, output error message instead
                    MessageBox.Show(MESSAGE, CAPTION, MessageBoxButtons.OK);
                    txtOutput.Text = "User entered an invalid number";
                }
            }
        }

        private void btnTips_Click(object sender, EventArgs e)
        {
            frmTip frmTips = new frmTip();
            frmTips.Show();
        }
    }
}
