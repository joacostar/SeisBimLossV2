using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using InventoryCreator.PerformanceModel.Classification;
using VDS.RDF;
using VDS.RDF.Ontology;
using VDS.RDF.Parsing;

namespace InventoryCreator.ViewModel
{
    public class ClassificationCategoriesViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<FragilityCategory> FragilityCategories { get; set; } = [];

        private FragilityCategory? _selectedFragilityCategory;
        public FragilityCategory? SelectedFragilityCategory
        {
            get { return _selectedFragilityCategory; }
            set
            {
                _selectedFragilityCategory = value;
                OnPropertyChanged();
            }
        }

        private string _selectedFragilityDescription = "";
        public string SelectedFragilityDescription
        {
            get { return _selectedFragilityDescription; }
            set
            {
                _selectedFragilityDescription = value;
                OnPropertyChanged();
            }
        }

        public Dictionary<string, string> DescriptionsDict { get; set; } = [];


        public ClassificationCategoriesViewModel()
        {
            LoadFragilityCategories();
        }
        public void LoadFragilityCategories()
        {
            string sfrontPath = "C:\\Users\\Joaquin\\Dropbox\\2024_OntologyClassification\\Version_0.5\\SeisFront.ttl";

            string sfrontAlignInferencesPath = "C:\\Users\\Joaquin\\Dropbox\\2024_OntologyClassification\\Version_0.5\\SeisFrontTBoxInferences.ttl";

            OntologyGraph sfront = new();
            OntologyGraph sfrontAlignInferences = new ();
            FileLoader.Load(sfront, sfrontPath);
            FileLoader.Load(sfrontAlignInferences, sfrontAlignInferencesPath);

            Uri sfrontPrefix = sfront.NamespaceMap.GetNamespaceUri("sfront");
            IUriNode? fragHierarchy = sfrontAlignInferences.GetUriNode(new Uri($"{sfrontPrefix}FragilityCategory"))
                ?? throw new ArgumentException("FragilityCategory", nameof(sfrontAlignInferences));

            Uri dcPrefix = sfront.NamespaceMap.GetNamespaceUri("dc");
            IUriNode? description = sfront.GetUriNode(new Uri($"{dcPrefix}description"))
                ?? throw new ArgumentException("dc:description", nameof(sfront));

            OntologyClass topClass = sfrontAlignInferences.CreateOntologyClass(fragHierarchy);

            var desc = sfront.GetTriplesWithPredicate(description);
            DescriptionsDict.Clear();
            foreach (Triple t in desc)
            {
                DescriptionsDict.TryAdd(t.Subject.ToString(), t.Object.ToString());
            }


            FragilityCategory OntologyToCategory(OntologyClass c)
            {
                DescriptionsDict.TryGetValue(c.Resource.ToString(), out string? desc);
                return new FragilityCategory(c.Resource.ToString(), c.DirectSubClasses.Select(dsc => OntologyToCategory(dsc)).ToList(), desc);
            }

            List<FragilityCategory> categories = topClass.DirectSubClasses
                                                         .Select(OntologyToCategory)
                                                         .ToList();

            foreach (var category in categories)
            {
                FragilityCategories.Add(category);
            }
            
            
            
            //TODO: add the description foreach element in the treeview, for faster inspection
        }

    }
}
