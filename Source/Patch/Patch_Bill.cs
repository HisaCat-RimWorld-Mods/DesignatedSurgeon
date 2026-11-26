using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using HisaCat.DesignatedSurgeon.Settings;
using RimWorld;
using UnityEngine;
using Verse;

namespace HisaCat.DesignatedSurgeon.Patch
{
    /// <summary>수술 Bill 행 높이에 여유를 더합니다.</summary>
    [HarmonyPatch(typeof(Bill), nameof(Bill.DoInterface))]
    internal static class Patch_Bill_DoInterface_Height
    {
        internal const float MedicalExtraHeight = 16f;

        internal static readonly float VanillaBaseHeight = ReadVanillaBaseHeight();

        static float ReadVanillaBaseHeight()
        {
            FieldInfo field = AccessTools.Field(typeof(Bill), "InterfaceBaseHeight");
            return (float)field.GetRawConstantValue();
        }

        static float GetInterfaceHeight(Bill bill, float vanillaBase)
            => bill is Bill_Medical ? vanillaBase + MedicalExtraHeight : vanillaBase;

        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                // IL에 들어 있는 바닐라 높이를 그대로 두고, 그 값에 추가분만 더합니다.
                if (instruction.opcode == OpCodes.Ldc_R4 && (float)instruction.operand == VanillaBaseHeight)
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return instruction;
                    yield return CodeInstruction.Call(
                        typeof(Patch_Bill_DoInterface_Height),
                        nameof(GetInterfaceHeight));
                }
                else
                {
                    yield return instruction;
                }
            }
        }
    }

    /// <summary>
    /// 바닐라 Bill 설정 줄에서 정보(i) 버튼 왼쪽에 집도의 버튼을 그립니다.
    /// 왼쪽은 라벨과 같은 패딩으로 붙이고, i는 카드 하단 기준으로 올린 뒤 그 줄에 맞춥니다.
    /// </summary>
    [HarmonyPatch(typeof(Bill), "DoConfigInterface")]
    internal static class Patch_Bill_DoConfigInterface
    {
        private const float ConfigRowOffsetY = 29f;
        private const float InfoButtonHalf = 12f;
        private const float LeftPad = 28f;
        private const float ButtonHeight = 22f;
        private const float LabelInnerPad = 8f;

        private const float InfoButtonRaiseFromBottom = 6f;
        private const float SurgeonButtonRaiseFromBottom = 0f;
        private const float SurgeonButtonRightPadding = 12f;

        // 바닐라에서 i는 카드 하단에 붙습니다(설정 줄 높이 24).
        // 카드가 커져도 하단 기준으로 두고, 상수만큼 위로 올립니다.
        [HarmonyPrefix]
        static void Prefix(Bill __instance, ref Rect rect)
        {
            if (__instance is Bill_Medical)
            {
                float vanillaHeight = Patch_Bill_DoInterface_Height.VanillaBaseHeight;
                rect.y = Mathf.Max(0f, rect.yMax - vanillaHeight - InfoButtonRaiseFromBottom);
                rect.height = vanillaHeight;
            }
        }

        [HarmonyPostfix]
        static void Postfix(Bill __instance, Rect rect, Color baseColor)
        {
            if (__instance is not Bill_Medical medical)
                return;

            // Bill.DoConfigInterface와 동일한 보정으로 i 위치를 구합니다.
            Rect configRect = rect;
            configRect.yMin += ConfigRowOffsetY;
            float centerY = configRect.center.y;
            float infoX = configRect.xMax - (configRect.yMax - centerY) - InfoButtonHalf;

            float buttonWidth = infoX - SurgeonButtonRightPadding - LeftPad;

            // 왼쪽은 수술명 라벨과 같이 붙입니다.
            Rect buttonRect = new(
                LeftPad,
                configRect.yMax - SurgeonButtonRaiseFromBottom - ButtonHeight,
                buttonWidth,
                ButtonHeight);

            string fullLabel = SurgeonCandidates.FormatBillSurgeonButtonLabel(medical);

            GameFont oldFont = Text.Font;
            Text.Font = GameFont.Tiny;
            string shownLabel = fullLabel.Truncate(buttonWidth - LabelInnerPad);

            GUI.color = baseColor;
            if (Widgets.ButtonText(buttonRect, shownLabel))
                SurgeonCandidates.OpenAssignMenu(medical);

            string tip = shownLabel == fullLabel
                ? KeyedKeys.UI.SurgeonButtonTip.Translate()
                : fullLabel + "\n\n" + KeyedKeys.UI.SurgeonButtonTip.Translate();
            TooltipHandler.TipRegion(buttonRect, tip);

            GUI.color = Color.white;
            Text.Font = oldFont;
        }
    }

    /// <summary>
    /// 집도의 사망 시 수술 Bill 처리를 설정에 맞게 가로챕니다.
    /// ON: Bill 삭제 + 취소 메시지. OFF: 제한만 해제(아무나) + 전용 메시지.
    /// 바닐라 <c>MessageBillValidationPawnUnavailable</c>는 사망 경로에서 쓰지 않습니다.
    /// 납치, 세력 이탈 등은 기존 바닐라 <see cref="Bill.ValidateSettings"/>를 그대로 따릅니다.
    /// </summary>
    [HarmonyPatch(typeof(Bill), nameof(Bill.ValidateSettings))]
    internal static class Patch_Bill_ValidateSettings
    {
        [HarmonyPrefix]
        static bool Prefix(Bill __instance)
        {
            if (__instance is not Bill_Medical medical)
                return true;

            Pawn surgeon = SurgeonAssignment.GetSurgeon(medical);
            if (surgeon == null || surgeon.Dead == false)
                return true;

            if (medical == BillUtility.Clipboard)
            {
                SurgeonAssignment.Unassign(medical);
                return false;
            }

            string surgeryLabel = medical.Label;
            string surgeonLabel = surgeon.LabelShortCap;

            if (DesignatedSurgeonModSettings.Instance.CancelSurgeryOnSurgeonDeath)
            {
                medical.billStack?.Delete(medical);
                Messages.Message(
                    KeyedKeys.Messages.SurgeryCancelledSurgeonDied.Translate(surgeonLabel, surgeryLabel),
                    MessageTypeDefOf.NegativeEvent);
            }
            else
            {
                SurgeonAssignment.Unassign(medical);
                Messages.Message(
                    KeyedKeys.Messages.SurgeonClearedSurgeonDied.Translate(surgeonLabel, surgeryLabel),
                    MessageTypeDefOf.NegativeEvent);
            }

            return false;
        }
    }
}
