using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace IfcMethodsLibrary
{
    public enum QuantityType
    {
        Length,
        Area,
        NetSideArea,
        NetArea,
        Volume,
        Each
    }
    public static class HelperQuantities
    {
        public static string GetDefaultUnitName(Dictionary<QuantityType, string> defaultUnits, QuantityType quantityType)
        {
            return quantityType.ToString() switch
            {
                string x when x.Contains("LENGTH", StringComparison.InvariantCultureIgnoreCase) => defaultUnits[QuantityType.Length],
                string x when x.Contains("AREA", StringComparison.InvariantCultureIgnoreCase) => defaultUnits[QuantityType.Area],
                string x when x.Contains("VOLUME", StringComparison.InvariantCultureIgnoreCase) => defaultUnits[QuantityType.Volume],
                _ => "Unit type not recognized",
            };
        }

        public static (double Quantity, string Unit) GetIfcQuantityWithName(this IIfcElement ifcElement, Dictionary<QuantityType, string> defaultUnits, QuantityType quantityType)
        {
            if (ifcElement is IIfcPlate || ifcElement is IIfcMember || ifcElement is IIfcOpeningElement)
            {
                // These element types might get a classification code from their parent entity
                // I am doing this only to avoid throwing an error message. These components should have
                // their classification codes removed if they aggregate another entity.
                return (1, "EACH");
            }

            static bool QuantityHasName(IIfcPhysicalSimpleQuantity prop, string quantityName)
                => prop.Name.ToString()
                            .Contains(quantityName, StringComparison.InvariantCultureIgnoreCase);

            IEnumerable<IIfcPhysicalSimpleQuantity> elementQuantities
                = ifcElement.IsDefinedBy
                            .SelectMany(r => r.RelatingPropertyDefinition.PropertySetDefinitions)
                            .OfType<IIfcElementQuantity>()
                            .SelectMany(qset => qset.Quantities)
                            .OfType<IIfcPhysicalSimpleQuantity>()
                            .Where(q => QuantityHasName(q, quantityType.ToString()));

            string unitName;

            if (elementQuantities.Any())
            {
                // Get the first one (there should be just one).
                IIfcPhysicalSimpleQuantity q = elementQuantities.FirstOrDefault()!;

                // Get units
                if (q.Unit is not null)
                {
                    unitName = GetIfcUnitName(q.Unit);
                }
                else // Unit has been omitted in the definition -> resort to project's default
                {
                    unitName = GetDefaultUnitName(defaultUnits, quantityType);
                }

                return q switch
                {
                    IIfcQuantityLength length => (length.LengthValue, unitName),
                    IIfcQuantityArea area => (area.AreaValue, unitName),
                    IIfcQuantityVolume volume => (volume.VolumeValue, unitName),
                    _ => throw new ArgumentException($"Quantity {q.Name} of element #{ifcElement.EntityLabel} not a length, area, or volume."),
                };
                ;
            }
            else // Quantity was not found in BaseQuantities Pset or the Pset did not exist
            {
                return GetQuantityIfcPropertySingleValue(defaultUnits, ifcElement, quantityType);
            }
        }

        public enum QuantityError
        {
            IfcElementQuantityNotFound,
            QuantityOfRequiredTypeNotFound,
            QuantityNotLengthAreaVolume,
            QuantityUnitTypeNotRecognized
        }

        #region MethodsForUnits
        public static string? GetIfcUnitsAssignment(this IIfcProject project, IfcUnitEnum unitType)
        {
            // TODO: handle case of IfcDerivedUnit and others
            // Assumes that the units are IfcNamedUnit (most likely the case for length, area, and volume.)

            var unit = project
                .UnitsInContext.Units
                .OfType<IIfcNamedUnit>()
                .Where(u => u.UnitType == unitType)
                .FirstOrDefault();

            //return unit switch
            //{
            //    IIfcSIUnit siUnit => $"{siUnit.Prefix}{siUnit.Name}",
            //    IIfcConversionBasedUnit convUnit => convUnit.Name,
            //    _ => unit.FullName,
            //};
            return unit?.FullName;
        }

        public static string GetIfcUnitName(IIfcNamedUnit unit)
        {
            return unit switch
            {
                IIfcContextDependentUnit contextDependentUnit
                    => (string)contextDependentUnit.Name,
                IIfcConversionBasedUnit conversionBasedUnit
                    => $"{conversionBasedUnit.Name} {conversionBasedUnit.ConversionFactor.ValueComponent}",
                IIfcSIUnit siUnit
                    => $"{siUnit.Name} {((siUnit.Prefix is IfcSIPrefix prefix) ? prefix : null)}",
                IIfcDerivedUnit derivedUnit
                    => $"{derivedUnit.UnitType}",
                //The UnitType attribute is just the type of unit, like ACCELERATIONUNIT
                //This unit entity has subcomponents, like [m] and [s] with exponents.
                //I don't expect this kind of unit be used in a quantity set, thus I'm only
                //outputting its type for reference.
                //No other relevant types in the schema
                _ => "Unit type not recognized",
            };
        }

        public static (double Quantity, string Unit) GetQuantityIfcPropertySingleValue(Dictionary<QuantityType, string> defaultUnits, IIfcElement ifcElement, QuantityType quantityName)
        {
            IEnumerable<IIfcPropertySingleValue> elementPropertySingleValues
                = ifcElement.IsDefinedBy
                            .SelectMany(r => r.RelatingPropertyDefinition.PropertySetDefinitions)
                            .OfType<IIfcPropertySet>()
                            .SelectMany(r => r.HasProperties)
                            .OfType<IIfcPropertySingleValue>();

            static bool PropHasName(IIfcPropertySingleValue prop, string propName)
                => prop.Name.ToString()
                            .Contains(propName, StringComparison.InvariantCultureIgnoreCase);

            IIfcPropertySingleValue? propertyWithFullName
                = elementPropertySingleValues.Where(p => PropHasName(p, quantityName.ToString()))?
                                             .FirstOrDefault();

            IIfcPropertySingleValue? elementProperty;

            if (propertyWithFullName is not null)
            {
                elementProperty = propertyWithFullName;
            }
            else
            {
                string simpleQuantityName = SimplifyQuantityName(quantityName.ToString());

                elementProperty = elementPropertySingleValues.Where(p => PropHasName(p, simpleQuantityName))?
                                                             .FirstOrDefault();
            }

            if (elementProperty is not null)
            {
                double propertyValue = (double)elementProperty.NominalValue.Value;

                if (elementProperty.Unit is IIfcUnit propertyUnit)
                {
                    return (propertyValue, propertyUnit.FullName);
                }
                else // Unit has been omitted in the definition -> resort to project's default
                {
                    string defaultUnit = GetDefaultUnitName(defaultUnits, quantityName);

                    return (propertyValue, defaultUnit);
                }
            }
            else
            {
                //return (-4, $"{quantityName} property of {ifcElement.ExpressType} not found.");
                //throw new ArgumentException($"{quantityName} property of element #{ifcElement.EntityLabel} not found.");
                return (0.0, "QuantityNotFound");
            }
        }

        public static string SimplifyQuantityName(string quantityFullName)
            => quantityFullName switch
            {
                string x when x.Contains("LENGTH", StringComparison.CurrentCultureIgnoreCase) => "LENGTH",
                string x when x.Contains("AREA", StringComparison.CurrentCultureIgnoreCase) => "AREA",
                string x when x.Contains("VOLUME", StringComparison.CurrentCultureIgnoreCase) => "VOLUME",
                _ => "Unit type not recognized",
            };
    #endregion
}
}
