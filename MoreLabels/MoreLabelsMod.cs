using System;
using MelonLoader;
using MoreLabels;
using UnityEngine;

[assembly: MelonInfo(typeof(MoreLabelsMod), "MoreLabels", "1.0.0", "ITR")]
[assembly: MelonGame("UmiArt", "Demon Bluff")]

namespace MoreLabels;

public class MoreLabelsMod : MelonMod
{
    public static Sprite[] Sprites;

    public override void OnLateInitializeMelon()
    {
        Sprites = EmbeddedSpriteLoader.LoadAllSprites();
    }
}