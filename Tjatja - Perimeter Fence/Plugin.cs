using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using HarmonyLib.Tools;
using Nicki0;
using SpaceCraft;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace PerimeterFence;

[BepInPlugin("Tjatja.theplanetcraftermods.PerimeterFence", PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    static ManualLogSource logger;
    static ConfigEntry<bool> modEnabled;
    static string currentLanguage;
    static AssetBundle bundle;
    static ConfigEntry<bool> Asset0;

    private void Awake()
    {
        logger = Logger;
        if (ModVersionCheck.ModVersionCheck.Check(this, Logger.LogInfo, out bool hashError, out string repoURL))
        {
            ModVersionCheck.ModVersionCheck.NotifyUser(this, hashError, repoURL, Logger.LogInfo);
        }
        modEnabled = Config.Bind("General", "Enabled", true, "[Default is Enabled]");
        Asset0 = Config.Bind("General", "Perimeter Fence", true, "[Add Perimeter Fence]");

        MaterialsHelper.InitMaterialsHelper(Logger);
        Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is loaded!");
        if (modEnabled.Value)
        {
            Harmony.CreateAndPatchAll(typeof(Plugin));
            Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} is Enabled!");
        }
        // Plugin startup logic
    }
    [HarmonyPrefix]
    [HarmonyPatch(typeof(Localization), nameof(Localization.SetLangage))]
    static void Localization_SetLanguage(string langage)
    {
        currentLanguage = langage;
    }
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Localization), "LoadLocalization")]
    static void Localization_LoadLocalization(Dictionary<string, Dictionary<string, string>> ___localizationDictionary)
    {
        if (___localizationDictionary.TryGetValue("english", out var dict))
        {
            dict["GROUP_NAME_Rock1"] = "Perimeter Fence";
        }
        if (___localizationDictionary.TryGetValue("french", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Clôture périmétrique";
        }
        if (___localizationDictionary.TryGetValue("russian", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Ограждение по периметру";
        }
        if (___localizationDictionary.TryGetValue("schinese", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "周边围栏";
        }
        if (___localizationDictionary.TryGetValue("tchinese", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "周界圍籬";
        }
        if (___localizationDictionary.TryGetValue("german", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Außenzaun";
        }
        if (___localizationDictionary.TryGetValue("portuguese", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Cerca perimetral";
        }
        if (___localizationDictionary.TryGetValue("spanish", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Cerco Perimetral";
        }
        if (___localizationDictionary.TryGetValue("koreana", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "외곽 울타리";
        }
        if (___localizationDictionary.TryGetValue("japanese", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "外周フェンス";
        }
        if (___localizationDictionary.TryGetValue("turk", out dict))
        {
            dict["GROUP_NAME_Rock1"] = "Çevre Çiti";
        }
    }
    [HarmonyPrefix]
    [HarmonyPatch(typeof(StaticDataHandler), "LoadStaticData")]
    private static void StaticDataHandler_LoadStaticData2(List<GroupData> ___groupsData)
    {
        if (___groupsData.Select(gd => gd.id).Where(id => id == "TjaFence").Any()) return;

        if (bundle == null)
        {
            string filepath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/tjafence";
            if (!File.Exists(filepath))
            {
                return;
            }
            bundle ??= AssetBundle.LoadFromFile(filepath);
        }
        if (bundle == null)
        {
            return;
        }
        // networking code
        NetworkManager.Singleton.NetworkConfig.ForceSamePrefabs = false;
        Action<object, object>? SetGlobalObjectIdHash = null;
        var globalHashField = typeof(NetworkObject).GetField("GlobalObjectIdHash", BindingFlags.Instance | BindingFlags.NonPublic);
        if (globalHashField is not null) SetGlobalObjectIdHash = globalHashField.SetValue;

        //networking code
        if (Asset0.Value)
        {
            GroupDataConstructible cubeGDI1 = bundle.LoadAsset<GroupDataConstructible>("assets/TjaFence.asset");
            if (___groupsData.Contains(cubeGDI1))
            {
                return;
            }
            MaterialsHelper.ApplyGameMaterials(cubeGDI1.associatedGameObject, true);
            ___groupsData.Add(cubeGDI1);
            //networking code
            uint newint = 204376348;
            SetGlobalObjectIdHash(cubeGDI1.associatedGameObject.GetComponent<NetworkObject>(), newint);
            NetworkManager.Singleton.AddNetworkPrefab(cubeGDI1.associatedGameObject);
            //networking code
        }
        NetworkManager.Singleton.NetworkConfig.ForceSamePrefabs = true;
    }
}
