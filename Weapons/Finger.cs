using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using CupheadFinger.Projectiles;
using Microsoft.CodeAnalysis;
using System;

namespace CupheadFinger.Weapons
{
    internal class Finger : ModItem
    {
        private int mode = 0;
        private int holdTime = 0; // Counter to track how long the mouse is held down
        private bool isHolding = false;
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.Magic;
            Item.width = 40;
            Item.height = 40;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Red;
            Item.value = 100000;

            if (mode == 0) //peashooter
            {
                Item.damage = 10;
                Item.shootSpeed = 10f;
                Item.knockBack = 1;
                Item.useTime = 15;
                Item.useAnimation = 15;
                Item.shoot = ModContent.ProjectileType<Peashooter>();
            }
            if (mode == 1) //spreadshot
            {
                Item.damage = 5;
                Item.shootSpeed = 10f;
                Item.knockBack = 1;
                Item.useTime = 15;
                Item.useAnimation = 15;
                Item.shoot = ModContent.ProjectileType<SpreadShot>();
            }
            if (mode == 2) //chaser
            {
                Item.damage = 7;
                Item.shootSpeed = 9f;
                Item.knockBack = 0;
                Item.useTime = 15;
                Item.useAnimation = 15;
                Item.shoot = ModContent.ProjectileType<Chaser>();
            }
            if (mode == 3) //roundabout
            {
                Item.damage = 10;
                Item.shootSpeed = 14f;
                Item.knockBack = 6;
                Item.useTime = 15;
                Item.useAnimation = 15;
                Item.shoot = ModContent.ProjectileType<Roundabout>();
            }
            if (mode == 4) //lobber
            {
                Item.damage = 15;
                Item.shootSpeed = 8f;
                Item.knockBack = 6;
                Item.useTime = 25;
                Item.useAnimation = 25;
                Item.shoot = ModContent.ProjectileType<Lobber>();
            }
            if (mode == 5) //crackshot
            {
                Item.damage = 10;
                Item.shootSpeed = 10f;
                Item.knockBack = 6;
                Item.useTime = 20;
                Item.useAnimation = 20;
                Item.shoot = ModContent.ProjectileType<Crackshot>();
            }
            if (mode == 6) //chargeshot
            {
                Item.damage = 8;
                Item.shootSpeed = 10f;
                Item.knockBack = 6;
                Item.useTime = 15;
                Item.useAnimation = 15;
            }

        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                mode++;
                if (mode > 6)
                {
                    mode = 0;
                }
                return false;
            }
            return true;
            
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Item.channel = false;
            Item.autoReuse = true;
            if (mode == 1)
            {
                type = ModContent.ProjectileType<SpreadShot>();
            }
            if (mode == 2)
            {
                type = ModContent.ProjectileType<Chaser>();
            }
            if (mode == 3) 
            {
                type = ModContent.ProjectileType<Roundabout>();
            }
            if (mode == 4)
            {
                type = ModContent.ProjectileType<Lobber>();
            }
            if (mode == 5)
            {
                type = ModContent.ProjectileType<Crackshot>();
            }
            if (mode == 6)
            {
                Item.channel = true;
                Item.autoReuse = false;
                type = 0;
                return;
            }
        }

        public override void HoldItem(Player player)
        {
            
            if (mode == 6)
            {
                if (player.channel) // If the player is holding down the mouse
                {
                    isHolding = true;
                    holdTime++; // Increment the hold time by 1 tick
                }
                else if (isHolding) // The mouse button was just released
                {
                    isHolding = false;

                    if (holdTime >= 60) // 60 ticks = 1 seconds
                    {
                        FireProjectile(player, ModContent.ProjectileType<Charge>());
                    }
                    else
                    {
                        FireProjectile(player, ModContent.ProjectileType<Uncharge>());
                    }
                    holdTime = 0; // Reset the hold time
                }
            }
        }
        private void FireProjectile(Player player, int type)
        {
            // Fire the projectile in the direction the player is facing
            Vector2 direction = Main.MouseWorld - player.Center;
            direction.Normalize();
            direction *= Item.shootSpeed;

            // Spawn the projectile
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, direction, type, Item.damage, Item.knockBack, player.whoAmI);
        }
    }

}
