using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.PerformanceModel.Functions
{
    public static class Selection
    {
        public static IEnumerable<IIfcElement> SelectPipesWithDiameterLarger(this IfcStore model, double minDiameter)
        {
            List<IIfcElement> selectedPipes = [];
            var pipes = model.Instances.OfType<IIfcPipeSegment>();
            foreach (var pipe in pipes)
            {
                var props = pipe.IsDefinedBy.OfType<IIfcRelDefinesByProperties>()
                    .Select(r => r.RelatingPropertyDefinition as IIfcPropertySet)
                    .SelectMany(ps => ps.HasProperties)
                    .OfType<IIfcPropertySingleValue>()
                    .Where(p => p.Name.ToString().Equals("Diameter") && p.NominalValue is IIfcLengthMeasure m && m.Value >= minDiameter);

                if (props.Any())
                {
                    selectedPipes.Add(pipe as IIfcElement);
                }
            }
            return selectedPipes;
        }

        public static IEnumerable<IIfcElement> SelectByPropertyValue(this IfcStore model, string propCommaVal)
        {
            var words = propCommaVal.Split(',');
            string propertyName = words[0].Trim();
            string propertyValue = words[1].Trim();

            var props = model.Instances.OfType<IIfcPropertySingleValue>()
                                       .Where(p => p.Name.ToString().Equals(propertyName))
                                       .Where(p => p.NominalValue.Value is object obj && obj.ToString().Equals(propertyValue));
                                       //.ToList();

            List<IIfcElement> elements = [];

            if (props.Any())
            {
                foreach (var prop in props)
                {
                    var rels = model.Instances.OfType<IIfcRelDefinesByProperties>()
                                              .Where(r => r.RelatingPropertyDefinition is IIfcPropertySet pset
                                                       && pset.HasProperties.Contains(prop));
                                              //.ToList();

                    var thisPropElements = rels.SelectMany(r => r.RelatedObjects)
                                               .OfType<IIfcElement>();
                                               //.ToList();

                    elements.AddRange(thisPropElements);
                }
                

                return elements.Distinct();
            }
            return [];
        }



    }
}
