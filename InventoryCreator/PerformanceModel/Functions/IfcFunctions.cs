using System;
using System.Collections.Generic;
using InventoryCreator.PerformanceModel.InventoryClasses;
using MyIfcMethodsLibrary;
using Xbim.Ifc4.Interfaces;
using static InventoryCreator.PerformanceModel.InventoryClasses.InventoryItem;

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

        public static (double Quantity, string Unit) GetItemQuantityTuple(this IIfcElement element, Dictionary<QuantityType, string> defaultUnits, string? classificationCode)
        {
            //var quantityType = InventoryItem.GetPactUnit(element.ExpressType.ToString());
            QuantityName quantityType = FragilityUtils.GetFragilityUnitOfMeasure(classificationCode);
            //string quantityName = Enum.GetName(typeof(QuantityName), quantityType)!;
            QuantityType quantityName = quantityType switch
            {
                QuantityName.LENGTH => QuantityType.Length,
                QuantityName.AREA => QuantityType.Area,
                QuantityName.NETSIDEAREA => QuantityType.Area,
                QuantityName.VOLUME => QuantityType.Volume,
                QuantityName.EACH => QuantityType.Each,
                _ => QuantityType.Each
            };
            return quantityType is QuantityName.EACH
                ? (1, "EACH")
                : element.GetIfcQuantityWithName2<IIfcPhysicalSimpleQuantity>(defaultUnits, quantityName);
        }
    }
}
