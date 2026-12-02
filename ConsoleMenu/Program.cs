using ConsoleMenu.Menu;
using PizzaLibrary.Exceptions;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using PizzaLibrary.Services;
using System.Reflection;

Console.WriteLine("Hello, World!");
UserMenu u1 = new UserMenu();
Customer c1 = new VIPCustomer("mikmik", "65874035", "brandvej 68", true, true);
MenuItem m1 = new Beverage("cokacola", 43, "sukker drink", MenuType.TILBEHØR, true);
MenuItemRepository mRepo = new MenuItemRepository();
mRepo.AddMenuItem(m1);
CustomerRepository cRepo = new CustomerRepository();
cRepo.AddCustomer(c1);

u1.ShowMenu();
