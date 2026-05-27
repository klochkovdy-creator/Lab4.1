using System;
using System.Collections.Generic;

namespace ComputerConfigurator
{
    public class Computer
    {
        public string CPU { get; set; }
        public int RAM { get; set; }
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; }

        public Computer()
        {
            AdditionalComponents = new List<string>();
        }

        public Computer(Computer other)
        {
            CPU = other.CPU;
            RAM = other.RAM;
            GPU = other.GPU;
            AdditionalComponents = new List<string>(other.AdditionalComponents);
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            return new Computer(this);
        }

        public void Display()
        {
            Console.WriteLine($"CPU: {CPU}");
            Console.WriteLine($"RAM: {RAM} GB");
            Console.WriteLine($"GPU: {GPU}");
            Console.WriteLine("Additional components: " +
                (AdditionalComponents.Count > 0
                    ? string.Join(", ", AdditionalComponents)
                    : "none"));
            Console.WriteLine("------------------------------");
        }
    }
}
