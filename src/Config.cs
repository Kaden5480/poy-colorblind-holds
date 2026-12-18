using BepInEx.Configuration;
using ModMenu.Config;
using UnityEngine;

namespace ColorblindHolds {
    internal static class Config {
        // General
        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Enabled")]
        internal static ConfigEntry<bool> enabled { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Toggle Visuals")]
        internal static ConfigEntry<KeyCode> toggleVisuals { get; private set; }

        [Field("Toggle Settings UI")]
        internal static ConfigEntry<KeyCode> toggleSettings { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Color")]
        internal static ConfigEntry<Color> color { get; private set; }

        // Holds
        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Climbable")]
        internal static ConfigEntry<bool> climbable { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("ClimbableMicroHold")]
        internal static ConfigEntry<bool> climbableMicroHold { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("ClimbablePitch")]
        internal static ConfigEntry<bool> climbablePitch { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("ClimbableRigidbody")]
        internal static ConfigEntry<bool> climbableRigidbody { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Crack")]
        internal static ConfigEntry<bool> crack { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Ice")]
        internal static ConfigEntry<bool> ice { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("PinchHold")]
        internal static ConfigEntry<bool> pinchHold { get; private set; }

        [Listener(typeof(Highlighter), nameof(Highlighter.UpdateVisuals))]
        [Field("Volume")]
        internal static ConfigEntry<bool> volume { get; private set; }

        /**
         * <summary>
         * Initializes the config by binding to the provided `ConfigFile`.
         * </summary>
         * <param name="configFile">The config file to bind to</param>
         */
        internal static void Init(ConfigFile configFile) {
            // General
            enabled = configFile.Bind(
                "General", "enabled", true,
                "Whether something is enabled."
            );

            toggleVisuals = configFile.Bind(
                "General", "toggleVisuals", KeyCode.F2,
                "The keybind to toggle the hold visuals."
            );

            toggleSettings = configFile.Bind(
                "General", "toggleSettings", KeyCode.F5,
                "The keybind to toggle the settings UI."
            );

            color = configFile.Bind(
                "General", "color", Color.white,
                "The color to highlight holds with."
            );

            // Holds
            climbable = configFile.Bind(
                "Holds", "climbable", true,
                "Whether holds tagged as \"Climbable\" are visible."
            );

            climbableMicroHold = configFile.Bind(
                "Holds", "climbableMicroHold", true,
                "Whether holds tagged as \"ClimbableMicroHold\" are visible."
            );

            climbablePitch = configFile.Bind(
                "Holds", "climbablePitch", true,
                "Whether holds tagged as \"ClimbablePitch\" are visible."
            );

            climbableRigidbody = configFile.Bind(
                "Holds", "climbableRigidbody", true,
                "Whether holds tagged as \"ClimbableRigidbody\" are visible."
            );

            crack = configFile.Bind(
                "Holds", "crack", true,
                "Whether holds tagged as \"Crack\" are visible."
            );

            ice = configFile.Bind(
                "Holds", "ice", false,
                "Whether holds tagged as \"Ice\" are visible."
            );

            pinchHold = configFile.Bind(
                "Holds", "pinchHold", true,
                "Whether holds tagged as \"PinchHold\" are visible."
            );

            volume = configFile.Bind(
                "Holds", "volume", true,
                "Whether holds tagged as \"Volume\" are visible."
            );
        }
    }
}
