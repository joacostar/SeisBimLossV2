using System;
using System.Windows.Input;

namespace InventoryCreator.ViewModel.Commands
{
    public class LoadModelCommand : ICommand
    {
        public InventoryCreatorViewModel VM { get; set; }

        public LoadModelCommand(InventoryCreatorViewModel vm)
        {
            VM = vm;
        }
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public async void Execute(object? parameter)
        {
            VM.ClearModel();
            // Configure open file dialog box
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                FileName = "Model", // Default file name
                DefaultExt = ".ifc", // Default file extension
                Filter = "Ifc files (.ifc)|*.ifc" // Filter files by extension
            };

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                VM.FilePath = dialog.FileName;
                await VM.GetModelOverviewAsync();
            }
        }
    }
}
