using WebAPIPart_1.Models;

namespace WebAPIPart_1.Services
{
    public class SuperHeroService : ISuperHeroService
    {

        private static List<SuperHeros> obj1 = new List<SuperHeros>
        {
            new SuperHeros{Id=1,FirstName="Tony",LastName="Stark",Position="IronMan"},
            new SuperHeros{Id=2,FirstName="Steve",LastName="Rogers",Position="Captain America"},
            new SuperHeros{Id=3,FirstName="Thor",LastName="Odinson",Position="Thor"}
        };
        public List<SuperHeros> AddHerosById(SuperHeros obj)
        {
            obj1.Add(obj);
            return obj1;
        }

        public List<SuperHeros>? DeleteHeros(int id)
        {
            SuperHeros? a = obj1.Find(x => x.Id == id); //we have to play with only the obj "heros" in the whole code
            if (a == null)
                return null;
            obj1.Remove(a);
            return obj1;
        }

        public List<SuperHeros> GetAllHeros()
        {
            return obj1;
        }

        public SuperHeros? GetHerosById(int id)
        {
            SuperHeros? a = obj1.Find(x => x.Id == id);
            if (a == null)
                return null;
            return a; // dont pass the object of the list here pass the "a" for return the single value
        }

        public List<SuperHeros>? UpdateHeros(int id, SuperHeros newobj)
        {
            SuperHeros? a = obj1.Find(x => x.Id == id);
            if (a == null)
                return null;
            a.Position = newobj.Position;
            a.FirstName = newobj.FirstName;
            a.LastName = newobj.LastName;
            return obj1; // dont pass the object of the list here pass the "a" for return the single value        }
        }
    }
}
