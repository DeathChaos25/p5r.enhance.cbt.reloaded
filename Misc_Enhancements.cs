using p5r.enhance.cbt.reloaded.Configuration;
using p5r.enhance.cbt.reloaded.Template;
using p5rpc.flowscriptframework.interfaces;
using p5rpc.lib.interfaces;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using Reloaded.Memory;
using Reloaded.Memory;
using Reloaded.Memory.Interfaces;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text;
using static p5r.enhance.cbt.reloaded.GameFunctions_Structs;
using static p5r.enhance.cbt.reloaded.Utils;
using static p5rpc.lib.interfaces.Enums;

namespace p5r.enhance.cbt.reloaded
{
    internal unsafe class Misc_Enhancements
    {
        /// <summary>
        /// Provides access to the mod loader API.
        /// </summary>
        private readonly IModLoader _modLoader;

        /// <summary>
        /// Provides access to the Reloaded.Hooks API.
        /// </summary>
        /// <remarks>This is null if you remove dependency on Reloaded.SharedLib.Hooks in your mod.</remarks>
        private readonly IReloadedHooks? _hooks;

        /// <summary>
        /// Provides access to the Reloaded logger.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Entry point into the mod, instance that created this class.
        /// </summary>
        private readonly IMod _owner;

        /// <summary>
        /// Provides access to this mod's configuration.
        /// </summary>
        private static Config _configuration;

        private static IP5RLib? _p5rLib;

        /// <summary>
        /// The configuration of the currently executing mod.
        /// </summary>
        private readonly IModConfig _modConfig;

        static private GameFunctions _gameFunctions;

        static private bool isDayAnnounced = false;

        public unsafe delegate int calendar_trans_play_knife_sfx_Delegate(CalendarTransStruct* a1);
        static private IHook<calendar_trans_play_knife_sfx_Delegate> _hook_calendar_trans_play_knife_sfx;

        public unsafe delegate int GetUnitModelID_Delegate(ushort a1, ushort a2, ushort a3, ushort a4, ushort a5);
        static private IHook<GetUnitModelID_Delegate> _hookGetUnitModelID;

        public unsafe delegate nint LoadResourceImpl_Delegate(ushort type, byte a2, ushort index, ushort major, byte minor, byte sub, short a7, nint a8, ushort a9, short a10);
        static private IHook<LoadResourceImpl_Delegate> _hookLoadResourceImpl;

        public unsafe delegate nint SetTitleBGM_Delegate(TitleScreenStruct* a1);
        static private IHook<SetTitleBGM_Delegate> _hookSetTitleBGM;

        public unsafe delegate int UnitTurnStart_Delegate(StructD* a1, nint a2, nint a3, nint a4);
        static private IHook<UnitTurnStart_Delegate> _hookUnitTurnStart;

        public unsafe delegate void CombineColorBytes_Delegate(nint a1, SoundBank_Struct* a2, nint a3);
        static private IHook<CombineColorBytes_Delegate> _hookCombineColorBytes;

        public unsafe delegate void CheckShaderExists_Delegate(nint a1);
        static private IHook<CheckShaderExists_Delegate> _hookCheckShaderExists;

        public unsafe delegate bool isMakotoNaviAvailable_Delegate();
        static private IHook<isMakotoNaviAvailable_Delegate> _hookIsMakotoNaviAvailable;

        public unsafe delegate void checkHasEnemyDDSBossName_Delegate(EnemyPersonaFunctionStruct3* a1);
        static private IHook<checkHasEnemyDDSBossName_Delegate> _hookcheckHasEnemyDDSBossName;

        public unsafe delegate bool checkHasEnemyDDSBossNameOld_Delegate(ushort a1);
        static private IHook<checkHasEnemyDDSBossNameOld_Delegate> _hookcheckHasEnemyDDSBossNameOld;

        public unsafe delegate bool AreBattleUnitsDeadDelegate(Participate* a1);
        static private IHook<AreBattleUnitsDeadDelegate> _hookAreBattleUnitsDead;

        public delegate nint PlayerEscapeDelegate(nint a1, nint a2);
        static private IHook<PlayerEscapeDelegate> _hookPlayerEscape;

        public delegate int GetJyokyoHelpMessageNoDelegate(nint a1, short skillID, nint a3, ushort a4);
        static private IHook<GetJyokyoHelpMessageNoDelegate> _hookGetJyokyoHelpMessageNo;

        public delegate nint FillSupportFieldsDelegate(nint a1, nint messageScript, int naviID);
        static private IHook<FillSupportFieldsDelegate> _hookFillSupportFields;

        public unsafe delegate void VoiceUseSkillDelegate(CueIDThingy* a1, nint a2, ushort skillID);
        static private IHook<VoiceUseSkillDelegate> _hookDarkechiVoiceUseSkill;
        static private IHook<VoiceUseSkillDelegate> _hookJokerVoiceUseSkill;
        static private IHook<VoiceUseSkillDelegate> _hookMarukiVoiceUseSkill;
        static private IHook<VoiceUseSkillDelegate> _hookMakotoVoiceUseSkill;
        static private IHook<VoiceUseSkillDelegate> _hookYuVoiceUseSkill;

        public unsafe delegate void PartyVoiceUseSkillDelegate(CueIDThingy* a1, nint a2, ushort skillID, byte a4, byte a5);
        static private IHook<PartyVoiceUseSkillDelegate> _hookPartyVoiceUseSkill;

        public unsafe delegate void JokerVoiceSayPersonaNameDelegate(CueIDThingy* a1, nint a2);
        static private IHook<JokerVoiceSayPersonaNameDelegate> _hookJokerVoiceSayPersonaName;

        public delegate int CheckFutabaUltimateSupportUseDelegate(nint a1, nint a2, nint a3);
        static private IHook<CheckFutabaUltimateSupportUseDelegate> _hookCheckFutabaUltimateSupportUse;

        public unsafe delegate bool doesUnitHaveSkillOrAccessoryGearDelegate(datUnit* unit, ushort skillID);
        static private IHook<doesUnitHaveSkillOrAccessoryGearDelegate> _hookDoesUnitHaveSkillOrAccessoryGear;

        public unsafe delegate void JokerPortraitSelectDelegate(JokerPortraitSelectStruct* a1);
        static private IHook<JokerPortraitSelectDelegate> _hookJokerPortraitSelect;

        public unsafe delegate bool TargetFunctionsBaseDelegate(SmartPointer_btl__Action* a1);
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARMINE;
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARHPMAX;
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARHPMIN;
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARLVMIN;
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARMYAI;
        static private IHook<TargetFunctionsBaseDelegate> _hookAITARRND;

        public unsafe delegate bool AITARBADInternalDelegate(SmartPointer_btl__Action* a1, int a2, nint a3, nint a4, bool a5, short a6, nint a7);
        static private IHook<AITARBADInternalDelegate> _hookAITARBAD;

        public static byte rndTitle = 0;

        private static nint TitleBGMAddr = 0;
        private static nint PlayerOutlineColorAddr = 0;

        private static readonly int[] BTL_COUNTERS = new int[512];

        private static nint UNIT_TBL_Section0_PTR;
        private static nint UNIT_TBL_Section1_PTR;
        private static nint UNIT_TBL_Section3_PTR;
        private static nint UNIT_TBL_Section4_PTR;
        private static nint ELSAI_TBL_Section0_PTR;
        private static nint ENCOUNT_TBL_Section0_PTR;

        private static nint SKILL_TBL_Section0_PTR;
        private static nint SKILL_TBL_Section1_PTR;

        private static nint ENEMY_ANALYSIS_DATA_PTR;

        private static nint CurrentAIBasePTR;

        private static int UNIT_TBL_Section0_EntrySize = 68;    // 0x44
        private static int UNIT_TBL_Section1_EntrySize = 40;    // 0x28
        private static int UNIT_TBL_Section3_EntrySize = 24;    // 0x18
        private static int UNIT_TBL_Section4_EntrySize = 6;     // 0x06
        private static int ELSAI_TBL_Section0_EntrySize = 44;   // 0x2C
        private static int ENCOUNT_TBL_Section0_EntrySize = 44; // 0x2C

        private static int SKILL_TBL_Section0_EntrySize = 8;  // 0x08
        private static int SKILL_TBL_Section1_EntrySize = 48; // 0x30

        // SET_SKILL_VOICELINE: unit -> cue to play on that unit's next skill
        private static readonly ConcurrentDictionary<nint, int> _pendingSkillVoicelines = new();

        private static nint EnemyAnalyzeIDsAddress = 0;
        private nint fontSelectStringAddr = 0;

        // dead player takes a turn bugfix
        static readonly ConcurrentDictionary<nint, byte> _skipFlagged = new();

        private static int CurrentJokerPortraitID_Forced = 0;

        internal Misc_Enhancements(ModContext context)
        {
            _modLoader = context.ModLoader;
            _hooks = context.Hooks;
            _logger = context.Logger;
            _owner = context.Owner;
            _configuration = context.Configuration;
            _modConfig = context.ModConfig;

            Array.Fill(BTL_COUNTERS, 0);

            _gameFunctions = new GameFunctions(context);

            var memory = Memory.Instance;

            var flowFrameworkController = _modLoader.GetController<IFlowFramework>();
            if (flowFrameworkController == null || !flowFrameworkController.TryGetTarget(out var flowFramework))
            {
                throw new Exception("Failed to get IFlowFramework Controller");
            }

            var p5rLibController = _modLoader.GetController<IP5RLib>();
            if (p5rLibController == null || !p5rLibController.TryGetTarget(out var p5rLib))
            {
                throw new Exception("Failed to get IP5RLib Controller");
            }

            _p5rLib = p5rLib;

            // v1.0.0 = 0x14097D305
            SigScan("48 8B 05 ?? ?? ?? ?? 0F B6 50 ?? 0F BF 08 E8 ?? ?? ?? ?? 3C 09", "get_days_Sig", address =>
            {
                _gameFunctions.SetDaysAddr(address);
            });

            if (_configuration._016_fixDoubleStatsBug)
            {
                // v1.0.0 = 0x140dee1f2
                SigScan("E8 ?? ?? ?? ?? 41 0F B7 D4 0F BE D8", "double_stats_bug_1_Sig", address =>
                {
                    WriteReturn0(address);
                    WriteReturn0(address + 0xF);
                    WriteReturn0(address + 0x21);
                    WriteReturn0(address + 0x33);
                });

                // v1.0.0 = 0x140dee347
                SigScan("E8 ?? ?? ?? ?? BA 03 00 00 00 0F BE D8", "double_stats_bug_2_Sig", address =>
                {
                    WriteReturn0(address);
                    WriteReturn0(address + 0x10);
                    WriteReturn0(address + 0x23);
                    WriteReturn0(address + 0x36);
                });
            }

            if (_configuration._012_enableAnnounceWeekday)
            {
                Log("Joker announcing Week Day Enabled");
                // v1.0.0 = 0x140bd1c70
                SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC 40 44 8B 05 ?? ?? ?? ??", "calendar_trans_play_knife_sfx_Sig", address =>
                {
                    _hook_calendar_trans_play_knife_sfx = _hooks.CreateHook<calendar_trans_play_knife_sfx_Delegate>(HookCalendarTransPlayKnifeSfx, address).Activate();
                });
            }

            // v1.0.0 = 0x14166b400
            SigScan("66 44 89 4C 24 ?? 44 88 44 24 ??", "get_unit_model_id_Sig", address =>
            {
                _hookGetUnitModelID = _hooks.CreateHook<GetUnitModelID_Delegate>(GetUnitModelId, address).Activate();
            });


            // v1.0.0 = 0x141648aa0
            SigScan("40 53 55 56 57 41 54 41 55 41 56 41 57 48 83 EC 48 0F B7 9C 24 ?? ?? ?? ??", "LoadResourceImpl_Sig", address =>
            {
                _hookLoadResourceImpl = _hooks.CreateHook<LoadResourceImpl_Delegate>(LoadResourceImpl, address).Activate();
            });


            // v1.0.0 = 0x14146bba7
            // v1.0.4 = 0x14138e75f
            SigScan("B9 85 03 00 00 66 89 53 ??", "set_titleBGM_Sig", address =>
            {
                TitleBGMAddr = address + 1;

                if (_configuration._011_randomTitle)
                {
                    rndTitle = (byte)_gameFunctions.RandomIntBetween(0, 2);

                    int rndBGM = rndTitle;
                    if (rndBGM == 1)
                    {
                        memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)101));   // Cue 101, P5 title screen
                    }
                    else if (rndBGM == 2)
                    {
                        memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)10999)); // Cue 10999, P5S title screen
                    }
                    else
                    {
                        memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)901));  // Cue 901, P5R title screen
                    }
                }
            });

            // v1.0.0 = 0x14146b940
            // v1.0.4 = 0x14138e3c0
            SigScan("48 8B C4 48 89 58 ?? 48 89 68 ?? 48 89 70 ?? 57 41 54 41 55 41 56 41 57 48 81 EC F0 04 00 00", "set_titleBGMFunc_Sig", address =>
            {
                if (_configuration._011_randomTitle)
                    _hookSetTitleBGM = _hooks.CreateHook<SetTitleBGM_Delegate>(SetTitleBGMFunc, address).Activate();
            });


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
                    _hookUnitTurnStart = _hooks.CreateHook<UnitTurnStart_Delegate>(UnitTurnStart, address).Activate();
            });

            // v1.0.0 = 0x14094be02
            SigScan("E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 8B C8 48 8D 54 24 ?? E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B C8 48 8D 54 24 ?? E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B C8 B2 01 E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B CE", "combine_color_struct_Sig", address =>
            {
                if (_configuration._030_enableCustomColors)
                {
                    var funcAddress = GetGlobalAddress(address + 1);
                    _hookCombineColorBytes = _hooks.CreateHook<CombineColorBytes_Delegate>(CombineColorBytes, (long)funcAddress).Activate();
                }
            });

            // v1.0.0 = 0x140205c3a
            SigScan("E8 ?? ?? ?? ?? 44 0F B6 65 ?? 45 84 E4", "check_shader_sig", address =>
            {
                if (_configuration._018_shaderWorkaround)
                {
                    var funcAddress = GetGlobalAddress(address + 1);
                    _hookCheckShaderExists = _hooks.CreateHook<CheckShaderExists_Delegate>(CheckShaderExists, (long)funcAddress).Activate();
                }
            });

            // v1.0.0 = 0x14163cb30
            // v1.0.4 = 0x1415359f0
            SigScan("48 83 EC 28 4C 8B 01 4C 8B D1", "check_load_PSZ_Model_Sig", address =>
            {
                byte[] Bytes = { 0x48, 0xE9 }; // // change jz to jmp

                memory.SafeWrite((nuint)address + 0x3A, Bytes);
            });

            // v1.0.4 = 0x140b527c0
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8D AC 24 ?? ?? ?? ?? 48 81 EC 10 02 00 00", "checkHasEnemyDDSBossName", address =>
            {
                _hookcheckHasEnemyDDSBossName = _hooks.CreateHook<checkHasEnemyDDSBossName_Delegate>(checkHasEnemyDDSBossName, address).Activate();
            });

            // v1.0.4 = 0x140b52824
            SigScan("C7 44 24 ?? C9 00 CA 00", "checkHasEnemyDDSBossName", address =>
            {
                EnemyAnalyzeIDsAddress = address;
            });

            // v1.0.4 = 0x140b52a70
            SigScan("40 55 48 8D 6C 24 ?? 48 81 EC F0 00 00 00 B8 46 02 00 00", "checkHasEnemyDDSBossNameOld", address =>
            {
                _hookcheckHasEnemyDDSBossNameOld = _hooks.CreateHook<checkHasEnemyDDSBossNameOld_Delegate>(checkHasEnemyDDSBossNameOld, address).Activate();
            });

            // v1.0.0 = 0x14163cb52
            SigScan("45 33 C0 48 8D 15 ?? ?? ?? ?? 66 0F 1F 44 ?? 00 0F B7 02 3B C1 74 ?? 41 FF C0 48 83 C2 02 41 81 F8 AB 00 00 00", "PSZ_check_2_Sig", address =>
            {
                byte[] Bytes = { 0xEB }; // // change jz to jmp

                memory.SafeWrite((nuint)address + 0x15, Bytes);
            });

            // v1.0.4 = 0x14167770d
            SigScan("83 F8 1A 0F 86 ?? ?? ?? ??", "Joker Select Portait Range Fix", address =>
            {
                byte[] Bytes = { 0x31 }; // change 26 to 49

                memory.SafeWrite((nuint)address + 2, Bytes);
            });

            if (_configuration._013_NoGameOverOnJokerDie)
            {
                SigScan("4C 8B DC 48 83 EC 48 F6 41 ?? 04", "areBattleUnitsDead_Sig", address =>
                {
                    _hookAreBattleUnitsDead = _hooks.CreateHook<AreBattleUnitsDeadDelegate>(AreBattleUnitsDead, address).Activate();
                });

                SigScan("48 8B C4 48 89 50 ?? 55 53 56 48 8D A8 ?? ?? ?? ??", "PlayerEscape", address =>
                {
                    _hookPlayerEscape = _hooks.CreateHook<PlayerEscapeDelegate>(PlayerEscape, address).Activate();
                });

                SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 55 57 41 54 41 55 41 57 48 8D 6C 24 ?? 48 81 EC B0 00 00 00", "CheckFutabaUltimateSupportUse", address =>
                {
                    _hookCheckFutabaUltimateSupportUse = _hooks.CreateHook<CheckFutabaUltimateSupportUseDelegate>(CheckFutabaUltimateSupportUse, address).Activate();
                });
            }

            // v1.0.1 = 0x1408f31a0
            // v1.0.4 = 0x1408db1d0
            SigScan("48 89 5C 24 ?? 66 89 54 24 ?? 48 89 4C 24 ?? 55 56 57 41 54 41 55 41 56 41 57 48 8B EC", "GetJyokyoHelpMessageNo_Sig", address =>
            {
                _hookGetJyokyoHelpMessageNo = _hooks.CreateHook<GetJyokyoHelpMessageNoDelegate>(GetJyokyoHelpMessageNo, address).Activate();
            });

            // v1.0.1 = 0x140b75270
            // v1.0.4 = 0x140b37b10
            SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 41 56 48 83 EC 20 45 33 F6 48 8D 05 ?? ?? ?? ?? 48 89 01", "fillSupportFields_Sig", address =>
            {
                _hookFillSupportFields = _hooks.CreateHook<FillSupportFieldsDelegate>(FillSupportFields, address).Activate();
            });

            // v1.0.1 = 0x140101ff0
            // v1.0.4 = 0x1400b9de0
            SigScan("45 0F B7 C8 4C 8B D1 41 81 F9 F3 00 00 00", "darkechi_combatvoice_useskill_Sig", address =>
            {
                _hookDarkechiVoiceUseSkill = _hooks.CreateHook<VoiceUseSkillDelegate>(DarkechiVoiceUseSkill, address).Activate();
            });

            // v1.0.1 = 0x1400f9f70
            // v1.0.4 = 0x1400b2cd0
            SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 74 24 ?? 57 41 54 41 56 48 83 EC 20 48 8B 41 ??", "party_use_skill_Sig", address =>
            {
                _hookPartyVoiceUseSkill = _hooks.CreateHook<PartyVoiceUseSkillDelegate>(PartyVoiceUseSkill, address).Activate();
            });

            // v1.0.1 = 0x1408f92de
            // v1.0.4 vtable = 0x141994210
            SigScan("48 8D 05 ?? ?? ?? ?? 66 45 89 66 ??", "joker_combatvoice_vtable_Sig", address =>
            {
                _hookJokerVoiceUseSkill = _hooks.CreateHook<VoiceUseSkillDelegate>(JokerVoiceUseSkill, MergeUseSkillSlots(address)).Activate();
            });

            // v1.0.0 = 0x1408fb2f9
            SigScan("48 8D 05 ?? ?? ?? ?? 48 89 07 EB ?? 49 8B FC 48 8D 4F ?? 48 8D 54 24 ?? E8 ?? ?? ?? ?? 41 B9 F6 01 01 00", "maruki_combatvoice_vtable_Sig", address =>
            {
                _hookMarukiVoiceUseSkill = _hooks.CreateHook<VoiceUseSkillDelegate>(MarukiVoiceUseSkill, MergeUseSkillSlots(address)).Activate();
            });

            // v1.0.4 = 0x140b5ce9a
            SigScan("48 8D 05 ?? ?? ?? ?? 48 89 03 EB ?? 33 DB 48 8D 4B ?? 48 8B D7 E8 ?? ?? ?? ?? 41 B8 E8 02 00 00", "makoto_combatvoice_vtable_Sig", address =>
            {
                _hookMakotoVoiceUseSkill = _hooks.CreateHook<VoiceUseSkillDelegate>(MakotoVoiceUseSkill, MergeUseSkillSlots(address)).Activate();
            });

            // v1.0.4 = 0x140b5cf5a
            SigScan("48 8D 05 ?? ?? ?? ?? 48 89 03 EB ?? 33 DB 48 8D 4B ?? 48 8B D7 E8 ?? ?? ?? ?? 41 B8 E9 02 00 00", "yu_combatvoice_vtable_Sig", address =>
            {
                _hookYuVoiceUseSkill = _hooks.CreateHook<VoiceUseSkillDelegate>(YuVoiceUseSkill, MergeUseSkillSlots(address)).Activate();
            });

            // v1.0.1 = 0x1400f94b0
            // v1.0.4 = 0x1400b2220
            SigScan("48 89 5C 24 ?? 57 48 83 EC 20 0F B7 05 ?? ?? ?? ?? 4C 8D 0D ?? ?? ?? ??", "joker_combatvoice_saypersonaname_Sig", address =>
            {
                _hookJokerVoiceSayPersonaName = _hooks.CreateHook<JokerVoiceSayPersonaNameDelegate>(JokerVoiceSayPersonaName, address).Activate();
            });

            // v1.0.0 = 0x140de801d
            SigScan("49 81 FA 40 0C 01 00", "PersonaVisualTBLALimit_Sig", address =>
            {
                memory.SafeWrite((nuint)address + 3, BitConverter.GetBytes(148 * 1000));
            });

            // v1.0.0 = 0x140de8327
            // v1.0.4 = 0x140d76b8f
            SigScan("48 C7 45 ?? D0 01 00 00", "PersonaVisualTBLBLimit_Sig", address =>
            {
                memory.SafeWrite((nuint)address + 4, BitConverter.GetBytes(1000));
            });

            // v1.0.0 = 0x140b749a0
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8B EC 48 81 EC 80 00 00 00 45 33 FF", "isMakotoAvailableNavi_Sig", address =>
            {
                if (_configuration._014_disableMakotoNavi)
                {
                    _hookIsMakotoNaviAvailable = _hooks.CreateHook<isMakotoNaviAvailable_Delegate>(() => false, address).Activate();
                }
            });

            // v1.0.4 = 0x1415df4fc
            SigScan("48 8D 05 ?? ?? ?? ?? 8B 14 ?? 41 8B C1", "UNIT_TBL_Section0_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                UNIT_TBL_Section0_PTR = (nint)funcAddress;
                Log($"UNIT_TBL_Section0_PTR: 0x{UNIT_TBL_Section0_PTR:X}");
            });

            // v1.0.4 = 0x140d7a8e9
            SigScan("48 8D 35 ?? ?? ?? ?? 0F C8 48 83 C3 04 4C 63 C0 48 8B D3 89 44 24 ?? 48 8B CE E8 ?? ?? ?? ?? 4C 63 44 24 ?? 41 8D 50 ?? 8B C2 25 0F 00 00 80 7D ?? FF C8 83 C8 F0 FF C0 F7 D8 4A 8D 3C ??", "UNIT_TBL_Section1_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                UNIT_TBL_Section1_PTR = (nint)funcAddress;
                Log($"UNIT_TBL_Section1_PTR: 0x{UNIT_TBL_Section1_PTR:X}");
            });

            // v1.0.4 = 0x140d7a9c6
            SigScan("48 8D 0D ?? ?? ?? ?? 0F C8 48 83 C7 04 4C 63 C0 48 8B D7 89 44 24 ?? E8 ?? ?? ?? ?? 4C 63 44 24 ??", "UNIT_TBL_Section3_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                UNIT_TBL_Section3_PTR = (nint)funcAddress;
                Log($"UNIT_TBL_Section3_PTR: 0x{UNIT_TBL_Section3_PTR:X}");
            });

            // v1.0.4 = 0x140a45b5f
            SigScan("48 8D 0D ?? ?? ?? ?? 0F B7 0C ?? B8 A0 00 00 00", "UNIT_TBL_Section4_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                UNIT_TBL_Section4_PTR = (nint)funcAddress;
                Log($"UNIT_TBL_Section4_PTR: 0x{UNIT_TBL_Section4_PTR:X}");
            });

            // v1.0.4 = 0x14c322259
            SigScan("48 8D 35 ?? ?? ?? ?? 0F C8 48 83 C3 04 4C 63 C0 48 89 DA", "ELSAI_TBL_Section0_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                ELSAI_TBL_Section0_PTR = (nint)funcAddress;
                Log($"ELSAI_TBL_Section0_PTR: 0x{ELSAI_TBL_Section0_PTR:X}");
            });

            // v1.0.4 = 0x141172149
            SigScan("48 03 15 ?? ?? ?? ?? 0F B7 0A", "ENCOUNT_TBL_Section0_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                ENCOUNT_TBL_Section0_PTR = (nint)funcAddress;
                Log($"ENCOUNT_TBL_Section0_PTR: 0x{ENCOUNT_TBL_Section0_PTR:X}");
            });

            SigScan("48 8D 0D ?? ?? ?? ?? 80 7C ?? ?? 01", "SKILL_TBL_Section0_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                SKILL_TBL_Section0_PTR = (nint)funcAddress;
                Log($"SKILL_TBL_Section0_PTR: 0x{SKILL_TBL_Section0_PTR:X}");
            });

            SigScan("48 8D 05 ?? ?? ?? ?? 80 7C ?? ?? 01", "SKILL_TBL_Section1_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                SKILL_TBL_Section1_PTR = (nint)funcAddress;
                Log($"SKILL_TBL_Section1_PTR: 0x{SKILL_TBL_Section1_PTR:X}");
            });

            SigScan("48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 0F B6 05 ?? ?? ?? ?? 48 8D 1D ?? ?? ?? ??", "ENEMY_ANALYSIS_DATA_PTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                ENEMY_ANALYSIS_DATA_PTR = (nint)funcAddress;
                Log($"ENEMY_ANALYSIS_DATA_PTR: 0x{ENEMY_ANALYSIS_DATA_PTR:X}");
            });

            SigScan("4C 8B 05 ?? ?? ?? ?? 41 8B 50 ?? 29 CA", "CurrentAIBasePTR", address => // 
            {
                var funcAddress = GetGlobalAddress(address + 3);
                CurrentAIBasePTR = (nint)funcAddress;
                Log($"CurrentAIBasePTR: 0x{CurrentAIBasePTR:X}");
            });

            // v1.0.1 = 0x14179f8d0
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 81 EC 20 01 00 00 F6 01 08", "draw_joker_select", address =>
            {
                _hookJokerPortraitSelect = _hooks.CreateHook<JokerPortraitSelectDelegate>(JokerPortraitSelect, address).Activate();
            });

            // v1.0.4 = 0x?????????
            SigScan("66 6f 6e 74 2f 73 65 6c 65 63 74 2f 63 75 74 69 6e 5f 25 30 33 64 5f 25 30 33 64 2e 64 64 73 00 66 6f 6e 74 2f 61 73 73 69 73 74 2f 74 75 62 75 79 61 6b 69 2e 70 6c 67 00", "font/select/cutin_%03d_%03d.dds", address =>
            {
                fontSelectStringAddr = address;
            });

            // this is all needed to fix item use targetting

            // v1.0.4 = 0x1407a2f70
            SigScan("48 89 5C 24 ?? 48 89 7C 24 ?? 4C 89 64 24 ?? 55 41 56 41 57 48 8D 6C 24 ?? 48 81 EC A0 00 00 00", "AI_TAR_MINE internal", address =>
            {
                _hookAITARMINE = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARMINE, address).Activate();
            });

            // v1.0.4 = 0x140793a60
            SigScan("89 54 24 ?? 48 89 4C 24 ?? 55 53 56 57 41 54 41 55 41 56 48 8D 6C 24 ??", "AI_TAR_BAD internal", address =>
            {
                _hookAITARBAD = _hooks.CreateHook<AITARBADInternalDelegate>(AITARBAD, address).Activate();
            });

            // v1.0.4 = 0x140791860 -> 0x140791bd0
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 4C 89 64 24 ?? 55 41 56 41 57 48 8D 6C 24 ?? 48 81 EC A0 00 00 00 48 8B 51 ??", "AI_TAR_HPMAX internal", address =>
            {

                address += 0x370;
                // AI_TAR_HPMAX and AI_TAR_MPMAX are identical, causing sigscans to be impossible, thanks atlus!!!!!
                _hookAITARHPMAX = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARHPMAX, address).Activate();
            });

            // v1.0.4 = 0x140794a50
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8D 6C 24 ?? 48 81 EC 00 01 00 00 48 8B 51 ?? 48 8D 05 ?? ?? ?? ?? 45 33 E4 48 89 45 ?? 0F 57 C0 4C 89 65 ?? 48 83 C2 40 4C 89 65 ?? 4C 8D 2D ?? ?? ?? ?? 4C 89 65 ?? 4C 8D 05 ?? ?? ?? ?? 4C 89 6C 24 ?? F3 0F 7F 44 24 ?? 4C 89 6D ?? 4C 8B F9 F3 0F 7F 45 ?? 4C 89 45 ?? 4C 89 65 ?? 48 8B 42 ?? 44 89 65 ?? F3 0F 7F 45 ?? 48 85 C0 74 ?? 48 89 45 ?? 48 8D 4D ?? 48 89 55 ?? 48 8B 42 ?? 48 89 48 ?? 48 8D 45 ?? 48 89 42 ?? 48 8B 4D ?? EB ?? 48 8D 45 ?? 48 8B CA 48 89 42 ?? 48 89 55 ?? 48 8B 5A ?? 48 8B 45 ?? 48 89 5D ?? 4C 89 45 ?? 48 85 C9 75 ?? 48 85 C0 75 ?? 48 85 DB 74 ?? 48 8B 03 8D 51 ?? 48 8B CB FF 10 48 8B 45 ?? 48 8B 4D ?? 4C 89 65 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4D ?? 48 89 48 ?? 49 8B C4 49 8B CC 48 89 45 ?? 48 89 4D ?? 48 8D 35 ?? ?? ?? ?? 48 89 75 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4D ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 65 ?? 4C 8D 73 ?? 49 8B CE 4C 89 75 ?? E8 ?? ?? ?? ?? 44 8B 53 ?? 48 8D 53 ?? 44 8B 4B ?? 48 8D 4D ?? 0F 57 C0 4C 89 6D ?? F3 0F 7F 45 ?? 4C 89 65 ?? E8 ?? ?? ?? ?? 48 8B 53 ?? 4C 8D 45 ?? 44 88 64 24 ?? 48 8D 4D ?? 44 89 54 24 ?? E8 ?? ?? ?? ?? 0F B7 43 ?? 48 8D 0C ?? 48 03 C9 48 8D 05 ?? ?? ?? ?? 44 38 24 ?? 0F 84 ?? ?? ?? ?? 48 8B 75 ?? 48 8B DE 48 85 F6 0F 84 ?? ?? ?? ?? 0F 1F 40 00 0F 1F 84 ?? 00 00 00 00 48 8D 7B ?? 48 8B 1B 48 8D 44 24 ?? 48 3B F8 74 ?? 48 8B 45 ?? 48 39 47 ?? 74 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? EB ?? 48 8B 4C 24 ?? 48 8B 45 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4C 24 ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B D7 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B 45 ?? 4C 89 65 ?? 4C 89 6D ?? 48 85 C0 74 ?? 48 8D 4C 24 ?? 48 89 45 ?? 48 89 4D ?? 48 8D 4D ?? 48 89 48 ?? 48 8D 45 ?? 48 89 45 ?? EB ?? 48 8D 45 ?? 48 89 45 ?? 48 8D 44 24 ?? 48 89 45 ?? 48 8B 45 ?? 48 8D 55 ?? 49 8B CE 48 89 45 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 85 DB 0F 85 ?? ?? ?? ?? 48 8B 55 ?? 48 8B 45 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 45 ?? 48 8B 55 ?? 4C 8D 0D ?? ?? ?? ?? 4C 89 4D ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 4C 8B 44 24 ?? 48 8B 45 ?? 4C 89 6C 24 ?? 4D 85 C0 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 41 8D 50 ?? FF 10 48 8B 45 ?? 4C 8D 0D ?? ?? ?? ?? 4C 8B 44 24 ?? 4C 89 65 ?? EB ?? 49 89 40 ?? 48 8B 45 ?? 48 85 C0 74 ?? 4C 8B 44 24 ?? 4C 89 40 ?? 49 8B C4 4C 89 64 24 ?? 48 89 45 ?? 4D 8B C4 4C 89 4C 24 ?? 4D 85 C0 75 ?? 48 85 C0 74 ?? EB ?? 49 89 40 ?? 48 8B 45 ?? 48 85 C0 74 ?? 4C 8B 44 24 ?? 4C 89 40 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 85 F6 0F 84 ?? ?? ?? ?? 0F 1F 00 48 8B 3E 48 8D 4E ?? E8 ?? ?? ?? ?? 48 8D 4E ?? 4C 89 66 ?? E8 ?? ?? ?? ?? 48 8B CE E8 ?? ?? ?? ?? 48 8B F7 48 85 FF 75 ?? E9 ?? ?? ?? ?? 0F 57 C0 4C 89 6D ?? 48 8D 53 ?? 4C 89 65 ?? 48 8D 4D ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8D 55 ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 84 C0 0F 84 ?? ?? ?? ?? 48 8B 55 ?? 48 8B 45 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 45 ?? 48 8B 55 ?? 48 89 75 ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 54 24 ?? 48 8B 45 ?? 4C 89 6C 24 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 48 8B 45 ?? 48 8B 54 24 ?? 4C 89 65 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 54 24 ?? 48 89 50 ?? 49 8B C4 49 8B D4 48 89 45 ?? 48 89 54 24 ?? 48 89 74 24 ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 54 24 ?? 48 89 50 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B 75 ?? 48 85 F6 0F 84 ?? ?? ?? ?? 66 66 66 0F 1F 84 ?? 00 00 00 00 48 8B 3E 48 8D 4E ?? E8 ?? ?? ?? ?? 48 8D 4E ?? 4C 89 66 ?? E8 ?? ?? ?? ?? 48 8B CE E8 ?? ?? ?? ?? 48 8B F7 48 85 FF 75 ?? E9 ?? ?? ?? ?? 48 8B 7D ?? BE FF FF FF 7F 48 85 FF 0F 84 ?? ?? ?? ?? 4C 8D 35 ?? ?? ?? ?? 66 0F 1F 84 ?? 00 00 00 00 48 8D 5F ?? 48 8B 3F 48 8D 44 24 ?? 48 3B D8 74 ?? 48 8B 45 ?? 48 39 43 ?? 74 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? EB ?? 48 8B 4C 24 ?? 48 8B 45 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4C 24 ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B D3 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B 45 ?? 4C 89 65 ?? 4C 89 6D ?? 48 85 C0 74 ?? 48 8D 4C 24 ?? 48 89 45 ?? 48 89 4D ?? 48 8D 4D ?? 48 89 48 ?? 48 8D 45 ?? 48 89 45 ?? EB ?? 48 8D 45 ?? 48 89 45 ?? 48 8D 44 24 ?? 48 89 45 ?? 48 8B 45 ?? 48 8D 4D ?? 0F 57 C0 48 89 45 ?? 49 8B D7 4C 89 6D ?? F3 0F 7F 45 ?? 4C 89 65 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 49 8B 57 ?? 48 8D 4D ?? 0F 57 C0 4C 89 75 ?? 48 83 C2 40 4C 89 65 ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8B 55 ?? 4C 8D 0D ?? ?? ?? ?? 0F 57 C0 4C 89 4D ?? 48 83 C2 18 4C 89 65 ?? 48 8D 4D ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8B 4D ?? 48 8B 41 ??", "AI_TAR_HPMIN internal", address =>
            {
                _hookAITARHPMIN = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARHPMIN, address).Activate();
            });

            // v1.0.4 = 0x140791070
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8D 6C 24 ?? 48 81 EC 00 01 00 00 48 8B 51 ?? 48 8D 05 ?? ?? ?? ?? 45 33 E4 48 89 45 ?? 0F 57 C0 4C 89 65 ?? 48 83 C2 40 4C 89 65 ?? 4C 8D 2D ?? ?? ?? ?? 4C 89 65 ?? 4C 8D 05 ?? ?? ?? ?? 4C 89 6C 24 ?? F3 0F 7F 44 24 ?? 4C 89 6D ?? 4C 8B F9 F3 0F 7F 45 ?? 4C 89 45 ?? 4C 89 65 ?? 48 8B 42 ?? 44 89 65 ?? F3 0F 7F 45 ?? 48 85 C0 74 ?? 48 89 45 ?? 48 8D 4D ?? 48 89 55 ?? 48 8B 42 ?? 48 89 48 ?? 48 8D 45 ?? 48 89 42 ?? 48 8B 4D ?? EB ?? 48 8D 45 ?? 48 8B CA 48 89 42 ?? 48 89 55 ?? 48 8B 5A ?? 48 8B 45 ?? 48 89 5D ?? 4C 89 45 ?? 48 85 C9 75 ?? 48 85 C0 75 ?? 48 85 DB 74 ?? 48 8B 03 8D 51 ?? 48 8B CB FF 10 48 8B 45 ?? 48 8B 4D ?? 4C 89 65 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4D ?? 48 89 48 ?? 49 8B C4 49 8B CC 48 89 45 ?? 48 89 4D ?? 48 8D 35 ?? ?? ?? ?? 48 89 75 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4D ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 65 ?? 4C 8D 73 ?? 49 8B CE 4C 89 75 ?? E8 ?? ?? ?? ?? 44 8B 53 ?? 48 8D 53 ?? 44 8B 4B ?? 48 8D 4D ?? 0F 57 C0 4C 89 6D ?? F3 0F 7F 45 ?? 4C 89 65 ?? E8 ?? ?? ?? ?? 48 8B 53 ?? 4C 8D 45 ?? 44 88 64 24 ?? 48 8D 4D ?? 44 89 54 24 ?? E8 ?? ?? ?? ?? 0F B7 43 ?? 48 8D 0C ?? 48 03 C9 48 8D 05 ?? ?? ?? ?? 44 38 24 ?? 0F 84 ?? ?? ?? ?? 48 8B 75 ?? 48 8B DE 48 85 F6 0F 84 ?? ?? ?? ?? 0F 1F 40 00 0F 1F 84 ?? 00 00 00 00 48 8D 7B ?? 48 8B 1B 48 8D 44 24 ?? 48 3B F8 74 ?? 48 8B 45 ?? 48 39 47 ?? 74 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? EB ?? 48 8B 4C 24 ?? 48 8B 45 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4C 24 ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B D7 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B 45 ?? 4C 89 65 ?? 4C 89 6D ?? 48 85 C0 74 ?? 48 8D 4C 24 ?? 48 89 45 ?? 48 89 4D ?? 48 8D 4D ?? 48 89 48 ?? 48 8D 45 ?? 48 89 45 ?? EB ?? 48 8D 45 ?? 48 89 45 ?? 48 8D 44 24 ?? 48 89 45 ?? 48 8B 45 ?? 48 8D 55 ?? 49 8B CE 48 89 45 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 85 DB 0F 85 ?? ?? ?? ?? 48 8B 55 ?? 48 8B 45 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 45 ?? 48 8B 55 ?? 4C 8D 0D ?? ?? ?? ?? 4C 89 4D ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 4C 8B 44 24 ?? 48 8B 45 ?? 4C 89 6C 24 ?? 4D 85 C0 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 41 8D 50 ?? FF 10 48 8B 45 ?? 4C 8D 0D ?? ?? ?? ?? 4C 8B 44 24 ?? 4C 89 65 ?? EB ?? 49 89 40 ?? 48 8B 45 ?? 48 85 C0 74 ?? 4C 8B 44 24 ?? 4C 89 40 ?? 49 8B C4 4C 89 64 24 ?? 48 89 45 ?? 4D 8B C4 4C 89 4C 24 ?? 4D 85 C0 75 ?? 48 85 C0 74 ?? EB ?? 49 89 40 ?? 48 8B 45 ?? 48 85 C0 74 ?? 4C 8B 44 24 ?? 4C 89 40 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 85 F6 0F 84 ?? ?? ?? ?? 0F 1F 00 48 8B 3E 48 8D 4E ?? E8 ?? ?? ?? ?? 48 8D 4E ?? 4C 89 66 ?? E8 ?? ?? ?? ?? 48 8B CE E8 ?? ?? ?? ?? 48 8B F7 48 85 FF 75 ?? E9 ?? ?? ?? ?? 0F 57 C0 4C 89 6D ?? 48 8D 53 ?? 4C 89 65 ?? 48 8D 4D ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8D 55 ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 84 C0 0F 84 ?? ?? ?? ?? 48 8B 55 ?? 48 8B 45 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 45 ?? 48 8B 55 ?? 48 89 75 ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 55 ?? 48 89 50 ?? 48 8B 54 24 ?? 48 8B 45 ?? 4C 89 6C 24 ?? 48 85 D2 75 ?? 48 85 C0 75 ?? 48 8B 4D ?? 48 85 C9 74 ?? 48 8B 01 BA 01 00 00 00 FF 10 48 8B 45 ?? 48 8B 54 24 ?? 4C 89 65 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 54 24 ?? 48 89 50 ?? 49 8B C4 49 8B D4 48 89 45 ?? 48 89 54 24 ?? 48 89 74 24 ?? 48 85 D2 75 ?? 48 85 C0 74 ?? EB ?? 48 89 42 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 54 24 ?? 48 89 50 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B 75 ?? 48 85 F6 0F 84 ?? ?? ?? ?? 66 66 66 0F 1F 84 ?? 00 00 00 00 48 8B 3E 48 8D 4E ?? E8 ?? ?? ?? ?? 48 8D 4E ?? 4C 89 66 ?? E8 ?? ?? ?? ?? 48 8B CE E8 ?? ?? ?? ?? 48 8B F7 48 85 FF 75 ?? E9 ?? ?? ?? ?? 48 8B 7D ?? BE FF FF FF 7F 48 85 FF 0F 84 ?? ?? ?? ?? 4C 8D 35 ?? ?? ?? ?? 66 0F 1F 84 ?? 00 00 00 00 48 8D 5F ?? 48 8B 3F 48 8D 44 24 ?? 48 3B D8 74 ?? 48 8B 45 ?? 48 39 43 ?? 74 ?? 48 8D 4C 24 ?? E8 ?? ?? ?? ?? EB ?? 48 8B 4C 24 ?? 48 8B 45 ?? 48 85 C9 75 ?? 48 85 C0 74 ?? EB ?? 48 89 41 ?? 48 8B 45 ?? 48 85 C0 74 ?? 48 8B 4C 24 ?? 48 89 48 ?? 4C 89 65 ?? 4C 89 64 24 ?? 48 8B D3 48 8D 4C 24 ?? E8 ?? ?? ?? ?? 48 8B 45 ?? 4C 89 65 ?? 4C 89 6D ?? 48 85 C0 74 ?? 48 8D 4C 24 ?? 48 89 45 ?? 48 89 4D ?? 48 8D 4D ?? 48 89 48 ?? 48 8D 45 ?? 48 89 45 ?? EB ?? 48 8D 45 ?? 48 89 45 ?? 48 8D 44 24 ?? 48 89 45 ?? 48 8B 45 ?? 48 8D 4D ?? 0F 57 C0 48 89 45 ?? 49 8B D7 4C 89 6D ?? F3 0F 7F 45 ?? 4C 89 65 ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 48 8D 4D ?? E8 ?? ?? ?? ?? 49 8B 57 ?? 48 8D 4D ?? 0F 57 C0 4C 89 75 ?? 48 83 C2 40 4C 89 65 ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8B 55 ?? 4C 8D 0D ?? ?? ?? ?? 0F 57 C0 4C 89 4D ?? 48 83 C2 18 4C 89 65 ?? 48 8D 4D ?? F3 0F 7F 45 ?? E8 ?? ?? ?? ?? 48 8B 4D ?? 48 8B 49 ??", "AI_TAR_LVMIN internal", address =>
            {
                _hookAITARLVMIN = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARLVMIN, address).Activate();
            });

            // v1.0.4 = 0x14078f9f0
            SigScan("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8D 6C 24 ?? 48 81 EC 20 01 00 00 48 8B 51 ??", "AI_TAR_MYAI internal", address =>
            {
                _hookAITARMYAI = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARMYAI, address).Activate();
            });

            // v1.0.4 = 0x140795240
            SigScan("48 89 5C 24 ?? 48 89 4C 24 ?? 55 56 57 41 54 41 55 41 56 41 57 48 8D AC 24 ?? ?? ?? ?? 48 81 EC 10 03 00 00", "AI_TAR_RND internal", address =>
            {
                _hookAITARRND = _hooks.CreateHook<TargetFunctionsBaseDelegate>(AITARRND, address).Activate();
            });

            /*SigScan("48 89 5C 24 ?? 48 89 6C 24 ?? 56 57 41 56 48 83 EC 70 44 0F B7 59 ??", "DoesUnitHaveSkillOrAccessoryGear", address => // 
            {
                _hookDoesUnitHaveSkillOrAccessoryGear = _hooks.CreateHook<doesUnitHaveSkillOrAccessoryGearDelegate>(DoesUnitHaveSkillOrAccessoryGear, address).Activate();
            });*/

            ////////////////////////////////
            ////////////////////////////////
            ////////////////////////////////
            // standalone flow functions

            var flowApi = flowFramework.GetFlowApi();

            if (_configuration._017_restoreDebugPrintingFunctions)
            {
                flowFramework.Register("PUT", 1, () =>
                {
                    LogNoPrefix(flowApi.GetIntArg(0).ToString());
                    return FlowStatus.SUCCESS;
                }, 0x0002);

                flowFramework.Register("PUTS", 1, () =>
                {
                    LogNoPrefix(flowApi.GetStringArg(0));
                    return FlowStatus.SUCCESS;
                }, 0x0003);

                flowFramework.Register("PUTF", 1, () =>
                {
                    LogNoPrefix(flowApi.GetFloatArg(0).ToString());
                    return FlowStatus.SUCCESS;
                }, 0x0004);

                flowFramework.Register("PUT_HEX", 1, () =>
                {
                    LogNoPrefix($"0x{flowApi.GetIntArg(0):X8}");
                    return FlowStatus.SUCCESS;
                });
            }

            flowFramework.Register("BTL_GET_COUNTER", 1, () =>
            {
                LogDebugFunc("BTL_GET_COUNTER called");
                
                var COUNTER = flowApi.GetIntArg(0);

                flowApi.SetReturnValue(BTL_COUNTERS[COUNTER]);

                return FlowStatus.SUCCESS;
            }, 0x0015);

            flowFramework.Register("BTL_SET_COUNTER", 2, () =>
            {
                LogDebugFunc("BTL_SET_COUNTER called");

                var COUNTER = flowApi.GetIntArg(0);
                var value = flowApi.GetIntArg(1);

                BTL_COUNTERS[COUNTER] = value;

                return FlowStatus.SUCCESS;
            }, 0x0016);

            flowFramework.Register("SET_HUMAN_LV", 2, () =>
            {
                LogDebugFunc("SET_HUMAN_LV called");

                var unitID = flowApi.GetIntArg(0);

                if (unitID != 1) return FlowStatus.SUCCESS;

                var targetLV = flowApi.GetIntArg(1);

                if (targetLV < 0 || targetLV > 100) return FlowStatus.SUCCESS;

                datUnit* Joker = _gameFunctions.getDatUnitFromPlayerID(1);

                Joker->Joker_Lv = (ushort)targetLV;
                Joker->Joker_EXP = JokerExpValues[targetLV];

                return FlowStatus.SUCCESS;
            }, 0x00D6);

            flowFramework.Register("FLAG_DATA_INPUT", 3, () =>
            {
                LogDebugFunc("FLAG_DATA_INPUT called");

                int majorID = flowApi.GetIntArg(0);
                int minorID = flowApi.GetIntArg(1);

                string flagData = $"debug/flagdata/flg_data_{majorID:D2}_{minorID:D2}.bin";
                var filename = Marshal.StringToHGlobalAnsi(flagData);

                Log($"loading debug flag data file {flagData}");

                fileHandleStruct* flagFile = _gameFunctions.file_open_simple((char*)filename)->ptrtoStruct;
                int fileStatus = _gameFunctions.fsSync(flagFile);

                while (fileStatus != 1)
                {
                    fileStatus = _gameFunctions.fsSync(flagFile);
                }

                Marshal.FreeHGlobal(filename);

                DebugFlagData* FlagData = (DebugFlagData*)flagFile->pointerToFile;

                for (int i = 0; i < 12800; i++)
                {
                    _gameFunctions.BIT_SET(i, FlagData->FlagStatus[i]);
                }

                return FlowStatus.SUCCESS;
            }, 0x01a1);

            flowFramework.Register("FLD_START_DEBUG_SCRIPT", 2, () =>
            {
                LogDebugFunc("FLD_START_DEBUG_SCRIPT called");

                int majorID = flowApi.GetIntArg(0);
                int minorID = flowApi.GetIntArg(1);

                string debugFile = $"debug/script/dbgscr_{majorID:D3}_{minorID:D3}.bf";

                Log($"loading debug script {debugFile}");

                var filename = Marshal.StringToHGlobalAnsi(debugFile);

                fileHandleStruct* targetBF = _gameFunctions.file_open_simple((char*)filename)->ptrtoStruct;
                int fileStatus = _gameFunctions.fsSync(targetBF);

                while (fileStatus != 1)
                {
                    fileStatus = _gameFunctions.fsSync(targetBF);
                }

                Marshal.FreeHGlobal(filename);

                _gameFunctions.scrRunScript(0, targetBF->pointerToFile, (nint)targetBF->bufferSize, 0);

                return FlowStatus.SUCCESS;
            }, 0x11f1);

            flowFramework.Register("SET_DBG_DAY", 3, () =>
            {
                LogDebugFunc("SET_DBG_DAY called");
                
                ushort month = (ushort)flowApi.GetIntArg(0);
                byte day = (byte)flowApi.GetIntArg(1);
                byte time = (byte)flowApi.GetIntArg(2);

                ushort totalDay = _gameFunctions.GetTotalDayFromDate(month, day);

                _gameFunctions.SetCurrentTotalDay(totalDay);
                _gameFunctions.SetCurrentTimeslot(time);

                p5rLib.FlowCaller.FAKE_DATE_RESET();

                return FlowStatus.SUCCESS;
            }, 0x63);

            flowFramework.Register("SET_SKILL_VOICELINE", 1, () =>
            {
                LogDebugFunc("SET_SKILL_VOICELINE called");

                int voiceline = flowApi.GetIntArg(0);
                datUnit* unit = GetDatUnitFromCurrentAI();

                if (voiceline > 0 && unit != null)
                {
                    _pendingSkillVoicelines[(nint)unit] = voiceline;
                }

                return FlowStatus.SUCCESS;
            }, 0x2160);

            flowFramework.Register("CALL_NAVI_DIALOGUE", 3, () =>
            {
                LogDebugFunc("CALL_NAVI_DIALOGUE called");

                int charID = flowApi.GetIntArg(0);
                int expressionID = flowApi.GetIntArg(1);
                int messageIndex = flowApi.GetIntArg(2);

                int targetBustup = _gameFunctions.GetAssistBustupID(charID, expressionID);

                if (targetBustup > -1 && messageIndex > 0)
                {
                    _gameFunctions.CallNaviDialogueImpl(targetBustup, messageIndex);
                }

                return FlowStatus.SUCCESS;
            }, 0x20d0);

            // custom flow functions

            flowFramework.Register("GET_MAXBULLETS", 1, () =>
            {
                LogDebugFunc("GET_MAXBULLETS called");

                var partyMember = flowApi.GetIntArg(0);

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                var currentBullets = PartyMember->numOfBullets;

                p5rLib.FlowCaller.BULLET_RECOVERY(partyMember);

                flowApi.SetReturnValue(PartyMember->numOfBullets);

                memory.Write<ushort>((nuint)(&PartyMember->numOfBullets), currentBullets);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_BULLETS", 1, () =>
            {
                LogDebugFunc("GET_BULLETS called");

                var partyMember = flowApi.GetIntArg(0);

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                var currentBullets = PartyMember->numOfBullets;

                flowApi.SetReturnValue(currentBullets);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_BULLETS", 2, () =>
            {
                LogDebugFunc("SET_BULLETS called");

                var partyMember = flowApi.GetIntArg(0);
                var newBullets = (ushort)flowApi.GetIntArg(1);

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                memory.Write<ushort>((nuint)(&PartyMember->numOfBullets), newBullets);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_TACTIC", 1, () =>
            {
                LogDebugFunc("GET_TACTIC called");
                var partyMember = flowApi.GetIntArg(0);

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                var currentTactics = PartyMember->TacticsState;

                flowApi.SetReturnValue(currentTactics);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_TACTIC", 2, () =>
            {
                LogDebugFunc("SET_TACTIC called");
                var partyMember = flowApi.GetIntArg(0);
                var newTactics = (ushort)flowApi.GetIntArg(1);

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                memory.Write<ushort>((nuint)(&PartyMember->TacticsState), newTactics);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_FLAGS", 3, () =>
            {
                LogDebugFunc("SET_UNIT_FLAGS called");
                int unitID = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<int>((nuint)(&currUnit->Flags), ToggleBit(currUnit->Flags, toggleFlag, onOff));

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_FLAGS", 2, () =>
            {
                LogDebugFunc("GET_UNIT_FLAGS called");
                int unitID = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                int isSet = IsBitSet(currUnit->Flags, toggleFlag);
                flowApi.SetReturnValue(isSet);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_ITEM_DROP_ITEM", 3, () =>
            {
                LogDebugFunc("SET_UNIT_ITEM_DROP_ITEM called");
                int unitID = flowApi.GetIntArg(0);
                int ItemDropSlot = flowApi.GetIntArg(1);
                int ItemID = flowApi.GetIntArg(2);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                memory.Write<short>((nuint)(&currUnit->ItemDrops[ItemDropSlot*2]), (short)ItemID);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_ITEM_DROP_PROBABILITY", 3, () =>
            {
                LogDebugFunc("SET_UNIT_ITEM_DROP_PROBABILITY called");
                int unitID = flowApi.GetIntArg(0);
                int ItemDropSlot = flowApi.GetIntArg(1);
                int itemProbability = flowApi.GetIntArg(2);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                memory.Write<short>((nuint)(&currUnit->ItemDrops[ItemDropSlot * 2 + 1]), (short)itemProbability);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ITEM_DROP_ITEM", 2, () =>
            {
                LogDebugFunc("GET_UNIT_ITEM_DROP_ITEM called");
                int unitID = flowApi.GetIntArg(0);
                int ItemDropSlot = flowApi.GetIntArg(1);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                int itemID = memory.Read<short>((nuint)(&currUnit->ItemDrops[ItemDropSlot * 2]));
                flowApi.SetReturnValue(itemID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ITEM_DROP_PROBABILITY", 2, () =>
            {
                LogDebugFunc("GET_UNIT_ITEM_DROP_PROBABILITY called");
                int unitID = flowApi.GetIntArg(0);
                int ItemDropSlot = flowApi.GetIntArg(1);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                int itemProbability = memory.Read<short>((nuint)(&currUnit->ItemDrops[ItemDropSlot * 2 + 1]));
                flowApi.SetReturnValue(itemProbability);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_EVT_ITEM", 3, () =>
            {
                LogDebugFunc("SET_UNIT_EVT_ITEM called");
                int unitID = flowApi.GetIntArg(0);
                int ItemSlot = flowApi.GetIntArg(1);
                int ItemID = flowApi.GetIntArg(2);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                memory.Write<short>((nuint)(&currUnit->EvtItemDrop[ItemSlot]), (short)ItemID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_EVT_ITEM", 2, () =>
            {
                LogDebugFunc("GET_UNIT_EVT_ITEM called");
                int unitID = flowApi.GetIntArg(0);
                int ItemSlot = flowApi.GetIntArg(1);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                int itemID = memory.Read<short>((nuint)(&currUnit->EvtItemDrop[ItemSlot]));
                flowApi.SetReturnValue(itemID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_STATUS_EFFECT", 3, () =>
            {
                LogDebugFunc("SET_STATUS_EFFECT called");
                var partyMember = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                memory.Write<int>((nuint)(&PartyMember->StatusAilments), ToggleBit((int)PartyMember->StatusAilments, toggleFlag, onOff));

                return FlowStatus.SUCCESS;
            });

            // starting reference point: https://github.com/DeathChaos25/ps3-ckit/blob/main/prx/modules/p5/EXFLW/EXFLW.c#L1432

            flowFramework.Register("SET_UNIT_ARCANA", 2, () =>
            {
                LogDebugFunc("SET_UNIT_ARCANA called");
                int unitID = flowApi.GetIntArg(0);
                byte arcana = (byte)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->Arcana), arcana);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ARCANA", 1, () =>
            {
                LogDebugFunc("GET_UNIT_ARCANA called");
                int unitID = flowApi.GetIntArg(0);
                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);
                flowApi.SetReturnValue(currUnit->Arcana);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_LEVEL", 2, () =>
            {
                LogDebugFunc("SET_UNIT_LEVEL called");
                int unitID = flowApi.GetIntArg(0);
                short tarLv = (short)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<short>((nuint)(&currUnit->UnitLv), tarLv);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_LEVEL", 1, () =>
            {
                LogDebugFunc("GET_UNIT_LEVEL called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->UnitLv);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_HP", 2, () =>
            {
                LogDebugFunc("SET_UNIT_HP called");
                int unitID = flowApi.GetIntArg(0);
                int targetHP = flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<int>((nuint)(&currUnit->HP), targetHP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_HP", 1, () =>
            {
                LogDebugFunc("GET_UNIT_HP called");
                int unitID = flowApi.GetIntArg(0);


                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->HP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_SP", 2, () =>
            {
                LogDebugFunc("SET_UNIT_SP called");
                int unitID = flowApi.GetIntArg(0);
                int targetSP = flowApi.GetIntArg(1);


                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<int>((nuint)(&currUnit->SP), targetSP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_SP", 1, () =>
            {
                LogDebugFunc("GET_UNIT_SP called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->SP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_STATS", 3, () =>
            {
                LogDebugFunc("SET_UNIT_STATS called");
                int unitID = flowApi.GetIntArg(0);
                int stat_type = flowApi.GetIntArg(1);
                byte stat_value = (byte)flowApi.GetIntArg(2);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->Stats[stat_type]), stat_value);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_STATS", 2, () =>
            {
                LogDebugFunc("GET_UNIT_STATS called");
                int unitID = flowApi.GetIntArg(0);
                int stat_type = flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->Stats[stat_type]);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_SKILL", 3, () =>
            {
                LogDebugFunc("SET_UNIT_SKILL called");
                int unitID = flowApi.GetIntArg(0);
                int skill_slot = flowApi.GetIntArg(1);
                short skill_id = (short)flowApi.GetIntArg(2);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<short>((nuint)(&currUnit->BattleSkills[skill_slot]), skill_id);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_SKILL", 2, () =>
            {
                LogDebugFunc("GET_UNIT_SKILL called");
                int unitID = flowApi.GetIntArg(0);
                int skill_slot = flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->BattleSkills[skill_slot]);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_REWARD_EXP", 2, () =>
            {
                LogDebugFunc("SET_UNIT_REWARD_EXP called");
                int unitID = flowApi.GetIntArg(0);
                short exp = (short)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<short>((nuint)(&currUnit->ExpReward), exp);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_REWARD_EXP", 1, () =>
            {
                LogDebugFunc("GET_UNIT_REWARD_EXP called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->ExpReward);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_REWARD_MONEY", 2, () =>
            {
                LogDebugFunc("SET_UNIT_REWARD_MONEY called");
                int unitID = flowApi.GetIntArg(0);
                int money = flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<int>((nuint)(&currUnit->MoneyReward), money);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_REWARD_MONEY", 1, () =>
            {
                LogDebugFunc("GET_UNIT_REWARD_MONEY called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->MoneyReward);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_ATTACK_ELEMENT", 2, () =>
            {
                LogDebugFunc("SET_UNIT_ATTACK_ELEMENT called");
                int unitID = flowApi.GetIntArg(0);
                byte element = (byte)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->AtkAttribute), element);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ATTACK_ELEMENT", 1, () =>
            {
                LogDebugFunc("GET_UNIT_ATTACK_ELEMENT called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->AtkAttribute);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_ATTACK_ACCURACY", 2, () =>
            {
                LogDebugFunc("SET_UNIT_ATTACK_ACCURACY called");
                int unitID = flowApi.GetIntArg(0);
                byte acc = (byte)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->AtkAccuracy), acc);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ATTACK_ACCURACY", 1, () =>
            {
                LogDebugFunc("GET_UNIT_ATTACK_ACCURACY called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->AtkAccuracy);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_ATTACK_DAMAGE", 2, () =>
            {
                LogDebugFunc("SET_UNIT_ATTACK_DAMAGE called");
                int unitID = flowApi.GetIntArg(0);
                short dmg = (short)flowApi.GetIntArg(1);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                memory.Write<short>((nuint)(&currUnit->AtkDamage), dmg);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_ATTACK_DAMAGE", 1, () =>
            {
                LogDebugFunc("GET_UNIT_ATTACK_DAMAGE called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = _gameFunctions.GetUnitTBL_Segment0_Entry(unitID);

                flowApi.SetReturnValue(currUnit->AtkDamage);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_PERSONA_MASK", 2, () =>
            {
                LogDebugFunc("SET_UNIT_PERSONA_MASK called");
                int unitID = flowApi.GetIntArg(0);
                short personaID = (short)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(UNIT_TBL_Section4_PTR + (long)(unitID * UNIT_TBL_Section4_EntrySize));
                memory.Write<short>(targetPTR, personaID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_PERSONA_MASK", 1, () =>
            {
                LogDebugFunc("GET_UNIT_PERSONA_MASK called");
                int unitID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(UNIT_TBL_Section4_PTR + (long)(unitID * UNIT_TBL_Section4_EntrySize));
                short personaID = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(personaID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_MODEL", 2, () =>
            {
                LogDebugFunc("SET_UNIT_MODEL called");
                int unitID = flowApi.GetIntArg(0);
                byte modelID = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(UNIT_TBL_Section4_PTR + (long)(unitID * UNIT_TBL_Section4_EntrySize + 2));
                memory.Write<byte>(targetPTR, modelID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_MODEL", 1, () =>
            {
                LogDebugFunc("GET_UNIT_MODEL called");
                int unitID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(UNIT_TBL_Section4_PTR + (long)(unitID * UNIT_TBL_Section4_EntrySize + 2));
                byte modelID = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(modelID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_AI", 2, () =>
            {
                LogDebugFunc("SET_UNIT_AI called");
                int unitID = flowApi.GetIntArg(0);
                short ai_ID = (short)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(ELSAI_TBL_Section0_PTR + (long)(unitID * ELSAI_TBL_Section0_EntrySize + 2));
                memory.Write<short>(targetPTR, ai_ID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_AI", 1, () =>
            {
                LogDebugFunc("GET_UNIT_AI called");
                int unitID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(ELSAI_TBL_Section0_PTR + (long)(unitID * ELSAI_TBL_Section0_EntrySize + 2));
                short ai_ID = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(ai_ID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_ENCOUNT_ENEMY", 3, () =>
            {
                LogDebugFunc("SET_ENCOUNT_ENEMY called");
                int encount_ID = flowApi.GetIntArg(0);
                int enemySlot = flowApi.GetIntArg(1);
                int enemyID = flowApi.GetIntArg(2);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);
                memory.Write<ushort>((nuint)(&currEnc->BattleUnitID[enemySlot]), (ushort)enemyID);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_ENCOUNT_ENEMY", 2, () =>
            {
                LogDebugFunc("GET_ENCOUNT_ENEMY called");
                int encount_ID = flowApi.GetIntArg(0);
                int enemySlot = flowApi.GetIntArg(1);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                flowApi.SetReturnValue(memory.Read<ushort>((nuint)(&currEnc->BattleUnitID[enemySlot])));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_ENCOUNT_FIELD", 3, () =>
            {
                LogDebugFunc("SET_ENCOUNT_FIELD called");
                int encount_ID = flowApi.GetIntArg(0);
                int majorID = flowApi.GetIntArg(1);
                int minorID = flowApi.GetIntArg(2);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);
                memory.Write<ushort>((nuint)(&currEnc->FieldID), (ushort)majorID);
                memory.Write<ushort>((nuint)(&currEnc->RoomID), (ushort)minorID);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_ENCOUNT_FIELD_MAJOR", 1, () =>
            {
                LogDebugFunc("GET_ENCOUNT_FIELD_MAJOR called");
                int encount_ID = flowApi.GetIntArg(0);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                flowApi.SetReturnValue(memory.Read<ushort>((nuint)(&currEnc->FieldID)));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_ENCOUNT_FIELD_MINOR", 1, () =>
            {
                LogDebugFunc("GET_ENCOUNT_FIELD_MINOR called");
                int encount_ID = flowApi.GetIntArg(0);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                flowApi.SetReturnValue(memory.Read<ushort>((nuint)(&currEnc->RoomID)));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_ENCOUNT_BGM", 2, () =>
            {
                LogDebugFunc("SET_ENCOUNT_BGM called");
                int encount_ID = flowApi.GetIntArg(0);
                int bgmID = flowApi.GetIntArg(1);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);
                memory.Write<ushort>((nuint)(&currEnc->BGMID), (ushort)bgmID);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_ENCOUNT_BGM", 1, () =>
            {
                LogDebugFunc("GET_ENCOUNT_BGM called");
                int encount_ID = flowApi.GetIntArg(0);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                flowApi.SetReturnValue(memory.Read<ushort>((nuint)(&currEnc->BGMID)));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_AFFINITY", 3, () =>
            {
                LogDebugFunc("SET_UNIT_AFFINITY called");
                int unitID = flowApi.GetIntArg(0);
                int affinity_slot = flowApi.GetIntArg(1);
                short new_affinity = (short)flowApi.GetIntArg(2);
                nuint targetPTR = (nuint)(UNIT_TBL_Section1_PTR + (long)(unitID * UNIT_TBL_Section1_EntrySize) + (long)(affinity_slot * 2));
                memory.Write<short>(targetPTR, new_affinity);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_AFFINITY", 2, () =>
            {
                LogDebugFunc("GET_UNIT_AFFINITY called");
                int unitID = flowApi.GetIntArg(0);
                int affinity_slot = flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(UNIT_TBL_Section1_PTR + (long)(unitID * UNIT_TBL_Section1_EntrySize) + (long)(affinity_slot * 2));
                short affinity_value = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(affinity_value);
                return FlowStatus.SUCCESS;
            });

            //
            // reference: https://github.com/tge-was-taken/010-Editor-Templates/blob/master/templates/p5r_tbl.bt
            //

            flowFramework.Register("SET_SKILL_ELEMENT", 2, () =>
            {
                LogDebugFunc("SET_SKILL_ELEMENT called");
                int skill_ID = flowApi.GetIntArg(0);
                byte element = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize));
                memory.Write<byte>(targetPTR, element);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_ELEMENT", 1, () =>
            {
                LogDebugFunc("GET_SKILL_ELEMENT called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize));
                byte element = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(element);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_PASSIVE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_PASSIVE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte isPassive = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize + 1));
                memory.Write<byte>(targetPTR, isPassive);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_PASSIVE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_PASSIVE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize + 1));
                byte isPassive = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(isPassive);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_INHERITABLE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_INHERITABLE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte isInherit = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize + 2));
                memory.Write<byte>(targetPTR, isInherit);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_INHERITABLE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_INHERITABLE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section0_PTR + (long)(skill_ID * SKILL_TBL_Section0_EntrySize + 2));
                byte isInherit = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(isInherit);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_AREA_USABLE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_AREA_USABLE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte area_val = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 5));
                memory.Write<byte>(targetPTR, area_val);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_AREA_USABLE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_AREA_USABLE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 5));
                byte area_val = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(area_val);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_DAMAGE_STAT", 2, () =>
            {
                LogDebugFunc("SET_SKILL_DAMAGE_STAT called");
                int skill_ID = flowApi.GetIntArg(0);
                byte stat_type = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 6));
                memory.Write<byte>(targetPTR, stat_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_DAMAGE_STAT", 1, () =>
            {
                LogDebugFunc("GET_SKILL_DAMAGE_STAT called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 6));
                byte stat_type = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(stat_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_COST_TYPE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_COST_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte cost_type = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 7));
                memory.Write<byte>(targetPTR, cost_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_COST_TYPE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_COST_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 7));
                byte cost_type = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(cost_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_COST", 2, () =>
            {
                LogDebugFunc("SET_SKILL_COST called");
                int skill_ID = flowApi.GetIntArg(0);
                short cost = (short)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 8));
                memory.Write<short>(targetPTR, cost);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_COST", 1, () =>
            {
                LogDebugFunc("GET_SKILL_COST called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 8));
                short cost = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(cost);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_TARGETING_TYPE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_TARGETING_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte tar_type = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 12));
                memory.Write<byte>(targetPTR, tar_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_TARGETING_TYPE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_TARGETING_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 12));
                byte tar_type = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(tar_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_TARGETS", 2, () =>
            {
                LogDebugFunc("SET_SKILL_TARGETS called");
                int skill_ID = flowApi.GetIntArg(0);
                byte tar = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 13));
                memory.Write<byte>(targetPTR, tar);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_TARGETS", 1, () =>
            {
                LogDebugFunc("GET_SKILL_TARGETS called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 13));
                byte tar = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(tar);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_ACCURACY", 2, () =>
            {
                LogDebugFunc("SET_SKILL_ACCURACY called");
                int skill_ID = flowApi.GetIntArg(0);
                byte acc = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 20));
                memory.Write<byte>(targetPTR, acc);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_ACCURACY", 1, () =>
            {
                LogDebugFunc("GET_SKILL_ACCURACY called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 20));
                byte acc = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(acc);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_MIN_HITS", 2, () =>
            {
                LogDebugFunc("SET_SKILL_MIN_HITS called");
                int skill_ID = flowApi.GetIntArg(0);
                byte min_hits_amt = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 21));
                memory.Write<byte>(targetPTR, min_hits_amt);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_MIN_HITS", 1, () =>
            {
                LogDebugFunc("GET_SKILL_MIN_HITS called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 21));
                byte min_hits_amt = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(min_hits_amt);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_MAX_HITS", 2, () =>
            {
                LogDebugFunc("SET_SKILL_MAX_HITS called");
                int skill_ID = flowApi.GetIntArg(0);
                byte max_hits_amt = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 22));
                memory.Write<byte>(targetPTR, max_hits_amt);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_MAX_HITS", 1, () =>
            {
                LogDebugFunc("GET_SKILL_MAX_HITS called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 22));
                byte max_hits_amt = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(max_hits_amt);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_DAMAGE_HEALING_TYPE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_DAMAGE_HEALING_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte val = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 23));
                memory.Write<byte>(targetPTR, val);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_DAMAGE_HEALING_TYPE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_DAMAGE_HEALING_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 23));
                byte val = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(val);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_DAMAGE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_DAMAGE called");
                int skill_ID = flowApi.GetIntArg(0);
                short dmg = (short)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 24));
                memory.Write<short>(targetPTR, dmg);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_DAMAGE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_DAMAGE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 24));
                short dmg = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(dmg);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_DEPLETE_SP", 2, () =>
            {
                LogDebugFunc("SET_SKILL_DEPLETE_SP called");
                int skill_ID = flowApi.GetIntArg(0);
                byte SP = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 26));
                memory.Write<byte>(targetPTR, SP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_DEPLETE_SP", 1, () =>
            {
                LogDebugFunc("GET_SKILL_DEPLETE_SP called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 26));
                byte SP = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(SP);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_CRIT_CHANCE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_CRIT_CHANCE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte crit_chance = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 45));
                memory.Write<byte>(targetPTR, crit_chance);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_CRIT_CHANCE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_CRIT_CHANCE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 45));
                byte crit_chance = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(crit_chance);
                return FlowStatus.SUCCESS;
            });


            // https://i.imgur.com/Cm13zBQ.gif my reaction to this function
            flowFramework.Register("UNIT_CLEAR_ANALYSIS", 1, () =>
            {
                LogDebugFunc("UNIT_CLEAR_ANALYSIS called");
                int enemy_ID = flowApi.GetIntArg(0);

                for (int bitIndex = 0; bitIndex < 11; bitIndex++)
                {
                    WriteEnemyBit(ENEMY_ANALYSIS_DATA_PTR, enemy_ID, bitIndex, false);
                }

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_ENCOUNT_FLAG", 3, () =>
            {
                LogDebugFunc("SET_ENCOUNT_FLAG called");
                int encount_ID = flowApi.GetIntArg(0);
                int toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                memory.Write<int>((nuint)(&currEnc->flags), ToggleBit((int)currEnc->flags, toggleFlag, onOff));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_ENCOUNT_FLAG", 2, () =>
            {
                LogDebugFunc("GET_ENCOUNT_FLAG called");
                int encount_ID = flowApi.GetIntArg(0);
                int toggleFlag = flowApi.GetIntArg(1);

                encounterIDTBL* currEnc = _gameFunctions.GetEncounterTBLData(encount_ID);

                int flags = memory.Read<int>((nuint)(&currEnc->flags));

                flowApi.SetReturnValue(IsBitSet(flags, toggleFlag));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_BATTLE_FLAG", 3, () =>
            {
                LogDebugFunc("SET_BATTLE_FLAG called");
                var partyMember = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }

                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                memory.Write<int>((nuint)(&PartyMember->Flags), ToggleBit((int)PartyMember->Flags, toggleFlag, onOff));

                return FlowStatus.SUCCESS;
            }, 0x2550);

            flowFramework.Register("GET_BATTLE_FLAG", 2, () =>
            {
                LogDebugFunc("GET_BATTLE_FLAG called");
                var partyMember = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                bool isValid = partyMember >= 1 && partyMember <= 10;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }
                datUnit* PartyMember = _gameFunctions.getDatUnitFromPlayerID((ushort)partyMember);
                int flags = memory.Read<int>((nuint)(&PartyMember->Flags));
                flowApi.SetReturnValue(IsBitSet(flags, toggleFlag));
                return FlowStatus.SUCCESS;
            }, 0x2551);

            flowFramework.Register("SET_SKILL_EFFECT_TYPE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_EFFECT_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte eff_type = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 30));
                memory.Write<byte>(targetPTR, eff_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_EFFECT_TYPE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_EFFECT_TYPE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 30));
                byte eff_type = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(eff_type);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_EFFECT_CHANCE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_EFFECT_CHANCE called");
                int skill_ID = flowApi.GetIntArg(0);
                byte eff_chance = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 31));
                memory.Write<byte>(targetPTR, eff_chance);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_EFFECT_CHANCE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_EFFECT_CHANCE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 31));
                byte eff_chance = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(eff_chance);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_EFFECT_EXTRA", 2, () =>
            {
                LogDebugFunc("SET_SKILL_EFFECT_EXTRA called");
                int skill_ID = flowApi.GetIntArg(0);
                byte eff_duration = (byte)flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 44));
                memory.Write<byte>(targetPTR, eff_duration);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_EFFECT_EXTRA", 1, () =>
            {
                LogDebugFunc("GET_SKILL_EFFECT_EXTRA called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 44));
                byte eff_duration = memory.Read<byte>(targetPTR);
                flowApi.SetReturnValue(eff_duration);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_EFFECT", 3, () =>
            {
                LogDebugFunc("SET_SKILL_EFFECT called");
                int skill_ID = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 32));
                long eff_bitfield = memory.Read<long>(targetPTR);
                memory.Write<long>(targetPTR, ToggleBit(eff_bitfield, toggleFlag, onOff));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_EFFECT", 2, () =>
            {
                LogDebugFunc("GET_SKILL_EFFECT called");
                int skill_ID = flowApi.GetIntArg(0);
                var toggleFlag = flowApi.GetIntArg(1);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 32));
                long eff_bitfield = memory.Read<long>(targetPTR);
                flowApi.SetReturnValue(IsBitSet(eff_bitfield, toggleFlag));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("AI_SET_FLAG", 2, () =>
            {
                LogDebugFunc("AI_SET_FLAG called");
                bool isValid = (nint)GetDatUnitFromCurrentAI() > 0;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }

                var toggleFlag = flowApi.GetIntArg(0);
                bool onOff = flowApi.GetIntArg(1) > 0;

                datUnit* currEnemy = GetDatUnitFromCurrentAI();
                memory.Write<int>((nuint)(&currEnemy->Flags), ToggleBit((int)currEnemy->Flags, toggleFlag, onOff));

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("AI_GET_FLAG", 1, () =>
            {
                LogDebugFunc("AI_GET_FLAG called");
                bool isValid = (nint)GetDatUnitFromCurrentAI() > 0;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }
                var toggleFlag = flowApi.GetIntArg(0);
                datUnit* currEnemy = GetDatUnitFromCurrentAI();
                int flags = (int)currEnemy->Flags;
                flowApi.SetReturnValue(IsBitSet(flags, toggleFlag));
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("AI_SET_LV", 1, () =>
            {
                LogDebugFunc("AI_SET_LV called");
                bool isValid = (nint)GetDatUnitFromCurrentAI() > 0;
                if (!isValid)
                {
                    return FlowStatus.SUCCESS;
                }
                ushort targetLV = (ushort)flowApi.GetIntArg(0);
                datUnit* currEnemy = GetDatUnitFromCurrentAI();

                memory.Write<ushort>((nuint)(&currEnemy->Joker_Lv), targetLV);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("AI_GET_LV", 0, () =>
            {
                LogDebugFunc("AI_GET_LV called");
                bool isValid = (nint)GetDatUnitFromCurrentAI() > 0;
                if (!isValid)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }
                datUnit* currEnemy = GetDatUnitFromCurrentAI();
                ushort lv = memory.Read<ushort>((nuint)(&currEnemy->Joker_Lv));
                flowApi.SetReturnValue(lv);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_SKILL_JYOKYO_MESSAGE", 2, () =>
            {
                LogDebugFunc("SET_SKILL_JYOKYO_MESSAGE called");
                int skill_ID = flowApi.GetIntArg(0);
                short messID = (short)flowApi.GetIntArg(1);

                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 42)); // 0x2A

                memory.Write<short>(targetPTR, messID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_JYOKYO_MESSAGE", 1, () =>
            {
                LogDebugFunc("GET_SKILL_JYOKYO_MESSAGE called");
                int skill_ID = flowApi.GetIntArg(0);
                nuint targetPTR = (nuint)(SKILL_TBL_Section1_PTR + (long)(skill_ID * SKILL_TBL_Section1_EntrySize + 42)); // 0x2A
                short messID = memory.Read<short>(targetPTR);
                flowApi.SetReturnValue(messID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_VOICE_ID", 2, () =>
            {
                LogDebugFunc("SET_UNIT_VOICE_ID called");
                int unitID = flowApi.GetIntArg(0);
                byte voiceID = (byte)flowApi.GetIntArg(1);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->VoiceID), voiceID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_VOICE_ID", 1, () =>
            {
                LogDebugFunc("GET_UNIT_VOICE_ID called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                flowApi.SetReturnValue(currUnit->VoiceID);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_TALK_PERSONALITY", 2, () =>
            {
                LogDebugFunc("SET_UNIT_TALK_PERSONALITY called");
                int unitID = flowApi.GetIntArg(0);
                byte talktype = (byte)flowApi.GetIntArg(1);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->TALK_PERSON), talktype);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_TALK_PERSONALITY", 1, () =>
            {
                LogDebugFunc("GET_UNIT_TALK_PERSONALITY called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                flowApi.SetReturnValue(currUnit->TALK_PERSON);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SET_UNIT_VOICE_ABC", 2, () =>
            {
                LogDebugFunc("SET_UNIT_VOICE_ABC called");
                int unitID = flowApi.GetIntArg(0);
                byte abc = (byte)flowApi.GetIntArg(1);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                memory.Write<byte>((nuint)(&currUnit->VoicePackABC), abc);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_UNIT_VOICE_ABC", 1, () =>
            {
                LogDebugFunc("GET_UNIT_VOICE_ABC called");
                int unitID = flowApi.GetIntArg(0);

                var currUnit = GetUnitTBL_Segment3_Entry(unitID);

                flowApi.SetReturnValue(currUnit->VoicePackABC);
                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("BTL_SET_ENEMY_FLAG", 3, () =>
            {
                LogDebugFunc("BTL_SET_ENEMY_FLAG called");
                
                int unitID = flowApi.GetIntArg(0);
                int toggleFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                List<nint> datUnits = GetDatUnitOfTypeAndIDFromPackage(GetPackageFromScriptContext(), 2, (ushort)unitID);

                foreach (nint datUnitPtr in datUnits)
                {
                    if (datUnitPtr == 0)
                    {
                        continue;
                    }
                    datUnit* currUnit = (datUnit*)datUnitPtr;
                    memory.Write<int>((nuint)(&currUnit->Flags), ToggleBit((int)currUnit->Flags, toggleFlag, onOff));
                }

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("BTL_GET_ENEMY_FLAG", 2, () =>
            {
                LogDebugFunc("BTL_GET_ENEMY_FLAG called");
                
                int unitID = flowApi.GetIntArg(0);
                int toggleFlag = flowApi.GetIntArg(1);

                List<nint> datUnits = GetDatUnitOfTypeAndIDFromPackage(GetPackageFromScriptContext(), 2, (ushort)unitID);

                if (datUnits.Count == 0)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }

                foreach (nint datUnitPtr in datUnits)
                {
                    if (datUnitPtr == 0)
                    {
                        continue;
                    }
                    datUnit* currUnit = (datUnit*)datUnitPtr;
                    int flags = memory.Read<int>((nuint)(&currUnit->Flags));

                    flowApi.SetReturnValue(IsBitSet(flags, toggleFlag));
                }

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("BTL_SET_ENEMY_STATUS", 3, () =>
            {
                LogDebugFunc("BTL_SET_ENEMY_STATUS called");
                
                int unitID = flowApi.GetIntArg(0);
                int statusFlag = flowApi.GetIntArg(1);
                bool onOff = flowApi.GetIntArg(2) > 0;

                List<nint> datUnits = GetDatUnitOfTypeAndIDFromPackage(GetPackageFromScriptContext(), 2, (ushort)unitID);

                if (datUnits.Count == 0)
                {
                    return FlowStatus.SUCCESS;
                }

                foreach (nint datUnitPtr in datUnits)
                {
                    if (datUnitPtr == 0)
                    {
                        continue;
                    }
                    datUnit* currUnit = (datUnit*)datUnitPtr;
                    memory.Write<int>((nuint)(&currUnit->StatusAilments), ToggleBit((int)currUnit->StatusAilments, statusFlag, onOff));
                }

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("BTL_GET_ENEMY_STATUS", 2, () =>
            {
                LogDebugFunc("BTL_GET_ENEMY_STATUS called");
                
                int unitID = flowApi.GetIntArg(0);
                int statusFlag = flowApi.GetIntArg(1);
                List<nint> datUnits = GetDatUnitOfTypeAndIDFromPackage(GetPackageFromScriptContext(), 2, (ushort)unitID);

                if (datUnits.Count == 0)
                {
                    flowApi.SetReturnValue(0);
                    return FlowStatus.SUCCESS;
                }

                foreach (nint datUnitPtr in datUnits)
                {
                    if (datUnitPtr == 0)
                    {
                        continue;
                    }
                    datUnit* currUnit = (datUnit*)datUnitPtr;
                    int statusAilments = memory.Read<int>((nuint)(&currUnit->StatusAilments));
                    flowApi.SetReturnValue(IsBitSet(statusAilments, statusFlag));
                }

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SELTEX_FORCE", 1, () =>
            {
                LogDebugFunc("SELTEX_FORCE called");

                CurrentJokerPortraitID_Forced = flowApi.GetIntArg(0);
                ForcedJokerPortraits.Enqueue(CurrentJokerPortraitID_Forced);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("SELTEX_FORCE_CLEAR", 0, () =>
            {
                LogDebugFunc("SELTEX_FORCE_CLEAR called");

                ForcedJokerPortraits.Clear();

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("AI_ACT_ITEM", 1, () =>
            {
                CurrentAIStruct* UnitAI = GetCurrentAIStruct();

                int itemID = flowApi.GetIntArg(0);

                LogDebugFunc($"AI_ACT_ITEM called for item 0x{itemID:x4}");

                UnitAI->skillID = itemID + 0x3000;
                UnitAI->act_type = 2; // item use type

                flowApi.SetReturnValue(itemID);

                return FlowStatus.SUCCESS;
            });

            flowFramework.Register("GET_SKILL_FROM_ITEM", 1, () =>
            {
                int itemID = flowApi.GetIntArg(0);

                int returnVal = _gameFunctions.GetSkillIDFromItemID((ushort)itemID);

                LogNoPrefix($"GET_SKILL_FROM_ITEM 0x{itemID:x4} -> {returnVal}");

                flowApi.SetReturnValue(returnVal);

                return FlowStatus.SUCCESS;
            });
        }

        public static unsafe int HookCalendarTransPlayKnifeSfx(CalendarTransStruct* a1)
        {
            if (a1 == null)
            {
                return _hook_calendar_trans_play_knife_sfx.OriginalFunction(a1);
            }

            int result = _hook_calendar_trans_play_knife_sfx.OriginalFunction(a1);

            if (a1->announceState == 2)
            {
                isDayAnnounced = false;
            }
            else if (a1->announceState == 3 && !isDayAnnounced)
            {
                if (a1->isCallingCard == 5)
                {
                    _gameFunctions.playSingleWordCue(51); // It's Showtime!
                }
                else
                {
                    int[] dayMapping = { 4, 5, 6, 0, 1, 2, 3 };
                    int Variation = _gameFunctions.RandomIntBetween(0, 1);
                    int DayOfWeek = _gameFunctions.GetTotalDays() % 7;
                    // Log($"HookCalendarTransPlayKnifeSfx: DayOfWeek {_gameFunctions.GetTotalDays()}, Struct Test {_gameFunctions.GetTotalDaysStruct()->CurrentTotalDay}");
                    int mappedDayOfWeek = dayMapping[DayOfWeek];
                    int DayCue = 120 + Variation + (mappedDayOfWeek * 2);
                    _gameFunctions.playSingleWordCue(DayCue);
                }
                isDayAnnounced = true;
            }
            return result;
        }

        private const short MIN_CHAR_ID = 1;
        private const short MAX_CHAR_ID = 10;
        private const ushort PHANTOM_THIEF_DEFAULT = 51;
        private const ushort PHANTOM_THIEF_DEFAULT_DARK_SUIT = 52;

        public static unsafe int GetUnitModelId(ushort characterId, ushort modelId, ushort subID, ushort a4, ushort a5)
        {
            LogDebugFunc($"GetUnitModelId called: characterId {characterId}, modelId {modelId}, subID {subID}");

            if (characterId < MIN_CHAR_ID || characterId > MAX_CHAR_ID || !_configuration._010_enableCutsceneOutfits || modelId < PHANTOM_THIEF_DEFAULT)
            {
                return _hookGetUnitModelID.OriginalFunction(characterId, modelId, subID, a4, a5);
            }

            for (int i = 0; i < 6; i++)
            {
                if (modelId == CharModelReplacementTable[characterId, i])
                {
                    ushort newId = (ushort)_hookGetUnitModelID.OriginalFunction(characterId, 50, 0, a4, a5);

                    if (newId != PHANTOM_THIEF_DEFAULT && newId != PHANTOM_THIEF_DEFAULT_DARK_SUIT && newId > 0)
                    {
                        LogDebug($"GetUnitModelId: Replacing model ID {modelId} for character {characterId} with new ID {newId}");
                        return newId;
                    }
                    break;
                }
            }

            return _hookGetUnitModelID.OriginalFunction(characterId, modelId, subID, a4, a5);
        }

        public static unsafe nint LoadResourceImpl(
            ushort type, byte a2, ushort index, ushort major, byte minor, byte sub, short a7, nint a8, ushort a9, short a10)
        {
            LogDebug($"LoadResourceImpl: type {type}, a2 {a2}, index {index}, major {major}, minor {minor}, sub {sub}, a7 {a7}, a8 {a8}, a9 {a9}, a10 {a10}");
            if (type == 2 || type == 5)
            {
                if (major >= MIN_CHAR_ID && major <= MAX_CHAR_ID)
                {
                    if (minor == 48 && _configuration._011_randomTitle)
                    {
                        LogDebug($"LoadResourceImpl Called; Replacing Title Screen Sub model ID for character {major:d2}");
                        sub = rndTitle;
                    }
                    else if (minor >= 51 && _configuration._010_enableCutsceneOutfits)
                    {
                        LogDebug($"LoadResourceImpl Called; checking model ID {minor} for character {major:d2} to see if it will be replaced");
                        for (int i = 0; i < 6; i++)
                        {
                            if (minor == CharModelReplacementTable[major, i])
                            {
                                ushort newId = (ushort)GetUnitModelId(major, 50, 0, 0, 0);
                                if (newId != 51 && newId != 52)
                                {
                                    minor = (byte)newId;
                                }
                            }
                        }
                    }
                }
            }

            return _hookLoadResourceImpl.OriginalFunction(type, a2, index, major, minor, sub, a7, a8, a9, a10);
        }

        public static nint SetTitleBGMFunc(TitleScreenStruct* a1)
        {
            nint result = _hookSetTitleBGM.OriginalFunction(a1);

            if (a1->PtrToSub1->StateID == 7)
            {
                var memory = Memory.Instance;

                int rndBGM = rndTitle;

                while (rndBGM == rndTitle)
                {
                    rndTitle = (byte)_gameFunctions.RandomIntBetween(0, 2);
                }

                if (rndBGM == 1)
                {
                    memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)101));              // Cue 101, P5 title screen
                }
                else if (rndBGM == 2)
                {
                    memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)10999));     // Cue 10999, P5S title screen
                }
                else
                {
                    memory.SafeWrite((nuint)TitleBGMAddr, BitConverter.GetBytes((uint)901)); // Cue 901, P5R title screen
                }
            }

            return result;
        }

        public static unsafe int UnitTurnStart(StructD* a1, nint a2, nint a3, nint a4)
        {
            LogDebugFunc("UnitTurnStart called");
            
            if (a1 == null || a1->nextPTR == null || a1->nextPTR->datUnitPtr == null) return _hookUnitTurnStart.OriginalFunction(a1, a2, a3, a4);

            if (a1->nextPTR->datUnitPtr->unitType == 1)
            {
                uint targetColor = 0xFF0000FF;
                switch (a1->nextPTR->datUnitPtr->unitID)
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

                var memory = Memory.Instance;
                memory.SafeWrite((nuint)PlayerOutlineColorAddr + 6, GetBytesBigEndian(targetColor));
            }

            return _hookUnitTurnStart.OriginalFunction(a1, a2, a3, a4);
        }

        public static unsafe void CheckShaderExists(nint a1)
        {
            if (a1 == 0)
            {
                Log("Warning: Using default shader as backup due to missing shader\n");
                return;
            }

            _hookCheckShaderExists.OriginalFunction(a1);
        }

        public unsafe void checkHasEnemyDDSBossName(EnemyPersonaFunctionStruct3* a1)
        {
            LogDebugFunc($"checkHasEnemyDDSBossName called; a1 is 0x{(nint)a1:X8}");

            // a1 is the analyze screen's btlEnemyAnalyzeData: int count at +0x08, datUnit* units[5] at +0x10.
            // The original function loads one boss-name DDS per entry of exactly this list, so read the IDs
            // from it rather than from the battle package (same layout in v1.0.1 and v1.0.4).
            short[] enemyIDs = new short[5];

            if (a1 != null)
            {
                int count = *(int*)((byte*)a1 + 0x08);
                datUnit** units = (datUnit**)((byte*)a1 + 0x10);

                for (int i = 0; i < 5 && i < count; i++)
                {
                    enemyIDs[i] = units[i] != null ? (short)units[i]->unitID : (short)0;
                }
            }

            Memory memory = Memory.Instance;

            if (enemyIDs[0] > 0 && IsBitSet(_gameFunctions.GetUnitTBL_Segment0_Entry(enemyIDs[0])->Flags, 31) > 0)
            {
                memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 4, BitConverter.GetBytes(enemyIDs[0]));
            }
            else memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 4, BitConverter.GetBytes((short)201));

            if (enemyIDs[1] > 0 && IsBitSet(_gameFunctions.GetUnitTBL_Segment0_Entry(enemyIDs[1])->Flags, 31) > 0)
            {
                memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 4 + 2, BitConverter.GetBytes(enemyIDs[1]));
            }
            else memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 4 + 2, BitConverter.GetBytes((short)202));

            if (enemyIDs[2] > 0 && IsBitSet(_gameFunctions.GetUnitTBL_Segment0_Entry(enemyIDs[2])->Flags, 31) > 0)
            {
                memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 4, BitConverter.GetBytes(enemyIDs[2]));
            }
            else memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 4, BitConverter.GetBytes((short)206));

            if (enemyIDs[3] > 0 && IsBitSet(_gameFunctions.GetUnitTBL_Segment0_Entry(enemyIDs[3])->Flags, 31) > 0)
            {
                memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 4 + 2, BitConverter.GetBytes(enemyIDs[3]));
            }
            else memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 4 + 2, BitConverter.GetBytes((short)207));

            if (enemyIDs[4] > 0 && IsBitSet(_gameFunctions.GetUnitTBL_Segment0_Entry(enemyIDs[4])->Flags, 31) > 0)
            {
                memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 8 + 4, BitConverter.GetBytes(enemyIDs[4]));
            }
            else memory.SafeWrite((nuint)EnemyAnalyzeIDsAddress + 8 + 8 + 4, BitConverter.GetBytes((short)208));

            _hookcheckHasEnemyDDSBossName.OriginalFunction(a1);
        }

        public static unsafe bool checkHasEnemyDDSBossNameOld(ushort a1)
        {
            LogDebugFunc($"checkHasEnemyDDSBossNameOld called for enemy {a1}");
            if (a1 > 0)
            {
                int unitFlags = _gameFunctions.GetUnitTBL_Segment0_Entry(a1)->Flags;
                Log($"DDS Has Boss Name function checked for enemy {a1} with unit tbl flags 0x{unitFlags:X8}\n");
                if (IsBitSet(unitFlags, 31) != 0)
                {
                    LogDebug($"DDS Boss Name patch applied for enemy {a1}\n");
                    return true;
                }
            }
            return _hookcheckHasEnemyDDSBossNameOld.OriginalFunction(a1);
        }

        public static unsafe void CombineColorBytes(nint a1, SoundBank_Struct* a2, nint a3)
        {
            a2->Field000 = (int)ByteswapUlong((uint)CombineBytes(_configuration._031_JokerColor_R, _configuration._031_JokerColor_G, _configuration._031_JokerColor_B));

            _hookCombineColorBytes.OriginalFunction(a1, a2, a3);
        }

        public static unsafe int GetJyokyoHelpMessageNo(nint a1, short skillID, nint a3, ushort a4)
        {
            LogDebugFunc("GetJyokyoHelpMessageNo called");

            int result = _hookGetJyokyoHelpMessageNo.OriginalFunction(a1, skillID, a3, a4);

            if (skillID <= 0 || SKILL_TBL_Section1_PTR == 0)
            {
                return result;
            }

            var skill = (SkillTBL_ActiveSkill*)(SKILL_TBL_Section1_PTR + skillID * SKILL_TBL_Section1_EntrySize);

            if (skill->datJyokyoHelpID > 0)
            {
                LogDebug($"Skill {skillID} using datJyokyoHelp message {skill->datJyokyoHelpID}");
                result = skill->datJyokyoHelpID;
            }

            return result;
        }

        private static readonly string[] GameLanguages = { "EN", "FR", "IT", "DE", "ES", "PT", "RU", "JP", "TC", "SC", "KR" };

        public static unsafe nint FillSupportFields(nint a1, nint messageScript, int naviID)
        {
            LogDebugFunc("FillSupportFields called");

            short language = _gameFunctions.GetUserLang();

            if (naviID == 0 || language < 0 || language >= GameLanguages.Length)
            {
                return _hookFillSupportFields.OriginalFunction(a1, messageScript, naviID);
            }

            string naviFile = $"battle/message/{GameLanguages[language]}/navi_{naviID:D2}.bmd";
            nint filename = Marshal.StringToHGlobalAnsi(naviFile);

            fileHandleStruct* naviMessages = _gameFunctions.file_open_simple((char*)filename)->ptrtoStruct;

            int fileStatus = 0;
            if (naviMessages != null)
            {
                // 0 = still loading, 1 = loaded, -1 = failed
                do
                {
                    fileStatus = _gameFunctions.fsSync(naviMessages);
                } while (fileStatus == 0);
            }

            Marshal.FreeHGlobal(filename);

            if (fileStatus != 1)
            {
                return _hookFillSupportFields.OriginalFunction(a1, messageScript, naviID);
            }

            LogDebug($"Loading external navi file {naviFile}");

            return _hookFillSupportFields.OriginalFunction(a1, naviMessages->pointerToFile, naviID);
        }

        private static unsafe nint MergeUseSkillSlots(nint vtableReference)
        {
            var vtable = (CombatVoiceVTable*)GetGlobalAddress(vtableReference + 3);
            nint useSkill = vtable->UseSkill2;

            Memory.Instance.SafeWrite((nuint)(&vtable->UseSkill), BitConverter.GetBytes((long)useSkill));
            return useSkill;
        }

        private static unsafe bool TryPlaySkillVoiceline(CueIDThingy* a1, nint a2)
        {
            if (!_pendingSkillVoicelines.TryRemove((nint)a1->PointerToStruct->datUnitPtr, out int voiceline))
            {
                return false;
            }

            LogDebug($"Playing custom skill voiceline {voiceline}");

            _gameFunctions.LoadSoundByCueIDCombatVoice((nint)a1, a2, voiceline, 0);
            return true;
        }

        public static unsafe void DarkechiVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID)
        {
            LogDebugFunc("DarkechiVoiceUseSkill called");

            if (!TryPlaySkillVoiceline(a1, a2))
            {
                _hookDarkechiVoiceUseSkill.OriginalFunction(a1, a2, skillID);
            }
        }

        public static unsafe void PartyVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID, byte a4, byte a5)
        {
            LogDebugFunc("PartyVoiceUseSkill called");

            if (!TryPlaySkillVoiceline(a1, a2))
            {
                _hookPartyVoiceUseSkill.OriginalFunction(a1, a2, skillID, a4, a5);
            }
        }

        public static unsafe void JokerVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID)
        {
            LogDebugFunc("JokerVoiceUseSkill called");

            if (!TryPlaySkillVoiceline(a1, a2))
            {
                _hookJokerVoiceUseSkill.OriginalFunction(a1, a2, skillID);
            }
        }

        public static unsafe void MarukiVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID)
        {
            LogDebugFunc("MarukiVoiceUseSkill called");

            if (TryPlaySkillVoiceline(a1, a2))
            {
                return;
            }

            uint unitID = a1->PointerToStruct->datUnitPtr->unitID;

            if (unitID == 0x1F6 || unitID == 0x1F7)
            {
                _hookMarukiVoiceUseSkill.OriginalFunction(a1, a2, skillID);
            }
            else
            {
                // custom bosses use this voice type, give them a default line
                _gameFunctions.LoadSoundByCueIDCombatVoice((nint)a1, a2, _gameFunctions.RandomIntBetween(2, 5), 0);
            }
        }

        public static unsafe void MakotoVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID)
        {
            LogDebugFunc("MakotoVoiceUseSkill called");

            if (!TryPlaySkillVoiceline(a1, a2))
            {
                _hookMakotoVoiceUseSkill.OriginalFunction(a1, a2, skillID);
            }
        }

        public static unsafe void YuVoiceUseSkill(CueIDThingy* a1, nint a2, ushort skillID)
        {
            LogDebugFunc("YuVoiceUseSkill called");

            if (!TryPlaySkillVoiceline(a1, a2))
            {
                _hookYuVoiceUseSkill.OriginalFunction(a1, a2, skillID);
            }
        }

        public static unsafe void JokerVoiceSayPersonaName(CueIDThingy* a1, nint a2)
        {
            LogDebugFunc("JokerVoiceSayPersonaName called");

            if (_gameFunctions.RandomIntBetween(0, 100) > 30)
            {
                _hookJokerVoiceSayPersonaName.OriginalFunction(a1, a2);
            }
            else
            {
                _gameFunctions.LoadSoundByCueIDCombatVoice((nint)a1, a2, 213, 0); // "Persona Change!"
            }
        }

        public unsafe bool AreBattleUnitsDead(Participate* a1)
        {
            bool jokerDead = isDatUnitDead(1);
            bool anyPartyAlive = !isDatUnitDead(_gameFunctions.GetPlayerIDFromPartySlot(1)) ||
                                 !isDatUnitDead(_gameFunctions.GetPlayerIDFromPartySlot(2)) ||
                                 !isDatUnitDead(_gameFunctions.GetPlayerIDFromPartySlot(3));

            bool original = _hookAreBattleUnitsDead.OriginalFunction(a1);
            bool result = original;
            bool isEnemy = isCurrentParticipateFromEnemy(a1);

            if (isEnemy)
            {
                if (GetNumberOfEnemyUnitsAlive(a1) == 0)
                {
                    if (jokerDead)
                    {
                        CheckJokerDeadAndRevive();
                    }
                    result = true;
                }
            }
            else
            {
                if (jokerDead)
                {
                    if (anyPartyAlive)
                    {
                        result = false;
                    }
                    else
                    {
                        result = true;
                    }
                }
            }

            // Fix for "dead units still take a turn".
            //
            // Setting Bit27 or Bit28 of Participate.Field08 to 1 will cause the unit to be skipped in the turn order.
            // We use Bit 28 rather than 27 because the engine uses Bit 27 in the formation code, which would cause 
            // a visual bug where the dead unit was not considered part of the formation and their position could be
            // used by a unit that was alive, causing an overlap of models
            if (!isEnemy && a1 != null)
            {
                uint* field08 = (uint*)((byte*)a1 + 0x08);

                if (original && !result)
                {
                    *field08 |= 0x10000000u;   // unit is dead, we return alive, this causes the bug and they gain a turn -> force-skip to prevent bug
                    _skipFlagged[(nint)a1] = 0;
                }
                else if (!original && _skipFlagged.TryRemove((nint)a1, out _))
                {
                    // the game does not clear this bit when a unit is revived after we forcefully enabled it
                    // so we need to clear it here to prevent the unit from being skipped in the turn order
                    *field08 &= ~0x10000000u;
                }
            }

            return result;
        }

        public static readonly IntQueue ForcedJokerPortraits = new IntQueue("ForcedJokerPortraits");

        public unsafe void JokerPortraitSelect(JokerPortraitSelectStruct* a1)
        {
            bool wasForced = false;
            int forcedPortraitId = 0;

            // Check if we have any forced portraits in the specific queue
            if (ForcedJokerPortraits.TryDequeue(out forcedPortraitId))
            {
                LogDebug($"Joker Dialogue Select cutin forced to ID {forcedPortraitId:D3} (Queue remaining: {ForcedJokerPortraits.Count})");

                string newPortrait = $"font/select/cutin_{forcedPortraitId:D3}_000.dds";
                var fontStringbytes = Encoding.ASCII.GetBytes(newPortrait + "\0");

                wasForced = true;

                var memory = Memory.Instance;
                var strBuffer = Marshal.StringToHGlobalAnsi(newPortrait);
                memory.SafeWrite((nuint)fontSelectStringAddr, fontStringbytes);
                Marshal.FreeHGlobal(strBuffer);
            }

            _hookJokerPortraitSelect.OriginalFunction(a1);

            if (wasForced)
            {
                var memory = Memory.Instance;
                var fontString = "font/select/cutin_%03d_%03d.dds";
                var fontStringbytes = Encoding.ASCII.GetBytes(fontString + "\0");

                var strBuffer = Marshal.StringToHGlobalAnsi(fontString);
                memory.SafeWrite((nuint)fontSelectStringAddr, fontStringbytes);
                Marshal.FreeHGlobal(strBuffer);
            }
        }

        public bool AITARMINE(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_MINE: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_MINE: Player {datUnit->unitID} AI using AI_TAR_MINE");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_MINE: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_MINE: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARMINE.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARBAD(SmartPointer_btl__Action* a1, int a2, nint a3, nint a4, bool a5, short a6, nint a7)
        {
            LogDebugFunc("AI_TAR_BAD: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_BAD: Player {datUnit->unitID} AI using AI_TAR_BAD");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_BAD: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_BAD: Could not match to item use");
            }

            result = _hookAITARBAD.OriginalFunction(a1, a2, a3, a4, a5, a6, a7);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARHPMAX(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_HPMAX: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_HPMAX: Player {datUnit->unitID} AI using AI_TAR_HPMAX");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_HPMAX: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_HPMAX: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARHPMAX.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARHPMIN(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_HPMIN: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_HPMIN: Player {datUnit->unitID} AI using AI_TAR_HPMIN");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_HPMIN: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_HPMIN: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARHPMIN.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARLVMIN(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_LVMIN: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_LVMIN: Player {datUnit->unitID} AI using AI_TAR_LVMIN");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_LVMIN: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_LVMIN: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARLVMIN.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARMYAI(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_MYAI: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_MYAI: Player {datUnit->unitID} AI using AI_TAR_MYAI");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_MYAI: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_MYAI: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARMYAI.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public bool AITARRND(SmartPointer_btl__Action* a1)
        {
            LogDebugFunc("AI_TAR_RND: internal fix run");
            bool result = false;
            bool wasFixed = false;
            ushort item_id = 0x3000;

            var datUnit = getDatUnitFromParticipate(a1->participatePtr);

            LogDebugFunc($"AI_TAR_RND: Player {datUnit->unitID} AI using AI_TAR_RND");

            var BattleAI = a1->participatePtr->ptrToBtlAI.ptrToAI;

            if (BattleAI != null && datUnit->unitType == 1 && BattleAI->act_type == 2)
            {
                LogDebugFunc($"AI_TAR_RND: Fixed AI targetting for item 0x{BattleAI->skillID:X4}");
                item_id = (ushort)BattleAI->skillID;
                BattleAI->skillID = _gameFunctions.GetSkillIDFromItemID((ushort)BattleAI->skillID);
                // BattleAI->act_type = 1;
                wasFixed = true;
            }
            else
            {
                LogDebugFunc($"AI_TAR_RND: Could not match to item use; acttype {BattleAI->act_type} - skill 0x{BattleAI->skillID:X4}");
            }

            result = _hookAITARRND.OriginalFunction(a1);

            if (wasFixed)
            {
                BattleAI->skillID = item_id;
                // BattleAI->act_type = 2;
            }

            return result;
        }

        public int CheckFutabaUltimateSupportUse(nint a1, nint a2, nint a3)
        {
            LogDebugFunc("CheckFutabaUltimateSupportUse called");

            if (isDatUnitDead(1)) // Joker is dead
            {
                LogDebug("Futaba Ultimate Support check skipped due to dead Joker");
                _gameFunctions.FreeSmartPointer(a3);
                return -1;
            }
            else return _hookCheckFutabaUltimateSupportUse.OriginalFunction(a1, a2, a3);
        }

        public nint PlayerEscape(nint a1, nint a2)
        {
            LogDebugFunc("PlayerEscape called");

            CheckJokerDeadAndRevive();

            return _hookPlayerEscape.OriginalFunction(a1, a2);
        }

        /*public bool DoesUnitHaveSkillOrAccessoryGear(datUnit* unit, ushort skillID)
        {
            bool result = _hookDoesUnitHaveSkillOrAccessoryGear.OriginalFunction(unit, skillID);

            if (skillID != 1033 && skillID != 1034 && skillID != 1035 && skillID != 1036 && skillID != 1037 && skillID != 1038 
                && skillID != 1015 && skillID != 1023 && skillID != 1014 && skillID != 1024
                && skillID != 994 && skillID != 995 && skillID != 917 && skillID != 853 && skillID != 899)
            {
                if (unit->unitType == 1) LogNoPrefix($"Checking if {(unit->unitType == 2 ? "enemy" : "player")} ID {unit->unitID:D3} has skill {skillID:D4} -> {result}");
            }

            return result;
        }*/


        static unsafe bool isDatUnitDead(ushort unitID)
        {
            if (unitID == 0) return true; // Invalid unit ID

            datUnit* unit = _gameFunctions.getDatUnitFromPlayerID(unitID);

            if (unit->currentHP <= 0 || IsBitSet(unit->StatusAilments, 19) > 0) return true;
            else return false;
        }

        public void CheckJokerDeadAndRevive()
        {
            // clear these to prevent false positives on the next battle
            _skipFlagged.Clear();

            var Joker = _gameFunctions.getDatUnitFromPlayerID(1);
            if (Joker->currentHP == 0)
            {
                Joker->currentHP = 1;
                Joker->StatusAilments = ToggleBit(Joker->StatusAilments, 19, false); // Clear the "Dead" bit
            }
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

        static int ToggleBit(int flags, int n, bool setBit)
        {
            if (n < 0 || n >= 32)
                throw new ArgumentOutOfRangeException(nameof(n), "Bit position must be between 0 and 31.");

            if (setBit)
            {
                return flags | (1 << n);
            }
            else
            {
                return flags & ~(1 << n);
            }
        }

        static long ToggleBit(long flags, int n, bool setBit) // 64 bits
        {
            if (n < 0 || n >= 64)
                throw new ArgumentOutOfRangeException(nameof(n), "Bit position must be between 0 and 63.");

            return setBit
                ? flags | (1L << n)    // Set bit
                : flags & ~(1L << n);   // Clear bit
        }

        static int IsBitSet(int flags, int n)
        {
            if (n < 0 || n >= 32)
                throw new ArgumentOutOfRangeException(nameof(n), "Bit position must be between 0 and 31.");

            return (flags & (1 << n)) != 0 ? 1 : 0;
        }

        static long IsBitSet(long flags, int n)
        {
            if (n < 0 || n >= 64)
                throw new ArgumentOutOfRangeException(nameof(n), "Bit position must be between 0 and 63.");

            return (flags & (1L << n)) != 0 ? 1 : 0;
        }

        public unsafe static CurrentAIStruct* GetCurrentAIStruct()
        {
            ulong baseAddress = *(ulong*)CurrentAIBasePTR;
            ulong addr = *(ulong*)(baseAddress + 0x260);

            if (addr == 0)
            {
                LogNoPrefix("CurrentAIBasePTR is null, returning null datUnit pointer\n");
                return (CurrentAIStruct*)0;
            }

            return (CurrentAIStruct*)addr;
        }


        // The battle package of the script that is executing right now, or null outside battle scripts.
        // Same path the existing battle flow functions use (BTL_CHK_ENCOUNTFLAG, BTL_CUTSCENE_LOAD):
        // ScriptInterpreter::instance->scriptAI (+0x260) -> AI.ptrToPackage (+0x68).
        public unsafe static Package_combat* GetPackageFromScriptContext()
        {
            if (CurrentAIBasePTR == 0) return null;

            nint interpreter = *(nint*)CurrentAIBasePTR;
            if (interpreter == 0) return null;

            btlAI* scriptAI = *(btlAI**)(interpreter + 0x260);
            if (scriptAI == null)
            {
                LogDebug("GetPackageFromScriptContext: no scriptAI, not called from a battle script");
                return null;
            }

            return scriptAI->PtrToPackage;
        }

        public unsafe static datUnit* GetDatUnitFromCurrentAI()
        {
            ulong baseAddress = *(ulong*)CurrentAIBasePTR; 
            ulong addr = *(ulong*)(baseAddress + 0x260);

            if (addr == 0)
            {
                LogNoPrefix("CurrentAIBasePTR is null, returning null datUnit pointer\n");
                return (datUnit*)0;
            }

            CurrentAIStruct* currAI = (CurrentAIStruct*)addr;

            if (currAI->StructD_ptr == null || currAI->StructD_ptr->nextPTR == null || currAI->StructD_ptr->nextPTR->datUnitPtr == null)
            {
                return (datUnit*)0;
            }

            datUnit* currEnemy = currAI->StructD_ptr->nextPTR->datUnitPtr;
            // LogNoPrefix($"datUnit PTR for Current enemy is 0x{(nint)(&currEnemy):X8}\nEnemy ID / Level -> {currEnemy->unitID} / {currEnemy->Joker_Lv} \nHP/SP -> {currEnemy->currentHP}/{currEnemy->currentSP} \ndatUnit Flags -> 0x{currEnemy->Flags:X8}");
            return currEnemy;
        }

        //
        ///// I have no idea what the fuck I'm doing here, pray for all of our souls
        //
        public int GetNumberOfEnemyUnitsAlive(Participate* a1)
        {
            if (a1 == null || a1->ptrToBtlAI.ptrToAI == null || a1->ptrToBtlAI.ptrToAI->PtrToPackage == null)
            {
                LogDebug("Error: Participate or AI package is null");
                return -1;
            }
            return GetNumberOfEnemyUnitsAlive(a1->ptrToBtlAI.ptrToAI->PtrToPackage);
        }

        public int GetNumberOfEnemyUnitsAlive(Package_combat* a1)
        {
            if (a1 == null || a1->enemyUnits.first == null)
            {
                LogDebug("Error: Package_combat or enemyUnits list is null");
                return -1;
            }
            PointerListEntry_gfw_SmartPointer_btlAction* current = a1->enemyUnits.first;
            int aliveCount = 0;
            while (current != null)
            {
                SmartPointer_btl__Action* action = &current->btlAction;
                if (action->participatePtr != null && action->participatePtr->field18.field18 != null)
                {
                    datUnit* datUnit = action->participatePtr->field18.field18->datUnitPtr;
                    if (datUnit != null && datUnit->currentHP > 0 && IsBitSet(datUnit->StatusAilments, 19) == 0)
                    {
                        aliveCount++;
                    }
                }
                current = current->next;
            }
            return aliveCount;
        }

        public unsafe List<nint> GetDatUnitOfTypeAndIDFromParticipate(Participate* a1, int unitType, int unitID)
        {
            if (a1 == null || a1->ptrToBtlAI.ptrToAI == null || a1->ptrToBtlAI.ptrToAI->PtrToPackage == null)
            {
                return null;
            }
            return GetDatUnitOfTypeAndIDFromPackage(a1->ptrToBtlAI.ptrToAI->PtrToPackage, unitType, unitID);
        }

        public unsafe List<nint> GetDatUnitOfTypeAndIDFromPackage(Package_combat* a1, int unitType, int unitID)
        {
            List<nint> result = new List<nint>();
            if (a1 == null || a1->allUnits.first == null)
            {
                LogDebug("Error: Package_combat or allUnits list is null");
                return result;
            }
            PointerListEntry_gfw_SmartPointer_btlAction* current = a1->allUnits.first;
            while (current != null)
            {
                SmartPointer_btl__Action* action = &current->btlAction;
                if (action->participatePtr != null && action->participatePtr->field18.field18 != null)
                {
                    datUnit* datUnit = action->participatePtr->field18.field18->datUnitPtr;
                    if (datUnit != null && datUnit->unitType == unitType && datUnit->unitID == unitID)
                    {
                        result.Add((nint)datUnit);
                    }
                }
                current = current->next;
            }
            return result;
        }

        public unsafe List<nint> GetDatUnitsOfTypeFromParticipate(Participate* a1, int unitType)
        {
            if (a1 == null || a1->ptrToBtlAI.ptrToAI == null || a1->ptrToBtlAI.ptrToAI->PtrToPackage == null)
            {
                return null;
            }
            return GetDatUnitsOfTypeFromPackage(a1->ptrToBtlAI.ptrToAI->PtrToPackage, unitType);
        }

        public unsafe List<nint> GetDatUnitsOfTypeFromPackage(Package_combat* a1, int unitType)
        {
            List<nint> result = new List<nint>();
            if (a1 == null || a1->allUnits.first == null)
            {
                LogDebug("Error: Package_combat or allUnits list is null");
                return result;
            }
            PointerListEntry_gfw_SmartPointer_btlAction* current = a1->allUnits.first;
            while (current != null)
            {
                SmartPointer_btl__Action* action = &current->btlAction;
                if (action->participatePtr != null && action->participatePtr->field18.field18 != null)
                {
                    datUnit* datUnit = action->participatePtr->field18.field18->datUnitPtr;
                    if (datUnit != null && datUnit->unitType == unitType)
                    {
                        result.Add((nint)datUnit);
                    }
                }
                current = current->next;
            }
            return result;
        }

        public unsafe bool isCurrentParticipateFromEnemy(Participate* a1)
        {
            if (a1 == null || a1->field18.field18 == null || a1->field18.field18->datUnitPtr == null)
            {
                return false;
            }
            
            return a1->field18.field18->datUnitPtr->unitType == 2;
        }

        public datUnit* getDatUnitFromParticipate(Participate* a1)
        {
            if (a1 == null || a1->field18.field18 == null || a1->field18.field18->datUnitPtr == null)
            {
                return null;
            }
            
            return a1->field18.field18->datUnitPtr;
        }

        public datUnit* getDatUnitFromPackage(Package_combat* a1)
        {
            if (a1 == null || a1->allUnits.first == null)
            {
                LogDebug("Error: Package_combat or enemyUnits list is null");
                return null;
            }

            PointerListEntry_gfw_SmartPointer_btlAction* current = a1->allUnits.first;

            while (current != null)
            {
                SmartPointer_btl__Action* action = &current->btlAction;
                if (action->participatePtr != null && action->participatePtr->field18.field18 != null)
                {
                    datUnit* datUnit = action->participatePtr->field18.field18->datUnitPtr;
                    if (datUnit != null)
                    {
                        return datUnit;
                    }
                }
                current = current->next;
            }
            return null;
        }

        public void LogAllUnitsInCurrentPackage(Package_combat* a1)
        {
            if (a1 == null || a1->allUnits.first == null)
            {
                LogDebug("Error: Package_combat or allUnits list is null");
                return;
            }
            PointerListEntry_gfw_SmartPointer_btlAction* current = a1->allUnits.first;
            int unitCount = 0;
            while (current != null)
            {
                unitCount++;
                SmartPointer_btl__Action* action = &current->btlAction;
                if (action->participatePtr == null || action->participatePtr->field18.field18 == null)
                {
                    LogDebug($"  Error: participatePtr or field18 pointer is null for unit #{unitCount}");
                    current = current->next;
                    continue;
                }
                Participate* participate = action->participatePtr;
                datUnit* datUnit = participate->field18.field18->datUnitPtr;
                if (datUnit == null)
                {
                    LogDebug($"  Error: datUnitPtr is null for unit #{unitCount}");
                    current = current->next;
                    continue;
                }
                LogNoPrefix($"  {(datUnit->unitType == 2 ? "Enemy" : "Player")} Unit ID: {datUnit->unitID}");
                current = current->next;
            }
            LogNoPrefix($"Finished logging {unitCount} units in the current package");
        }

        public void WriteEnemyBit(nint baseAddress, int enemyId, int bitIndex, bool value)
        {
            var memory = Memory.Instance;

            int absoluteBitPos = (enemyId * 11) + bitIndex;
            int targetByteOffset = absoluteBitPos / 8;
            int bitInByte = absoluteBitPos % 8;

            byte currentByte = memory.Read<byte>((nuint)(baseAddress + targetByteOffset));

            if (value)
                currentByte |= (byte)(1 << bitInByte);  // on
            else
                currentByte &= (byte)~(1 << bitInByte); // off

            memory.Write<byte>((nuint)(baseAddress + targetByteOffset), currentByte);
        }

        public UnitTBL_Segment3* GetUnitTBL_Segment3_Entry(int enemyID)
        {
            nuint targetPTR = (nuint)(UNIT_TBL_Section3_PTR + (long)(enemyID * UNIT_TBL_Section3_EntrySize));
            return (UnitTBL_Segment3*)targetPTR;
        }
    }
}
