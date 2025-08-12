namespace day_3_absractintr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal dog = new Dog();
            dog.speak();
        }
        abstract class Animal {
            public abstract void speak();
        }
        class Dog : Animal
        {
            public override void speak()
            {
                Console.WriteLine("Woolf");
            }
        }
    }
}
