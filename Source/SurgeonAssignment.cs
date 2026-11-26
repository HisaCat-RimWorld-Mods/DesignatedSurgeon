using RimWorld;
using Verse;
using Verse.AI;

namespace HisaCat.DesignatedSurgeon
{
    /// <summary>
    /// 수술 Bill에 대한 바닐라 <see cref="Bill"/> 폰 제한 API의 얇은 래퍼입니다.
    /// 저장, 적용은 게임이 담당하며, 이 타입은 호출 지점만 모읍니다.
    /// </summary>
    public static class SurgeonAssignment
    {
        public static Pawn GetSurgeon(Bill_Medical bill)
        {
            if (bill == null) return null;

            return bill.PawnRestriction;
        }

        public static bool HasSurgeon(Bill_Medical bill) => GetSurgeon(bill) != null;

        /// <summary>집도의를 지정합니다.</summary>
        /// <remarks>
        /// 해당 수술을 이미 진행 중인 림이 지정된 집도의와 다르면, 해당 림의 작업을 취소합니다.
        /// </remarks>
        public static void Assign(Bill_Medical bill, Pawn surgeon)
        {
            if (bill == null || surgeon == null)
                return;

            bill.SetPawnRestriction(surgeon);
            InterruptUnassignedSurgeon(bill, surgeon);
        }

        /// <summary>집도의 지정을 해제하여 누구나 수술할 수 있도록 합니다.</summary>
        /// <remarks>
        /// 이미 진행 중인 수술에는 영향을 주지 않습니다.
        /// </remarks>
        public static void Unassign(Bill_Medical bill)
        {
            if (bill == null)
                return;

            bill.SetAnyPawnRestriction();
        }

        /// <summary>
        /// 수술 Bill을 만들고, <paramref name="surgeon"/>이 있으면 해당 폰으로 제한합니다.
        /// surgeon이 null이면 바닐라와 같이 제한 없이 등록합니다.
        /// </summary>
        public static Bill_Medical CreateSurgeryBill(Pawn patient, RecipeDef recipe, BodyPartRecord part, Pawn surgeon, bool sendMessages = true)
        {
            Bill_Medical bill = HealthCardUtility.CreateSurgeryBill(patient, recipe, part, null, sendMessages);
            if (surgeon != null) Assign(bill, surgeon);

            return bill;
        }

        /// <summary>
        /// <paramref name="bill"/>을 현재 Job으로 수행 중이며 <paramref name="surgeon"/>이 아닌 림의 작업을 강제 중단합니다.
        /// </summary>
        private static void InterruptUnassignedSurgeon(Bill_Medical bill, Pawn surgeon)
        {
            // 의료 BillGiver는 Pawn 또는 Corpse. MapHeld로 맵을 얻는다.
            Thing billGiver = bill.billStack?.billGiver as Thing;
            Map map = billGiver?.MapHeld;
            if (map == null) return;

            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (pawn == null || pawn == surgeon || pawn.Dead)
                    continue;

                Job job = pawn.CurJob;
                if (job == null || job.bill != bill)
                    continue;

                // 집도의 지정에 따라 기존 작업을 강제로 중단합니다.
                pawn.jobs?.EndCurrentJob(JobCondition.InterruptForced);
            }
        }
    }
}
