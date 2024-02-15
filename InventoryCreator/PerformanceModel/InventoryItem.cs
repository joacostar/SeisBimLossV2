using InventoryCreator.PerformanceModel.StructuralAnalysis;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xbim.Ifc4.UtilityResource;


namespace InventoryCreator.PerformanceModel
{
    public class InventoryItem : IPerformanceGroup, IIfcEntity
    {
        public int EntityLabel { get; set; }
        //public int InventoryId { get; set; }
        public string? GlobalId { get; set; }
        public string? ExpressType { get; set; }
        public string? Name { get; set; }
        public string? ContainedIn { get; set; }
        public int? Storey { get; set; }
        public string? Classification { get; set; }
        public string FragilityCode
        {
            get { return Classification; }
            set { Classification = value; }
        }
        public int PerformanceGroup { get; set; }
        public string? GroupingTag { get; set; }
        //Consider renaming and USING these as 'QuantitySI' and keep them in SI units
        private double quantity;
        public double Quantity
        {
            get { return quantity; }
            set
            {
                quantity = value;
                ComputeDirectionalQuantity();
            }
        }

        public double QuantityX { get; set; }
        public double QuantityY { get; set; }
        public string? QuantityUnit { get; set; }        
        public double NormalizedQuantity { get; set; }
        public double NormalizedQuantityX { get; set; }
        public double NormalizedQuantityY {  get; set; }
        public FragilityUtils.DemandDirectionality Directionality { get; set; }
        public double LengthX { get; set; }
        public double LengthY { get; set; }
        public double LengthZ { get; set; }
        public double Xcoord { get; set; }
        public double Ycoord { get; set; }
        public double Zcoord { get; set; }
        public double[] BBoxLongSideVector { get; set; }
        public double Angle { get; set; }
        public int NodeNumber { get; set; }
        public NodeResponse? EDP { get; set; }
        public NodeResponseType EDPType { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //TODO: this works well only for components that are completely aligned at either X or Y
        //For inclined components, the idea is to take a proportion for each direction.
        public void ComputeDirectionalQuantity()
        {
            if ((Quantity > 0) && ItemIsDirectional(this) && (LengthX >= 0) && (LengthY >= 0))
            {
                QuantityX = LengthX >= LengthY ? Quantity : 0;
                QuantityY = LengthX >= LengthY ? 0 : Quantity;
            }
        }

        //TODO: this works well only for components that are completely aligned at either X or Y
        //For inclined components, the idea is to take a proportion for each direction.
        public void ComputeDirectionalQuantityFromLength(string lengthUnit)
        {
            if (ItemIsDirectional(this) && (LengthX >= 0) && (LengthY >= 0))
            {
                QuantityX = LengthX >= LengthY ? LengthX : 0;
                QuantityY = LengthX >= LengthY ? 0 : LengthY;
                Quantity = Math.Max(QuantityX, QuantityY);
                QuantityUnit = lengthUnit;
            }
        }

        public void ComputeAngle()
        {
            if (BBoxLongSideVector[0] != 0)
            {
                Angle = Math.Atan2(BBoxLongSideVector[1], BBoxLongSideVector[0]);
                if (Angle < 0)
                {
                    Angle += Math.PI;
                }
                if (!(Angle < Math.PI))
                {
                    Angle -= Math.PI;
                }
                Angle *= 180.0 / Math.PI;
            }
            else
            {
                Angle = 90.0;
            }            
        }
        
        public static bool ItemIsDirectional(InventoryItem item)
            => item.Directionality == FragilityUtils.DemandDirectionality.YES;

        

        /// <summary>
        /// Return true if the aspect ratio of one of the vertical faces of an item's bounding box
        /// has a larger aspect ratio than its corresponding horizontal ratio. This is definition is made-up,
        /// but it works for the purpose of giving 3D text tags a better orientation.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool ItemIsVertical(InventoryItem item)
            => (item.LengthZ/item.LengthY >= item.LengthX/item.LengthY) || (item.LengthZ/item.LengthX >= item.LengthY/item.LengthX);


        /// <summary>
        /// Rename PG numbers with consecutive integers starting from startPgNum + 1.
        /// </summary>
        /// <param name="items"></param>
        /// <param name="startPgNum"></param>
        /// <param name="unclassifiedItemPgNumIn">PG number used for items not in any performance group before renaming.</param>
        /// <param name="unclassifiedItemPgNumOut">PG number used for items not in any performance group after renaming.</param>
        public static void RenamePerformanceGroups(IEnumerable<InventoryItem> items, int startPgNum = 0, int unclassifiedItemPgNumIn = 0, int unclassifiedItemPgNumOut = 0)
        {
            var unclassifiedItems = items.Where(i => i.Classification is null || i.PerformanceGroup == unclassifiedItemPgNumIn);

            foreach (InventoryItem item in unclassifiedItems)
            {
                item.PerformanceGroup = unclassifiedItemPgNumOut;
            }

            var performanceGroupsItems = items.Where(c => c.Classification is not null && c.PerformanceGroup != unclassifiedItemPgNumIn)
                                              .GroupBy(c => $"{c.PerformanceGroup}_{c.Storey}")
                                              .ToDictionary(grp => grp.Key, grp => grp.ToList());
            
            var pgNumberSwap = performanceGroupsItems.Keys.Select((c, index) => (c, index))
                                                          .ToDictionary(c => c.c, c => c.index + startPgNum + 1);

            foreach (var performanceGroup in performanceGroupsItems)
            {
                foreach (var item in performanceGroup.Value)
                {
                    item.PerformanceGroup = pgNumberSwap[performanceGroup.Key];
                }
            }
        }


        public enum QuantityName : sbyte
        {
            LENGTH,
            AREA,
            NETSIDEAREA,
            VOLUME,
            EACH
        }


    }
}