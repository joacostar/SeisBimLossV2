using System;
using System.Collections.Generic;
using InventoryCreator.PerformanceModel;
using MyIfcMethodsLibrary;
using Xbim.Ifc4.Interfaces;
using static InventoryCreator.PerformanceModel.InventoryItem;

namespace InventoryCreator.PerformanceModel.Functions
{
    public static class IfcFunctions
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

        public static (double Quantity, string Unit) GetItemQuantityTuple(this IIfcElement element, Dictionary<string, string> defaultUnits, string? classificationCode)
        {
            //var quantityType = InventoryItem.GetPactUnit(element.ExpressType.ToString());
            QuantityName quantityType = FragilityUtils.GetFragilityUnitOfMeasure(classificationCode);
            string quantityName = Enum.GetName(typeof(QuantityName), quantityType)!;
            return quantityType is QuantityName.EACH
                ? (1, "EACH")
                : element.GetIfcQuantityWithName2<IIfcPhysicalSimpleQuantity>(defaultUnits, quantityName);
        }

        public static void GetClassification(IIfcElement element)
        {
            //TODO: return a string (based on the code-in-the-back)
        }


    }
}
