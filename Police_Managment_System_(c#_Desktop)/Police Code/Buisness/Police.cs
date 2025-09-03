using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Policetutor.Buisness
{
    internal class Police
    {
        public int Id;
        public string Name;
        public string Address;
        public string Phone;
        public string Designation;
        public string Password;
        public Police(int Id,string Name,string Address,string Phone,string Designation ,string Password)
        {
            this.Id = Id;
            this.Name = Name;
            this.Address = Address;
            this.Phone = Phone;
            this.Designation = Designation;
            this.Password = Password;
        }
        public Police(string Name, string Address, string Phone,string Designation, string Password)
        {
            this.Name = Name;
            this.Address = Address;
            this.Phone = Phone;
            this.Designation = Designation;
            this.Password = Password;
        }

    }
}
