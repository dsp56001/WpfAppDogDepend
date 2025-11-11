using DogLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfAppDog.Models;
using WpfAppDogDepend.Models.Repo;

namespace WpfAppDogDepend
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ObservableCollection<ViewModelMammal> mammals;

        SimpleMammalRepo repo;

        public App()
        {
            repo = new SimpleMammalRepo();

            repo.Add(new Dog("Fido", 1, 2, "woof!"));
            repo.Add(new Dog("Rover", 1, 2, "woof!"));
            repo.Add(new Cat("Bella", 1, 2, "meow!"));

            mammals = new ObservableCollection<ViewModelMammal>();
            foreach (var mammal in repo.GetAllMammals())
            {
                mammals.Add(new ViewModelMammal(mammal));
            }
        }
    }
}
