using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.DataStructures;
using Terraria;
using Terraria.ModLoader;

namespace CupheadFinger.Projectiles
{
    internal class SpreadShot : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.aiStyle = 0;
            Projectile.timeLeft = 20;
            Projectile.width = 16; //Set the hitbox width
            Projectile.height = 16; //Set the hitbox height
            Projectile.friendly = true; //Tells the game whether it is friendly to players/friendly npcs or not
            Projectile.hostile = false; //Tells the game whether it is hostile to players or not
            Projectile.tileCollide = true; //Tells the game whether or not it can collide with a tile
            Projectile.ignoreWater = true; //Tells the game whether or not projectile will be affected by water
            Projectile.DamageType = DamageClass.Magic; //Tells the game whether it is a ranged projectile or not
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[1] == 0)
            {
                float numberProjectiles = 2; // 2 shots

                for (int i = 0; i < numberProjectiles; i++)
                {

                    Vector2 vel = Projectile.velocity.RotatedBy(MathHelper.ToRadians(-22.5f + 45 * i));
                    Projectile.NewProjectile(Projectile.GetSource_NaturalSpawn(), Projectile.Center, vel, Projectile.type, Projectile.damage, Projectile.knockBack, Projectile.owner, 0, 1);
                }
            }
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
    }
}
