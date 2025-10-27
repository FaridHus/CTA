using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostOffice
{
    internal class InternationalRegisteredLetter
    {
        public override byte Duration
        {
            get
            {
                return Convert.ToByte(Math.Ceiling(Distance / 50))
            }
        }
    }
}
