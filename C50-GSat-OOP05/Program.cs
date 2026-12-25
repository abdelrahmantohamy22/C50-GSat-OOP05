using System.Diagnostics.Metrics;
using System.Drawing;
using System.Net;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        }
    }
}
