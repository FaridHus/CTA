using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace PostOffice
{
    internal class RegisteredLetter
    {
		private double distance;

		public virtual double Distance
		{
			get { return distance; }
			set 
			{ 
				if(value > 0)
				{
                    distance = value;

                }
				else
				{
                    Console.WriteLine("De waarde moet groter dan 0 zijn.");
				}
            }
		}

		

		public virtual byte Duration
		{
			get { return Convert.ToByte(Math.Ceiling(Distance/100)); }
			
		}
		

		public virtual double Price
		{
			get 
			{ 
			 if(Distance < 15)
				{
					return 15;
				}
				else
				{
					double extra = (Distance - 100) / 100;
					return 15 + extra * 10;
				}
			}
			
		}


	}
}
