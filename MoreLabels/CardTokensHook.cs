using System.Collections.Generic;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;
using UnityEngine.UI;

namespace MoreLabels
{
    [HarmonyPatch]
    public static class CardTokensHooks
    {
        private static Dictionary<CardTokens, GameObject[]> _tokens;

        private static Color[] _colors;

        public static void Init()
        {
            _tokens = new();
            _colors = new[]
            {
                Color.green,
                Color.yellow,
                Color.red,
                Color.white,
                Color.black,
                Color.blue,
                Color.magenta,
                Color.cyan,
                Color.clear,
                Color.clear,
            };
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CardTokens), "OnEnable")]
        public static void OnEnablePostfix(CardTokens __instance)
        {
            if (_tokens.ContainsKey(__instance)) return;

            var tokens = new GameObject[10];
            _tokens.Add(__instance, tokens);
            tokens[0] = __instance.tagGood;
            tokens[1] = __instance.tagUnsure;
            tokens[2] = __instance.tagBad;

            var proto = __instance.tagBad;

            for (var i = 3; i < tokens.Length; i++)
            {
                var newTag = Object.Instantiate(proto, proto.transform.parent);
                var images = newTag.GetComponentsInChildren<Image>();
                var image = images[images.Length - 1];
                image.color = _colors[i];
                tokens[i] = newTag;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(CardTokens), "Update")]
        public static void UpdatePostfix(CardTokens __instance)
        {
            var startCode = (int)KeyCode.Alpha0;
            var endCode = (int)KeyCode.Alpha9 + 1;
            var ownedCode = (int)KeyCode.Alpha4;
            for (var kc = startCode; kc < endCode; kc++)
            {
                if (!Input.GetKeyDown((KeyCode)kc)) continue;
                var tokens = _tokens[__instance];
                var index = kc - startCode;

                // Since 1-3 is handled by the regular class, we need to skip them here when handling keys 1-3
                var startIndex = kc < ownedCode ? 3 : 0;
                for (var i = startIndex; i < tokens.Length; i++)
                {
                    var go = tokens[i];
                    if (i == index) go.SetActive(!go.activeSelf);
                    go.SetActive(false);
                }
            }

            if (!Input.GetKeyDown(KeyCode.O)) return;
            {
                var tokens = _tokens[__instance];
                foreach (var token in tokens) token.SetActive(false);
                var finalToken = tokens[tokens.Length - 1];
                finalToken.SetActive(true);

                var images = finalToken.GetComponentsInChildren<Image>();
                var image = images[images.Length - 1];
                image.color = Random.ColorHSV();
            }
        }
    }
}