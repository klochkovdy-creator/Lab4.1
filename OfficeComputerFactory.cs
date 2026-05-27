namespace ComputerConfigurator
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i3")
                .WithRAM(8)
                .WithGPU("Integrated")
                .WithComponent("SSD 256GB")
                .Build();
        }
    }
}
