using UnityEngine;
using Verse;

namespace HisaCat.DesignatedSurgeon.Settings
{
    public class DesignatedSurgeonModSettings : ModSettings
    {
        public ConfigValue<bool> sortByMedicalSkill = new(true);
        public bool SortByMedicalSkill => this.sortByMedicalSkill.value;

        public ConfigValue<bool> cancelSurgeryOnSurgeonDeath = new(true);
        public bool CancelSurgeryOnSurgeonDeath => this.cancelSurgeryOnSurgeonDeath.value;

        public class ConfigValue<T>
        {
            public T value;
            public readonly T defaultValue;

            public ConfigValue(T defaultValue)
            {
                this.value = defaultValue;
                this.defaultValue = defaultValue;
            }

            public void ResetToDefault() => this.value = this.defaultValue;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref this.sortByMedicalSkill.value, nameof(this.sortByMedicalSkill), this.sortByMedicalSkill.defaultValue);
            Scribe_Values.Look(ref this.cancelSurgeryOnSurgeonDeath.value, nameof(this.cancelSurgeryOnSurgeonDeath), this.cancelSurgeryOnSurgeonDeath.defaultValue);
            base.ExposeData();
        }

        public void ResetToDefaults()
        {
            this.sortByMedicalSkill.ResetToDefault();
            this.cancelSurgeryOnSurgeonDeath.ResetToDefault();
        }

        private static DesignatedSurgeonModSettings _instance = null;
        public static DesignatedSurgeonModSettings Instance
            => _instance ??= LoadedModManager.GetMod<DesignatedSurgeonMod>().GetSettings<DesignatedSurgeonModSettings>();
    }

    public class DesignatedSurgeonMod : Mod
    {
        private readonly DesignatedSurgeonModSettings settings = null;

        public DesignatedSurgeonMod(ModContentPack content) : base(content)
        {
            this.settings = this.GetSettings<DesignatedSurgeonModSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new();
            listingStandard.Begin(inRect);
            {
                listingStandard.CheckboxLabeled(
                    KeyedKeys.Settings.SortByMedicalSkill.Translate(),
                    ref this.settings.sortByMedicalSkill.value,
                    tooltip: KeyedKeys.Settings.SortByMedicalSkillTip.Translate());

                listingStandard.CheckboxLabeled(
                    KeyedKeys.Settings.CancelSurgeryOnSurgeonDeath.Translate(),
                    ref this.settings.cancelSurgeryOnSurgeonDeath.value,
                    tooltip: KeyedKeys.Settings.CancelSurgeryOnSurgeonDeathTip.Translate());
                listingStandard.Gap();

                if (listingStandard.ButtonText(KeyedKeys.Settings.ResetToDefaults.Translate()))
                {
                    this.settings.ResetToDefaults();
                }
            }
            listingStandard.End();

            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
            => KeyedKeys.DesignatedSurgeon.Translate();
    }
}
