using MelonLoader;
using MoreLabels;

[assembly: MelonInfo(typeof(MoreLabelsMod), "MoreLabels", "0.1.0", "ITR")]
[assembly: MelonGame("UmiArt", "Demon Bluff")]

namespace MoreLabels
{
    public class MoreLabelsMod : MelonMod
    {
        public override void OnLateInitializeMelon()
        {
            CardTokensHooks.Init();
            HarmonyInstance.PatchAll();
        }
    }
}