using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xbim.Common.Geometry;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;
using Xbim.Ifc4.MeasureResource;

namespace IfcMethodsLibrary
{
    public class IfcMethods
    {
        #region MethodsForWalls
        public static string GetIfcWalls(string fileAddress, string userKeyWord)
        {
            string modelOutput = "";
            using (var model = IfcStore.Open(fileAddress))
            {
                var walls = model.Instances.OfType<IIfcWall>().ToList();
                var walls_filtered = walls
                                    .Where(w => w.Name.ToString().Contains(userKeyWord))
                                    .Select(w => (w.Name, w.GlobalId, w.ExpressType));
                int counter = 1;

                foreach (var (name, globalId, objectType) in walls_filtered)
                {
                    modelOutput += $"{counter}\t{name}\t{globalId}\t\t({objectType})\n";
                    counter++;
                }
            }
            return modelOutput;
        }

        public static Task<string> GetIfcWallsAsync(string fileAddress, string userKeyWord)
        {
            var modelOutput = Task.Run(() =>
            {
                string aux = "";
                using (var model = IfcStore.Open(fileAddress))
                {
                    var walls = model.Instances.OfType<IIfcWall>().ToList();
                    var walls_filtered = walls
                                        .Where<IIfcWall>(w => w.Name.ToString().Contains(userKeyWord))
                                        .Select(w => (w.Name, w.GlobalId, w.ExpressType));
                    int counter = 1;

                    foreach (var (Name, GlobalId, ExpressType) in walls_filtered)
                    {
                        aux += $"{counter}\t{Name}\t{GlobalId}\t\t({ExpressType})\n";
                        counter++;
                    }
                }
                return aux;
            }
            );
            return modelOutput;
        }

        public static List<string> GetIfcWallPropertySets(string fileName, string elementId)
        {
            List<string> aux = new List<string>();
            using (var model = IfcStore.Open(fileName))
            {
                var theElement = model.Instances.FirstOrDefault<IIfcWall>(w => w.GlobalId == elementId);
                var propertySets = theElement.IsDefinedBy
                    .Where(r => r.RelatingPropertyDefinition is IIfcPropertySet)
                    .Select(p => (IIfcPropertySet)p.RelatingPropertyDefinition).ToList();

                Console.WriteLine($"Number of property sets found: {propertySets.Count}");

                foreach (var propertySet in propertySets)
                {
                    aux.Add((string)propertySet.Name);
                }
            }
            return aux;
        }

        public static List<string> GetIfcWallPropertySets(string fileName, string elementId, string userKeyWord)
        {
            List<string> aux = new List<string>();
            using (var model = IfcStore.Open(fileName))
            {
                var theElement = model.Instances.FirstOrDefault<IIfcWall>(w => w.GlobalId == elementId);
                var propertySets = theElement.IsDefinedBy
                    .SelectMany(r => r.RelatingPropertyDefinition.PropertySetDefinitions)
                    .OfType<IIfcPropertySet>()
                    .Where(pset => pset.Name.ToString().Contains(userKeyWord)).ToList();

                Console.WriteLine($"Number of property sets found: {propertySets.Count}");

                foreach (var propertySet in propertySets)
                {
                    aux.Add((string)propertySet.Name);
                }
            }
            return aux;
        }

        #endregion
    }
}
