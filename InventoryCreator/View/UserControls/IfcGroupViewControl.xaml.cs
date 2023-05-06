using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Xbim.Ifc4.Interfaces;

namespace InventoryCreator.View.UserControls
{
    /// <summary>
    /// Interaction logic for IfcGroupViewControl.xaml
    /// </summary>
    public partial class IfcGroupViewControl : UserControl
    {
        public IfcGroupViewControl()
        {
            InitializeComponent();
        }


        public IIfcGroup SelectedGroup
        {
            get { return (IIfcGroup)GetValue(SelectedGroupProperty); }
            set { SetValue(SelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedGroupProperty =
            DependencyProperty.Register("SelectedGroup", typeof(IIfcGroup), typeof(IfcGroupViewControl), new PropertyMetadata(null));


        public IEnumerable<IIfcGroup> ModelGroups
        {
            get { return (IEnumerable<IIfcGroup>)GetValue(ModelGroupsProperty); }
            set { SetValue(ModelGroupsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ModelGroups.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ModelGroupsProperty =
            DependencyProperty.Register("ModelGroups", typeof(IEnumerable<IIfcGroup>), typeof(IfcGroupViewControl), new PropertyMetadata(null));


        public ICommand SelectElementsFromSelectedGroup
        {
            get { return (ICommand)GetValue(SelectElementsFromSelectedGroupProperty); }
            set { SetValue(SelectElementsFromSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectElementsFromSelectedGroupProperty =
            DependencyProperty.Register("SelectElementsFromSelectedGroup", typeof(ICommand), typeof(IfcGroupViewControl), new PropertyMetadata(null));


        public ICommand HideElementsFromSelectedGroup
        {
            get { return (ICommand)GetValue(HideElementsFromSelectedGroupProperty); }
            set { SetValue(HideElementsFromSelectedGroupProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectElementsFromSelectedGroup.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty HideElementsFromSelectedGroupProperty =
            DependencyProperty.Register("HideElementsFromSelectedGroup", typeof(ICommand), typeof(IfcGroupViewControl), new PropertyMetadata(null));
    }
}
