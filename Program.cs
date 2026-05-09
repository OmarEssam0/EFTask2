using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OrmTask2.DataAccess;
using OrmTask2.Models;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Threading;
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

            //var stores = _context.Orders.GroupBy(s => s.Store.StoreName).Select(s => new
            //{
            //    s.Key,
            //    Count = s.Count()
            //});

            //foreach (var store in stores)
            //{
            //    Console.WriteLine($"{store.Key}  , {store.Count}");
            //}


            //5 - List all orders that have not been shipped yet(shipped_date is null).

            //var orders = _context.Orders.AsQueryable();

            //orders = _context.Orders.Where(o => o.ShippedDate == null);

            //foreach (var order in orders)
            //{
            //    Console.WriteLine($"{order.OrderDate}");
            //}



            //6 - Display each customer’s full name and the number of orders they have placed.

            //var customers = _context.Orders
            //    .GroupBy(o => new
            //    {
            //        o.CustomerId,
            //        o.Customer!.FirstName,
            //        o.Customer!.LastName,

            //    }).Select(o => new
            //    {
            //       fullName =  o.Key.FirstName +" "+ o.Key.LastName,
            //        Count = o.Count()
            //    });

            //foreach (var customer in customers) {
            //    Console.WriteLine($"{customer.fullName} , {customer.Count}");
            //}


            //7 - List all products that have never been ordered(not found in order_items).

            //var orders = _context.OrderItems.GroupBy(p => new
            //{
            //    p.ProductId,
            //    p.Product.ProductName,

            //}).Select(
            //    p => new
            //    {

            //    }
            //    );

            //8 - Display products that have a quantity of less than 5 in any store stock.


            //var orders = _context.OrderItems.GroupBy(p => new
            //{
            //    p.ProductId,
            //    p.Product.ProductName,
            //    p.Quantity,

            //}).Select(x => new
            //{
            //    x.Key.ProductName,
            //    x.Key.ProductId,
            //    x.Key.Quantity,
            //}).Where(o => o.Quantity < 5 );


            //foreach (var item in orders) {
            //    Console.WriteLine($"pName = {item.ProductId } , quantity = {item.Quantity}");
            //}


            //9 - Retrieve the first product from the products table.

            //var product = _context.Products.FirstOrDefault();

            //Console.WriteLine($"{product.ProductName }");

            //10 - Retrieve all products from the products table with a certain model year.

            //var product = _context.Products.AsQueryable().Where(p => p.ModelYear == 2019);

            //foreach (var item in product) {
            //    Console.WriteLine($"{item.ProductName} {item.ModelYear}");
            //}


            //11 - Display each product with the number of times it was ordered.

            //var orders = _context.OrderItems.GroupBy(p => new
            //{
            //    p.ProductId,
            //    p.Product.ProductName,
            //    p.Quantity,

            //}).Select(x => new
            //{
            //    x.Key.ProductName,
            //    x.Key.ProductId,
            //    x.Key.Quantity,
            //});


            //foreach (var item in orders)
            //{
            //    Console.WriteLine($"pName = {item.ProductId} , quantity = {item.Quantity}");
            //}

            //12 - Count the number of products in a specific category.

            //var cat = _context.Products.GroupBy(c => new
            //{
            //    c.Category.CategoryName,
            //    //c.ProductId
            //}).Select(x => new
            //{
            //    //x.Key.ProductId,
            //    x.Key.CategoryName,
            //    Count = x.Count()
            //});


            //foreach (var item in cat)
            //{
            //    Console.WriteLine($" cat = {item.CategoryName} , count = {item.Count}");
            //}


            //13 - Calculate the average list price of products.


            //var avg = _context.Products
            //    .Average(p => p.ListPrice);

            //Console.WriteLine(avg);


            //14 - Retrieve a specific product from the products table by ID.

            //var p = _context.Products.AsQueryable().Where(p => p.ProductId == 1);


            //foreach (var product in p) {

            //    Console.WriteLine(product.ProductId);
            //}

            //15 - List all products that were ordered with a quantity greater than 3 in any order.
            //var product = products.Join(
            // _context.OrderItems,
            // p => p.ProductId,
            //oi => oi.ProductId,
            //(p, oi) => new { p, oi }
            // )
            //.Where(x => x.oi.Quantity > 3).Select(x => x.p);

            //foreach (var p in product)
            //{
            //    Console.WriteLine($"{p.ProductId} - {p.ProductName}");
            //}

            //16- Display each staff member’s name and how many orders they processed.
            //var staffOrders = _context.Staffs.Select(s => new
            //{
            //    FullName = s.FirstName + " " + s.LastName,
            //    OrdersCount = s.Orders.Count()
            //});

            //foreach (var item in staffOrders)
            //{
            //    Console.WriteLine($"{item.FullName} - Orders Processed: {item.OrdersCount}");
            //}
            //17- List active staff members only (active = true) along with their phone numbers.
            //var activeStaff = _context.Staffs.Where(s => s.Active == true).Select(s => new
            //{
            //    FullName = s.FirstName + " " + s.LastName,
            //    Phone = s.Phone
            //});


            //foreach (var staff in activeStaff)
            //{
            //    Console.WriteLine($"{staff.FullName} - {staff.Phone}");
            //}

            //18- List all products with their brand name and category name.
            //var product = products.Include(p => p.Brand).Include(p => p.Category).Select(p => new
            //{
            //    ProductName = p.ProductName,
            //    BrandName = p.Brand.BrandName,
            //    CategoryName = p.Category.CategoryName
            //});

            //foreach (var p in product)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.BrandName} - {p.CategoryName}");
            //}


            //19- Retrieve orders that are completed.
            //var orders = _context.Orders.Where(o => o.OrderStatus== "Completed")

            //foreach (var o in orders)
            //{
            //    Console.WriteLine($"{o.OrderId} - {o.OrderDate} - {o.OrderStatus}");
            //}

             //20- List each product with the total quantity sold (sum of quantity from order_items).
            //var product = products.GroupJoin(
            //    _context.OrderItems,
            //   p => p.ProductId,
            //  oi => oi.ProductId,
            //  (p, orderItems) => new
            //  {
            //      ProductName = p.ProductName,
            //      TotalQuantity = orderItems.Sum(x => (int?)x.Quantity) ?? 0
            //  });
            //foreach (var item in product)
            //{
            //    Console.WriteLine($"{item.ProductName} - Total Quantity Sold: {item.TotalQuantity}");
            //}
        }
    }
}
