using InventoryCreator.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace InventoryCreator.ViewModel
{
    public class AssignCustomPGNumberVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public InventoryCreatorVM VM { get; set; }

        private int _maximumPGNumber = 0;
        public int MaximumPGNumber
        {
            get { return _maximumPGNumber; }
            set
            {
                _maximumPGNumber = value;
                OnPropertyChanged();
            }
        }


        private int _pgNumbToAssign;
        public int PgNumToAssign
        {
            get { return _pgNumbToAssign; }
            set
            {
                _pgNumbToAssign = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<int> _availablePgNumbs;
        public ObservableCollection<int> AvailablePgNumbs
        {
            get { return _availablePgNumbs; }
            set
            {
                _availablePgNumbs = value;
                OnPropertyChanged();
            }
        }

        private int _selectedPgNumb;
        public int SelectedPgNumb
        {
            get { return _selectedPgNumb; }
            set
            {
                _selectedPgNumb = value;
                OnPropertyChanged();
                PgNumToAssign = _selectedPgNumb;
            }
        }

        public AssignCustomPGNumberVM()
        {
            PgNumToAssign = 0;
            AvailablePgNumbs = new ObservableCollection<int>();
        }

        public void SetAvailablePGNumbs(IEnumerable<int> numbs)
        {
            foreach (int numb in numbs)
            {
                AvailablePgNumbs.Add(numb);
            }
        }

        public int GetPGNumbToAssign()
        {
            return _pgNumbToAssign;
        }

        public void AssignPGNumber()
        {
            VM.PgNumbToAssign = _pgNumbToAssign;
        }

        #region COMMANDS
        public ICommand GetPGNumbToAssignCommand =>
            new RelayCommandLocal(obj => AssignPGNumber(), obj => obj is int);
        #endregion

    }
}
