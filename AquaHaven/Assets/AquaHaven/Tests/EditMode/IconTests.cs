using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace AquaHaven.Tests
{
    // #39: the app icon must be saved in Player Settings, not only applied by the build script,
    // so builds from Unity's own Build button get it too.
    public sealed class IconTests
    {
        [Test] public void DefaultIconIsTheGoldie()
        {
            var icons = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Any);
            Assert.IsNotEmpty(icons);
            Assert.True(icons[0], "Player Settings → Default Icon is empty; run AquaHaven → Apply App Icons");
            Assert.AreEqual("AppIcon", icons[0].name);
        }

        [Test] public void EveryAndroidIconSlotIsFilled()
        {
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                bool adaptive = kind.ToString().Contains("Adaptive");
                foreach (var icon in PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind))
                {
                    var textures = icon.GetTextures();
                    Assert.IsNotEmpty(textures, $"{kind} {icon.width}px");
                    if (adaptive)
                    {
                        Assert.AreEqual(2, textures.Length, $"{kind} {icon.width}px");
                        Assert.AreEqual("AppIconBackground", Name(textures[0]), $"{kind} background");
                        Assert.AreEqual("AppIconForeground", Name(textures[1]), $"{kind} foreground");
                    }
                    else Assert.AreEqual("AppIcon", Name(textures[0]), $"{kind} {icon.width}px");
                }
            }
        }

        static string Name(Texture2D texture) => texture ? texture.name : "(none)";
    }
}
