using p5r.enhance.cbt.reloaded.Configuration;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory.Interfaces;
using static p5r.enhance.cbt.reloaded.GameFunctions_Structs;
using static p5r.enhance.cbt.reloaded.Utils;

namespace p5r.enhance.cbt.reloaded;

// Recolors the combat model outlines and the COMMAND menu UI models
internal static unsafe class TurnUIColors
{
    // Menu object
    private const int ActingUnit = 0x7D0;   // StructD*
    private const int MenuFront = 0x17B8;
    private const int MenuBack = 0x17C8;
    private const int GunBack = 0x17F0;

    // Model
    private const int ModelMaterials = 0x40;

    // Material list
    private const int MaterialCount = 0x08;
    private const int MaterialPointers = 0x10;

    // Material
    private const int Diffuse = 0x10;       // float[4]
    private const int MaterialFlags = 0x54;
    private const int MaterialName = 0xA0;  // char*

    [Function(CallingConventions.Microsoft)]
    private delegate void RecolorDelegate(nint menu);

    public unsafe delegate int UnitTurnStart_Delegate(StructD* a1, nint a2, nint a3, nint a4);
    static private IHook<UnitTurnStart_Delegate> _hookUnitTurnStart;

    public unsafe delegate void CombineColorBytes_Delegate(nint a1, SoundBank_Struct* a2, nint a3);
    static private IHook<CombineColorBytes_Delegate> _hookCombineColorBytes;

    private static readonly List<IAsmHook> _asmHooks = new();
    private static readonly RecolorDelegate _recolor = Recolor;
    private static IReverseWrapper<RecolorDelegate>? _reverseWrapper;

    private static Config _configuration;
    private static GameFunctions _gameFunctions;

    private static nint PlayerOutlineColorAddr = 0;


    internal static void Install(IReloadedHooks hooks, Config configuration, GameFunctions gameFunctions)
    {
        _configuration = configuration;
        _gameFunctions = gameFunctions;

        // v1.0.0 = 0x140ab0801
        // v1.0.4 = 0x140a8b6bf
        SigScan("C7 85 ?? ?? ?? ?? FF 00 00 FF 48 83 C2 18 4C 89 6C 24 ??", "red_combat_model_color_Sig", address =>
        {
            PlayerOutlineColorAddr = address;
        });

        // v1.0.0 = 0x140759dc0
        SigScan("4C 8B DC 4D 89 43 ?? 49 89 53 ?? 55 41 55", "unit_turn_start_Sig", address =>
        {
            if (_configuration._030_enableCustomColors)
                _hookUnitTurnStart = hooks.CreateHook<UnitTurnStart_Delegate>(UnitTurnStart, address).Activate();
        });

        // v1.0.0 = 0x14094be02
        SigScan("E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 8B C8 48 8D 54 24 ?? E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B C8 48 8D 54 24 ?? E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B C8 B2 01 E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B CE", "combine_color_struct_Sig", address =>
        {
            if (_configuration._030_enableCustomColors)
            {
                var funcAddress = GetGlobalAddress(address + 1);
                _hookCombineColorBytes = hooks.CreateHook<CombineColorBytes_Delegate>(CombineColorBytes, (long)funcAddress).Activate();
            }
        });

        if (_configuration._030_enableCustomColors && _configuration._041_enableTurnUIColors)
        {
            string callRecolor = hooks.Utilities.GetAbsoluteCallMnemonics(_recolor, out _reverseWrapper);

            // open command menu, function at 0x140a8a640
            // v1.0.4 = 0x140a8bba4
            SigScan("44 89 A7 98 14 00 00 44 89 A7 C8 14 00 00", "OpenCommandMenu_AfterColors_Sig", address =>
                Add(hooks, RecolorAsm("rdi", callRecolor), address));

            // open gun view, function at 0x140a723a0
            // v1.0.4 = 0x140a7321c
            SigScan("44 89 B6 94 14 00 00 48 8D 0D ?? ?? ?? ?? 44 89 B6 84 1A 00 00", "OpenGunMenu_AfterColors_Sig", address =>
                Add(hooks, RecolorAsm("rsi", callRecolor), address));
        }
    }

    private static void Add(IReloadedHooks hooks, string[] asm, nint address)
    {
        _asmHooks.Add(hooks.CreateAsmHook(asm, address, AsmHookBehaviour.ExecuteFirst, 7).Activate());
    }

    internal static string[] RecolorAsm(string menuReg, string callRecolor) => new[]
    {
        "use64",
        $"mov rcx, {menuReg}",
        "sub rsp, 0x20",
        callRecolor,
        "add rsp, 0x20",
    };

    // 0xRRGGBBAA
    private static uint GetCharacterColor(uint unitID)
    {
        uint targetColor = 0xFF0000FF;
        switch (unitID)
        {
            case 1:
                targetColor = (uint)CombineBytes(_configuration._031_JokerColor_R, _configuration._031_JokerColor_G, _configuration._031_JokerColor_B);
                break;
            case 2:
                targetColor = (uint)CombineBytes(_configuration._032_SkullColor_R, _configuration._032_SkullColor_G, _configuration._032_SkullColor_B);
                break;
            case 3:
                targetColor = (uint)CombineBytes(_configuration._033_MonaColor_R, _configuration._033_MonaColor_G, _configuration._033_MonaColor_B);
                break;
            case 4:
                targetColor = (uint)CombineBytes(_configuration._034_PantherColor_R, _configuration._034_PantherColor_G, _configuration._034_PantherColor_B);
                break;
            case 5:
                targetColor = (uint)CombineBytes(_configuration._035_FoxColor_R, _configuration._035_FoxColor_G, _configuration._035_FoxColor_B);
                break;
            case 6:
                targetColor = (uint)CombineBytes(_configuration._036_QueenColor_R, _configuration._036_QueenColor_G, _configuration._036_QueenColor_B);
                break;
            case 7:
                targetColor = (uint)CombineBytes(_configuration._037_NoirColor_R, _configuration._037_NoirColor_G, _configuration._037_NoirColor_B);
                break;
            case 8:
                targetColor = (uint)CombineBytes(_configuration._031_JokerColor_R, _configuration._031_JokerColor_G, _configuration._031_JokerColor_B);
                break;
            case 9:
                if (_gameFunctions.BIT_CHK(0x40000110)) targetColor = (uint)CombineBytes(_configuration._039_CrowDarkColor_R, _configuration._039_CrowDarkColor_G, _configuration._039_CrowDarkColor_B);
                else targetColor = (uint)CombineBytes(_configuration._038_CrowPrinceColor_R, _configuration._038_CrowPrinceColor_G, _configuration._038_CrowPrinceColor_B);
                break;
            case 10:
                targetColor = (uint)CombineBytes(_configuration._040_VioletColor_R, _configuration._040_VioletColor_G, _configuration._040_VioletColor_B);
                break;

            default:
                targetColor = 0xFF0000FF;
                break;
        }

        return targetColor;
    }

    public static unsafe int UnitTurnStart(StructD* a1, nint a2, nint a3, nint a4)
    {
        LogDebugFunc("UnitTurnStart called");
        
        if (a1 == null || a1->nextPTR == null || a1->nextPTR->datUnitPtr == null) return _hookUnitTurnStart.OriginalFunction(a1, a2, a3, a4);

        if (a1->nextPTR->datUnitPtr->unitType == 1)
        {
            uint targetColor = GetCharacterColor(a1->nextPTR->datUnitPtr->unitID);

            var memory = Memory.Instance;
            memory.SafeWrite((nuint)PlayerOutlineColorAddr + 6, GetBytesBigEndian(targetColor));
        }

        return _hookUnitTurnStart.OriginalFunction(a1, a2, a3, a4);
    }

    public static unsafe void CombineColorBytes(nint a1, SoundBank_Struct* a2, nint a3)
    {
        a2->Field000 = (int)ByteswapUlong((uint)CombineBytes(_configuration._031_JokerColor_R, _configuration._031_JokerColor_G, _configuration._031_JokerColor_B));

        _hookCombineColorBytes.OriginalFunction(a1, a2, a3);
    }

    private static void Recolor(nint menu)
    {
        var unit = *(StructD**)(menu + ActingUnit);
        if (unit == null || unit->nextPTR == null || unit->nextPTR->datUnitPtr == null) return;

        datUnit* datUnit = unit->nextPTR->datUnitPtr;
        if (datUnit->unitType != 1) return;

        uint color = GetCharacterColor(datUnit->unitID);
        LogDebug($"Turn UI color for unit {datUnit->unitID} is 0x{color:X8}");

        // The game makes the color red again every turn, or black if the command can't be used.
        RecolorModel(*(nint*)(menu + MenuFront), color, onlyRed: true);
        RecolorModel(*(nint*)(menu + MenuBack), color, onlyRed: false);
        RecolorModel(*(nint*)(menu + GunBack), color, onlyRed: false);
    }

    private static void RecolorModel(nint model, uint color, bool onlyRed)
    {
        nint list = model != 0 ? *(nint*)(model + ModelMaterials) : 0;
        if (list == 0) return; // not loaded yet

        int count = *(int*)(list + MaterialCount);
        nint* materials = *(nint**)(list + MaterialPointers);
        if (materials == null) return;

        for (int i = 0; i < count; i++)
        {
            nint material = materials[i];
            if (material == 0 || !IsRedMaterial(*(byte**)(material + MaterialName))) continue;

            float* diffuse = (float*)(material + Diffuse);
            if (onlyRed && !(diffuse[0] == 1 && diffuse[1] == 0 && diffuse[2] == 0 && diffuse[3] == 1)) continue;

            // same as the game's own setter (v1.0.4 = 0x1401d5d30) for an opaque color
            diffuse[0] = (color >> 24) / 255f;
            diffuse[1] = (color >> 16 & 0xFF) / 255f;
            diffuse[2] = (color >> 8 & 0xFF) / 255f;
            diffuse[3] = 1;
            *(uint*)(material + MaterialFlags) |= 2;
        }
    }

    private static bool IsRedMaterial(byte* name)
    {
        if (name == null) return false;

        var text = System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpanFromNullTerminated(name);
        return text.SequenceEqual("red"u8) || text.SequenceEqual("red_trnsprncy_vrtx"u8);
    }

    static uint ByteswapUlong(uint value)
    {
        return ((value & 0x000000FF) << 24) |
               ((value & 0x0000FF00) << 8) |
               ((value & 0x00FF0000) >> 8) |
               ((value & 0xFF000000) >> 24);
    }

    public static byte[] GetBytesBigEndian(uint value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        Array.Reverse(bytes);
        return bytes;
    }

    static int CombineBytes(byte R, byte G, byte B)
    {
        return (R << 24) | (G << 16) | (B << 8) | 255;
    }
}
