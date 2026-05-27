namespace ComputerConfigurator
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 5")
                .WithRAM(16)
                .WithGPU("AMD Radeon RX 6600")
                .WithComponent("SSD 512GB")
                .Build();
        }
    }
}
