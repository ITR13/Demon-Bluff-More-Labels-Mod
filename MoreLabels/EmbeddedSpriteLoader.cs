using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MoreLabels;

public static class EmbeddedSpriteLoader
{
    private static Assembly Assembly => Assembly.GetExecutingAssembly();
    private static string Namespace => "MoreLabels";

    private static readonly string[] Colors =
        ["Green", "Orange", "Red", "Blue", "Gray", "Pink", "White"];

    private static Sprite LoadSprite(string color)
    {
        if (Array.IndexOf(Colors, color) < 0) throw new ArgumentException($"Invalid color: {color}", nameof(color));

        var resourceName = $"{Namespace}.{color}.png";
        using var stream = Assembly.GetManifestResourceStream(resourceName);
        if (stream == null) throw new FileNotFoundException($"Resource '{resourceName}' not found.");

        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        var bytes = ms.ToArray();

        var tex = new Texture2D(2, 2, TextureFormat.ARGB32, false);
        if (!ImageConversion.LoadImage(tex, bytes))
            throw new InvalidOperationException($"Failed to load PNG '{color}'");

        tex.filterMode = FilterMode.Bilinear;

        var sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(143f, 32f),
            100
        );

        return sprite;
    }

    public static Sprite[] LoadAllSprites() => Colors.Select(LoadSprite).ToArray();
}