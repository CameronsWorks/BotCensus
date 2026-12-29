using System.Collections.Generic;
using EFT;

namespace BotCensus
{
    // Maps vanilla WildSpawnType values to a display bucket. Values a name-substring test
    // would get wrong or miss are pinned by number; the well-behaved boss*/follower* families fall
    // through to the substring test. Verified against EFT 1.3.5's WildSpawnType enum, which now
    // runs through 85 and includes Black Division, Wedge and vsRF as vanilla roles.
    internal static class Classifier
    {
        public const int VanillaCeiling = 85;

        static readonly Dictionary<int, Bucket> Pinned = new Dictionary<int, Bucket>
        {
            // scavs the keyword test misses (10 cursedAssault, 19 assaultGroup) and the
            // 37 crazyAssaultEvent that BotCounter wrongly counted as a boss.
            { 0, Bucket.Scav }, { 1, Bucket.Scav }, { 10, Bucket.Scav }, { 19, Bucket.Scav }, { 37, Bucket.Scav },

            // 9 pmcBot is the Reserve/Labs Raider.
            { 9, Bucket.Raider },

            // rogues: 24 exUsec on Lighthouse, 34/35 the Bloodhound arena fighters.
            { 24, Bucket.Rogue }, { 34, Bucket.Rogue }, { 35, Bucket.Rogue },

            // the Goons hunt as a trio (Knight + Big Pipe + Birdeye); the keyword test would fold
            // them into Boss/follower, so pin them out.
            { 26, Bucket.Goon }, { 27, Bucket.Goon }, { 28, Bucket.Goon },

            // the zombie event faction.
            { 60, Bucket.Infected }, { 61, Bucket.Infected }, { 62, Bucket.Infected }, { 63, Bucket.Infected }, { 64, Bucket.Infected },

            // event bosses whose names carry no boss/follower keyword (38/40 Zryachiy events).
            { 38, Bucket.Boss }, { 40, Bucket.Boss },

            // 67 tagillaHelperAgro is one of Tagilla's guards, not the boss, and carries no keyword.
            { 67, Bucket.Guard },

            // 46 shooterBTR — the armoured car's turret gunner.
            { 46, Bucket.Btr },

            // non-combatant / special NPCs (test, gifter, spirits, peacemaker, skier).
            { 18, Bucket.Other }, { 25, Bucket.Other },
            { 48, Bucket.Other }, { 49, Bucket.Other }, { 50, Bucket.Other }, { 53, Bucket.Other },

            // EFT 1.3.5 roles that used to sit above the old ceiling of 67.
            { 68, Bucket.Pmc }, { 69, Bucket.Scav }, { 70, Bucket.Scav }, { 71, Bucket.Scav },
            { 72, Bucket.Other }, { 73, Bucket.Scav }, { 74, Bucket.Other }, { 75, Bucket.Rogue },
            { 76, Bucket.Boss }, { 77, Bucket.Boss }, { 78, Bucket.Guard }, { 79, Bucket.Pmc },
            { 80, Bucket.Boss }, { 81, Bucket.Guard }, { 82, Bucket.Pmc }, { 83, Bucket.Infected },
            { 84, Bucket.Boss }, { 85, Bucket.Guard },
        };

        public static bool IsNamedFaction(WildSpawnType role)
        {
            return VanillaFaction(role) != null;
        }

        // Black Division, Wedge and vsRF/RUAF now ship as vanilla WildSpawnType values. Keep them
        // on their own named lines the way custom-faction rows already worked.
        public static string VanillaFaction(WildSpawnType role)
        {
            switch ((int)role)
            {
                case 68:
                case 77:
                case 78:
                case 79:
                case 82:
                    return "Black Division";
                case 69:
                case 70:
                case 73:
                    return "RUAF";
                case 76:
                case 80:
                case 81:
                    return "Wedge";
                default:
                    return null;
            }
        }

        public static string VanillaFaction(int role) => VanillaFaction((WildSpawnType)role);

        public static bool IsVanillaEscort(WildSpawnType role)
        {
            int r = (int)role;
            return r == 78 || r == 81;
        }

        public static bool VanillaFactionHasBoss(string faction)
        {
            return faction == "Black Division" || faction == "Wedge";
        }

        public static Bucket Vanilla(WildSpawnType role)
        {
            if (Pinned.TryGetValue((int)role, out var bucket)) return bucket;

            string name = role.ToString().ToLowerInvariant();
            if (name.Contains("boss")) return Bucket.Boss;
            if (name.Contains("follower")) return Bucket.Guard;
            if (name.Contains("blackdiv")) return Bucket.Pmc;
            // "sectact" covers the 39 sectactPriestEvent typo in EFT's own enum.
            if (name.Contains("sectant") || name.Contains("sectact")) return Bucket.Cultist;
            return Bucket.Other;
        }

        // The floor under both MoreBotsAPI lookups: the faction int ranges are stable and
        // self-documenting, and they still answer when the API is absent or has been reshaped under us.
        // Prefer the live registry (MoreBotsBridge) when it is available.
        public static string RangeFallback(int r)
        {
            if (r >= 848400 && r <= 848405) return "RUAF";
            if (r == 848406) return "Remnant";
            if (r >= 848420 && r <= 848423) return "Black Division";
            if (r >= 848430 && r <= 848431) return "Wedge";
            if (r >= 868588 && r <= 868589) return "Blackout";
            if (r >= 1170 && r <= 1173) return "UNTAR";
            return null;
        }
    }
}
