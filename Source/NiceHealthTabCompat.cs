using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HisaCat.DesignatedSurgeon
{
    /// <summary>
    /// Nice Health Tab 호환.
    /// <see cref="NiceHealthTab.BodyPartTableWidget"/> 수술 상세의 Assign/Cancel 아래에 "집도의 지정"을 추가합니다.
    /// NHT가 없어도 런타임 의존성은 없으며, <see cref="Patch_NiceHealthTab_DrawOperationIngredients"/>의 Prepare에서 패치를 건너뜁니다.
    /// </summary>
    internal static class NiceHealthTabCompat
    {
        public const string PackageId = "Andromeda.NiceHealthTab";

        public static bool IsActive
            => ModLister.GetActiveModWithIdentifier(PackageId) != null;

        private static Type bodyPartTableWidgetType;
        private static Type operationsTabWidgetType;
        private static Type surgeryOptionType;
        private static FieldInfo fieldOperations;
        private static FieldInfo fieldPawn;
        private static FieldInfo fieldSelected;
        private static FieldInfo fieldRecipe;
        private static FieldInfo fieldPart;
        private static FieldInfo fieldAddable;

        public static bool TryResolveTypes()
        {
            if (bodyPartTableWidgetType != null)
                return true;

            if (TryTypeByName(ref bodyPartTableWidgetType, "NiceHealthTab.BodyPartTableWidget")) return false;
            if (TryTypeByName(ref operationsTabWidgetType, "NiceHealthTab.OperationsTabWidget")) return false;
            if (TryTypeByName(ref surgeryOptionType, "NiceHealthTab.SurgeryOption")) return false;
            static bool TryTypeByName(ref Type type, string name)
            {
                type = AccessTools.TypeByName(name);
                return type == null;
            }

            if (TryField(ref fieldOperations, bodyPartTableWidgetType, "Operations")) return false;
            if (TryField(ref fieldPawn, bodyPartTableWidgetType, "Pawn")) return false;
            if (TryField(ref fieldSelected, operationsTabWidgetType, "Selected")) return false;
            if (TryField(ref fieldRecipe, surgeryOptionType, "Recipe")) return false;
            if (TryField(ref fieldPart, surgeryOptionType, "Part")) return false;
            if (TryField(ref fieldAddable, surgeryOptionType, "Addable")) return false;
            static bool TryField(ref FieldInfo field, Type type, string name)
            {
                field = AccessTools.Field(type, name);
                return field == null;
            }

            return true;
        }

        public static object GetOperations(object bodyPartTableWidget)
            => fieldOperations.GetValue(bodyPartTableWidget);

        public static Pawn GetPawn(object bodyPartTableWidget)
            => fieldPawn.GetValue(bodyPartTableWidget) as Pawn;

        public static object GetSelected(object operationsTab)
            => operationsTab == null ? null : fieldSelected.GetValue(operationsTab);

        public static void SetSelected(object operationsTab, object selected)
        {
            if (operationsTab == null)
            {
                return;
            }

            fieldSelected.SetValue(operationsTab, selected);
        }

        public static bool TryReadSurgeryOption(object selected, out RecipeDef recipe, out BodyPartRecord part, out bool addable)
        {
            (recipe, part, addable) = (null, null, false);
            if (selected == null || surgeryOptionType.IsInstanceOfType(selected) == false)
                return false;

            recipe = fieldRecipe.GetValue(selected) as RecipeDef;
            part = fieldPart.GetValue(selected) as BodyPartRecord;
            addable = (bool)fieldAddable.GetValue(selected);
            return recipe != null;
        }

        /// <summary>
        /// <see cref="NiceHealthTab.OperationsTabWidget"/>.<c>AddTaskAndSelect</c>의 확인 창을 그대로 따라간 뒤
        /// <paramref name="onConfirm"/>을 실행합니다.
        /// </summary>
        public static void ConfirmThenCreate(Pawn patient, RecipeDef recipe, Action onConfirm)
        {
            if (patient == null || recipe == null || onConfirm == null)
                return;

            if (recipe.Worker is Recipe_ImplantXenogerm)
                return;

            HediffDef hediff = recipe.addsHediff ?? recipe.changesHediffLevel;
            if (hediff != null)
            {
                TaggedString violations = CompRoyalImplant.CheckForViolations(patient, hediff, recipe.hediffLevelOffset);
                if (violations.NullOrEmpty() == false)
                {
                    Find.WindowStack.Add(new Dialog_MessageBox(
                        text: violations,
                        buttonAText: "Yes".Translate(),
                        buttonAAction: onConfirm,
                        buttonBText: "No".Translate()));
                    return;
                }
            }

            TaggedString confirmation = recipe.Worker.GetConfirmation(patient);
            if (confirmation.NullOrEmpty() == false)
            {
                Find.WindowStack.Add(new Dialog_MessageBox(
                    text: confirmation,
                    buttonAText: "Yes".Translate(),
                    buttonAAction: onConfirm,
                    buttonBText: "No".Translate()));
                return;
            }

            onConfirm();
        }
    }

    /// <summary>
    /// <see cref="NiceHealthTab.BodyPartTableWidget"/>.<c>DrawOperationIngredients</c> Postfix로
    /// 집도의 지정 UI를 추가합니다. NHT 미활성 시 <see cref="Prepare"/>가 false를 반환합니다.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_NiceHealthTab_DrawOperationIngredients
    {
        private const float Pad = 8f;
        private const float ButtonHeight = 26f;
        private const float Gap = 4f;

        [HarmonyPrepare]
        static bool Prepare()
        {
            if (NiceHealthTabCompat.IsActive == false)
                return false;

            return NiceHealthTabCompat.TryResolveTypes();
        }

        [HarmonyTargetMethod]
        static MethodBase TargetMethod()
            => AccessTools.Method(AccessTools.TypeByName("NiceHealthTab.BodyPartTableWidget"), "DrawOperationIngredients");

#pragma warning disable RCS1163
        [HarmonyPostfix]
        static void Postfix(
            object __instance,
            Rect inner, float top,
            RecipeDef recipe, BodyPartRecord part, bool isTask,
            ref float __result)
        {
            if (recipe == null) return;

            object operations = NiceHealthTabCompat.GetOperations(__instance);
            Pawn patient = NiceHealthTabCompat.GetPawn(__instance);
            object selected = NiceHealthTabCompat.GetSelected(operations);

            Text.Font = GameFont.Small;

            if (isTask)
            {
                if (selected is not Bill_Medical bill) return;

                string billButtonLabel = SurgeonCandidates.FormatBillSurgeonButtonLabel(bill);
                float billButtonWidth = Mathf.Clamp(Text.CalcSize(billButtonLabel).x + 40f, 90f, 220f);
                Rect billButtonRect = new(
                    inner.xMax - Pad - billButtonWidth,
                    top + __result + Gap,
                    billButtonWidth,
                    ButtonHeight);

                if (Widgets.ButtonText(billButtonRect, billButtonLabel))
                    SurgeonCandidates.OpenAssignMenu(bill);

                TooltipHandler.TipRegion(billButtonRect, KeyedKeys.UI.SurgeonButtonTip.Translate());
                __result += Gap + ButtonHeight;
                return;
            }

            // 미리보기 수술 선택 중: NHT Assign 아래에 "집도의 지정"(등록+지정) 추가.
            if (NiceHealthTabCompat.TryReadSurgeryOption(selected, out RecipeDef optionRecipe, out BodyPartRecord optionPart, out bool addable) == false)
                return;

            if (optionRecipe != recipe) return;

            string assignLabel = KeyedKeys.UI.AssignSurgeon.Translate();
            float buttonWidth = Mathf.Clamp(Text.CalcSize(assignLabel).x + 40f, 90f, 150f);
            Rect buttonRect = new(
                inner.xMax - Pad - buttonWidth,
                top + __result + Gap,
                buttonWidth,
                ButtonHeight);

            bool enabled = addable
                && patient != null
                && (recipe.Worker is Recipe_ImplantXenogerm) == false;

            if (enabled)
            {
                if (Widgets.ButtonText(buttonRect, assignLabel))
                    OpenCreateWithSurgeonMenu(operations, patient, optionRecipe, optionPart);
            }
            else
            {
                GUI.color = Color.gray;
                Widgets.ButtonText(buttonRect, assignLabel, drawBackground: true, doMouseoverSound: false, active: false);
                GUI.color = Color.white;
            }

            __result += Gap + ButtonHeight;
        }
#pragma warning restore RCS1163

        private static void OpenCreateWithSurgeonMenu(
            object operations,
            Pawn patient,
            RecipeDef recipe,
            BodyPartRecord part)
        {
            List<FloatMenuOption> options = new();
            List<Pawn> candidates = SurgeonCandidates.GetAssignableSurgeons(patient).ToList();
            if (candidates.Count == 0)
            {
                options.Add(new FloatMenuOption(KeyedKeys.UI.NoCandidates.Translate(), null));
            }
            else
            {
                foreach (Pawn candidate in candidates)
                {
                    Pawn local = candidate;
                    options.Add(new FloatMenuOption(
                        SurgeonCandidates.FormatCandidateLabel(local),
                        () =>
                        {
                            NiceHealthTabCompat.ConfirmThenCreate(patient, recipe, () =>
                            {
                                Bill_Medical bill = SurgeonAssignment.CreateSurgeryBill(
                                    patient, recipe, part, local,
                                    sendMessages: false);
                                NiceHealthTabCompat.SetSelected(operations, bill);
                                SoundDefOf.ColonistOrdered.PlayOneShotOnCamera();
                            });
                        }));
                }
            }

            // 맨 아래 "아무나": NHT Assign과 같이 제한 없이 등록.
            options.Add(new FloatMenuOption(
                KeyedKeys.UI.AnySurgeon.Translate(),
                () =>
                {
                    NiceHealthTabCompat.ConfirmThenCreate(patient, recipe, () =>
                    {
                        Bill_Medical bill = SurgeonAssignment.CreateSurgeryBill(
                            patient, recipe, part, null,
                            sendMessages: false);
                        NiceHealthTabCompat.SetSelected(operations, bill);
                        SoundDefOf.ColonistOrdered.PlayOneShotOnCamera();
                    });
                }));

            Find.WindowStack.Add(new FloatMenu(options));
        }
    }
}
