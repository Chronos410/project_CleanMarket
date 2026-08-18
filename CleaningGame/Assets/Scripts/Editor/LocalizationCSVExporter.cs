using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using CleanMarket.UI;

namespace CleanMarket.EditorTools
{
    public class LocalizationCSVExporter
    {
        private const string CSV_PATH = "Assets/Resources/Localization.csv";

        [MenuItem("Tools/Localization/Open CSV File")]
        public static void OpenCSVFile()
        {
            if (File.Exists(CSV_PATH))
            {
                EditorUtility.OpenWithDefaultApp(CSV_PATH);
            }
            else
            {
                Debug.LogWarning($"CSV File not found at {CSV_PATH}. Creating template...");
                CreateDefaultCSV();
            }
        }

        [MenuItem("Tools/Localization/Reload CSV in Editor")]
        public static void ReloadCSV()
        {
            AssetDatabase.Refresh();
            LocalizationManager.LoadCSVTable();
            Debug.Log("Successfully reloaded Localization.csv in Editor!");
        }

        public static void CreateDefaultCSV()
        {
            string dir = Path.GetDirectoryName(CSV_PATH);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Key,Korean,English,Japanese,ChineseSimplified,ChineseTraditional");
            sb.AppendLine("title_game_name,클린 마켓,Clean Market,クリーンマーケット,清洁超市,清潔超市");
            sb.AppendLine("title_start_game,▶ 게임 시작,▶ Start Game,▶ ゲーム開始,▶ 开始游戏,▶ 開始遊戲");
            sb.AppendLine("title_settings,⚙️ 게임 설정,⚙️ Settings,⚙️ 設定,⚙️ 游戏设置,⚙️ 遊戲設定");
            sb.AppendLine("title_quit,🚪 게임 종료,🚪 Quit Game,🚪 ゲーム終了,🚪 退出游戏,🚪 退出遊戲");

            File.WriteAllText(CSV_PATH, sb.ToString(), Encoding.UTF8);
            AssetDatabase.Refresh();
            Debug.Log($"Created default CSV template at {CSV_PATH}");
        }
    }
}
