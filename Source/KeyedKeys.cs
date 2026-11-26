namespace HisaCat.DesignatedSurgeon
{
    public static class KeyedKeys
    {
        public const string DesignatedSurgeon = "DesignatedSurgeon";

        public static class Settings
        {
            public const string SortByMedicalSkill = "DesignatedSurgeon.Settings.SortByMedicalSkill";
            public const string SortByMedicalSkillTip = "DesignatedSurgeon.Settings.SortByMedicalSkillTip";
            public const string CancelSurgeryOnSurgeonDeath = "DesignatedSurgeon.Settings.CancelSurgeryOnSurgeonDeath";
            public const string CancelSurgeryOnSurgeonDeathTip = "DesignatedSurgeon.Settings.CancelSurgeryOnSurgeonDeathTip";
            public const string ResetToDefaults = "DesignatedSurgeon.Settings.ResetToDefaults";
        }

        public static class UI
        {
            public const string AssignSurgeon = "DesignatedSurgeon.UI.AssignSurgeon";
            public const string AnySurgeon = "DesignatedSurgeon.UI.AnySurgeon";
            public const string SurgeonLabel = "DesignatedSurgeon.UI.SurgeonLabel";
            public const string CandidateLabel = "DesignatedSurgeon.UI.CandidateLabel";
            public const string NoCandidates = "DesignatedSurgeon.UI.NoCandidates";
            public const string SurgeonButtonTip = "DesignatedSurgeon.UI.SurgeonButtonTip";
        }

        public static class Messages
        {
            public const string SurgeryCancelledSurgeonDied = "DesignatedSurgeon.Message.SurgeryCancelledSurgeonDied";
            public const string SurgeonClearedSurgeonDied = "DesignatedSurgeon.Message.SurgeonClearedSurgeonDied";
        }
    }
}
