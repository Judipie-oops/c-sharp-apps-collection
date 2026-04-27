using Microsoft.VisualBasic;

namespace MethodsIntro
{
    /* Programmer: Jude D Hakes (Usually put BPA num here)
     *  Purpose: Calculate kilometers from miles or vise versa
     *  Input: Value (double) entered by the user
     *  Output: Double, using a converstion between miles and kilometers */
    public partial class Form1 : Form
    {
        const double CONVERSION_FACTOR = 1.60934;
        Bird myBird = new Bird("Happy", "feathers");
        Cat myCat = new Cat();
        Bird owl = new Bird("Owl", "thick feathers");
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = myBird.Name + " has " myBird.BodyCovering + " and says " + myBird.Speak();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            bool result = double.TryParse(txtInput.Text, out double value);
            bool rdoCheck = rdoKMToMiles.Checked || rdoMilesToKM.Checked;

            if (result && rdoCheck)
            {
                if (rdoKMToMiles.Checked) // valid data and one radio button checked

                {
                    txtOutput.Text = Conversion(value, rdoKMToMiles);
                }
                else
                {
                    txtOutput.Text = Conversion(value, rdoMilesToKM);
                }
                // valid data and one radio button checked
            }
            else if ((!rdoCheck) && (txtInput.Text.Length > 0))
            { // user did not select a radio button
                txtOutput.Text = "One of the conversion options were not selected, please select one and try again.";
            }
            else
            { // user did not enter a double value
                txtOutput.Text = "Invalid number entry, please try again.";
                txtInput.Focus();
                txtInput.SelectAll();
            }
        }

        // access returnTyle name( parameter_list ) { }
        public void Conversion()
        {
            /* Step 1: Read in do
             * Step 2: Determine which rdo is checked
             * Step 3: Convert to appropriate measurement */

            double input = Convert.ToDouble(txtInput.Text);
            if (rdoMilesToKM.Checked)
            { // Conversion if user wants an output in kilometers
                double kms = input * CONVERSION_FACTOR;
                txtOutput.Text = input.ToString() + " miles is " + kms.ToString() + " kilometers.";
            }
            else if (rdoKMToMiles.Checked)
            { // Conversion if user wants an output in miles
                double miles = input / CONVERSION_FACTOR;
                txtOutput.Text = input.ToString() + " kilometers is " + miles.ToString() + " miles.";
            }
        }
        // example of an overload method
        public string Conversion(double input)
        {
            /* Step 1: Read in do
             * Step 2: Determine which rdo is checked
             * Step 3: Convert to appropriate measurement */
            string output = "";

            if (rdoMilesToKM.Checked)
            { // Conversion if user wants an output in kilometers
                double kms = input * CONVERSION_FACTOR;
                output = input.ToString() + " miles is " + kms.ToString() + " kilometers.";
            }
            else if (rdoKMToMiles.Checked)
            { // Conversion if user wants an output in miles
                double miles = input / CONVERSION_FACTOR;
                output = input.ToString() + " kilometers is " + miles.ToString() + " miles.";
            }

            return output;
        }

        public double Conversion(double input, RadioButton rdo)
        {
            string output = "";
            if (rdo.Name == "rdoKMToMiles")
            { // Conversion if user wants an output in kilometers
                double kms = input * CONVERSION_FACTOR;
                output = input.ToString() + " miles is " + kms.ToString() + " kilometers.";
            }
            else if (rdo.Name == "rdoMilesToKM")
            { // Conversion if user wants an output in miles

            }
        }
    }
}
