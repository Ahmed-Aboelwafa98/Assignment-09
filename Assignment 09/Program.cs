namespace Assignment_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Object Copying
            //a) What happens when you assign one object variable to another object variable?
            //the reference will copy the value and save in heap both variables will point to the same object in memoryboth variables will point to the same object in memory
            //b) Does assigning one object to another create a new object? Explain.
            //No, it does not create a new object. It simply copies the reference of the existing object to the new variable. Both variables will refer to the same object in memory.
            //c) What is the difference between shallow copy and deep copy?
            //A shallow copy creates a new object but does not create copies of the objects that are referenced by the original object. Instead, it copies the references to those objects.
            #endregion
            #region Question02 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?
            //A shallow copy creates a new object but does not create copies of the objects that are referenced by the original object. Instead, it copies the references to those objects.
            //b) What is a Deep Copy?
            //A deep copy creates a new object and also creates copies of all the objects that are referenced by the original object. This means that the new object is completely independent of the original object and any changes made to one object will not affect the other.
            //c) What happens to reference-type members when a Shallow Copy is created?
            //When a shallow copy is created, the reference-type members of the original object are not copied. Instead, the references to those members are copied to the new object. This means that both the original and the new object will refer to the same instances of the reference-type members. Any changes made to those members through one object will be reflected in the other object as well.
            //d) What happens to reference-type members when a Deep Copy is created?
            //When a deep copy is created, the reference-type members of the original object are also copied to the new object. This means that the new object will have its own copies of the reference-type members, and any changes made to those members through one object will not affect the other object.
            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //One situation where deep copy would be safer than shallow copy is when you have an object that contains mutable reference-type members, and you want to create a new object that is completely independent of the original object. In this case, using a deep copy ensures that any changes made to the reference-type members of the new object will not affect the original object, and vice versa. This can help prevent unintended side effects and make your code more robust.

            #endregion
        }
    }
}
