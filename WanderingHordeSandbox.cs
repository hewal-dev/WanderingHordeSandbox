using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using SandboxOptions;
using SandboxOptionId = SandboxOptions.SandboxOptions;
// Gleichnamige Klassen gibt es im Spiel auch ohne Namespace, darum eindeutige Namen.
using OptionFloat = SandboxOptions.SandboxOptionFloat;
using OptionInt = SandboxOptions.SandboxOptionInt;

namespace WanderingHordeSandbox
{
    public class WanderingHordeSandboxMod : IModApi
    {
        // Eigene Sandbox-IDs 640-643. Der Sandbox-Code speichert jede ID als zwei
        // Buchstaben (26 x 26), erlaubt ist also höchstens 675. Nach Veröffentlichung
        // nie ändern, sonst verlieren gespeicherte Codes ihre Werte.
        public const int IdEnabled = 640;
        public const int IdSize = 641;
        public const int IdStrength = 642;
        public const int IdFrequency = 643;

        public static readonly SandboxOptionId OptEnabled = (SandboxOptionId)IdEnabled;
        public static readonly SandboxOptionId OptSize = (SandboxOptionId)IdSize;
        public static readonly SandboxOptionId OptStrength = (SandboxOptionId)IdStrength;
        public static readonly SandboxOptionId OptFrequency = (SandboxOptionId)IdFrequency;

        public const string Version = "1.0.0";

        public const string CategoryWorld = "World";
        public const string WanderingHordeStageName = "WanderingHorde";

        const string ValueSetEnabled = "WanderingHordeEnabled";
        const string ValueSetSize = "WanderingHordeSize";
        const string ValueSetStrength = "WanderingHordeStrength";
        const string ValueSetFrequency = "WanderingHordeFrequency";

        // Nur während eines Spawns einer Wanderhorde gesetzt.
        public static bool UpgradeActive;

        public void InitMod(Mod _modInstance)
        {
            new Harmony("eltern.vs.zombies.wanderinghordesandbox").PatchAll(Assembly.GetExecutingAssembly());

            // Das Spiel ruft SandboxOptionManager.Init() schon vor dem Laden der Mods auf.
            // Dabei gingen die neuen Werte in gespeicherten Voreinstellungen verloren, also
            // Optionen eintragen und die Voreinstellungen neu laden.
            SandboxOptionManager manager = SandboxOptionManager.Current;
            if (manager != null && manager.initRun)
            {
                Register(manager);
                manager.LoadPresets();
            }

            Log.Out("[WanderingHordeSandbox] Version " + Version + " aktiv: Wanderhorden-Optionen im Sandbox-Menü eingetragen.");
        }

        // Trägt die vier Optionen und ihre Wertelisten ein. Mehrfachaufruf ist harmlos.
        public static void Register(SandboxOptionManager manager)
        {
            if (manager == null || manager.SandboxOptionsDict == null) return;
            if (manager.SandboxOptionsDict.ContainsKey(OptEnabled)) return;
            if (manager.ValueSets == null) return;

            manager.ValueSets[ValueSetEnabled] = new SandboxOptionValueSetBool
            {
                BoolValues = new[] { false, true },
                DisplayValues = new[] { "xuiNo", "goWanderingHordeYesDefault" }
            };
            manager.ValueSets[ValueSetSize] = new SandboxOptionValueSetFloat
            {
                // Vanilla: 2 bis 11 Zombies je Horde. 750 % entspricht etwa "Bigger Hordes".
                FloatValues = new[] { 1f, 1.5f, 2f, 3f, 4f, 5f, 7.5f, 10f },
                DisplayFormat = "goPercent",
                DisplayValues = new[] { "goWanderingHordePercentDefault" }
            };
            manager.ValueSets[ValueSetStrength] = new SandboxOptionValueSetInt
            {
                IntValues = new[] { 0, 1, 2, 3, 4 },
                DisplayValues = new[]
                {
                    "goWanderingHordeStrengthLight",
                    "goWanderingHordeStrengthNormal",
                    "goWanderingHordeStrengthStrong",
                    "goWanderingHordeStrengthVeryStrong",
                    "goWanderingHordeStrengthExtreme"
                }
            };
            manager.ValueSets[ValueSetFrequency] = new SandboxOptionValueSetFloat
            {
                FloatValues = new[] { 0.5f, 1f, 2f, 3f, 4f },
                DisplayFormat = "goPercent",
                // Leere Einträge zeigt das Spiel über DisplayFormat an.
                DisplayValues = new[] { null, "goWanderingHordePercentDefault" }
            };

            var enabled = new SandboxOptionBoolean(OptEnabled, "Wandering Hordes", CategoryWorld, ValueSetEnabled, true, true,
                new SandboxOptionBoolean.DisabledOptionsOnValue(new[] { OptSize, OptStrength, OptFrequency }, false));
            enabled.OverrideOptionName = "goWanderingHordeEnabled";
            enabled.OverrideDescriptionName = "goWanderingHordeEnabledDesc";

            var size = new OptionFloat(OptSize, "Wandering Horde Size", CategoryWorld, ValueSetSize, 1f, false, null);
            size.OverrideOptionName = "goWanderingHordeSize";
            size.OverrideDescriptionName = "goWanderingHordeSizeDesc";

            var strength = new OptionInt(OptStrength, "Wandering Horde Strength", CategoryWorld, ValueSetStrength, 1, false, null);
            strength.OverrideOptionName = "goWanderingHordeStrength";
            strength.OverrideDescriptionName = "goWanderingHordeStrengthDesc";

            var frequency = new OptionFloat(OptFrequency, "Wandering Horde Frequency", CategoryWorld, ValueSetFrequency, 1f, false, null);
            frequency.OverrideOptionName = "goWanderingHordeFrequency";
            frequency.OverrideDescriptionName = "goWanderingHordeFrequencyDesc";

            BaseSandboxOption[] options = { enabled, size, strength, frequency };
            for (int i = 0; i < options.Length; i++)
            {
                manager.SandboxOptionsDict[options[i].Option] = options[i];
            }

            // In der Kategorie "World" direkt vor BloodMoonFrequency einsortieren.
            DictionaryList<string, List<BaseSandboxOption>> byCategory = manager.OptionsByCategory;
            if (byCategory == null || byCategory.dict == null) return;
            List<BaseSandboxOption> world;
            if (!byCategory.dict.TryGetValue(CategoryWorld, out world))
            {
                world = new List<BaseSandboxOption>();
                byCategory.Add(CategoryWorld, world);
            }
            int insertAt = world.FindIndex(o => o != null && o.Option == SandboxOptionId.BloodMoonFrequency);
            if (insertAt < 0) insertAt = world.Count;
            world.InsertRange(insertAt, options);
        }

        public static bool IsEnabled()
        {
            SandboxOptionManager manager = SandboxOptionManager.Current;
            if (manager == null || manager.SandboxOptionsDict == null) return false;
            if (!manager.SandboxOptionsDict.ContainsKey(OptEnabled)) return false;
            return SandboxOptionManager.GetBool(OptEnabled);
        }

        // Größenfaktor; 1 bei deaktivierter Option oder ungültigem Wert.
        public static float GetSizeFactor()
        {
            if (!IsEnabled()) return 1f;
            float value = SandboxOptionManager.GetFloat(OptSize);
            return value > 0f ? value : 1f;
        }

        // Häufigkeitsfaktor; 1 bei deaktivierter Option oder ungültigem Wert.
        public static float GetFrequencyFactor()
        {
            if (!IsEnabled()) return 1f;
            float value = SandboxOptionManager.GetFloat(OptFrequency);
            return value > 0f ? value : 1f;
        }

        // 0 = Leicht, 1 = Normal, 2 = Stark, 3 = Sehr stark, 4 = Extrem.
        public static int GetStrengthLevel()
        {
            if (!IsEnabled()) return 1;
            SandboxOptionManager manager = SandboxOptionManager.Current;
            if (manager == null || manager.SandboxOptionsDict == null || !manager.SandboxOptionsDict.ContainsKey(OptStrength)) return 1;
            int value = SandboxOptionManager.GetInt(OptStrength);
            if (value < 0) return 0;
            if (value > 4) return 4;
            return value;
        }

        // Echte Spielstufe je Horde. Vanilla behält davon nur "Spielstufe % 50".
        sealed class HordeStage { public int Value; }
        static readonly ConditionalWeakTable<AIDirectorGameStagePartySpawner, HordeStage> Stages =
            new ConditionalWeakTable<AIDirectorGameStagePartySpawner, HordeStage>();

        public static void SetGameStage(AIDirectorGameStagePartySpawner spawner, int gameStage)
        {
            Stages.GetOrCreateValue(spawner).Value = gameStage;
        }

        public static int GetGameStage(AIDirectorGameStagePartySpawner spawner)
        {
            HordeStage stage;
            return spawner != null && Stages.TryGetValue(spawner, out stage) ? stage.Value : 0;
        }

        // Spielstufe der Horde, die gerade spawnt.
        public static int ActiveGameStage;

        // Anteile je Spielstufe in Prozent: Stufe, verwildert, verstrahlt, Elite.
        // Bis 300 geglättet nach den Vanilla-Gruppen sleeperHordeStageGS*, darüber
        // weitergeführt; das erreichen nur "Sehr stark" und "Extrem".
        static readonly float[][] TierCurve =
        {
            new[] {  60f,  0f,  0f,  0f },
            new[] {  90f, 28f,  0f,  0f },
            new[] { 120f, 35f,  0f,  0f },
            new[] { 165f, 42f, 26f,  0f },
            new[] { 200f, 36f, 35f,  6f },
            new[] { 250f, 25f, 38f, 16f },
            new[] { 300f, 22f, 38f, 24f },
            new[] { 500f, 20f, 42f, 33f },
            new[] { 900f, 10f, 45f, 45f }
        };

        // Rechnet die Spielstufe je Stärke hoch. Der Deckel hält die Stärken auch bei
        // sehr hoher Spielstufe auseinander.
        public static float EffectiveStage(int strength, int gameStage)
        {
            if (gameStage < 0) gameStage = 0;
            switch (strength)
            {
                case 2: return Math.Min(gameStage * 1.25f, 300f);
                case 3: return Math.Min(gameStage * 2f + 15f, 500f);
                case 4: return Math.Min(gameStage * 3f + 40f, 900f);
                default: return 0f;
            }
        }

        // Würfelt die Zielstufe. roll liegt in [0,1). Normal = keine Aufwertung.
        public static EntityClass.EntityTierTypes RollTier(int strength, int gameStage, float roll)
        {
            float stage = EffectiveStage(strength, gameStage);
            if (stage <= TierCurve[0][0]) return EntityClass.EntityTierTypes.Normal;

            int i = 1;
            while (i < TierCurve.Length - 1 && stage > TierCurve[i][0]) i++;
            float[] low = TierCurve[i - 1];
            float[] high = TierCurve[i];
            float t = Math.Min((stage - low[0]) / (high[0] - low[0]), 1f);

            float percent = roll * 100f;
            percent -= low[3] + (high[3] - low[3]) * t;
            if (percent < 0f) return EntityClass.EntityTierTypes.Elite;
            percent -= low[2] + (high[2] - low[2]) * t;
            if (percent < 0f) return EntityClass.EntityTierTypes.Radiated;
            percent -= low[1] + (high[1] - low[1]) * t;
            return percent < 0f ? EntityClass.EntityTierTypes.Feral : EntityClass.EntityTierTypes.Normal;
        }

        static readonly string[] FeralSuffix = { "Feral" };
        static readonly string[] RadiatedSuffix = { "Radiated" };
        static readonly string[] EliteSuffix = { "Charged", "Infernal" };

        // Hebt eine Zombie-Klasse bis höchstens zur Zielstufe an (nur verwildert und höher).
        // Klassen-IDs sind Hashwerte und dürfen negativ sein; ungültig ist nur -1.
        public static int Upgrade(int classId, EntityClass.EntityTierTypes targetTier, GameRandom random)
        {
            if (classId == -1 || random == null) return classId;
            EntityClass start = EntityClass.GetEntityClass(classId);
            if (start == null) return classId;

            // Erst die eigene Verwandtschaft (zombieJoe -> zombieJoeRadiated), sonst die
            // nächstniedrigere Stufe. Nicht jeder Zombie hat jede Variante.
            string family = FamilyName(start.entityClassName);
            for (int tier = (int)targetTier; tier >= (int)EntityClass.EntityTierTypes.Feral && tier > (int)start.EntityTier; tier--)
            {
                List<int> variants = new List<int>();
                foreach (string suffix in SuffixesFor(tier))
                {
                    int id = EntityClass.GetId(family + suffix);
                    EntityClass ec = id == -1 ? null : EntityClass.GetEntityClass(id);
                    if (ec != null && ec.bIsEnemyEntity && (int)ec.EntityTier == tier) variants.Add(id);
                }
                if (variants.Count > 0) return variants[random.RandomRange(variants.Count)];
            }

            // Zombies aus anderen Mods mit eigenen Namen: über deren Vorgänger-Angabe gehen.
            int curId = classId;
            EntityClass cur = start;
            while ((int)cur.EntityTier < (int)targetTier)
            {
                List<int> next = new List<int>();
                foreach (KeyValuePair<int, EntityClass> kv in EntityClass.list.Dict)
                {
                    EntityClass ec = kv.Value;
                    if (ec == null || !ec.bIsEnemyEntity || string.IsNullOrEmpty(ec.PreviousTierZombieName)) continue;
                    if (ec.EntityTier < EntityClass.EntityTierTypes.Feral || ec.EntityTier <= cur.EntityTier || ec.EntityTier > targetTier) continue;
                    foreach (string name in ec.PreviousTierZombieName.Split(','))
                    {
                        if (name.Trim() != cur.entityClassName) continue;
                        next.Add(kv.Key);
                        break;
                    }
                }
                if (next.Count == 0) break;
                curId = next[random.RandomRange(next.Count)];
                cur = EntityClass.GetEntityClass(curId);
            }
            return curId;
        }

        static string[] SuffixesFor(int tier)
        {
            if (tier >= (int)EntityClass.EntityTierTypes.Elite) return EliteSuffix;
            return tier == (int)EntityClass.EntityTierTypes.Radiated ? RadiatedSuffix : FeralSuffix;
        }

        static string FamilyName(string name)
        {
            if (name.EndsWith("Feral")) return name.Substring(0, name.Length - "Feral".Length);
            if (name.EndsWith("Radiated")) return name.Substring(0, name.Length - "Radiated".Length);
            return name;
        }
    }

    [HarmonyPatch(typeof(SandboxOptionManager), nameof(SandboxOptionManager.SetupOptions))]
    public static class Patch_SandboxOptionManager_SetupOptions
    {
        public static void Postfix(SandboxOptionManager __instance)
        {
            WanderingHordeSandboxMod.Register(__instance);
        }
    }

    [HarmonyPatch(typeof(AIDirectorWanderingHordeComponent), nameof(AIDirectorWanderingHordeComponent.TickNextTime))]
    public static class Patch_AIDirectorWanderingHordeComponent_TickNextTime
    {
        public static bool Prefix(ref ulong _nextTime, AIWanderingHordeSpawner.SpawnType _spawnType)
        {
            // Aus: automatische Wanderhorden pausieren; StartSpawning bleibt nutzbar.
            if (_spawnType == AIWanderingHordeSpawner.SpawnType.Horde && !WanderingHordeSandboxMod.IsEnabled())
            {
                _nextTime = 0UL;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(AIDirectorWanderingHordeComponent), nameof(AIDirectorWanderingHordeComponent.ChooseNextTime))]
    public static class Patch_AIDirectorWanderingHordeComponent_ChooseNextTime
    {
        public static void Postfix(AIDirectorWanderingHordeComponent __instance, AIWanderingHordeSpawner.SpawnType _spawnType)
        {
            if (_spawnType != AIWanderingHordeSpawner.SpawnType.Horde) return;
            float factor = WanderingHordeSandboxMod.GetFrequencyFactor();
            if (factor == 1f) return;

            ulong worldTime = __instance.Director.World.worldTime;
            ulong next = __instance.HordeNextTime;
            if (next <= worldTime) return; // kein Unterlauf bei ulong
            ulong remaining = next - worldTime;
            ulong scaled = (ulong)Math.Round(remaining / (double)factor);
            __instance.HordeNextTime = worldTime + scaled;
        }
    }

    [HarmonyPatch(typeof(AIDirectorGameStagePartySpawner), nameof(AIDirectorGameStagePartySpawner.SetupGroup))]
    public static class Patch_AIDirectorGameStagePartySpawner_SetupGroup
    {
        public static void Postfix(AIDirectorGameStagePartySpawner __instance)
        {
            if (__instance.def == null || __instance.def.name != WanderingHordeSandboxMod.WanderingHordeStageName) return;
            if (__instance.spawnGroup == null) return;
            float factor = WanderingHordeSandboxMod.GetSizeFactor();
            if (factor == 1f || __instance.numToSpawn <= 0) return;
            int scaled = (int)Math.Round(__instance.numToSpawn * (double)factor);
            if (scaled < 1) scaled = 1;
            __instance.numToSpawn = scaled;
        }
    }

    [HarmonyPatch(typeof(AIDirectorGameStagePartySpawner), nameof(AIDirectorGameStagePartySpawner.CalcStageSpawnMax))]
    public static class Patch_AIDirectorGameStagePartySpawner_CalcStageSpawnMax
    {
        public static void Postfix(AIDirectorGameStagePartySpawner __instance, ref int __result)
        {
            if (__instance.def == null || __instance.def.name != WanderingHordeSandboxMod.WanderingHordeStageName) return;
            float factor = WanderingHordeSandboxMod.GetSizeFactor();
            if (factor == 1f || __result <= 0) return;
            int scaled = (int)Math.Round(__result * (double)factor);
            if (scaled < 1) scaled = 1;
            __result = scaled;
        }
    }

    [HarmonyPatch(typeof(AIDirectorGameStagePartySpawner), nameof(AIDirectorGameStagePartySpawner.ResetPartyLevel))]
    public static class Patch_AIDirectorGameStagePartySpawner_ResetPartyLevel
    {
        // Hier kennt der Spawner die Spieler noch, danach entfernt Vanilla sie aus der Liste.
        public static void Prefix(AIDirectorGameStagePartySpawner __instance)
        {
            if (__instance.def == null || __instance.def.name != WanderingHordeSandboxMod.WanderingHordeStageName) return;
            WanderingHordeSandboxMod.SetGameStage(__instance, __instance.CalcPartyLevel());
        }
    }

    [HarmonyPatch(typeof(AIDirectorGameStagePartySpawner), nameof(AIDirectorGameStagePartySpawner.SetPartyLevel))]
    public static class Patch_AIDirectorGameStagePartySpawner_SetPartyLevel
    {
        public static void Prefix(AIDirectorGameStagePartySpawner __instance, ref int _partyLevel)
        {
            if (__instance.def == null || __instance.def.name != WanderingHordeSandboxMod.WanderingHordeStageName) return;
            if (WanderingHordeSandboxMod.GetStrengthLevel() != 0) return;
            if (_partyLevel > 14)
            {
                _partyLevel = 1 + (_partyLevel - 1) % 14; // Leicht: frühe Hordenstufen
            }
        }
    }

    [HarmonyPatch(typeof(AIWanderingHordeSpawner), nameof(AIWanderingHordeSpawner.UpdateSpawn))]
    public static class Patch_AIWanderingHordeSpawner_UpdateSpawn
    {
        public static void Prefix(AIWanderingHordeSpawner __instance)
        {
            WanderingHordeSandboxMod.ActiveGameStage = WanderingHordeSandboxMod.GetGameStage(__instance.spawner);
            WanderingHordeSandboxMod.UpgradeActive =
                __instance.spawnType == AIWanderingHordeSpawner.SpawnType.Horde
                && WanderingHordeSandboxMod.GetStrengthLevel() > 1;
        }

        public static void Finalizer()
        {
            WanderingHordeSandboxMod.UpgradeActive = false;
        }
    }

    [HarmonyPatch(typeof(EntityGroups), nameof(EntityGroups.GetRandomEntityFromGroupMaxTier))]
    public static class Patch_EntityGroups_GetRandomEntityFromGroupMaxTier
    {
        public static void Postfix(ref int __result)
        {
            if (!WanderingHordeSandboxMod.UpgradeActive || __result == -1) return;
            int strength = WanderingHordeSandboxMod.GetStrengthLevel();
            if (strength <= 1) return;

            GameManager gameManager = GameManager.Instance;
            if (gameManager == null || gameManager.World == null) return;
            GameRandom random = gameManager.World.GetGameRandom();
            if (random == null) return;

            EntityClass.EntityTierTypes target = WanderingHordeSandboxMod.RollTier(strength, WanderingHordeSandboxMod.ActiveGameStage, random.RandomFloat);
            EntityClass.EntityTierTypes max = EntityFactory.MaxEntityTier;
            if ((int)target > (int)max) target = max;
            __result = WanderingHordeSandboxMod.Upgrade(__result, target, random);
        }
    }
}
