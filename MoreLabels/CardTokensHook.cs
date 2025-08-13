using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using UnityEngine.UI;

namespace MoreLabels;

[HarmonyPatch]
public static class CardTokensHooks
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardTokens), "Update")]
    public static bool UpdatePrefix(CardTokens __instance)
    {
        var character = __instance.character;
        if (character.placement != ECharacterPlacement.Gameplay) return false;
        if (!character.hover) return false;

        var startCode = (int)KeyCode.Alpha1;
        var endCode = (int)KeyCode.Alpha9 + 1;
        for (var kc = startCode; kc < endCode; kc++)
        {
            if (!Input.GetKeyDown((KeyCode)kc)) continue;
            var index = kc - startCode;
            var sprite = index < MoreLabelsMod.Sprites.Length ? MoreLabelsMod.Sprites[index] : null;
            var color = index == 0 ? new Color(0.427f, 0.831f, 0.725f, 1f) : Color.white;

            var go = __instance.tagGood;
            var images = go.GetComponentsInChildren<Image>();
            var image = images[images.Length - 1];
            if (sprite == null || (go.activeSelf && image.sprite == sprite))
            {
                go.SetActive(false);
                return false;
            }

            image.sprite = sprite;
            image.color = color;
            go.SetActive(true);

            return false;
        }

        return false;
    }
}