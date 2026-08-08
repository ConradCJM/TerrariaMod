using Terraria;
using Terraria.ModLoader;

//custom class for julian

namespace SomethingCreative.Content.Classes
{
    public class MamboDamage : DamageClass
    {
        public override StatInheritanceData GetModifierInheritance(DamageClass damageClass)
        {
            if (damageClass == DamageClass.Generic)
                return StatInheritanceData.Full;

            return new StatInheritanceData(
                damageInheritance: 2f,
                critChanceInheritance: 2f,
                attackSpeedInheritance: 2f,
                armorPenInheritance: 2f,
                knockbackInheritance: 2f);
        }

        public override bool GetEffectInheritance(DamageClass damageClass)
        {
            return false;
        }

        public override void SetDefaultStats(Player player)
        {
            player.GetArmorPenetration<MamboDamage>() += 999;
            player.GetCritChance<MamboDamage>() += 100;
            player.GetKnockback<MamboDamage>() += 100;
        }

        public override bool UseStandardCritCalcs => true;

        public override bool ShowStatTooltipLine(Player player, string lineName)
        {
            return base.ShowStatTooltipLine(player, lineName);
        }
    }
}
