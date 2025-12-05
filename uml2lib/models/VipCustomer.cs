using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PizzaLibary.models
{
    public class VipCustomer: Customer
    {
        private string _name;
        private string _mobile;
        private string _adress;
        private bool _Clubmember;
        private static int _id = 0;
        private int _dicount;
       
        public VipCustomer(int discount, string name, string mobile, string adress, bool Clubmember):base (name, mobile,  adress, Clubmember) 
        {
            _name = name;
            _mobile = mobile;
            _adress = adress;
            _id++;
            _Clubmember = Clubmember;
            _dicount = discount;
        }
        public int discount
        {
            get { return _dicount; }
            set { _dicount = value; }
        }
        public string Address
        {
            get { return _adress; }
            set { _adress = value; }
        }

        public bool ClubMember
        {
            get { return _Clubmember; }
            set { _Clubmember = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Mobile
        {
            get { return _mobile; }
            set { _mobile = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }




        public override string ToString()
        {


            return $"this is the {_name} this is the {_mobile} this is the {_adress} ";
        }

    }
}
