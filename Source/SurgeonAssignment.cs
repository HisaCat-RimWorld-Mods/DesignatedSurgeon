using RimWorld;
using Verse;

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

        public static void Assign(Bill_Medical bill, Pawn surgeon)
        {
            if (bill == null || surgeon == null)
                return;

            bill.SetPawnRestriction(surgeon);
        }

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
    }
}
