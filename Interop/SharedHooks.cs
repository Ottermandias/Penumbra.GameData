using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using Luna;
using Luna.Generators;
using Penumbra.GameData.Structs;

namespace Penumbra.GameData.Interop;

public static class SharedHookUtility
{
    public const int PenumbraPriority = 1000;
}

[SharedHook("SetupVisorHook")]
public unsafe delegate byte SetupVisorDelegate(Human* human, PrimaryId modelId, byte on);

[SharedHook("SetupVieraEarsHook")]
public unsafe delegate void SetupVieraEarsDelegate(DrawDataContainer* drawData, byte on);

[SharedHook("UpdateDrawDataHook")]
public unsafe delegate bool UpdateDrawDataDelegate(Human* human, byte* data, byte skipEquipment);

public static unsafe class SetupVisor
{
    extension(SetupVisorHook)
    {
        public static SetupVisorHook Create(LunaLogger log, IGameInteropProvider interop, IDalamudPluginInterface pluginInterface)
            => new(log, interop, pluginInterface, new Version(1, 0, 0, 0), "SharedHook.SetupVisor",
                new HookResolveData("SetupVisor", (nint)Human.MemberFunctionPointers.SetupVisor));
    }
}

public static unsafe class SetupVieraEars
{
    extension(SetupVieraEarsHook)
    {
        public static SetupVieraEarsHook Create(LunaLogger log, IGameInteropProvider interop, IDalamudPluginInterface pluginInterface)
            => new(log, interop, pluginInterface, new Version(1, 0, 0, 0), "SharedHook.SetupVieraEars",
                new HookResolveData("SetupVieraEars", Sigs.SetupVieraEars));
    }
}

public static unsafe class UpdateDrawData
{
    extension(UpdateDrawDataHook)
    {
        public static UpdateDrawDataHook Create(LunaLogger log, IGameInteropProvider interop, IDalamudPluginInterface pluginInterface)
            => new(log, interop, pluginInterface, new Version(1, 0, 0, 0), "SharedHook.UpdateDrawData",
                new HookResolveData("UpdateDrawData", (nint)Human.MemberFunctionPointers.UpdateDrawData));
    }
}
