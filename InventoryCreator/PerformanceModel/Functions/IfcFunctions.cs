using System;
using System.Collections.Generic;
using InventoryCreator.PerformanceModel.InventoryClasses;
using IfcMethodsLibrary;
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
        //        : HelperQuantities.GetIfcQuantityWithName1<IIfcPhysicalSimpleQuantity>(defaultUnits, element, quantityName);
        //    return $"{quantities.Item1:0.###} ({quantities.Item2})";
        //}

        public static (double Quantity, string Unit) GetItemQuantityWithUnit(this IIfcElement element, Dictionary<QuantityType, string> defaultUnits, string? classificationCode)
        {
            //var quantityType = InventoryItem.GetPactUnit(element.ExpressType.ToString());
            QuantityName quantityType = FragilityUtils.GetFragilityUnitOfMeasure(classificationCode, element);
            //string quantityName = Enum.GetName(typeof(QuantityName), quantityType)!;
            QuantityType quantityName = quantityType switch
            {
                QuantityName.LENGTH => QuantityType.Length,
                QuantityName.AREA => QuantityType.Area,
                QuantityName.NETSIDEAREA => QuantityType.NetSideArea,
                QuantityName.NETAREA => QuantityType.NetArea,
                QuantityName.VOLUME => QuantityType.Volume,
                QuantityName.EACH => QuantityType.Each,
                _ => QuantityType.Each
            };
            return quantityType is QuantityName.EACH
                ? (1, "EACH")
                : element.GetIfcQuantityWithName(defaultUnits, quantityName);
        }
    }
}
