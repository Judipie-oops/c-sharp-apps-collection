using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodsIntro
{
    class Bird : Animal
    {
        public override string Name
        {
            get; set;
        }
        public override string BodyCovering
        {
            get; set;
        }
        public override string Speak()
        {
            return "chirp chirp";
        }

        // constructor for the bird object
        public Bird(string n, string bc)
        {
            Name = n;
            BodyCovering = bc;
        }
    }
}
