using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace X_OClassLibrary
{
    public class User
    {
        public string Name;
        public bool XorO;
        public string GameResult = null;

        public User(string name, bool xorO)
        {
            Name = name;
            XorO = xorO;
        }
    }
}
