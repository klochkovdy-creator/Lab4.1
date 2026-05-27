using System;

namespace ComputerConfigurator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Computer Configurator ===\n");

            IComputerFactory officeFactory = new OfficeComputerFactory();
            Computer officePC = officeFactory.CreateComputer();
            Console.WriteLine("Office PC:");
            officePC.Display();

            IComputerFactory gamingFactory = new GamingComputerFactory();
            Computer gamingPC = gamingFactory.CreateComputer();
            Console.WriteLine("Gaming PC:");
            gamingPC.Display();

            IComputerFactory homeFactory = new HomeComputerFactory();
            Computer homePC = homeFactory.CreateComputer();
            Console.WriteLine("Home PC:");
            homePC.Display();

            Computer customPC = new ComputerBuilder()
                .WithCPU("AMD Threadripper")
                .WithRAM(64)
                .WithGPU("NVIDIA RTX 4090")
                .WithComponent("SSD 2TB")
                .WithComponent("10GbE NIC")
                .Build();
            Console.WriteLine("Custom PC:");
            customPC.Display();

            Console.WriteLine("\n--- Singleton (PrototypeRegistry) ---");

            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;
            Console.WriteLine($"registry1 == registry2 : {ReferenceEquals(registry1, registry2)}");

            Console.WriteLine("\n--- Prototype: cloning ---");

            Computer gamingPrototype = registry1.GetPrototype("Gaming");
            Console.WriteLine("Original prototype (Gaming):");
            gamingPrototype.Display();

            Computer shallowClone = gamingPrototype.ShallowCopy();
            shallowClone.AdditionalComponents.Add("Extra fan");
            Console.WriteLine("\nOriginal after modifying shallow copy:");
            gamingPrototype.Display();
            Console.WriteLine("Shallow copy (modified):");
            shallowClone.Display();

            Computer deepClone = gamingPrototype.DeepCopy();
            deepClone.AdditionalComponents.Add("RGB lighting");
            Console.WriteLine("\nOriginal after modifying deep copy:");
            gamingPrototype.Display();
            Console.WriteLine("Deep copy (modified):");
            deepClone.Display();

            Console.WriteLine("\n--- Checking registry prototype immutability ---");
            Computer gamingAgain = registry1.GetPrototype("Gaming");
            Console.WriteLine("Gaming prototype from registry again:");
            gamingAgain.Display();

            Console.WriteLine("\n--- Prototype 'Basic' from registry ---");
            Computer basicPC = registry1.GetPrototype("Basic");
            basicPC.Display();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
