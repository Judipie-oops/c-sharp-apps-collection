namespace C_Final
{
    public partial class frmMain : Form
    {
        // Strings used for messageboxes
        String INPUT_ERROR = "Input Error";
        String NUMERIC_MESSAGE = "Please enter a numeric value";

        public frmMain()
        {
            InitializeComponent();
        }

        // Method to calculate total toys produced
        int CalculateTotalToys(int totalToys, bool woodenIsInt, bool plushIsInt)
        {
            // Call variables only used within the method
            int wooden; int plush;

            // Convert inputs so int for calculations, made bools for failsafe
            woodenIsInt = int.TryParse(txtWoodToys.Text, out wooden);
            plushIsInt = int.TryParse(txtPlushToys.Text, out plush);

            // Main calculation
            totalToys = wooden + plush;

            // for txtOutput
            return totalToys;
        }

        // Method to calculate efficency
        float CalculateEfficency(float efficency, bool mwIsFloat)
        {
            // Call variables only used within the method
            float minutesWorked;

            // Convert input so int for calculations, made a bool for a failsafe
            mwIsFloat = float.TryParse(txtMinutesWorked.Text, out minutesWorked);

            // Main calculation
            efficency = CalculateTotalToys(0, true, true) / minutesWorked;

            // for txtOutput
            return efficency;
        }

        // Method to calculate energy units
        int CalculateEnergyUnits(int energyUnits, bool ccIsInt)
        {
            // Call variables only used within the method
            int candyCanes; int ccToEnergyConvert = 17; int hotCocoaAdditive = 28;

            // Convert input so int for calculations, made a bool for a failsafe
            ccIsInt = int.TryParse(txtCandyCanes.Text, out candyCanes);

            /* If standard mode is selected
             * run the standard calculation */
            if (rbStandardMode.Checked)
            {
                energyUnits = candyCanes * ccToEnergyConvert;
            }
            /* If holiday boost mode is selected
             * run the calculation with hotCocoaAdditive */
            else if (rbHolidayBoostMode.Checked)
            {
                energyUnits = (candyCanes * ccToEnergyConvert) + hotCocoaAdditive;
            }

            // for txtOutput
            return energyUnits;
        }

        /* Method to display my motivational messages
         * I originally made this in the button but made it it's own thing when realizing it had to be in the output box, so now it's available for both! */
        string Messages(string printedMessage)
        {
            // Array of strings that can display
            string[] messages = new string[]
            {
                "Keep up the great work, Elf!",
                "Your chistmas cheer is contagious!",
                "You're making the North Pole proud!",
                "The reindeer say thank you!",
                "Santa appreciates your dedication!",
                "Make sure to pass your certifications!",
            };

            // Generate a random index to select a message
            Random rand = new Random();
            int index = rand.Next(messages.Length);

            printedMessage = messages[index];

            /* While loop voids repeating the same message consecutively
             * so it actually looks random and doesn't look like it's broken */
            while (messages[index] == printedMessage)
            {
                index = rand.Next(messages.Length);
            }

            // for txtOutput and lblMessage
            return printedMessage;
        }

        // Code that changes to dark mode
        void DarkMode()
        {
            // Changes the background color
            this.BackColor = Color.FromArgb(0, 50, 134); // Dark Blue

            // Removes Dark Mode button and replaces it with the 
            btnDarkMode.Visible = false; btnLightMode.Visible = true;

            btnClear.BackColor = Color.Black; btnClear.ForeColor = Color.White;
            btnCalculate.BackColor = Color.Black; btnCalculate.ForeColor = Color.White;
            btnMessage.BackColor = Color.Black; btnMessage.ForeColor = Color.White; lblMessage.ForeColor = Color.White;
            gbECM.ForeColor = Color.White;
            txtWoodToys.BackColor = Color.Black; txtWoodToys.ForeColor = Color.White; lblWoodToys.ForeColor = Color.White;
            txtPlushToys.BackColor = Color.Black; txtPlushToys.ForeColor = Color.White; lblPlushToys.ForeColor = Color.White;
            txtCandyCanes.BackColor = Color.Black; txtCandyCanes.ForeColor = Color.White; lblCandyCanes.ForeColor = Color.White;
            txtMinutesWorked.BackColor = Color.Black; txtMinutesWorked.ForeColor = Color.White; lblMinutesWorked.ForeColor = Color.White;
            txtOutput.BackColor = Color.Black; txtOutput.ForeColor = Color.White;
        }

        // Code that changes to light mode
        void LightMode()
        {
            this.BackColor = Color.FromArgb(125, 218, 244); // Light Blue (default)

            btnLightMode.Visible = false; btnDarkMode.Visible = true;

            btnClear.BackColor = Color.White; btnClear.ForeColor = Color.Black;
            btnCalculate.BackColor = Color.White; btnCalculate.ForeColor = Color.Black;
            btnMessage.BackColor = Color.White; btnMessage.ForeColor = Color.Black; lblMessage.ForeColor = Color.Black;
            gbECM.ForeColor = Color.Black;
            txtWoodToys.BackColor = Color.White; txtWoodToys.ForeColor = Color.Black; lblWoodToys.ForeColor = Color.Black;
            txtPlushToys.BackColor = Color.White; txtPlushToys.ForeColor = Color.Black; lblPlushToys.ForeColor = Color.Black;
            txtCandyCanes.BackColor = Color.White; txtCandyCanes.ForeColor = Color.Black; lblCandyCanes.ForeColor = Color.Black;
            txtMinutesWorked.BackColor = Color.White; txtMinutesWorked.ForeColor = Color.Black; lblMinutesWorked.ForeColor = Color.Black;
            txtOutput.BackColor = Color.White; txtOutput.ForeColor = Color.Black;
        }

        // Prints all calculations to the output box
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            /* Call bools for input validation, for failsafes
             * underscores are used since we don't need the out values here */
            bool woodenIsInt = int.TryParse(txtWoodToys.Text, out _);
            bool plushIsInt = int.TryParse(txtPlushToys.Text, out _);
            bool ccIsInt = int.TryParse(txtCandyCanes.Text, out _);
            bool mwIsFloat = float.TryParse(txtMinutesWorked.Text, out _);

            // nested if statements to validate all inputs before calculating
            if ((rbStandardMode.Checked) || (rbHolidayBoostMode.Checked))
            {
                if (woodenIsInt)
                {
                    if (plushIsInt)
                    {
                        if (ccIsInt)
                        {
                            if (mwIsFloat)
                            {
                                // The whole output used when the stars align
                                txtOutput.Text = "Total toys produced: " + CalculateTotalToys(0, woodenIsInt, plushIsInt) +
                             "\r\n\r\nWrapping efficency: " + CalculateEfficency(0, mwIsFloat) +
                             "\r\n\r\nTotal energy points: " + CalculateEnergyUnits(0, ccIsInt) +
                             "\r\n\r\n" + Messages("");
                            }
                            else
                            {
                                // Failsafe if user inputs a non-numeric
                                MessageBox.Show(NUMERIC_MESSAGE + " in \"Minutes Worked\"", INPUT_ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtMinutesWorked.Clear(); txtMinutesWorked.Focus();
                            }
                        }
                        else
                        {
                            // Failsafe if user inputs a non-numeric
                            MessageBox.Show(NUMERIC_MESSAGE + " in \"Candy Canes Eaten\"", INPUT_ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtCandyCanes.Clear(); txtCandyCanes.Focus();
                        }
                    }
                    else
                    {
                        // Failsafe if user inputs a non-numeric
                        MessageBox.Show(NUMERIC_MESSAGE + " in \"Plush Toys Made\"", INPUT_ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPlushToys.Clear(); txtPlushToys.Focus();
                    }
                }
                else
                {
                    // Failsafe if user inputs a non-numeric
                    MessageBox.Show(NUMERIC_MESSAGE + " in \"Wood Toys Made\"", INPUT_ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtWoodToys.Clear(); txtWoodToys.Focus();
                }
            }
            else
            {
                // Failsafe is no rb is selected
                MessageBox.Show("Please choose one of the Energy Conversion Modes", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modivational messages for the elves seperate from txtOutput
        private void btnMessage_Click(object sender, EventArgs e)
        {
            /* Display the selected message in the label
             * empty string is used to call printedMessage since it's a string method */
            lblMessage.Text = Messages("");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Asks user if they want to clear form
            DialogResult clearConfirmation = MessageBox.Show("Are you sure you wish to clear the form?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // If yes, clears out all printed text
            if (clearConfirmation == DialogResult.Yes)
            {
                rbStandardMode.Checked = false; rbHolidayBoostMode.Checked = false;
                txtWoodToys.Clear(); txtPlushToys.Clear(); txtCandyCanes.Clear(); txtMinutesWorked.Clear();
                txtOutput.Clear();
                // No Clear() for labels i think
                lblMessage.Text = "";
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // lol
        }

        // Runs when Dark Mode is selected
        private void btnDarkMode_Click(object sender, EventArgs e)
        { 
            // Theme change
            DarkMode();

            // Change out Noelles
            pbNoelleIdle.Visible = false;
            pbNoelleClick.Visible = false;
            pbNoelleDark.Visible = true;
        }

        // Runs when Light Mode is selected
        private void btnLightMode_Click(object sender, EventArgs e)
        {
            // Theme change
            LightMode();

            // Change out Noelles
            pbNoelleIdle.Visible = true;
            pbNoelleDark.Visible = false;
        }

        // Changes the Noelle sprite when clicked on
        private void pbNoelleIdle_Click(object sender, EventArgs e)
        {
            // Starts timer for how long the secondary sprite is displayed
            tmrNoelleClick.Start();

            // Makes said sprite visible
            pbNoelleClick.Visible = true;
        }

        // What happens when timer ends
        private void timer1_Tick(object sender, EventArgs e)
        {
            // Makes appeared sprite dissapear
            pbNoelleClick.Visible = false;

            // Stops the timer
            tmrNoelleClick.Stop();
        }
    }
}
