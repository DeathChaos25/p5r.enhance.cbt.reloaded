using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using static p5r.enhance.cbt.reloaded.Utils;

namespace p5r.enhance.cbt.reloaded;

internal static unsafe class JokerDeathFix
{
    // Package
    private const int AllyUnits = 0x110;    // first node of the ally list
    private const int BattleResult = 0x8B8; // 2 = game over
    private const int CurrentOrder = 0x80;  // Order*
    private const int RoundCounter = 0x2B4;
    private const int Flags26C = 0x26C;

    // Order
    private const int UnitOrder = 0x10;     // first node of the turn queue

    // ally list and turn queue, next at +0x00, Participate* at +0x28
    private const int NodeParticipate = 0x28;

    private const int VtblAreBattleUnitsDead = 0x70;

    // datUnit
    private const int DatUnitSize = 0x2A0;
    private const int DatUnitHP = 0x0C;
    private const int DatUnitAilments = 0x14;
    private const uint AilmentDead = 1u << 19;

    private static readonly List<IAsmHook> _asmHooks = new(); // keeps them from being collected
    private static readonly List<Action> _needsJoker = new();
    private static nint _joker;

    internal static void Install(IReloadedHooks hooks)
    {
        // PhaseFightTick, "jokerDead = joker->areBattleUnitsDead()"
        // v1.0.1 = 0x140965072
        // v1.0.4 = 0x14094bce6
        SigScan("48 8B 4D ?? 48 8B 01 FF 50 70 44 0F B6 E8", "PhaseFightTick_JokerDead_Sig", address =>
            HookJokerDeadCheck(hooks, address, "r15"));

        // Two bosses only allow their "main enemy is dead" victory while Joker is alive
        // Without these the battle would go on until the other enemies are dead too.
        // EVENT_356::PhaseFightTick_0x44
        // v1.0.4 = 0x140816d05
        SigScan("48 8B 4D ?? 48 8B 01 FF 50 70 0F B6 F0 48 8B 4D", "EVENT_356_JokerDead_Sig", address =>
            HookJokerDeadCheck(hooks, address, "r14"));

        // MUSEUM::PhaseFightTick_0x44
        // v1.0.4 = 0x140847f45
        SigScan("48 8B 4D ?? 48 8B 01 FF 50 70 4C 8B 45 ?? 84 C0 45 0F B6 F6", "MUSEUM_JokerDead_Sig", address =>
            HookJokerDeadCheck(hooks, address, "rsi"));

        // post battle already revives every dead party member with 1 HP but not Joker
        // v1.0.1 = 0x1409435c9
        // v1.0.4 = 0x14092a229
        SigScan("66 41 83 7B F0 01 75 ?? 41 83 7B F4 01 74 ??", "PhaseFinalize_ReviveSkipsJoker_Sig", address =>
        {
            nint skip = address + 15 + *(sbyte*)(address + 14);
            Add(hooks, FinalizeReviveAsm(skip), address, AsmHookBehaviour.DoNotExecuteOriginal, 15);
        });

        // Joker has to be revived before the victory run
        // v1.0.0 = 0x14B94E3C0
        SigScan("0F B7 C1 48 8D 0D ?? ?? ?? ?? 48 69 C0 A0 02 00 00 48 01 C8", "partyMembers_Sig", address =>
        {
            _joker = (nint)GetGlobalAddress(address + 6) + DatUnitSize;
            InstallPending();
        });

        // setUnitNextTurn adds a round when Joker is at the front of the turn queue. Dead units are skipped but never
        // moved, so a dead Joker stays at the front and every single turn counted as a round.
        // v1.0.1 = 0x14071390e
        // v1.0.4 = 0x140700e2e
        SigScan("84 DB 74 12 41 FF 87 B4 02 00 00 41 81 A7 6C 02 00 00 FF FF DF FF", "setUnitNextTurn_RoundCounter_Sig", address =>
            WhenJokerIsKnown(() => Add(hooks, RoundCounterAsm(_joker), address, AsmHookBehaviour.DoNotExecuteOriginal, 22)));

        // v1.0.1 = 0x140949b30
        // v1.0.4 = 0x140930650
        SigScan("48 8B C4 48 89 50 10 48 89 48 08 55 53 56 48 8D A8", "Victory_func1main_Sig", address =>
            ReviveBefore(hooks, address, "Victory"));

        // v1.0.1 = 0x14093bdd0
        // v1.0.4 = 0x140922650
        SigScan("48 8B C4 48 89 58 08 48 89 50 10 55 56 57 41 54 41 55 41 56 41 57 48 8D A8 ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 33 F6 0F 29 70 B8 0F 29 78 A8 4C 8D 92 18 03 00 00", "ChallengeEnd_func1main_Sig", address =>
            ReviveBefore(hooks, address, "ChallengeEnd"));

        // v1.0.1 = 0x140950430
        // v1.0.4 = 0x140936f00
        SigScan("48 8B C4 48 89 50 ?? 55 53 56 48 8D A8 ?? ?? ?? ??", "AllyEscape_func1main_Sig", address =>
            ReviveBefore(hooks, address, "AllyEscape"));
    }

    private static void HookJokerDeadCheck(IReloadedHooks hooks, nint address, string packageReg)
    {
        Add(hooks, PartyWipedAsm(packageReg, *(sbyte*)(address + 3)), address, AsmHookBehaviour.DoNotExecuteOriginal, 10);
    }

    private static void ReviveBefore(IReloadedHooks hooks, nint address, string name)
    {
        WhenJokerIsKnown(() =>
        {
            LogDebug($"Reviving Joker before {name}");
            Add(hooks, ReviveJokerAsm(_joker), address, AsmHookBehaviour.ExecuteFirst, -1);
        });
    }

    // some hooks need both their own address and Joker's datUnit, whichever scan finishes last installs them
    private static void WhenJokerIsKnown(Action install)
    {
        _needsJoker.Add(install);
        InstallPending();
    }

    private static void InstallPending()
    {
        if (_joker == 0) return;

        foreach (var install in _needsJoker) install();
        _needsJoker.Clear();
    }

    private static void Add(IReloadedHooks hooks, string[] asm, nint address, AsmHookBehaviour behaviour, int length)
    {
        _asmHooks.Add(hooks.CreateAsmHook(asm, address, behaviour, length).Activate());
    }

    // al = 1 only if Joker and every other ally is dead
    internal static string[] PartyWipedAsm(string packageReg, int participateOffset) => new[]
    {
        "use64",
        $"mov rcx, [rbp + ({participateOffset})]",
        "mov rax, [rcx]",
        $"call qword [rax + {VtblAreBattleUnitsDead}]",
        "test al, al",
        "jz cbt_wipe_done",                 // Joker is alive
        "push rbx",
        "sub rsp, 0x28",
        $"mov rbx, [{packageReg} + {AllyUnits}]",
        "jmp cbt_wipe_check",
        "cbt_wipe_next:",
        $"mov rcx, [rbx + {NodeParticipate}]",
        "mov rbx, [rbx]",
        "test rcx, rcx",
        "jz cbt_wipe_check",
        "mov rax, [rcx]",
        $"call qword [rax + {VtblAreBattleUnitsDead}]",
        "test al, al",
        "jz cbt_wipe_restore",              // someone is still up, al = 0
        "cbt_wipe_check:",
        "test rbx, rbx",
        "jnz cbt_wipe_next",
        "mov al, 1",
        "cbt_wipe_restore:",
        "add rsp, 0x28",
        "pop rbx",
        "cbt_wipe_done:",
    };

    // game skips the revive for joker
    internal static string[] FinalizeReviveAsm(nint skip) => new[]
    {
        "use64",
        "cmp word [r11 - 0x10], 1",
        "jne cbt_finalize_revive",
        "cmp dword [r11 - 0x0C], 1",
        "jne cbt_finalize_revive",
        $"cmp byte [r13 + {BattleResult}], 2",
        "jne cbt_finalize_revive",
        "jmp qword [cbt_finalize_skip]",
        "cbt_finalize_skip:",
        $"dq 0x{skip:X}",
        "cbt_finalize_revive:",
    };

    // bl = Joker is the first in the queue, r15 = package.
    // While Joker is dead, the first living ally coming back around counts as the new round instead.
    // Only reads the turn order, so who acts next doesn't change.
    internal static string[] RoundCounterAsm(nint joker) => new[]
    {
        "use64",
        $"mov rax, 0x{joker:X}",
        $"test dword [rax + {DatUnitAilments}], 0x{AilmentDead:X}",
        "jnz cbt_round_joker_dead",
        $"cmp dword [rax + {DatUnitHP}], 0",
        "jle cbt_round_joker_dead",
        "test bl, bl",                      // alive, same as vanilla
        "jz cbt_round_done",
        "jmp cbt_round_count",

        "cbt_round_joker_dead:",
        "push rsi",
        "push rdi",
        "sub rsp, 0x20",
        $"mov rsi, [r15 + {AllyUnits}]",
        "call cbt_round_first_alive",
        "mov rdi, rax",
        $"mov rsi, [r15 + {CurrentOrder}]",
        "test rsi, rsi",
        "jz cbt_round_compare",             // no queue, finds nothing
        $"mov rsi, [rsi + {UnitOrder}]",
        "cbt_round_compare:",
        "call cbt_round_first_alive",
        "test rax, rax",
        "setnz cl",
        "cmp rax, rdi",
        "sete al",
        "and al, cl",
        "add rsp, 0x20",
        "pop rdi",
        "pop rsi",
        "test al, al",
        "jz cbt_round_done",

        "cbt_round_count:",
        $"inc dword [r15 + {RoundCounter}]",
        $"and dword [r15 + {Flags26C}], 0xFFDFFFFF",
        "jmp cbt_round_done",

        // rsi = first node, returns the first living Participate* or 0
        "cbt_round_first_alive:",
        "sub rsp, 0x28",
        "cbt_round_next:",
        "xor eax, eax",
        "test rsi, rsi",
        "jz cbt_round_found",
        $"mov rcx, [rsi + {NodeParticipate}]",
        "test rcx, rcx",
        "jz cbt_round_skip",
        "mov rax, [rcx]",
        $"call qword [rax + {VtblAreBattleUnitsDead}]",
        "test al, al",
        $"mov rax, [rsi + {NodeParticipate}]",
        "jz cbt_round_found",
        "cbt_round_skip:",
        "mov rsi, [rsi]",
        "jmp cbt_round_next",
        "cbt_round_found:",
        "add rsp, 0x28",
        "ret",
        "cbt_round_done:",
    };

    // function entry, rax and the flags are free
    internal static string[] ReviveJokerAsm(nint joker) => new[]
    {
        "use64",
        $"mov rax, 0x{joker:X}",
        $"test dword [rax + {DatUnitAilments}], 0x{AilmentDead:X}",
        "jnz cbt_revive_joker",
        $"cmp dword [rax + {DatUnitHP}], 0",
        "jg cbt_revive_done",
        "cbt_revive_joker:",
        $"mov dword [rax + {DatUnitHP}], 1",
        $"and dword [rax + {DatUnitAilments}], 0x{~AilmentDead:X}",
        "cbt_revive_done:",
    };
}
