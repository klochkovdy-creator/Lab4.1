using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace ComputerConfigurator
{
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(
                () => new PrototypeRegistry(),
                LazyThreadSafetyMode.ExecutionAndPublication);

        public static PrototypeRegistry Instance => _instance.Value;

        private readonly ConcurrentDictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            _prototypes = new ConcurrentDictionary<string, Computer>();

            _prototypes["Office"] = new OfficeComputerFactory().CreateComputer();
            _prototypes["Gaming"] = new GamingComputerFactory().CreateComputer();
            _prototypes["Home"] = new HomeComputerFactory().CreateComputer();
            _prototypes["Basic"] = new ComputerBuilder()
                .WithCPU("Intel Celeron")
                .WithRAM(4)
                .WithGPU("Integrated")
                .Build();
        }

        public Computer GetPrototype(string key)
        {
            if (_prototypes.TryGetValue(key, out Computer prototype))
            {
                return prototype.DeepCopy();
            }

            throw new KeyNotFoundException($"Prototype '{key}' not found.");
        }

        public void RegisterPrototype(string key, Computer prototype)
        {
            _prototypes[key] = prototype.DeepCopy();
        }
    }
}
