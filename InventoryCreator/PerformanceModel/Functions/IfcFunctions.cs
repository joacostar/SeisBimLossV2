using System;
using System.Collections.Generic;
using InventoryCreator.PerformanceModel;
using MyIfcMethodsLibrary;
using Xbim.Ifc4.Interfaces;
using static InventoryCreator.PerformanceModel.InventoryItem;

namespace InventoryCreator.PerformanceModel.Functions
{
    public class IfcFunctions
    {
        //public static string GetItemQuantity(Dictionary<string, string> defaultUnits, IIfcElement element)
        //{
        //    var quantityType = InventoryItem.GetPactUnit(element.ExpressType.ToString());
        //    string quantityName = Enum.GetName(typeof(InventoryItem.QuantityName), quantityType);
        //    var quantities = (quantityType is InventoryItem.QuantityName.EACH)
        //        ? (1,"each")
        //        : HelperQuantities.GetIfcQuantityWithName<IIfcPhysicalSimpleQuantity>(defaultUnits, element, quantityName);
        //    return $"{quantities.Item1:0.###} ({quantities.Item2})";
        //}

        public static (double, string) GetItemQuantityTuple(Dictionary<string, string> defaultUnits, IIfcElement element, string? classificationCode)
        {
            //var quantityType = InventoryItem.GetPactUnit(element.ExpressType.ToString());
            QuantityName quantityType = FragilityUtils.GetFragilityUnitOfMeasure(classificationCode);
            string quantityName = Enum.GetName(typeof(QuantityName), quantityType)!;
            return quantityType is QuantityName.EACH
                ? (1, "EACH")
                : HelperQuantities.GetIfcQuantityWithName2<IIfcPhysicalSimpleQuantity>(defaultUnits, element, quantityName);
        }

        public static void GetClassification(IIfcElement element)
        {
            //TODO: return a string (based on the code-in-the-back)
        }


    }
}
