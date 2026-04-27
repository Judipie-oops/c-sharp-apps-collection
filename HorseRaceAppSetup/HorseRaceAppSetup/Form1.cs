// Programmer is me hi guys
using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HorseRaceAppSetup
{
    public partial class Form1 : Form
    {
        public void horseInfo()
        { // Calling variables to be used throughout the script
            public string[] horseNames = { "Bella", "Sugar", "Alex", "Alexia", "Lady", "Tucker", "Fancy", "Cash", "Dakota", "Daisy", "Spirit", "Cisco", "Annie", "Buddy", "Chance", "Dallas", "Star", "Scout", "Lucky", "LadyBug", "Stinky", "Cricket", "Magic", "Red", "Bruno", "Sunshine", "Storm", "Rose", "Storm", "Cloud" };
        }
            
        
        //Horse Names: use these to create your race horses
        /*"Bella","Sugar","Alex","Alexia","Lady","Tucker","Fancy","Cash", "Dakota","Daisy","Spirit","Cisco","Annie","Buddy","Chance","Dallas","Star","Scout","Lucky","LadyBug","Stinky","Cricket","Magic","Red","Bruno","Sunshine","Storm","Rose","Storm","Cloud" 
        */

        //Student Point    
        private void setHorse()
        {
            // Prints each horse in ListHorses1
            listHorses1.Text = horseList;
        }
        //Given by VS. 
        public Form1()
        {
            InitializeComponent();
        }
        //This method runs when the form starts 
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        
        
        private void btnCreate_Click(object sender, EventArgs e)
        {
            setHorse();
        }
        
        //Student Point
        private void btnMax_Click(object sender, EventArgs e)
        {

           
        } 

        //Student Point
        private void btnMin_Click(object sender, EventArgs e)
        {
            
        }

        //Student Point x3
        private void btnAddHorse_Click(object sender, EventArgs e)
        {
            
            
        }
    }
}
