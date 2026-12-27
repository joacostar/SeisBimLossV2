using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using Xbim.Common;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace IfcMethodsLibrary
{
    public static class HelperContainers
    {
        #region MethodsToGetContainersIds

        public static Dictionary<IIfcElement, IIfcBuildingStorey> GetEntitiesFromStoreysAndInnerSpaces(this IfcStore model, IEnumerable<IIfcBuildingStorey> storeys)
        {
            Dictionary<IIfcElement, IIfcBuildingStorey> entitiesFromStoreys = GetEntitiesFromStoreys<IIfcElement>(storeys);
            IEnumerable<IIfcElement> entitiesNoAssignedStorey =
                model.Instances.OfType<IIfcElement>()
                               .Where(e => !entitiesFromStoreys.TryGetValue(e, out _));

            foreach (IIfcElement elem in entitiesNoAssignedStorey)
            {
                IIfcRelAggregates? rel = elem.Decomposes.FirstOrDefault();

                if (rel?.RelatingObject is IIfcElement parentElement)
                {
                    IIfcBuildingStorey? parentStorey = entitiesFromStoreys.TryGetValue(parentElement, out IIfcBuildingStorey? storeyValue)
                                                    ? storeyValue
                                                    : null;
                    if (parentStorey is not null)
                    {
                        entitiesFromStoreys.Add(elem, parentStorey);
                    }
                }
            }
            return entitiesFromStoreys;
        }

        public static IEnumerable<IIfcElement>? GetAllElementsInOtherStoreys(this IfcStore model, IIfcElement? element)
        {
            IEnumerable<IIfcBuildingStorey> storeys = model.Instances.OfType<IIfcBuildingStorey>();
            Dictionary<IIfcElement, IIfcBuildingStorey> entitiesFromStoreys = model.GetEntitiesFromStoreysAndInnerSpaces(storeys);

            if (element is null)
            {
                return null;
            }
            if (entitiesFromStoreys.TryGetValue(element, out IIfcBuildingStorey? elementStorey))
            {
                return entitiesFromStoreys.Where(i => i.Value != elementStorey).Select(i => i.Key);
            }
            return null;
        }

        public static IEnumerable<IIfcElement>? GetAllElementsInOtherStoreys(this IfcStore model, IIfcBuildingStorey? storey)
        {
            if (storey is null)
            {
                return null;
            }
            else
            {
                IEnumerable<IIfcBuildingStorey> otherStoreys = model.Instances.OfType<IIfcBuildingStorey>().Where(s => s.GlobalId != storey.GlobalId);
                return model.GetEntitiesFromStoreysAndInnerSpaces(otherStoreys).Keys;
            }
        }

        public static string GetElementsData<T>(IfcStore model) where T : IIfcProduct
        {
            string elementsOutput = "";
            var elements = model.Instances.OfType<T>()
                .Select(w => (w.Name, w.GlobalId, w.ExpressType));

            int counter = 1;

            foreach (var (name, globalId, objectType) in elements)
            {
                elementsOutput += $"{counter}\t{name}\t{globalId}\t\t({objectType})\n";
                counter++;
            }
            return elementsOutput;
        }

        /// <summary>
        /// Function returns a string with the Name parameter of the IfcBuildingStorey a given element is contained in. If the element is not contained in any, then returns "None".
        /// </summary>
        /// <param name="element">IfcElement type instance.</param>
        /// <returns>String with storey name or "None".</returns>
        public static string? GetStoreyName(this IIfcElement element)
        {
            if (element.ContainedInStructure.FirstOrDefault() is IIfcRelContainedInSpatialStructure firstContainer)
            {
                return firstContainer.RelatingStructure switch
                {
                    IIfcBuildingStorey storey => storey.Name?.ToString(),
                    IIfcSpace space => space.Decomposes.Any() ? space.Decomposes.FirstOrDefault()?.RelatingObject.Name.ToString() : space.Name.ToString(),
                    _ => "Container is not a storey nor a space"
                };
            }
            else
            {
                return "None";
            }
        }

        /// <summary>
        /// Function returns a list with all the products contained in the given storey, if any.
        /// </summary>
        /// <param name="storey">IfcBuildingStorey instance.</param>
        /// <returns>List of IfcProduct instances.</returns>
        public static List<IIfcProduct> GetStoreyProducts(IIfcBuildingStorey storey)
        {
            if (storey.ContainsElements != null)
            {
                return storey.ContainsElements.FirstOrDefault().RelatedElements.ToList();
            }
            else
            {
                return new List<IIfcProduct>();
            }
        }

        /// <summary>
        /// Function returns a list with all the elements of type <Type> contained in the given storey, if any.
        /// </summary>
        /// <typeparam name="T">Type of elements to return in the list of contained elements.</typeparam>
        /// <param name="storey">IfcBuildingStorey instance.</param>
        /// <returns>List of <T> instances.</returns>
        public static IEnumerable<T> GetStoreyProducts<T>(IIfcBuildingStorey storey) where T : IPersistEntity
        {
            var containedInStorey = storey.ContainsElements.Any()
                                    ? storey.ContainsElements.FirstOrDefault().RelatedElements.OfType<T>()
                                    : null;

            var containedInSpaces = storey.IsDecomposedBy
                                            .FirstOrDefault<IIfcRelAggregates>()?
                                            .RelatedObjects
                                            .Select(s => s as IIfcSpace)
                                            .Where(s => s.ContainsElements.FirstOrDefault() != null)
                                            .SelectMany(s => s.ContainsElements
                                                                .FirstOrDefault()
                                                                .RelatedElements
                                                                .OfType<T>());

            if (containedInStorey != null && containedInSpaces != null)
            {
                return containedInStorey.Concat(containedInSpaces);
            }
            else if (containedInStorey != null && containedInSpaces == null)
            {
                return containedInStorey;
            }
            else
            {
                return containedInSpaces;
            }
        }

        public static Dictionary<IIfcBuildingStorey, IEnumerable<T>> GetStoreysAndEntities<T>(IEnumerable<IIfcBuildingStorey> storeys) where T : IPersistEntity
        {
            return storeys
                .ToDictionary(s => s, s => GetStoreyProducts<T>(s));
        }

        public static Dictionary<T, IIfcBuildingStorey> GetEntitiesFromStoreys<T>(IEnumerable<IIfcBuildingStorey> storeys) where T : IPersistEntity
        {
            List<(T, IIfcBuildingStorey)> dictTuples = [];
            var entitiesStoreysTuples = storeys.Select(s => (GetStoreyProducts<T>(s), s).ToTuple());
            foreach( var (eleList, s) in entitiesStoreysTuples)
            {
                if (eleList != null && eleList.Count() > 0)
                {
                    dictTuples = dictTuples.Concat(eleList.Select(e => (e, s))).ToList();
                }
            }
            return dictTuples.ToDictionary(t => t.Item1, t => t.Item2);
        }

        /// <summary>
        /// Function receives a list of IfcProduct instances and returns a dictionary with the products as keys and their respective containing IfcBuildingStorey name parameter as value.
        /// </summary>
        /// <param name="products">Lis of IfcProduct instances.</param>
        /// <returns>Dictionary of <product, respective storey name>.</returns>
        public static Dictionary<IIfcProduct, string?> GetProductStorey(List<IIfcProduct> products)
        {
            var productStorey = new Dictionary<IIfcProduct, string?>();
            foreach (var product in products)
            {
                productStorey.Add(product, (product as IIfcElement).GetStoreyName());
            }
            return productStorey;
        }

        /// <summary>
        /// Borrowed from https://docs.xbim.net/examples/excel-space-report-from-ifc.html
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static IIfcBuildingStorey GetIfcStoreyFromObject(IIfcObject element)
        {
            return element
                .Decomposes
                .Select(r => r.RelatingObject)
                .OfType<IIfcBuildingStorey>()
                .FirstOrDefault();
        }

        public static IIfcBuildingStorey GetIfcStorey(IIfcElement element)
        {
            /// <summary>
            /// TODO: This doesn't work when the element is not contained in any storey, which can happen.
            /// Get the IfcBuildingStorey entity where an IfcElement is contained.
            /// </summary>
            return element
                .ContainedInStructure
                .Select(r => r.RelatingStructure)
                .OfType<IIfcBuildingStorey>()
                .FirstOrDefault();
        }

        public static IIfcBuilding GetIfcBuilding(IIfcElement element)
        {
            /// <summary>
            /// Based on https://docs.xbim.net/examples/excel-space-report-from-ifc.html
            /// </summary>
            var storey = GetIfcStorey(element);
            return storey
                .Decomposes
                .Select(r => r.RelatingObject)
                .OfType<IIfcBuilding>()
                .FirstOrDefault();
        }

        public static IIfcSite GetIfcSite(IIfcElement element)
        {
            var building = GetIfcBuilding(element);
            return building
                .Decomposes
                .Select(r => r.RelatingObject)
                .OfType<IIfcSite>()
                .FirstOrDefault();
        }

        public static IIfcProject GetIfcProject(IIfcElement element)
        {
            var site = GetIfcSite(element);
            return site
                .Decomposes
                .Select(r => r.RelatingObject)
                .OfType<IIfcProject>()
                .FirstOrDefault();
        }

        public static T GetIfcContainingStructure<T>(IIfcSpatialStructureElement element) where T : IIfcSpatialStructureElement
        {
            return element
                .Decomposes
                .Select(r => r.RelatingObject)
                .OfType<T>()
                .FirstOrDefault();
        }


        #endregion
    }
}
