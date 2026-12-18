using System.Linq;

using BepInEx;
using HarmonyLib;
using ModMenu;
using UILib;
using UILib.Patches;
using UnityEngine.SceneManagement;

namespace ColorblindHolds {
    [BepInDependency("com.github.Kaden5480.poy-ui-lib")]
    [BepInDependency(
        "com.github.Kaden5480.poy-mod-menu",
        BepInDependency.DependencyFlags.SoftDependency
    )]
    [BepInPlugin("com.github.Kaden5480.poy-colorblind-holds", "Colorblind Holds", PluginInfo.PLUGIN_VERSION)]
    internal class Plugin : BaseUnityPlugin {
        /**
         * <summary>
         * Executes when the plugin is being loaded.
         * </summary>
         */
        private void Awake() {
            SceneType allScenes = SceneType.Default | SceneType.QuickPlaytest;

            // Initialize the config
            ColorblindHolds.Config.Init(this.Config);

            UIRoot.onInit.AddListener(() => {
                UI.Init();

                Shortcut shortcut = new Shortcut(new[] {
                    ColorblindHolds.Config.toggleVisuals,
                });
                shortcut.onTrigger.AddListener(() => {
                    ColorblindHolds.Config.enabled.Value
                        = !ColorblindHolds.Config.enabled.Value;

                    Highlighter.UpdateVisuals();
                });
                UIRoot.AddShortcut(shortcut);
            });

            SceneLoads.AddLoadListener((Scene scene) => {
                Highlighter.CacheRenderers();
                Highlighter.UpdateVisuals();
            }, allScenes);

            SceneLoads.AddUnloadListener((Scene scene) => {
                Highlighter.Clear();
            }, allScenes);

            // Register with Mod Menu as an optional dependency
            if (AccessTools.AllAssemblies().FirstOrDefault(
                    a => a.GetName().Name == "ModMenu"
                ) != null
            ) {
                Register();
            }
        }

        /**
         * <summary>
         * Registers with Mod Menu.
         * </summary>
         */
        private void Register() {
            ModInfo info = ModManager.Register(this);
            info.Add(typeof(ColorblindHolds.Config));
            info.license = "GPL-3.0";
        }
    }
}
