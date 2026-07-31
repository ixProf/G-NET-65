
#region Q1: Encapsulation Problems
/*
 * a) Problems with public field design:
        1. No validation control: Since fields are public, any code can assign invalid values directly
        2. No encapsulation of internal representation: If you need to change how data is stored internally, every piece of code using the class breaks.
        3. No control over read/write access: You can't make a field read-only from outside while still writable internally
        4. No place to add side effects: You can't log changes, raise events, or trigger recalculation when a value changes.

  * b) And we fix it by Making all fields `private`, and expose `public` properties with `get`/`set` accessors.
            Inside the `set` accessor, validate input before assigning to the backing field.

  * c) public fields are bad practice in OOP because:
        - Allow any external code to put the object into an invalid/inconsistent state.
        - Remove the ability to change internal implementation without breaking external code (violates abstraction).
        - Prevent adding validation, logging, or computed logic later without changing the public interface (breaking change).
        - Make debugging harder — since state can be changed from anywhere, it's hard to trace *where* and *why* a value changed.
 */

#endregion
#region Q2: Fields vs Properties
/*
 * A field is a raw variable declared directly inside a class that stores data.
 * A property is a member that exposes a field (or computed value) through `get`/`set` accessors, acting like a method pair but used with field-like syntax.

   a property can absolutely contain logic: validation in the setter, transformation in the getter, or even no backing field at all.


   */
   // Example — read-only computed property:
   public class Rectangle
   {
       public double Width { get; set; }
       public double Height { get; set; }

       public double Area => Width * Height;
   }
#endregion
#region Q3: Indexers
/*
 * a) `this[int index]` is called an indexer. It allows instances of a class to be accessed using array-like syntax (`obj[i]`),
        typically used when a class wraps an internal collection and you want to expose element access without exposing the collection itself.

 * b) If `register` internally holds a fixed-size array (say, size 10, valid indices 0–9) and someone writes `register[10] = "Ali";`,
        this will throw an `IndexOutOfRangeException`
   To make it safer:

   public string this[int index]
   {
       get => (index >= 0 && index < data.Length) ? data[index] : null;
       set
       {
           if (index >= 0 && index < data.Length)
               data[index] = value;
           // else silently ignore, or throw a clear custom exception
       }
   }


 * c) Yes, a class can have multiple indexers, as long as their parameter signatures differ (overloading rules apply).
        This is useful when you want to access data by different key types — e.g., a `Dictionary`-like class that supports both:

   public string this[int index] { get; set; }
   public string this[string key] { get; set; }
 *
 */
#endregion
#region Q4: Static Members
/*
 * a) `static` on `TotalOrders` means the field belongs to the class itself, not to any individual instance.
        There is only one copy of `TotalOrders` shared across all `Order` objects — every instance reads/writes the same value.
        `Item`, without `static`, is an instance field — each `Order` object gets its own separate copy of `Item`.

 * b) a static method cannot directly access an instance field like `Item`. Static methods belong to the class, not to any specific object, so there's no `this` instance to resolve `Item` against.
        To access `Item` from a static method, you'd need to pass in a specific `Order` instance as a parameter.
 */
#endregion
