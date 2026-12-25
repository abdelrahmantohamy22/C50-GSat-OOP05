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
        }
    }
}
