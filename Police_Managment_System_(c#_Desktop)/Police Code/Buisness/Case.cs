using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policetutor.Buisness
{
    internal class Case
    {
        public int Id;
        public string Type;
        public string Heading;
        public string Detail;
        public string Place;
        public string Date;
        public int CrCode;
        public string CrName;
        // Composition: List of Charges associated with the Case
        private Charge c1;
    public Case(int cId, String Type, String aHeading, String Detail, String Place, string Date, int CrCode, string CrName, int chID, int CaID, string Heading, string Sheet, string Remarks, int Polcode)
        {
            this.Id = cId;
            this.Type = Type;
            this.Heading = Heading;
            this.Detail = Detail;
            this.Place = Place;
            this.Date = Date;
            this.CrCode = CrCode;
            this.CrName = CrName;
            c1=new Charge(chID,CaID, Heading, Sheet,Remarks, Polcode);
        }

        public Case(int Id,String Type,String Heading,String Detail,String Place,string Date,int CrCode,string CrName)
        {
            this.Id = Id;
            this.Type = Type;
            this.Heading = Heading;
            this.Detail = Detail;
            this.Place = Place;
            this.Date = Date;
            this.CrCode = CrCode;
            this.CrName = CrName;
        }
        public Case(String Type, String Heading, String Detail, String Place, string Date, int CrCode, string CrName)
        {
            this.Type= Type;
            this.Heading = Heading;
            this.Detail = Detail;
            this.Place = Place;
            this.Date = Date;
            this.CrCode = CrCode;
            this.CrName = CrName;
        }

        
        // Aggregation: Charges associated with a case
        public List<Charge> Charges { get; set; }
        public Case(int id)
        {
            Charges = new List<Charge>();
        }
        public void AddCharge(Charge charge,int id)
        {
            Charges.Add(charge);
        }
        public void RemoveCharge(Charge charge)
        {
            Charges.Remove(charge);
        }

    }
}


