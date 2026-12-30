using p3rpc.commonmodutils;
using p3rpc.femc.Configuration;
using Reloaded.Hooks.ReloadedII.Interfaces;
// using Reloaded.Hooks.Definitions;
using Reloaded.Memory;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using riri.bpmodloader.Interfaces;
using riri.eventframework.Interfaces;
using SharedScans.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Interfaces;

namespace p3rpc.femc
{
    public class FemcContext : UnrealToolkitContext
    {
        public new Config _config { get; set; } // hide original config
        public readonly ConfigColor ColorBlack = new ConfigColor(0x0, 0x0, 0x0, 0xff);
        public readonly ConfigColor ColorWhite = new ConfigColor(0xff, 0xff, 0xff, 0xff);
        public bool bIsAigis { get; init; }
        public bool bIsSteam { get; set; }
        public IEventFramework _eventFramework;
        public IBPModLoader _bpModLoader;

        public FemcContext(long baseAddress, IConfigurable config, ILogger logger, IStartupScanner startupScanner, 
            IReloadedHooks hooks, string modLocation, Utils utils, Memory memory, ISharedScans sharedScans, 
            bool _bIsAigis, IUnrealMemory toolkitMemory, IUnrealClasses toolkitClasses, IUnrealObjects toolkitObjects,
            IUnrealStrings toolkitStrings, IUnrealFactory toolkitFactory, IUnrealState toolkitState, 
            IUnrealSpawning toolkitSpawning, IEventFramework eventFramework, IBPModLoader bpModLoader)
            : base (baseAddress, config, logger, startupScanner, hooks, modLocation, utils, memory, sharedScans, 
                toolkitStrings, toolkitObjects, toolkitMemory, toolkitClasses, toolkitFactory, toolkitState, toolkitSpawning) 
        {
            _config = (Config)config;
            bIsAigis = _bIsAigis;
            bIsSteam = true;
            _toolkitMemory = toolkitMemory;
            _toolkitClasses = toolkitClasses;
            _toolkitObjects = toolkitObjects;
            _eventFramework = eventFramework;
            _bpModLoader = bpModLoader;
        }

        public override void OnConfigUpdated(IConfigurable newConfig) => _config = (Config)newConfig;
    }
}
