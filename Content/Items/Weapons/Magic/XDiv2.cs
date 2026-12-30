using Microsoft.Xna.Framework;
using SomethingCreative.Content.Projectiles.XDiv2;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace SomethingCreative.Content.Items.Weapons.Magic
{
    public class XDiv2 : ModItem
    {
        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.shootSpeed = 20f;
            Item.damage = 15;
            Item.DamageType = DamageClass.Magic;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.scale = 0.35f;
            Item.mana = 20;
            Item.alpha = 100;
            Item.crit = 6;
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.DD2_DarkMageHealImpact with { PitchVariance = 0.2f, Pitch = 0.3f };
        }
        public override void SetStaticDefaults()
        {
            Item.staff[Item.type] = true;
        }
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            Vector2 direction = Main.MouseWorld - player.Center;
            //player.itemRotation = direction.ToRotation();

            //flip player based on mouse direction
            player.direction = direction.X >= 0 ? 1 : -1;
        }

        public override Nullable<bool> UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */
        {

            int manaUsed = player.statMana;
            if (manaUsed >= 0)
            {
                player.statMana = -10;

                int damage = manaUsed + Item.damage;
                damage = damage / 4;

                Vector2 direction = Main.MouseWorld - player.Center;
                direction.Normalize();

                Projectile.NewProjectile(
                    player.GetSource_ItemUse(Item),
                    player.Center,
                    direction * Item.shootSpeed,
                    ModContent.ProjectileType<RecursiveDivBolt>(),
                    damage,
                    0f,
                    player.whoAmI
                );

            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.IronBar, 15).AddIngredient(ItemID.ManaCrystal, 3).AddTile(TileID.Anvils).Register();
            CreateRecipe().AddIngredient(ItemID.LeadBar, 15).AddIngredient(ItemID.ManaCrystal, 3).AddTile(TileID.Anvils).Register();
        }

        //doesnt do anything just leaving this here so i can reference what the codfe shoulld look like in the projectile
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            int damage = damageDone;
            while (Main.rand.NextBool())
            {
                damage = damage / 2;
                target.SimpleStrikeNPC(damage, 0, true, 0, DamageClass.Magic, false, 0, false);
            }
        }
    }
}
