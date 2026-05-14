using UnityEngine;
using System.Collections.Generic;

namespace HappyIsland.Core
{
    public enum Language { Lao }

    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        private Dictionary<string, string> laoTexts = new Dictionary<string, string>
        {
            // Main Menu
            ["game_title"] = "ໝູ່ເກາະມິດສຸກ",
            ["play"] = "ເລີ່ມເກມ",
            ["join_game"] = "ເຂົ້າຮ່ວມເກມ",
            ["host_game"] = "ເປັນເຈົ້າພາບ",
            ["settings"] = "ການຕັ້ງຄ່າ",
            ["quit"] = "ອອກ",

            // Game UI
            ["inventory"] = "ກະເປົ໋າ",
            ["crafting"] = "ສ້າງ",
            ["building"] = "ກໍ່ສ້າງ",
            ["map"] = "ແຜນທີ່",
            ["menu"] = "ເມນູ",

            // Resources
            ["wood"] = "ໄມ້",
            ["stone"] = "ຫີນ",
            ["fiber"] = "ສີບໄໝ",
            ["metal_ore"] = "ແຮ່ເຫຼັກ",
            ["metal_ingot"] = "ແທ່ງເຫຼັກ",
            ["rope"] = "ເຊືອກ",
            ["fabric"] = "ຜ້າ",
            ["food"] = "ອາຫານ",
            ["water"] = "ນໍ້າ",

            // Tools
            ["stone_axe"] = "ຂວານຫີນ",
            ["stone_pickaxe"] = "ສະຫີ້ຫີນ",
            ["wooden_axe"] = "ຂວານໄມ້",
            ["metal_axe"] = "ຂວານເຫຼັກ",
            ["fishing_rod"] = "ເບັດຕົກ​ປາ",

            // Structures
            ["campfire"] = "ກອງ​ໄຟ",
            ["workbench"] = "ໂຕະສ້າງ",
            ["smelter"] = "ເຕົາ​ຫລອມ",
            ["kitchen"] = "ຄົວ",
            ["chest"] = "ກະຕ່າ",
            ["tent"] = "ຕີນ​ອາ
,
            ["bed"] = "ຕຽງ",
            ["fence"] = "ຮົ້ວ",
            ["watchtower"] = "ຫໍສັງເກດການ",
            ["spike_trap"] = "ກັດບົວ",
            ["boat_station"] = "ໂຕະສ້າງເຮືອ",

            // Game Phase
            ["day"] = "ກາງ​ວັນ",
            ["dusk"] = "ພະອິສະຫວ່າງ",
            ["night"] = "ກາງ​ຄືນ",
            ["dawn"] = "ຮຸ່ງເຊົ້າ",
            ["day_count"] = "ວັນທີ {0}",

            // Difficulty
            ["casual"] = "ງ່າຍ",
            ["normal"] = "ປານກາງ",
            ["hard"] = "ຍາກ",

            // Messages
            ["game_start"] = "ຍິນດີຕ້ອນຮັບສູ່ໝູ່ເກາະ!",
            ["night_warning"] = "ກະລຸນາກັບຄືນ​ສູ່​ຄ້າຍກ່ອນກະຄືນ!",
            ["enemy_approaching"] = "ສັດ​ຮ້າຍ​ເຂົ້າ​ມາໃກ້!",
            ["victory"] = "ຊະນະ! ເຈົ້າຫນີອອກຈາກເກາະໄດ້!",
            ["defeat"] = "ແພ້! ລອງໃໝ່ອີກຄັ້ງ",

            // Actions
            ["gather"] = "ເກັບ",
            ["craft"] = "ສ້າງ",
            ["build"] = "ກໍ່ສ້າງ",
            ["cook"] = "ໃສ່ອາຫານ",
            ["eat"] = "ກິນ",
            ["drink"] = "ດື່ມ",
            ["sleep"] = "ນອນ",
            ["drop"] = "ຖອຍ",
            ["pickup"] = "ເກັບ",

            // Multiplayer
            ["player_joined"] = "{0} ເຂົ້າຮ່ວມເກມ",
            ["player_left"] = "{0} ອອກຈາກເກມ",
            ["waiting_players"] = "ລໍຖ້າຜູ້ຫຼິ້ນ...",
            ["server_address"] = "ທີ່ຢູ່ເຊີບເວີ",

            // Achievements
            ["achievement_unlocked"] = "ປົດລັອກຄວາມສຳເລັດ!",
            ["first_night"] = "ລອດຄືນ​ທຳ​ອິດ",
            ["cave_explorer"] = "ນັກສຳຫຼວດຖ້ຳ",
            ["master_chef"] = "ເຊຟມືອາຊີບ",
            ["speed_run"] = "ແຂ່ງຄວາມໄວ",

            // Errors
            ["connection_failed"] = "ເຊື່ອມຕໍ່ລົ້ມເຫຼວ",
            ["server_full"] = "ເຊີບເວີເຕັມ",
            ["invalid_address"] = "ທີ່ຢູ່ບໍ່ຖືກຕ້ອງ",
        };

        public Language CurrentLanguage { get; private set; } = Language.Lao;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public string GetText(string key)
        {
            if (laoTexts.TryGetValue(key, out string value))
            {
                return value;
            }
            return $"[{key}]";
        }

        public string GetText(string key, params object[] args)
        {
            string text = GetText(key);
            return string.Format(text, args);
        }
    }
}
