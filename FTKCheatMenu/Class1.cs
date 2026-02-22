using BepInEx;
using UnityEngine;

namespace FTKCheatMenu
{
    [BepInPlugin("com.norguet.ftkcheat", "FTK Cheat Menu", "1.0.0")]
    public class FTKCheat : BaseUnityPlugin
    {
        private bool showMenu = false;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Insert))
            {
                showMenu = !showMenu;
            }
        }

        void OnGUI()
        {
            if (!showMenu) return;

            GUI.Box(new Rect(10, 10, 220, 150), "FTK Cheat Menu");

            if (GUI.Button(new Rect(20, 40, 180, 30), "Add 5000 Gold"))
            {
                AddGold(5000);
            }

            if (GUI.Button(new Rect(20, 80, 180, 30), "Full heal"))
            {
                FullHeal();
            }

            if (GUI.Button(new Rect(20, 120, 180, 30), "+1000 XP"))
            {
                AddXP(1000);
            }
        }

        void AddGold(int amount)
        {
            CharacterStats[] allStats = FindObjectsOfType<CharacterStats>();
            foreach (CharacterStats stats in allStats)
            {
                if (stats != null)
                {
                    stats.ChangeGold(amount, true, true, false);
                }
            }
            Debug.Log($"Added {amount} gold for everyone!");
        }

        void FullHeal()
        {
            CharacterStats[] allStats = FindObjectsOfType<CharacterStats>();
            foreach (CharacterStats stats in allStats)
            {
                if (stats != null)
                {
                    stats.PlayerFullHealCheat();
                }
            }
            Debug.Log("All healed!");
        }

        void AddXP(int amount)
        {
            CharacterStats[] allStats = FindObjectsOfType<CharacterStats>();
            foreach (CharacterStats stats in allStats)
            {
                if (stats != null)
                {
                    stats.UpdateXP(amount, true, true);
                }
            }
            Debug.Log($"Added {amount} XP for everyone!");
        }
    }
}