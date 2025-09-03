using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policetutor.Buisness
{
    internal class Charge
    {
        public int ID;
        public int CaID;
        public string Heading;
        public string Sheet;
        public string Remarks;
        public int PolCode;

        public Charge()
        {
            
        }
        public Charge(int ID,int CaID,string Heading,string Sheet,string Remarks,int Polcode)
        {
            this.ID = ID;
            this.CaID = CaID;
            this.Heading = Heading;
            this.Sheet = Sheet;
            this.Remarks = Remarks;
            this.PolCode = Polcode;
        }
        public Charge(int CaID, string Heading, string Sheet, string Remarks, int Polcode)
        {
            this.CaID = CaID;
            this.Heading = Heading;
            this.Sheet = Sheet;
            this.Remarks = Remarks;
            this.PolCode = Polcode;
        }
                                                      //  Association
        //Criminal and Charge
        public Criminal[] clist = new Criminal[] { };
        int index1 = 0;

        public void CriminalAndPolice(Criminal cr )
        {
            clist[index1] = cr;
        }



        //Officer and Charge 
        public Police[] p1 = new Police[] { };
        int index2 = 0;

        public void ChargeAndPolice(Police p)
        {
            p1[index2]= p;
            index1++;
        }

    }
}
