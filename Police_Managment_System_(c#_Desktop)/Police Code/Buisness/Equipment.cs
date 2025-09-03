using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policetutor.Buisness
{
    internal class Equipment
    {
        private int Id;
        private string Primary;
        private string Secondary;
        private string Car;
        private int OfcrID;

        public Equipment(int Id,string Primary,string Secondary,String Car,int OfcrId)
        {
            this.Id = Id;
            this.Primary = Primary;
            this.Secondary = Secondary;
            this.Car = Car;
            this.OfcrID = OfcrId;
        }

        public Equipment(string Primary, string Secondary, String Car, int OfcrId)
        {
            this.Primary = Primary;
            this.Secondary = Secondary;
            this.Car = Car;
            this.OfcrID = OfcrId;
        }

    }
}
