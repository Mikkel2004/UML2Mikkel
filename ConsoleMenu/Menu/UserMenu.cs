using PizzaLibrary.Exceptions;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using PizzaLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleMenu.Menu
{
    public class UserMenu
    {
        private static string mainMenuChoices = "\t1.Vis Pizzamenu\n\t2.Vis Kunder\n\t3.Add Customer\n\t4.Add Pizza\n\t5.Add VIP Customer\n\t6.Add Beverage\n\tQ.Afslut\n\n\tIndtast valg:";

        private CustomerRepository _customerRepository = new CustomerRepository();
        private MenuItemRepository _menuItemRepository = new MenuItemRepository();
        private static string ReadChoice(string choices)
        {
            Console.Clear();
            Console.Write(choices);
            string choice = Console.ReadLine();
            Console.Clear();
            return choice.ToLower();
        }
        public void ShowMenu()
        {
            string theChoice = ReadChoice(mainMenuChoices);
            while (theChoice != "q")
            {
                switch (theChoice)
                {
                    case "1":
                        Console.WriteLine("Valg 1");
                        _menuItemRepository.MenuCard();
                        Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Valg 2");
                        _customerRepository.PrintAllCustomers();
                        Console.ReadLine();
                        break;
                    case "3":
                        Console.WriteLine("Valg 3");
                        Console.WriteLine("Indlæs navn:");
                        string name = Console.ReadLine();
                        Console.WriteLine("Indlæs mobil nr:");
                        string mobile = Console.ReadLine();
                        Console.WriteLine("Indlæs adresse:");
                        string address = Console.ReadLine();
                        Console.WriteLine("Vil du være clubmember y/n");
                        string clubMemberString = Console.ReadLine().ToLower();
                        bool isClubMember = (clubMemberString[0] == 'y') ? true : false;
                        try
                        {
                            ICustomer newCustomer = new Customer(name, mobile, address, isClubMember);
                            _customerRepository.AddCustomer(newCustomer);
                        }
                        catch (CustomerMobileNumberExist cme)
                        {
                            Console.WriteLine(cme.Message);
                            Console.ReadLine();
                        }
                        break;
                    case "4":
                        Console.WriteLine("Valg 4");
                        Console.WriteLine("Indlæs Pizza Navn:");
                        string pname = Console.ReadLine();
                        Console.WriteLine("indlæs Pizza Pris");
                        double pprice = double.Parse(Console.ReadLine());
                        Console.WriteLine("indlæs Pizza Description");
                        string pdescription = Console.ReadLine();
                        Console.WriteLine("hvad for en pizza: 1. Almindelig Pizza Ellers 2. Special Pizza");
                        int pType = int.Parse(Console.ReadLine());
                        MenuType theMenuType;
                        if(pType == 1)
                        {
                            theMenuType = MenuType.PIZZECLASSSICHE;
                        }
                        else
                        {
                            theMenuType = MenuType.PIZZASPECIALI;
                        }
                        IMenuItem newMenuPizza = new MenuItem(pname, pprice, pdescription, theMenuType);
                        _menuItemRepository.AddMenuItem(newMenuPizza);
                        break;
                    case "5":
                        Console.WriteLine("Valg 5");
                        Console.WriteLine("Indlæs navn:");
                        string name1 = Console.ReadLine();
                        Console.WriteLine("Indlæs mobil nr:");
                        string mobile1 = Console.ReadLine();
                        Console.WriteLine("Indlæs adresse:");
                        string address1 = Console.ReadLine();
                        Console.WriteLine("Vil du være clubmember y/n");
                        string clubMemberString1 = Console.ReadLine().ToLower();
                        bool isClubMember1 = (clubMemberString1[0] == 'y') ? true : false;
                        try
                        {
                            ICustomer newCustomer1 = new VIPCustomer(name1, mobile1, address1, isClubMember1, true);
                            _customerRepository.AddCustomer(newCustomer1);
                        }
                        catch (CustomerMobileNumberExist cme)
                        {
                            Console.WriteLine(cme.Message);
                            Console.ReadLine();
                        }
                        break;
                    case "6":
                        Console.WriteLine("Valg 6");
                        Console.WriteLine("Indlæs Beverage Navn:");
                        string mname = Console.ReadLine();
                        Console.WriteLine("indlæs Beverage Pris");
                        double mprice = double.Parse(Console.ReadLine());
                        Console.WriteLine("indlæs Beverage Description");
                        string mdescription = Console.ReadLine();
                        Console.WriteLine("er der alcohol i y/n");
                        string alcohol = Console.ReadLine().ToLower();
                        bool hasAlcohol = (alcohol[0] == 'y') ? true : false;
                        MenuType aMenuType = MenuType.TILBEHØR;
                        IMenuItem newMenuItem = new Beverage(mname, mprice, mdescription, aMenuType, hasAlcohol);
                        _menuItemRepository.AddMenuItem(newMenuItem);
                        break;
                    default:
                        Console.WriteLine("Angiv et tal fra 1..6 eller q for afslut");
                        break;
                }
                theChoice = ReadChoice(mainMenuChoices);
            }
        }

    }

}
