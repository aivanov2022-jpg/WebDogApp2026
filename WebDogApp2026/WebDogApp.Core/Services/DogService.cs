using WebDogApp.Core.Contracts;
using WebDogApp.Infrastructure.Data.Domain;

using WebDogApp2026.Infastructure.Data;


using WebDogApp.Core.Contracts;

namespace WebDogApp.Core.Services
{
    public class DogService : IDogService
    {
      private  readonly ApplicationDbContext _context;

        public DogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool Create(string name, int age , int breedId, string picture, string description)
        {
            Dog item = new Dog
            {

                Name = name,
                Age = age,
                Breed = _context.Breeds.Find(breedId),
                Picture = picture,
                Description = description
            };

            _context.Dogs.Add(item);
            return _context.SaveChanges() != 0;
        }


        public Dog GetDogById(int dogId) 
        {
          return _context.Dogs.Find(dogId);
        
        
        }


        public List<Dog> GetDogs()
        {

            List<Dog> dogs = _context.Dogs.ToList();
            return dogs;
        }


        public List<Dog> GetDogs(string searchStringBreed,  string searchStringName, string searchStringAge) 
        {
            List<Dog> dogs = _context.Dogs.ToList();

            if(!String.IsNullOrEmpty(searchStringBreed) && !String.IsNullOrEmpty(searchStringName) && !String.IsNullOrEmpty(searchStringAge))
            {
                dogs =dogs.Where(d =>d.Breed.Name.Contains(searchStringBreed) && d.Name.Contains(searchStringName) && d.Age==int.Parse(searchStringAge)).ToList();

            }
            else if (!String.IsNullOrEmpty(searchStringBreed))
            {
                dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed)).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringName))
            {
                dogs = dogs.Where(d => d.Name.Contains(searchStringName)).ToList();
            }
            else if (!String.IsNullOrEmpty(searchStringAge))
            {
                dogs = dogs.Where(d=>d.Age>=int.Parse(searchStringAge)).ToList();
            }
            return dogs;
        }


        public bool RemoveById(int dogId)
        {
            var dog = GetDogById(dogId);
            if(dog == default(Dog) )
            {
             return false;
            
            }
        
            _context.Remove(dog);
            return _context.SaveChanges() != 0;
        }

        public bool UpdateDog(int dogId, string name, int age, int breedId, string picture, string description)
        {
            var dog = GetDogById(dogId);
            if(dog == default(Dog) ) 
            {
             return false;
            }
            dog.Name = name;
            dog.Age = age;
            dog.Breed = _context.Breeds.Find(breedId);
            dog.Picture = picture;
            dog.Description = description;
            _context.Update(dog);
            return _context.SaveChanges() != 0;
        }
    }
}
