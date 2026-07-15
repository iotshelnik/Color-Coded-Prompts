using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ColorCodedPrompts
{
    public class ColorCodedPromptsMod : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            Debug.Log("[ColorCodedPrompts] Initializing...");
            new Harmony("com.iotshelnik.colorcodedprompts").PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    // Tint only the Activate/Use binding. Localization.csv supplies all state colors.
    [HarmonyPatch(typeof(XUiUtils), "GetBindingXuiMarkupString", new Type[] {
        typeof(InControl.PlayerAction), typeof(XUiUtils.EmptyBindingStyle),
        typeof(XUiUtils.DisplayStyle), typeof(string) })]
    public static class Patch_ActivateKeyColor
    {
        const string DefaultKeyColor = "56B4E9";

        static string GetKeyColor()
        {
            string color = Localization.Get("activateKeyColor", false);
            if (!string.IsNullOrEmpty(color)) color = color.Trim().TrimStart('#');
            if (color == null || color.Length != 6) return DefaultKeyColor;

            for (int i = 0; i < color.Length; i++)
            {
                char c = color[i];
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') ||
                      (c >= 'A' && c <= 'F'))) return DefaultKeyColor;
            }
            return color;
        }

        public static void Postfix(InControl.PlayerAction _action, ref string __result)
        {
            if (_action == null || string.IsNullOrEmpty(__result)) return;
            if (_action.Name != "Activate") return;
            __result = "[" + GetKeyColor() + "]" + __result + "[-]";
        }
    }
}
