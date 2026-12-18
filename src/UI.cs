using BepInEx.Configuration;
using UILib;
using UILib.Components;
using UILib.Layouts;
using UnityEngine;

namespace ColorblindHolds {
    internal static class UI {
        private static Window window;

        internal static void AddGroup(string name, UIComponent component) {
            Area area = new Area(250f, 30f);
            area.SetContentLayout(LayoutType.Horizontal);

            Label label = new Label(name, 20);
            label.SetSize(200f, 30f);

            area.Add(label);
            area.Add(component);

            window.Add(area);
        }

        internal static void AddToggle(string name, ConfigEntry<bool> option) {
            Toggle toggle = new Toggle(option.Value);
            toggle.SetSize(30f, 30f);
            toggle.onValueChanged.AddListener((bool value) => {
                option.Value = value;
                Highlighter.UpdateVisuals();
            });

            AddGroup(name, toggle);
        }

        internal static void Init() {
            window = new Window("Colorblind Holds", 280f, 560f);
            window.SetAnchor(AnchorType.MiddleRight);
            window.SetOffset(-100f, 0f);
            window.SetContentLayout(LayoutType.Vertical);
            window.SetElementSpacing(20f);

            AddToggle("Enabled", Config.enabled);

            ColorField color = new ColorField(Config.color.Value);
            color.AllowOpacity(false);
            color.SetSize(30f, 30f);
            color.onSubmit.AddListener((Color value) => {
                Config.color.Value = value;
                Highlighter.UpdateVisuals();
            });

            AddGroup("Color", color);

            AddToggle("Climbable", Config.climbable);
            AddToggle("ClimbableMicroHold", Config.climbableMicroHold);
            AddToggle("ClimbablePitch", Config.climbablePitch);
            AddToggle("ClimbableRigidbody", Config.climbableRigidbody);
            AddToggle("Crack", Config.crack);
            AddToggle("Ice", Config.ice);
            AddToggle("PinchHold", Config.pinchHold);
            AddToggle("Volume", Config.volume);

            Shortcut shortcut = new Shortcut(new[] {
                Config.toggleSettings,
            });
            shortcut.onTrigger.AddListener(() => {
                window.ToggleVisibility();
            });
            UIRoot.AddShortcut(shortcut);
        }
    }
}
