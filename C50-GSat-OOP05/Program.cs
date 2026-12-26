



namespace C50_GSat_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 
            // a)In reference-type OOP(like C# ), 
            //    the reference(memory address) is copied, not the
            //    object itself.Both variables now point to the exact same object on the heap.
            //B)No.No heap allocation happens during the assignment;
            //only a second alias/ handle to the existing instance is created.
            //    Mutating state through one variable is visible through the other. (Exception: value types / structs in C# copy their inline data rather than a reference.)
            // C) Copying a Reference: Copies only the memory address without creating a new object; both variables point to the same instance, so mutations are visible through both.
            //Copying an Object: Allocates a new, independent object instance—either a shallow copy(separates the outer object but shares nested references) or a deep copy(duplicates the object and all nested objects).
            #endregion

            #region Question 2 
            // A)A shallow copy creates a
            //new top- level object instance and copies its field values directly. Value - type(or primitive) fields are duplicated independently, while reference - type fields keep pointing to the same underlying objects.
            // B)Adeep copy creates a new top- level object instance and recursively duplicates
            //all nested objects/ references as well, producing a fully independent object graph in memory.
            // C)They are shared(aliased).Only the references(memory addresses) are copied,
            //so mutating a nested object through the copy also changes it in the original.
            //D)They are re - allocated and cloned. Each nested reference
            //- type member gets its own new object instance, so mutating nested state in one copy does not affect the other.
            //E) Drafting or editing an order / invoice snapshot(e.g., an
            //Order containing a mutable ShippingAddress or LineItems list): if you make a shallow copy to preview or revise a quote and mutate the address or item quantities, a shallow copy would silently corrupt the original saved order; a deep copy keeps both records isolated.
            #endregion

            #region Question 3
            //A)A static field belongs to the type (class) itself, not to any single object.
            //There is only one shared copy in memory for the entire program lifetime, regardless of how many instances are created.
            //An instance field belongs to each individual object; every new instance gets its own separate copy with its own state.
            // B)A static method belongs to the class itself and can be called using the class name without creating an object.
            //C)A static constructor is a parameterless, access - modifier - free initializer(in C#, e.g., static MyClass()) used to set up static state before the type is first used.
            //It is executed at most once automatically by the runtime before the
            //first static member is accessed or the first instance is created(exact timing is deferred / implementation - defined, not guaranteed at program startup).
            // D)Astatic class is a type that can contain only static members and cannot be inherited or extended.
            #endregion

            #region Question 4 
            //A)An extension method(in C#) 
            //lets you add new methods to an existing type—such as a built -in class, sealed class, struct, interface, or third-party library—without modifying its source code, recompiling it, or creating a derived subclass.At compile time, the compiler rewrites calls like obj.FormatLabel() into a static call on the declaring helper class.
            // b)The this keyword must precede the first parameter. 
            //It specifies the type being extended and tells the compiler to allow instance - style dot syntax on values of that type.
            //C)It must be declared as a public static method
            //inside a non-generic static class (top-level or non-nested; in modern C#, C# 14 also introduced extension blocks alongside classic this-parameter extension methods, though the classic static class + this parameter remains the standard answer for this question).
            //D)No.An extension method is external to the target type, 
            // so it can only access members visible at the call site—specifically public members(and internal members if it lives in the same assembly or a friend assembly via InternalsVisibleTo). Private and protected members remain inaccessible.
            #endregion

            #region Question 5
            // A)Apartial class
            //(in C#, declared with the partial keyword) splits a single class definition across two or more source files or declarations. At compile time, the compiler merges all parts into one single class type in the compiled assembly.
            // B)Code generation isolation:
            //Keep auto-generated code(such as UI designers, EF Core scaffolds, or source generators) separate from hand - written business logic so regenerating files does not overwrite custom edits.
            // C)Apartial method is a
            //method declared in one part
            //of a partial class or struct whose implementation may optionally be provided in another part.It allows a class author to define extension / hook points at compile time without requiring every consumer to implement them.
            //Void / no -return partial methods(classic pattern) :
            // The compiler removes both the declaration and every call site to it during compilation, so there is zero runtime overhead.
            //D)Non - void / accessibility - modified partial methods(modern C#): 
            //If a partial method has an explicit access modifier (like public or private) or a non-void return type, omitting its implementation causes a compile-time error(CS8795 / missing implementation).
            #endregion


            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();
            Shipment shipment1 = new Shipment(
        "SH001", "Laptop Delivery", 5, 100);
            shipment1.ShipmentType = "Standard";

            shipment1.DeliveryAddress =
                new DeliveryAddress("Cairo", "Shoubra", "Egypt");
            Shipment shipment2 = shipment1;
            Console.WriteLine("Reference Assignment:");
            Console.WriteLine(ReferenceEquals(shipment1, shipment2));
            shipment2.Description = "Changed Description";
            Console.WriteLine(shipment1.Description);
            DeliveryUtilities.PrintSeparator();
            Shipment shipment3 = shipment1.ShallowCopy();
            Console.WriteLine("Shallow Copy:");
            Console.WriteLine(ReferenceEquals(shipment1, shipment3));
            Console.WriteLine(
       ReferenceEquals(
           shipment1.DeliveryAddress,
           shipment3.DeliveryAddress
       )
   );


            shipment3.DeliveryAddress.City = "Alexandria";
            Console.WriteLine(shipment1.DeliveryAddress.City);
            DeliveryUtilities.PrintSeparator();
            shipment1.DeliveryAddress.City = "Cairo";
            Shipment shipment4 = shipment1.Deepcopy();
            Console.WriteLine("Deep Copy:");
            Console.WriteLine(ReferenceEquals(shipment1, shipment4));
            Console.WriteLine(
       ReferenceEquals(
           shipment1.DeliveryAddress,
           shipment4.DeliveryAddress
       )
   );
            shipment4.DeliveryAddress.City = "Giza";

            Console.WriteLine(shipment1.DeliveryAddress.City);
            Console.WriteLine(shipment4.DeliveryAddress.City);
            DeliveryUtilities.PrintSeparator();
            shipment1.UpdateTrackingStatus("Out For Delivery");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shipment Summary:");
            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine("Is Delivered:");
            Console.WriteLine(shipment1.IsDelivered());
            shipment1.UpdateTrackingStatus("Delivered");
            Console.WriteLine(shipment1.IsDelivered());
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine(
    "Total Shipments Created: " +
    Shipment.GetTotalShipmentsCreated()

           
   );








        }
    }
}
