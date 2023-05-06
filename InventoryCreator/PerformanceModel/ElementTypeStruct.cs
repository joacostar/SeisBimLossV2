using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common.Metadata;

namespace InventoryCreator.PerformanceModel
{
    public struct ElementTypesStruct
    {
        public ExpressType ElementType;
        public int ElementTypeQuantity;
        public ElementTypesStruct(ExpressType expressType, int quantity)
        {
            ElementType = expressType;
            ElementTypeQuantity = quantity;
        }
    }//TODO: It could be that it is more efficient to pass these around as a class object rather. Revise.
}
