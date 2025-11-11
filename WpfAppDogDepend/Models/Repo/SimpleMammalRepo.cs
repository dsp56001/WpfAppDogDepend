using DogLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppDogDepend.Models.Repo
{

   

    public class SimpleMammalRepo
    {
        List<IMammal> Mammals;

        public SimpleMammalRepo()
        {
            Mammals = new List<IMammal>();
        }

        public virtual void Add(IMammal Mammal)
        {
            this.Mammals.Add(Mammal);
        }

        public virtual void Remove(IMammal Mammal)
        {
            this.Mammals.Remove(Mammal);
        }

        public virtual IMammal? GetMammalByName(string name)
        {
            foreach (var mam in Mammals)
            {
                if (mam.Name == name)
                    return mam;
            }
            //null object anti pattern
            return null;
        }

        public virtual IMammal? GetMammalByWeight(int weight)
        {
            return Mammals.Where(m => m.Weight == weight).FirstOrDefault();


        }

        public virtual List<IMammal> GetAllMammals()
        {
            return Mammals.Take(10).ToList();
        }

    }
}
