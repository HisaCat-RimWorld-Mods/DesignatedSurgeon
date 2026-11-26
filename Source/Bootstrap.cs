using HarmonyLib;
using Verse;

namespace HisaCat.DesignatedSurgeon
{
    [StaticConstructorOnStartup]
    internal static class Bootstrap
    {
        public const string Id = "cat.hisa.designatedsurgeon";

        static Bootstrap()
        {
            var harmony = new Harmony(Id);
            harmony.PatchAll(typeof(Bootstrap).Assembly);
        }
    }
}
