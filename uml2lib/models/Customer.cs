using PizzaLibary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.models
{
    public class Customer : ICustomer
    {
        private string _name;
        private string _mobile;
        private string _adress;
        private bool _Clubmember;
        private static int _id = 0;
        


        public Customer(string name, string mobile, string adress, bool Clubmember)
        {
            _name = name;
            _mobile = mobile;
            _adress = adress;
            _id++;
            _Clubmember = Clubmember;


        }

        public string Address { get { return _adress; } 
                                set  { _adress = value; } }
        
        public bool ClubMember { get { return _Clubmember; }
                                set { _Clubmember = value; } }

        public int Id            { get { return _id; }
                                 set { _id = value; } }

        public string Mobile { get { return _mobile; } 
                            set { _mobile = value; } }
        
        public string Name { get { return _name; }
                            set { _name = value; } }


        

       public override string ToString()
        {


            return $"this is the {_name} this is the {_mobile} this is the {_adress} ";
        }
        

        
    }
}
