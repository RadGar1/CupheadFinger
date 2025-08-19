using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;
using System.Numerics;

namespace CupheadFinger.Projectiles
{
    internal class Roundabout : ModProjectile
    {
        //have it's velocity continuously decrease then if count < 1 change multiply the velocity by -1 and have it continuously increase
        public override void SetDefaults()
        {
            Projectile.aiStyle = 0;
            Projectile.timeLeft = 300;
            Projectile.width = 16; //Set the hitbox width
            Projectile.height = 14; //Set the hitbox height
            Projectile.friendly = true; //Tells the game whether it is friendly to players/friendly npcs or not
            Projectile.hostile = false; //Tells the game whether it is hostile to players or not
            Projectile.tileCollide = true; //Tells the game whether or not it can collide with a tile
            Projectile.ignoreWater = true; //Tells the game whether or not projectile will be affected by water
            Projectile.DamageType = DamageClass.Magic; //Tells the game whether it is a ranged projectile or not
        }
        private bool turn = false;
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (!turn)
            {
                Projectile.velocity *= 0.95f;
            }
            if (Projectile.velocity.X < 1 && Projectile.velocity.Y < 1 && Projectile.velocity.X > -1 && Projectile.velocity.Y > -1 && !turn)
            {
                turn = true;
                Projectile.velocity *= -1;
            }
            if (turn)
            {
                Projectile.velocity *= 1.05f;
            }
        }
    }
}