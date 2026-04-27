using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodsIntro
{
    class Cat : Animal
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
            return "meow";
        }
        public string FavoriteFood
        {
            get; set;
        }
        public Cat()
        { // default constructor - means no parameters
            Name = "Garfield";
            BodyCovering = "orange fur";
            FavoriteFood = "lasagna";
        }
    }
}
