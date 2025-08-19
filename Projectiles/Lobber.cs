using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace CupheadFinger.Projectiles
{
    internal class Lobber : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.aiStyle = 2;
            Projectile.timeLeft = 300;
            Projectile.width = 16; //Set the hitbox width
            Projectile.height = 16; //Set the hitbox height
            Projectile.friendly = true; //Tells the game whether it is friendly to players/friendly npcs or not
            Projectile.hostile = false; //Tells the game whether it is hostile to players or not
            Projectile.tileCollide = true; //Tells the game whether or not it can collide with a tile
            Projectile.ignoreWater = true; //Tells the game whether or not projectile will be affected by water
            Projectile.DamageType = DamageClass.Magic; //Tells the game whether it is a ranged projectile or not
        }
        private int bounces = 0;
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (bounces < 3)
            {
                bounces++;
                if (Projectile.velocity.X != oldVelocity.X)
                {
                    Projectile.velocity.X *= -1;
                }
                if (Projectile.velocity.Y != oldVelocity.Y)
                {
                    Projectile.velocity.Y *= -1;
                }
                return false;
            }
            return true;
        }
    }
}
