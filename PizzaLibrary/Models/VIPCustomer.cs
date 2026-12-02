using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PizzaLibrary.Models
{
    public class VIPCustomer : Customer
    {
        public static Random _rng = new Random();
        public bool VIP { get; set; }
        public int Discount { get; set; }
        public VIPCustomer(string name, string mobile, string address, bool clubMember, bool vip) : base(name, mobile, address, clubMember)
        {
            VIP = vip;
            DiscountNumber();
        }

        public override string ToString()
        {
            return $"";
        }
        public void DiscountNumber()
        {
            Discount = _rng.Next(1, 25);
        }
        
    }
}
