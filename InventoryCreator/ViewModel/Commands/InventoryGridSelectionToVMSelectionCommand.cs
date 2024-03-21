using System;
using System.Linq;
using System.Windows.Input;
using InventoryCreator.PerformanceModel.InventoryClasses;
using Xbim.Ifc4.Interfaces;
using Xbim.Presentation;

namespace InventoryCreator.ViewModel.Commands
{
    public class InventoryGridSelectionToVMSelectionCommand : ICommand
    {
        public InventoryCreatorVM VM { get; set; }

        public InventoryGridSelectionToVMSelectionCommand(InventoryCreatorVM vm)
        {
            VM = vm;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return parameter is System.Collections.IList;
        }

        public void Execute(object? parameter)
        {
            if (parameter is System.Collections.IList selectedItems)
            {
                var selection = new EntitySelection();
                foreach (InventoryItem item in selectedItems)
                {
                    selection.Add(VM.Model.Instances.OfType<IIfcElement>()
                                                    .FirstOrDefault(i => i.GlobalId == item.GlobalId));
                }
                VM.SelectedItems = selection;
            }
        }
    }
}
