using OrmTask2.DataAccess;
using OrmTask2.Models;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OrmTask2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BikeStores529Context _context = new BikeStores529Context();
            //1 - List all customers' first and last names along with their email addresses.

            //var customers = _context.Customers.AsQueryable();

            //foreach (var customer in customers) {
            //    Console.WriteLine($"FirstName={customer.FirstName} , LastName = {customer.LastName}, Email ={customer.Email} ");
            //}


            //2 - Retrieve all orders processed by a specific staff member(e.g., staff_id = 3).

            //var order = _context.Orders.AsQueryable();

            //   order = _context.Orders.Where(o => o.StaffId == 3);

            //foreach (var o in order)
            //{
            //    Console.WriteLine($"StaffId={o.StaffId} , Staff={o.ShippedDate}");
            //}

            //3 - Get all products that belong to a category named "Mountain Bikes".

            //var products = _context.Products.AsQueryable().Where(p => p.Category.CategoryName == "Mountain Bikes");

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"productName={item.ProductName} , CategoryName={item.Category.CategoryName}");
            //}

            //4 - Count the total number of orders per store.

            //var stores = _context.Stores.AsQueryable();

            //foreach (var store in stores) {
            //    Console.WriteLine($"{store.StoreName}");
            //}

            //var orders = _context.Orders.AsQueryable();
            ////orders = _context.Orders.Where(o => o.Store.StoreName == "Santa Cruz Bikes");
            ////orders = _context.Orders.Where(o => o.Store.StoreName == "Baldwin Bikes");
            //orders = _context.Orders.Where(o => o.Store.StoreName == "Rowlett Bikes");

            //Console.WriteLine(orders.Count());

            //5 - List all orders that have not been shipped yet(shipped_date is null).

            var orders = _context.Orders.AsQueryable();

            orders = _context.Orders.Where(o => o.ShippedDate == null );

            foreach (var order in orders)
            {
                Console.WriteLine($"{order.OrderDate}");
            }
        }
    }
}
