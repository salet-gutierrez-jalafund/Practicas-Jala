using PracticaJala.Composite;
using PracticaJala.Mediator;
using PracticaJala.Prototype;

class Program
{
    static void Main()
    {
        //Console.WriteLine("=== SISTEMA DE PEDIDOS - PROTOTYPE PATTERN ===\n");

        //// 1. Crear prototypes base usando la interfaz
        //IOrderPrototype wholesaleTemplate = new WholesaleOrder();
        //IOrderPrototype retailTemplate = new RetailOrder();

        //Console.WriteLine("prototypes creados. Listos para clonar.\n");

        //// 2. CLONAR Y CREAR PEDIDOS NUEVOS

        //// Clonar prototype mayorista
        //IOrderPrototype order1 = wholesaleTemplate.Clone();

        //((WholesaleOrder)order1).SetOrderNumber("WH-001");
        //((WholesaleOrder)order1).SetCustomerName("TechCorp International");
        //((WholesaleOrder)order1).AddProduct("Laptops x 100 units");
        //((WholesaleOrder)order1).AddProduct("Monitors x 80 units");
        //((WholesaleOrder)order1).AddProduct("Keyboards x 200 units");

        //// Clonar prototype minorista
        //IOrderPrototype order2 = retailTemplate.Clone();

        //((RetailOrder)order2).SetOrderNumber("RT-001");
        //((RetailOrder)order2).SetCustomerName("ElectroShop Local");
        //((RetailOrder)order2).AddProduct("Laptop x 1");
        //((RetailOrder)order2).AddProduct("Mouse x 3");
        //((RetailOrder)order2).AddProduct("USB Cable x 5");

        //// Otro pedido mayorista
        //IOrderPrototype order3 = wholesaleTemplate.Clone();
        //((WholesaleOrder)order3).SetOrderNumber("WH-002");
        //((WholesaleOrder)order3).SetCustomerName("OfficeElectro");
        //((WholesaleOrder)order3).AddProduct("Office Chairs x 50");
        //((WholesaleOrder)order3).AddProduct("Desks x 30");

        //// 3. MOSTRAR RESULTADOS
        //Console.WriteLine("=== PEDIDOS CREADOS MEDIANTE CLONACIÓN ===\n");

        //order1.DisplayOrder();
        //Console.WriteLine();

        //order2.DisplayOrder();
        //Console.WriteLine();

        //order3.DisplayOrder();
        //Console.WriteLine();

        //// 4. VERIFICAR QUE LOS PROTOTYPES NO SE MODIFICARON
        //Console.WriteLine("=== VERIFICACIÓN DE PROTOTYPE ORIGINALES ===");
        //Console.WriteLine("\nPrototYPE Mayorista Original:");
        //wholesaleTemplate.DisplayOrder();

        //Console.WriteLine("\nPrototype Minorista Original:");
        //retailTemplate.DisplayOrder();

        //// 5. DEMOSTRACIÓN DE INDEPENDENCIA
        //Console.WriteLine("\n=== DEMOSTRACIÓN DE INDEPENDENCIA ===");
        //Console.WriteLine("\nAgregando producto solo al clon (order1)");
        //((WholesaleOrder)order1).AddProduct("Tablets x 40");

        //Console.WriteLine("\nClon modificado (order1):");
        //order1.DisplayOrder();

        //Console.WriteLine("\nPrototype original (sin cambios):");
        //wholesaleTemplate.DisplayOrder();




        // -------------------------------------------------------------------------------------


        //Console.WriteLine("=== SISTEMA DE INVENTARIO - PATRÓN COMPOSITE ===\n");

        //// Crear productos individuales (hojas)
        //IInventoryComponent laptop = new Product("Laptop Gamer", 1200);
        //IInventoryComponent mouse = new Product("Mouse Inalámbrico", 50);
        //IInventoryComponent teclado = new Product("Teclado Mecánico", 80);
        //IInventoryComponent monitor = new Product("Monitor 24\"", 300);

        //// Crear paquete básico de computación (composite)
        //Package paqueteComputacion = new Package("Kit Oficina Básico");
        //paqueteComputacion.Add(laptop);
        //paqueteComputacion.Add(mouse);
        //paqueteComputacion.Add(teclado);

        //// Crear paquete premium (composite)
        //Package paquetePremium = new Package("Kit Gamer Premium");
        //paquetePremium.Add(new Product("Laptop Gamer Pro", 1800));
        //paquetePremium.Add(new Product("Mouse Gaming", 120));
        //paquetePremium.Add(new Product("Teclado RGB", 150));
        //paquetePremium.Add(monitor);

        //// Crear lote grande (composite de composites)
        //Package loteGrande = new Package("Lote Venta Mayorista");
        //loteGrande.Add(paqueteComputacion);
        //loteGrande.Add(paquetePremium);
        //loteGrande.Add(new Product("Router WiFi", 60));

        //Console.WriteLine("=== INVENTARIO DETALLADO ===\n");

        //// Mostrar individualmente
        //Console.WriteLine("1. PRODUCTOS INDIVIDUALES:");
        //laptop.Display();
        //mouse.Display();

        //Console.WriteLine("\n2. PAQUETE COMPUTACIÓN:");
        //paqueteComputacion.Display();

        //Console.WriteLine("\n3. PAQUETE PREMIUM:");
        //paquetePremium.Display();

        //Console.WriteLine("\n4. LOTE MAYORISTA COMPLETO:");
        //loteGrande.Display();

        //// Calcular precios (tratamiento uniforme)
        //Console.WriteLine("\n=== RESUMEN DE PRECIOS ===");
        //Console.WriteLine($"Laptop individual: ${laptop.GetPrice()}");
        //Console.WriteLine($"Paquete Computación: ${paqueteComputacion.GetPrice()}");
        //Console.WriteLine($"Paquete Premium: ${paquetePremium.GetPrice()}");
        //Console.WriteLine($"Lote Mayorista: ${loteGrande.GetPrice()}");

        //// Ejemplo de agregar dinámicamente
        //Console.WriteLine("\n=== EJEMPLO DINÁMICO ===");
        //Package paquetePersonalizado = new Package("Pedido Personalizado");
        //paquetePersonalizado.Add(laptop);
        //paquetePersonalizado.Add(paqueteComputacion);
        //paquetePersonalizado.Add(new Product("Cable HDMI", 15));

        //Console.WriteLine("\nPaquete Personalizado:");
        //paquetePersonalizado.Display();
        //Console.WriteLine($"Total personalizado: ${paquetePersonalizado.GetPrice()}");


        // -------------------------------------------------------------------------------------

        Console.WriteLine("=== WAREHOUSE MANAGEMENT SYSTEM - MEDIATOR PATTERN ===\n");

        // Create components
        var inventory = new Inventory();
        var sales = new Sales();
        var purchasing = new Purchasing();
        var billing = new Billing();

        // Create mediator
        var manager = new WarehouseManager(inventory, sales, purchasing, billing);

        // Scenario 1: Normal order
        Console.WriteLine("\n--- SCENARIO 1: NORMAL ORDER ---");
        sales.CreateOrder("LAPTOP", 2, "Company Electronic");

        Console.WriteLine("\n--- SCENARIO 2: OUT OF STOCK ---");
        sales.CreateOrder("MOUSE", 100, "Store XYZ"); // Solo hay 50 en stock

        Console.WriteLine("\n--- SCENARIO 3: RESTOCKED ORDER ---");
        sales.CreateOrder("MOUSE", 10, "Office Supplies"); // Ahora si hay mas
    }
}