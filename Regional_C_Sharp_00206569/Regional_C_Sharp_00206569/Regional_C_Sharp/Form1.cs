// Programmer: 00206569
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Regional_C_Sharp
{
    public partial class Form1 : Form
    {
        String EMPTY_MESSAGE = "There is a missing input, please provide all variables";
        String ERROR = "Error";

        int r = 0, P = 0, n = 0;

        int addEvens = 0;

        double distance = 0;

        int totalDigits = 0, evenDigits = 0, oddDigits = 0, zeroDigits = 0;
        public Form1()
        {
            InitializeComponent();
        }

        // SC1: Code that stores the list of Strings and populates a list box
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_VocabGen_Click(object sender, EventArgs e)
        {
            if (lst_VocabGen.Items.Count == 0)
            {
                string[] VocabList = new string[]
                { "Algorithm", "Binary", "Compiler", "Data Structure", "Encapsulation", "Function", "Inheritance", "Loop",
                  "Object-Oriented Programming", "Parameter", "Queue", "Recursion", "Syntax", "Variable", "While Loop" };

                Random VocabSelector = new Random();
                int index = VocabSelector.Next(VocabList.Length);

                string GeneratedVocab = VocabList[index];

                lst_VocabGen.Items.Add(GeneratedVocab);

                while (VocabList[index] == GeneratedVocab)
                {
                    lst_VocabGen.Items.Clear();
                    index = VocabSelector.Next(VocabList.Length);
                    lst_VocabGen.Items.Add(GeneratedVocab);
                }
            }
            else
            {
                lst_VocabGen.Items.Clear();
            }
        }

        // SC2: Code that executes applying a mathematical formula for financial calculations and understanding order of operations.
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_MonthlyPayment_Click(object sender, EventArgs e)
        {
            int.TryParse(txt_Interest.Text, out r);
            int.TryParse(txt_Prin.Text, out P);
            int.TryParse(txt_Years.Text, out n);

            if ((txt_Prin.Text.Length > 0) && (txt_Interest.Text.Length > 0) && (txt_Years.Text.Length > 0))
            {
                lst_MonthlyPayment.Items.Add((r * P * (1 + r) ^ n) / ((1 + r) ^ n - 1)).ToString();
            }
            else
            {
                MessageBox.Show(EMPTY_MESSAGE, ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SC3: Code that uses a data structure to help reverse the string
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_Backwards_Click(object sender, EventArgs e)
        {
            char[] chars = txt_Backwards.Text.ToCharArray();

            Array.Reverse(chars);

            string BackwardsOutput = new string(chars);

            lbl_Backwards.Text = BackwardsOutput;
        }

        // SC4: Code that executes filtering vowels from a string
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_NoVowels_Click(object sender, EventArgs e)
        {
           if (txt_NoVowels.Text.Length > 0)
            {
                string VowellessOutput = txt_NoVowels.Text.Replace("a", string.Empty).Replace("e", string.Empty)
                    .Replace("i", string.Empty).Replace("o", string.Empty).Replace("u", string.Empty).Replace("A", string.Empty)
                    .Replace("E", string.Empty).Replace("I", string.Empty).Replace("O", string.Empty).Replace("U", string.Empty);

                lbl_NoVowels.Text = VowellessOutput;
            }
        }

        // SC5: Code that executes creating a loop to iterate over even numbers and accumulating a sum.
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_AddEvens_Click(object sender, EventArgs e)
        {
            if (txt_AddEvens.Text.Length > 0)
            {
                int.TryParse(txt_AddEvens.Text, out addEvens);

                int calc = addEvens % 2;

                if (calc == 0)
                {
                    MessageBox.Show((addEvens * 2).ToString(), "Sum of two evens", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Input is not even, Please enter an even number", ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(EMPTY_MESSAGE, ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SC6: Code that executes detecting and categorizing digits using conditional logic.
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_Digits_Click(object sender, EventArgs e)
        {
            
           
        }

        // SC7: Code that executes branching logic based on radio button selection.
        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_Distance_Click(object sender, EventArgs e)
        {
            double.TryParse(txt_Distance.Text, out distance);

            if (txt_Distance.Text.Length > 0)
            {
                if (rdb_KM.Checked)
                {
                    lst_Distance.Items.Add(distance * 1.60934).ToString();
                }
                else if (rdb_Miles.Checked)
                {
                    lst_Distance.Items.Add(distance * 0.621371).ToString();
                }
                else
                {
                    MessageBox.Show("Please select one of the conversions", ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(EMPTY_MESSAGE, ERROR, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SC12: Programmatically triggering button click events to automate testing. It must test the following: btn_VocabGen, btn_MonthlyPayment, btn_Backwards, btn_NoVowels, btn_AddEvens, btn_Digits, btn_Distance (km and Miles)
        private void btn_GraderButton_Click(object sender, EventArgs e)
        {
           
        }

        // SC11: Code that executes dynamically creating and applying a new font with specific attributes.
        private void btn_RandomFont_Click(object sender, EventArgs e)
        {
           
        }

        // SC8: Code that executes incrementing a variable and calling a method to update the UI using private void UpdateCounterDisplay()
        private void btn_Add_Click(object sender, EventArgs e)
        {
           
        }

        // SC9: Code that executes decrementing a variable and calling a method to update the UI. private void UpdateCounterDisplay()
        private void btn_Subtract_Click(object sender, EventArgs e)
        {
            
        }

        private void UpdateCounterDisplay()
        {
           
        }

        // SC10: Code that executes toggling the visibility of a UI component.
        private void btn_HideShow_Click(object sender, EventArgs e)
        {
            
        }
    }
}
