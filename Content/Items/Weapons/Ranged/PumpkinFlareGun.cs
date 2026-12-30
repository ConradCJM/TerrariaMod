using SomethingCreative.Content.Items.Ammo.Pumpkins;
using SomethingCreative.Content.Items.Weapons.Melee;
using SomethingCreative.Content.Projectiles.PumpkinFlareGun;
using SomethingCreative.Content.Projectiles.Pumpkins;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace SomethingCreative.Content.Items.Weapons.Ranged
{
    public class PumpkinFlareGun : ModItem
    {
        public override void SetDefaults()
        {
            Item.reuseDelay = 60;
            Item.damage = 670;

            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
            {
                if (calamity.TryFind<ModRarity>("ExoticRainbow", out ModRarity exoticRainbow))
                {
                    Item.rare = exoticRainbow.Type;

                }
                else
                {
                    Item.rare = ItemRarityID.Master;
                }
            }
            else
            {
                Item.rare = ItemRarityID.Master;
            }

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.knockBack = 0f;

            Item.shoot = ModContent.ProjectileType<PumpkinFlareProjectile>();
            Item.shootSpeed = 18f;

            Item.ArmorPenetration = 300;

            Item.crit = 6;

            Item.DamageType = DamageClass.Ranged;
            Item.UseSound = SoundID.Item122 with { PitchVariance = 0.1f, Pitch = 0.3f };
        }

        public override Nullable<bool> UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {
            var modPlayer = player.GetModPlayer<SkibidiPlayer>();
            modPlayer.flareCoolDown = 60 * 45;//(60 ticks/1 second) * 45 seconds
            return base.UseItem(player);
        }

        public override bool CanUseItem(Player player)
        {
            var modPlayer = player.GetModPlayer<SkibidiPlayer>();
            if (modPlayer.flareCoolDown > 0)
            {
                return false;
            }
            return base.CanUseItem(player);
        }

        public override void AddRecipes()
        {
            Recipe r = CreateRecipe();
            r.AddIngredient(ItemID.FlareGun, 1);
            r.AddIngredient(ModContent.ItemType<DirtPumpkinAmmo>(), 67);
            r.AddIngredient(ModContent.ItemType<PumpkinAmmo>(), 67);
            r.AddIngredient(ModContent.ItemType<FlamingPumpkinAmmo>(), 67);
            r.AddIngredient(ModContent.ItemType<CrystalSlimePumpkinAmmo>(), 67);
            r.AddIngredient(ModContent.ItemType<ChlorophytePumpkinAmmo>(), 67);
            r.AddIngredient(ModContent.ItemType<VoidPumpkinAmmo>(), 67);
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind<ModTile>("CosmicAnvil", out ModTile cosmicAnvil))
            {
                if (calamity.TryFind<ModItem>("CosmiliteBar", out ModItem cosmiliteBar))
                {
                    r.AddIngredient(cosmiliteBar.Type, 25).AddTile(cosmicAnvil.Type);

                }

            }
            else
            {
                r.AddTile(TileID.LunarCraftingStation);
            }
            r.AddIngredient(ItemID.LunarBar, 25);
            r.Register();

        }

        public class SkibidiPlayer : ModPlayer
        {
            public int flareCoolDown = 0;


            public override void ResetEffects()
            {
                if (flareCoolDown >= 0)
                {
                    flareCoolDown--;

                }
                if (flareCoolDown == 0)
                {
                    SoundEngine.PlaySound(SoundID.AbigailSummon with {Pitch = 0.7f, PitchVariance = 0.2f, Volume = 5f }, Player.Center);

                    for (int i = 0; i < 8; i++)
                    {
                        Dust.NewDustPerfect(
                                Player.Center,
                                DustID.GemRuby,
                                Main.rand.NextVector2Circular(8f, 8f),
                                150,
                                default,
                                1f
                            );
                        Dust.NewDustPerfect(
                                        Player.Center,
                                        DustID.GemDiamond,
                                        Main.rand.NextVector2Circular(8f, 8f),
                                        150,
                                        default,
                                        1f
                                    );
                        Dust.NewDustPerfect(
                                            Player.Center,
                                            DustID.GemAmber,
                                            Main.rand.NextVector2Circular(1f, 1f),
                                            150,
                                            default,
                                            2f
                                        );
                    }
                }
            }

        }
    }
}
