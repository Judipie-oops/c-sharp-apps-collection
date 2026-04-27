using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorseRaceAppSetup
{
    internal class Horse
    {
        public Random rnd = new Random(); public string horseList = ""; public int horsesAmount = 10;
        public string getName()
        {
            for (int i = 0; i < horsesAmount; i++)
            { // Process that creates each horse
                // Grabs arrays for every horse
                int randomHorse = rnd.Next(0, Form1.Form1.horseNames.Length); int randomNum = rnd.Next(1, 100);
                // Creates the format that lists each horse
                string horseList = Form1.Form1.Names[randomHorse] + " #" + randomNum + "\n";
            }
        }
        public int getNumber()
        {

        }
    }
}
