using System.Collections.Generic;
using RPGFramework.Battle.Databases;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Battle.Editor
{
    /// <summary>The names in every one of the project's battle databases, for pickers and checks.</summary>
    internal static class BattleContentNames
    {
        internal static List<string> Enemies()
        {
            List<string>          names     = new List<string>();
            BattleEnemyDatabase[] databases = Load<BattleEnemyDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].Enemies.Count; j++)
                {
                    Add(names, databases[i].Enemies[j]?.Name);
                }
            }

            return names;
        }

        /// <summary>Every kind of points the project's enemies can give.</summary>
        internal static List<string> Points()
        {
            List<string>          names     = new List<string>();
            BattleEnemyDatabase[] databases = Load<BattleEnemyDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].Points.Count; j++)
                {
                    Add(names, databases[i].Points[j]?.Name);
                }
            }

            return names;
        }

        /// <summary>Whether beating any of the project's enemies can give anything.</summary>
        internal static bool AnyGiven()
        {
            BattleEnemyDatabase[] databases = Load<BattleEnemyDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].Enemies.Count; j++)
                {
                    BattleEnemyDefinition enemy = databases[i].Enemies[j];

                    if (enemy != null && enemy.GivesSomething)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        internal static List<string> EnemyGroups()
        {
            List<string>               names     = new List<string>();
            BattleEnemyGroupDatabase[] databases = Load<BattleEnemyGroupDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].EnemyGroups.Count; j++)
                {
                    Add(names, databases[i].EnemyGroups[j]?.Name);
                }
            }

            return names;
        }

        internal static List<string> Encounters()
        {
            List<string>              names     = new List<string>();
            BattleEncounterDatabase[] databases = Load<BattleEncounterDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].Encounters.Count; j++)
                {
                    Add(names, databases[i].Encounters[j]?.Name);
                }
            }

            return names;
        }

        internal static List<string> Arenas()
        {
            List<string>                          names     = new List<string>();
            BattleArenaDatabaseScriptableObject[] databases = Load<BattleArenaDatabaseScriptableObject>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].m_Arenas.Length; j++)
                {
                    GameObject prefab = databases[i].m_Arenas[j].Prefab;

                    Add(names, prefab != null ? prefab.name : null);
                }
            }

            return names;
        }

        /// <summary>Each of the project's enemy groups naming <paramref name="enemy" />, as Delete names them.</summary>
        internal static string[] GroupsNaming(string enemy)
        {
            List<string>               groups    = new List<string>();
            BattleEnemyGroupDatabase[] databases = Load<BattleEnemyGroupDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].EnemyGroups.Count; j++)
                {
                    BattleEnemyGroupDefinition group = databases[i].EnemyGroups[j];

                    if (group != null && Holds(group.Enemies, enemy))
                    {
                        groups.Add(GroupName(group.Name));
                    }
                }
            }

            return groups.ToArray();
        }

        /// <summary>Each of the project's encounters fighting <paramref name="group" />, as Delete names them.</summary>
        internal static string[] EncountersNaming(string group)
        {
            List<string>              encounters = new List<string>();
            BattleEncounterDatabase[] databases  = Load<BattleEncounterDatabase>();

            for (int i = 0; i < databases.Length; i++)
            {
                for (int j = 0; j < databases[i].Encounters.Count; j++)
                {
                    BattleEncounterDefinition encounter = databases[i].Encounters[j];

                    if (encounter != null && encounter.EnemyGroupName == group)
                    {
                        encounters.Add(EncounterName(encounter.Name));
                    }
                }
            }

            return encounters.ToArray();
        }

        private static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static string GroupName(string name) => "the enemy group " + name;

        private static string EncounterName(string name) => "the encounter " + name;

        private static void Add(List<string> names, string name)
        {
            if (!string.IsNullOrEmpty(name) && !names.Contains(name))
            {
                names.Add(name);
            }
        }

        private static T[] Load<T>() where T : ScriptableObject
        {
            string[] guids  = AssetDatabase.FindAssets("t:" + typeof(T).Name);
            T[]      loaded = new T[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                loaded[i] = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[i]));
            }

            return loaded;
        }
    }
}
