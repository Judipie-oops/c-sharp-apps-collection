// This is still a wip so even though I submitted it I'm still working on it, it may take a while because I have no idea what i'm doing
namespace CarDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Car object with all constructors
        public class Car
        {
            public string Make { get; set; }

            public string Model { get; set; }

            public int MilesPerGallon { get; set; }

            public string Color { get; set; }

            public string Type { get; set; }

            // Set of overloaded constructors for a case with all variable being set
            public Car(string ma, string mo, int mpg, string c, string t)
            {
                Make = ma;
                Model = mo;
                MilesPerGallon = mpg;
                Color = c;
                Type = t;
            }

            // Set of overloaded constructors for a case with all variables but MPG being set (defaults to 20)
            public Car(string ma, string mo, string c, string t)
            {
                Make = ma;
                Model = mo;
                MilesPerGallon = 20;
                Color = c;
                Type = t;
            }
        }

        private void btnIncrement_Click(object sender, EventArgs e)
        {
            
        }
    }
}
