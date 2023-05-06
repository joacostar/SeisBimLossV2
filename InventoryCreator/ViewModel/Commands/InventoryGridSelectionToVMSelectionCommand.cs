using System;
using System.Linq;
using System.Windows.Input;
using InventoryCreator.PerformanceModel;
using Xbim.Ifc4.Interfaces;
using Xbim.Presentation;

namespace InventoryCreator.ViewModel.Commands
{
    public class InventoryGridSelectionToVMSelectionCommand : ICommand
    {
        public InventoryCreatorViewModel VM { get; set; }

        public InventoryGridSelectionToVMSelectionCommand(InventoryCreatorViewModel vm)
        {
            VM = vm;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            var selectedItems = parameter as System.Collections.IList;
            return selectedItems != null;
        }

        public void Execute(object parameter)
        {
            var selectedItems = parameter as System.Collections.IList;
            var selection = new EntitySelection();
            foreach (InventoryItem item in selectedItems)
            {
                selection.Add(VM.Model.Instances
                                           .OfType<IIfcElement>()
                                           .Where(i => i.GlobalId == item.GlobalId)
                                           .FirstOrDefault());
            }
            VM.SelectedItems = selection;
        }
    }
}
