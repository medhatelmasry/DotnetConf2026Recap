using Oqtane.Models;
using Oqtane.Modules;

namespace BKit.Weather
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Weather",
            Description = "Weather",
            Version = "1.0.0",
			ServerManagerType = "BKit.Manager.ServerManager, BKit.Server.Oqtane",
			Dependencies = "BKit.Shared.Oqtane",
            PackageName = "BKit" 
        };
    }
}
