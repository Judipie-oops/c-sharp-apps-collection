using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodsIntro
{
    abstract class Animal
    { // first list the properties or attributes of the class
        public abstract string Name
        {
            get; set;
        }
        public abstract string BodyCovering
        {
            get; set;
        }
        public virtual string Speak()
        {
            return "make noise";
        }
    }
}
