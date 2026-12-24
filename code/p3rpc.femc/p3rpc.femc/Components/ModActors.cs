using p3rpc.commonmodutils;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionParam;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace p3rpc.femc.Components;

public unsafe class CasualBag : ModuleAsmInlineColorEdit<FemcContext>
{
    private IUObject? ModActor;
    
    public CasualBag(FemcContext context, Dictionary<string, ModuleBase<FemcContext>> modules) 
        : base(context, modules)
    {
        _context._utils.Log("Femc Casual Bag C# Start", LogLevel.Information);
        
        _context._bpModLoader.AddModActorListener("FemcCasualBag", NewModActor =>
        {
            ModActor = _context._toolkitFactory.CreateUObject(NewModActor);
            _context._utils.Log("Femc Purse Modactor Gottenn nya", LogLevel.Information);
        });
        
        _context._toolkitObjects.OnObjectLoadedByClass<UObjectBase>("AAtlEvtLevelSequenceActor", SequenceActor =>
        {
            var sequenceActorPtr = (nint)SequenceActor.Self;
            ModActor?.ProcessEvent("AtlusEventGrabNya", [
                new ObjectParam(new(&sequenceActorPtr))], out _);
        });   
    }
    public override void Register() { }
}