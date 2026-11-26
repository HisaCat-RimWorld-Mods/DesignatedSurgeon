using System;
using System.Collections.Generic;
using System.Linq;
using HisaCat.DesignatedSurgeon.Settings;
using RimWorld;
using Verse;

namespace HisaCat.DesignatedSurgeon
{
    /// <summary>집도의 FloatMenu용 의사 후보를 모으고 메뉴 옵션을 만듭니다.</summary>
    public static class SurgeonCandidates
    {
        public static int GetMedicalSkillLevel(Pawn pawn)
        {
            if (pawn?.skills == null) return 0;

            return pawn.skills.GetSkill(SkillDefOf.Medicine).Level;
        }

        public static IEnumerable<Pawn> GetAssignableSurgeons(Pawn patient)
        {
            var pawns = PawnsFinder.AllMaps_FreeColonists.Where(pawn => CanBeAssignedAsSurgeon(pawn, patient));

            // 의료 스킬 높은 순으로 정렬
            if (DesignatedSurgeonModSettings.Instance.SortByMedicalSkill)
            {
                pawns = pawns.OrderByDescending(GetMedicalSkillLevel)
                    .ThenBy(pawn => pawn.LabelShortCap, StringComparer.CurrentCultureIgnoreCase);
            }

            return pawns;
        }

        public static bool CanBeAssignedAsSurgeon(Pawn pawn, Pawn patient)
        {
            if (pawn == null) return false;

            if (pawn.Dead) return false;
            if (pawn == patient) return false;
            if (pawn.workSettings == null) return false;
            if (pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor)) return false; // 결격 체크
            if (pawn.workSettings.WorkIsActive(WorkTypeDefOf.Doctor) == false) return false; // 작업 활성화 체크

            return true;
        }

        /// <summary>집도의 후보 문구: "이름 (의료 N)".</summary>
        public static string FormatCandidateLabel(Pawn pawn)
            => KeyedKeys.UI.CandidateLabel.Translate(pawn.LabelShortCap, GetMedicalSkillLevel(pawn));

        /// <summary>집도의 지정 버튼 문구: "집도의: 아무나" / "집도의: 이름 (의료 N)".</summary>
        public static string FormatBillSurgeonButtonLabel(Bill_Medical bill)
        {
            Pawn surgeon = SurgeonAssignment.GetSurgeon(bill);
            if (surgeon == null)
                return KeyedKeys.UI.SurgeonLabel.Translate(KeyedKeys.UI.AnySurgeon.Translate());

            return KeyedKeys.UI.SurgeonLabel.Translate(FormatCandidateLabel(surgeon));
        }

        /// <summary>
        /// 기존 수술 Bill의 집도의 지정/변경/해제 메뉴입니다.
        /// 후보가 먼저 오고, 맨 아래 "아무나"는 제한을 해제합니다.
        /// </summary>
        public static List<FloatMenuOption> BuildAssignMenuOptions(Bill_Medical bill)
        {
            List<FloatMenuOption> options = new();
            if (bill == null) return options;

            Pawn patient = null;
            try
            {
                patient = bill.GiverPawn;
            }
            catch (InvalidOperationException)
            {
                // 아직 폰에 붙지 않은 Bill.
            }

            Pawn current = SurgeonAssignment.GetSurgeon(bill);
            List<Pawn> candidates = GetAssignableSurgeons(patient).ToList();
            if (candidates.Count == 0 && current == null)
            {
                options.Add(new FloatMenuOption(KeyedKeys.UI.NoCandidates.Translate(), null));
            }
            else
            {
                foreach (Pawn candidate in candidates)
                {
                    Pawn local = candidate;
                    bool isCurrent = current == local;
                    string label = FormatCandidateLabel(local);
                    if (isCurrent)
                        options.Add(new FloatMenuOption(label, null));
                    else
                        options.Add(new FloatMenuOption(label, () => SurgeonAssignment.Assign(bill, local)));
                }
            }

            // 맨 아래 "아무나": 제한을 풀어 아무 의사나 수술 가능하게 함.
            string anyoneLabel = KeyedKeys.UI.AnySurgeon.Translate();
            if (current == null)
                options.Add(new FloatMenuOption(anyoneLabel, null));
            else
                options.Add(new FloatMenuOption(anyoneLabel, () => SurgeonAssignment.Unassign(bill)));

            return options;
        }

        public static void OpenAssignMenu(Bill_Medical bill)
        {
            if (bill == null) return;

            Find.WindowStack.Add(new FloatMenu(BuildAssignMenuOptions(bill)));
        }

    }
}
