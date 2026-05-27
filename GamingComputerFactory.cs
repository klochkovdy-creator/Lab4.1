namespace ComputerConfigurator
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i7")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4070")
                .WithComponent("SSD 1TB")
                .WithComponent("Water Cooling")
                .Build();
        }
    }
}
