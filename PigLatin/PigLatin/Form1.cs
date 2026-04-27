using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;

namespace PigLatin
{
    public partial class frmPigLatin : Form
    {
        String MESSAGE = "Please enter a valid string";
        String CAPTION = "Input Entry Error";
        public frmPigLatin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtEnglishOutput.Text.Length > 0)
            { // Uses a split to seperate the words in a string for the case that the user enters more than 1 word
                txtPigOutput.Clear(); // Clears out previous output to prevent stacking
                string[] englishWords = txtEnglishOutput.Text.Trim().Split(" ");
                for (int i = 0; i < englishWords.Length; i++)
                { // Check if the first Letter of the English text is capitalized to capitalize the first letter of the Pig Latin text
                    if (txtEnglishOutput.Text.Length == 1) // special case for when the user input is 1 character
                    { // way because thats how it works i guess
                        txtPigOutput.Text = txtEnglishOutput.Text + "way";
                    }
                    else
                    {
                        if ((englishWords[i][0] == englishWords[i].ToUpper()[0]) && (englishWords[i][1..] == englishWords[i].ToLower()[1..]))
                        { // Translates the English text into Pig Latin and recapitalizes it
                            txtPigOutput.Text += englishWords[i].ToUpper()[1] + englishWords[i].ToLower()[2..] + englishWords[i].ToLower()[0] + "ay ";
                        }
                        else
                        {
                            if (englishWords[i] == englishWords[i].ToUpper())
                            { // Translates the English text into Pig Latin without doing the recapitalization (for all uppercase words)
                                txtPigOutput.Text += englishWords[i][1..] + englishWords[i][0] + "AY ";
                            }
                            else
                            {
                                if (englishWords[i] == englishWords[i].ToLower())
                                {// Translates the English text into Pig Latin without doing the recapitalization (for all lowercase words)
                                    txtPigOutput.Text += englishWords[i][1..] + englishWords[i][0] + "ay ";
                                }
                                else
                                {
                                    MessageBox.Show(MESSAGE, CAPTION, MessageBoxButtons.OK);
                                }
                            }
                        }
                    }

                }
            }
        }

        private void btnToEnglish_Click(object sender, EventArgs e)
        {
            if (txtPigOutput.Text.Length > 0)
            { // Uses a split to seperate the words in a string for the case that the user enters more than 1 word
                txtEnglishOutput.Clear(); // Clears out previous output to prevent stacking
                string[] pigWords = txtPigOutput.Text.Trim().Split(" ");
                for (int i = 0; i < pigWords.Length; i++)
                { // Check if the first Letter of the Pig Latin text is capitalized to capitalize the first letter of the English text
                    if (txtPigOutput.Text.Length == 1) // special case for when the user input is 1 character
                    { // way because thats how it works i guess
                        txtEnglishOutput.Text = txtPigOutput.Text + "way";
                    }
                    else
                    {
                        if ((pigWords[i][0] == pigWords[i].ToUpper()[0]) && (pigWords[i][1..] == pigWords[i].ToLower()[1..]))
                        { // Translates the Pig Latin text into English and recapitalizes it
                            txtEnglishOutput.Text += pigWords[i].ToUpper()[pigWords[i].Length - 3] + pigWords[i].ToLower().Substring(0, pigWords[i].Length - 3) + " ";
                        }
                        else
                        { // Translates the English text into Pig Latin without doing the recapitalization
                            txtEnglishOutput.Text += pigWords[i][pigWords[i].Length - 3] + pigWords[i].Substring(0, pigWords[i].Length - 3) + " ";
                        }
                    }
                }
            }
        }
    }
}
