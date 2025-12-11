using System;
using System.Collections.Generic;
using System.Windows.Input;
using InventoryCreator.PerformanceModel.InventoryClasses;

namespace InventoryCreator.ViewModel.Commands
{
    public class SaveInventoryToCsvCommand : ICommand
    {
        public InventoryCreatorVM VM { get; set; }

        public SaveInventoryToCsvCommand(InventoryCreatorVM vm)
        {
            VM = vm;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return (parameter as IEnumerable<InventoryItem>) != null;
        }

        public void Execute(object parameter)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Csv file (*.csv)|*.csv|All files (*.*)|*.*",
                DefaultExt = "csv"
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                (parameter as IEnumerable<InventoryItem>).SaveInventoryToCsv(dialog.FileName);
            }
            
        }
    }
}
