using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policetutor.Buisness
{
    internal class Criminal
    {
        public int CrCode;
        public string CrName;
        public string CrAddress;
        public string CrActivites;

        public Criminal(int CrCode,string CrName,string CrAddress,string CrActivites)
        {
            this.CrCode = CrCode;
            this.CrName = CrName;
            this.CrAddress = CrAddress;
            this.CrActivites = CrActivites;
        }
        public Criminal(string CrName, string CrAddress, string CrActivites)
        {
            this.CrName = CrName;
            this.CrAddress = CrAddress;
            this.CrActivites = CrActivites;
        }
    }
}
