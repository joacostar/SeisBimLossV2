using System;
using System.Windows.Input;
using Xbim.Ifc2x3.Interfaces;

namespace InventoryCreator.ViewModel.Commands
{
    //public class ComputeInventoryCommand : ICommand
    //{
    //    public InventoryCreatorViewModel VM { get; set; }

    //    public event EventHandler CanExecuteChanged
    //    {
    //        add { CommandManager.RequerySuggested += value; }
    //        remove { CommandManager.RequerySuggested -= value; }
    //    }

    //    public ComputeInventoryCommand(InventoryCreatorViewModel vm)
    //    {
    //        VM = vm;
    //    }

    //    public bool CanExecute(object parameter)
    //    {
    //        return parameter is IIfcClassification;
    //    }

    //    public async void Execute(object parameter)
    //    {            
    //        await VM.GetModelInventoryAsync();
    //    }

    //}

    //public class SelectGroupCommand : ICommand
    //{
    //    public InventoryCreatorViewModel VM { get; set; }

    //    public event EventHandler CanExecuteChanged
    //    {
    //        add { CommandManager.RequerySuggested += value; }
    //        remove { CommandManager.RequerySuggested -= value; }
    //    }

    //    public SelectGroupCommand(InventoryCreatorViewModel vm)
    //    {
    //        VM = vm;
    //    }

    //    public bool CanExecute(object parameter)
    //    {
    //        return parameter is IIfcGroup;
    //    }

    //    public void Execute(object parameter)
    //    {
    //        VM.SelectElementsFromSelectedGroup();
    //    }

    //}

    //public class HideGroupCommand : ICommand
    //{
    //    public InventoryCreatorViewModel VM { get; set; }

    //    public event EventHandler CanExecuteChanged
    //    {
    //        add { CommandManager.RequerySuggested += value; }
    //        remove { CommandManager.RequerySuggested -= value; }
    //    }

    //    public HideGroupCommand(InventoryCreatorViewModel vm)
    //    {
    //        VM = vm;
    //    }

    //    public bool CanExecute(object parameter)
    //    {
    //        return parameter is IIfcGroup;
    //    }

    //    public void Execute(object parameter)
    //    {
    //        VM.HideElementsFromSelectedGroup();
    //    }

    //}


}
