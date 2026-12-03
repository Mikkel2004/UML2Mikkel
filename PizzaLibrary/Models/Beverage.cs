using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaLibrary.Models
{
    public class Beverage : MenuItem
    {
        public Beverage(string name, double price, string description, MenuType menuType, bool alcohol) : base(name, price, description, menuType)
        {
            Alcohol = alcohol;
        }
        public bool Alcohol { get; set; }
        public override string ToString()
        {
            if (Alcohol == true)
            {
                return base.ToString() + $" Beverage has Alcohol";
            }
            else
            {
                return base.ToString() + $" Has no Alcohol";
            }
        }
    }
}
