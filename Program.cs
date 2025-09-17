using System;
using practicaCsharp.Models;

namespace practicaCsharp;

public class Program
{
    public static void Main(string[] args)
    {
        // Creacion de colecciones de TypeDocument
        var typesDocuments = new List<TypeDocument>
        {
            new TypeDocument { idTDocument = 1, typeDocument = "TI" },
            new TypeDocument { idTDocument = 2, typeDocument = "CC" },
            new TypeDocument { idTDocument = 3, typeDocument = "CE" },
            new TypeDocument { idTDocument = 4, typeDocument = "PTE" }
        };

        // Coleccion de clientes,¿:
        var clients = new List<Client>
        {
            new Client
            {
                idClientes = 1, name = "Diego", surname = "Vallejo", iDTypeDocument = 2, numberDocument = 2131266563, sex = 'm'
            },
            new Client
            {
                idClientes = 2, name = "Camila", surname = "Santamaria", iDTypeDocument = 1, numberDocument = 871543815, sex = 'f'
            },
            new Client
            {
                idClientes = 3, name = "Sergio", surname = "Bustamante", iDTypeDocument = 2, numberDocument = 878541211, sex = 'm'
            },
            new Client
            {
                idClientes = 4, name = "Edison", surname = "Alvarez", iDTypeDocument = 3, numberDocument = 989897414, sex = 'm'
            },
            new Client
            {
                idClientes = 5, name = "Antonia", surname = "Jimenez", iDTypeDocument = 2, numberDocument = 444555789, sex = 'f'
            },
            new Client
            {
                idClientes = 6, name = "Frank", surname = "Fajardo", iDTypeDocument = 3, numberDocument = 6686952, sex = 'm'
            }
        };
        
        
        // Coleccion de Productos:
        var products = new List<Product>
        {
            new Product { idProduct = 1, nameProduct = "Gorra", price = 35000.2, status = true },
            new Product { idProduct = 2, nameProduct = "Jeans", price = 120500.55, status = true },
            new Product { idProduct = 3, nameProduct = "Pantalones", price = 158233.5, status = true },
            new Product { idProduct = 4, nameProduct = "Blazer", price = 98900.0, status = false },
            new Product { idProduct = 5, nameProduct = "Camisa", price = 101500.5, status = true },
            new Product { idProduct = 6, nameProduct = "Camiseta", price = 45200.44, status = false },
        };
        
        
        // Coleccion de Orders:
        var orders = new List<Order>
        {
            new Order { idOrder = 1324, idClient = 2, idProduct = 5, quantity = 3 },
            new Order { idOrder = 1325, idClient = 3, idProduct = 6, quantity = 13 },
            new Order { idOrder = 1328, idClient = 1, idProduct = 6, quantity = 83 },
            new Order { idOrder = 1333, idClient = 4, idProduct = 5, quantity = 1 },
            new Order { idOrder = 1514, idClient = 1, idProduct = 2, quantity = 11 },
            new Order { idOrder = 1518, idClient = 5, idProduct = 1, quantity = 9 },
            new Order { idOrder = 123, idClient = 1, idProduct = 3, quantity = 5 }
        };
        
        // 1) Contar cuantas ventas se han hecho
        int nSales = orders.Count();

        Console.WriteLine($"El total de ventas a la fecha es: {nSales}");
        Console.WriteLine("--------------------------------------------");
        
        
        // 2) Imprimir los nombres de los hombres y mujeres agrupados por genero:
        
        var amountSex = from c in clients
            group c by c.sex into grupo
            select grupo;

        foreach (var grupo in amountSex)
        {
            Console.WriteLine($"Sexo: {grupo.Key}");
            foreach (var cliente in grupo)
            {
                Console.WriteLine($" - {cliente.name} {cliente.surname}");
            }
        }

        Console.WriteLine("--------------------------------------------");
        
        
        // 3) Cantidad de hombres:
        var maleCount = (from c in clients
            where c.sex == 'm'
            select c).Count();

        Console.WriteLine($"La cantidad de hombres es {maleCount}");
        Console.WriteLine("--------------------------------------------");
        
        
        
        
        
        
    }
}