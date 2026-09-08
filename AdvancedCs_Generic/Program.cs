// See https://aka.ms/new-console-template for more information


#region Q1: What is a Generic Class and Why use generics?

// Generic class is a class that uses a type parameter <T>
// Instead of specifying a concrete data type

class Container<T>
{
    public T Item { get; set; }
}

Container<int> intContainer = new Container<int>();
Container<string> stringContainer = new Container<string>();

/* Why use Generics?
 *      type safety
 *      code reusability
 *      avoid unnecessary casting
 *      reduce boxing and unboxing
 *      write flexible and reusable code
 */

#endregion


#region Q2: Write a Generic class Container<T> With Add and Get method

class GenericContainer<T>
{
    private T _item;

    public void add(T value)
    {
        _item = value;
    }

    public T get()
    {
        return _item;
    }
}

// usage
var container = new GenericContainer<int>();

container.add(10);

Console.WriteLine(container.get());

#endregion


#region Q3: What are Multiple Type Parameters? Write Pair<TKey, TValue>

// Multiple type parameters means that a generic class
// can have more than one type parameter

class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// usage
var pair = new Pair<int, string>(1, "Mahmoud");

Console.WriteLine(pair.Key);
Console.WriteLine(pair.Value);

#endregion


#region Q4: What is a Generic Method? Write Swap<T> method

// Generic method is a method that uses a type parameter <T>
// The method can work with different data types

static void Swap<T>(ref T first, ref T second)
{
    T temp = first;
    first = second;
    second = temp;
}

// usage
int x = 10;
int y = 20;

Swap(ref x, ref y);

Console.WriteLine(x);
Console.WriteLine(y);

#endregion


#region Q5: Write a Generic Method FindMax<T>

// FindMax<T> is a generic method that returns
// the maximum value between two values

static T FindMax<T>(T first, T second)
    where T : IComparable<T>
{
    if (first.CompareTo(second) > 0)
        return first;

    return second;
}

// usage
int max = FindMax(10, 20);

Console.WriteLine(max);

#endregion


#region Q6: What is a Generic Interface? Write IRepository<T>

// Generic interface is an interface that uses a type parameter <T>

interface IRepository<T>
{
    void Add(T entity);
    T GetById(int id);
    void Delete(T entity);
}

class UserRepository : IRepository<User>
{
    public void Add(User entity)
    {
        Console.WriteLine("User Added");
    }

    public User GetById(int id)
    {
        return new User();
    }

    public void Delete(User entity)
    {
        Console.WriteLine("User Deleted");
    }
}

class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

#endregion


#region Q7: What is the struct constraint?

// struct constraint means that T must be a value type

class StructContainer<T>
    where T : struct
{
    public T Item { get; set; }
}

// usage
var intContainer2 = new StructContainer<int>();

/*
 * Valid:
 *      int
 *      double
 *      bool
 *      DateTime
 *
 * Invalid:
 *      string
 *      User
 */

#endregion


#region Q8: What is the class constraint?

// class constraint means that T must be a reference type

class ClassContainer<T>
    where T : class
{
    public T Item { get; set; }
}

// usage
var userContainer = new ClassContainer<User>();

/*
 * Valid:
 *      User
 *      string
 *      any class
 *
 * Invalid:
 *      int
 *      double
 *      bool
 */

#endregion


#region Q9: What is the new() constraint?

// new() constraint means that T must have
// a public parameterless constructor

class Factory<T>
    where T : new()
{
    public T Create()
    {
        return new T();
    }
}

class Product
{
    public Product()
    {
    }
}

// usage
var factory = new Factory<Product>();

Product product = factory.Create();

#endregion


#region Q10: What is the Interface Constraint?

// Interface constraint means that T must implement
// a specific interface

interface IEntity
{
    int Id { get; set; }
}

class EntityRepository<T>
    where T : IEntity
{
    public int GetId(T entity)
    {
        return entity.Id;
    }
}

class Student : IEntity
{
    public int Id { get; set; }
}

// usage
var repository = new EntityRepository<Student>();

var student = new Student
{
    Id = 10
};

Console.WriteLine(repository.GetId(student));

#endregion


#region Q11: What is the Base Class Constraint?

// Base class constraint means that T must inherit
// from a specific base class

class Animal
{
    public string Name { get; set; }
}

class Dog : Animal
{
}

class AnimalRepository<T>
    where T : Animal
{
    public string GetName(T animal)
    {
        return animal.Name;
    }
}

// usage
var animalRepository = new AnimalRepository<Dog>();

var dog = new Dog
{
    Name = "Max"
};

Console.WriteLine(animalRepository.GetName(dog));

#endregion


#region Q12: How do you apply Multiple Constraints?

// We can apply multiple constraints using
// the where keyword

class MultiConstraint<T>
    where T : class, IEntity, new()
{
    public T Create()
    {
        return new T();
    }
}

// T must:
//      1. Be a reference type
//      2. Implement IEntity
//      3. Have a public parameterless constructor

class Employee : IEntity
{
    public int Id { get; set; }

    public Employee()
    {
    }
}

// usage
var employeeFactory = new MultiConstraint<Employee>();

Employee employee = employeeFactory.Create();

#endregion


#region Q13: What does the default keyword do in Generics?

// default returns the default value of the type T

static T GetDefault<T>()
{
    return default;
}

// Examples:
//
// default(int)    -> 0
// default(double) -> 0
// default(bool)   -> false
// default(string) -> null
// default(User)   -> null

// usage
int defaultInt = GetDefault<int>();
string defaultString = GetDefault<string>();

Console.WriteLine(defaultInt);
Console.WriteLine(defaultString);

#endregion


#region Q14: Write a SafeList<T>

// SafeList<T> returns default value
// when the index is invalid

class SafeList<T>
{
    private List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= _items.Count)
            return default;

        return _items[index];
    }
}

// usage
var safeList = new SafeList<int>();

safeList.Add(10);
safeList.Add(20);

Console.WriteLine(safeList.Get(0));  // 10
Console.WriteLine(safeList.Get(10)); // 0

#endregion


#region Q15: What is Covariance? Explain out keyword

// Covariance allows us to assign a more specific type to a more general type
// Example:
//      Dog -> Animal
//
// IEnumerable<Dog> can be assigned to IEnumerable<Animal>

// out keyword is used for covariance

interface IProducer<out T>
{
    T Get();
}

class DogProducer : IProducer<Dog>
{
    public Dog Get()
    {
        return new Dog();
    }
}

// usage
IProducer<Dog> dogProducer = new DogProducer();

IProducer<Animal> animalProducer = dogProducer;

#endregion


#region Q16: What is Contravariance? Explain in keyword

// Contravariance allows us to assign
// a more general type to a more specific type
//
// in keyword is used for contravariance

interface IConsumer<in T>
{
    void Consume(T item);
}

class AnimalConsumer : IConsumer<Animal>
{
    public void Consume(Animal item)
    {
        Console.WriteLine(item.Name);
    }
}

// usage
IConsumer<Animal> animalConsumer = new AnimalConsumer();

IConsumer<Dog> dogConsumer = animalConsumer;

#endregion


#region Q17: Difference between Covariance and Contravariance

/*
 * Covariance:
 *
 *      keyword: out
 *      direction: Specific -> General
 *      used for: Output
 *
 * Example:
 *      IEnumerable<Dog>
 *              ↓
 *      IEnumerable<Animal>
 *
 *
 * Contravariance:
 *
 *      keyword: in
 *      direction: General -> Specific
 *      used for: Input
 *
 * Example:
 *      IConsumer<Animal>
 *              ↓
 *      IConsumer<Dog>
 */

// Easy way to remember:
//
//      out -> T goes OUT
//      in  -> T goes IN

#endregion


#region Q18: How do Static Members Work in Generic Types?

// Each constructed generic type has
// its own copy of static members

class Counter<T>
{
    public static int Count;

    public Counter()
    {
        Count++;
    }
}

// usage

new Counter<int>();
new Counter<int>();

new Counter<string>();

Console.WriteLine(Counter<int>.Count);    // 2
Console.WriteLine(Counter<string>.Count); // 1

#endregion


#region Q19: How can you inherit from a Generic Class?

// A normal class can inherit from a generic class
// by specifying the type

class Repository<T>
{
    public void Add(T entity)
    {
        Console.WriteLine("Entity Added");
    }
}

class UserRepository2 : Repository<User>
{
}

// usage
var userRepository2 = new UserRepository2();

userRepository2.Add(new User());

// The derived class can also be generic

class SpecialRepository<T> : Repository<T>
{
}

#endregion


#region Q20: Complete Exercise - Generic Cache<TKey, TValue>

// Generic Cache that supports:
//
//      Add
//      Get
//      Remove
//      Contains
//      Expiration

class Cache<TKey, TValue>
{
    private class CacheItem
    {
        public TValue Value { get; set; }
        public DateTime Expiration { get; set; }
    }

    private Dictionary<TKey, CacheItem> _items = new();

    public void Add(
        TKey key,
        TValue value,
        TimeSpan expiration)
    {
        _items[key] = new CacheItem
        {
            Value = value,
            Expiration = DateTime.UtcNow.Add(expiration)
        };
    }

    public TValue Get(TKey key)
    {
        if (!_items.TryGetValue(key, out var item))
            return default;

        if (DateTime.UtcNow >= item.Expiration)
        {
            _items.Remove(key);
            return default;
        }

        return item.Value;
    }

    public bool Remove(TKey key)
    {
        return _items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!_items.TryGetValue(key, out var item))
            return false;

        if (DateTime.UtcNow >= item.Expiration)
        {
            _items.Remove(key);
            return false;
        }

        return true;
    }
}

// usage

var cache = new Cache<string, string>();

cache.Add(
    "username",
    "Mahmoud",
    TimeSpan.FromMinutes(5)
);

Console.WriteLine(cache.Get("username"));

Console.WriteLine(cache.Contains("username"));

cache.Remove("username");

Console.WriteLine(cache.Contains("username"));

#endregion