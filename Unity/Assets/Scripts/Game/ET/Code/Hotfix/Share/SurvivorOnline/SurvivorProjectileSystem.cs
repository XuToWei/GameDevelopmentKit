using System.Collections.Generic;

namespace ET
{
    public static class SurvivorProjectileSystem
    {
        public static void TickProjectiles(this SurvivorWorldComponent self)
        {
            self.Runtime.ProjectileRemovalStateIds.Clear();
            foreach (KeyValuePair<long, SurvivorProjectileState> pair in self.Data.Projectiles)
            {
                SurvivorProjectileState projectile = pair.Value;
                projectile.PositionX += projectile.VelocityX;
                projectile.PositionY += projectile.VelocityY;
                projectile.RemainingTicks--;
                if (projectile.RemainingTicks <= 0 || self.TryHitMonster(projectile))
                {
                    self.Runtime.ProjectileRemovalStateIds.Add(projectile.StateId);
                }
            }

            for (int index = 0; index < self.Runtime.ProjectileRemovalStateIds.Count; index++)
            {
                self.Data.Projectiles.Remove(self.Runtime.ProjectileRemovalStateIds[index]);
                self.Data.ProjectileSetRevision++;
            }
        }

        private static bool TryHitMonster(this SurvivorWorldComponent self, SurvivorProjectileState projectile)
        {
            foreach (KeyValuePair<long, SurvivorMonsterState> pair in self.Data.Monsters)
            {
                SurvivorMonsterState monster = pair.Value;
                if (!monster.Alive)
                {
                    continue;
                }

                if (!SurvivorMath.Overlaps(projectile.PositionX, projectile.PositionY, SurvivorDefaults.ProjectileCollisionRadius, SurvivorDefaults.ProjectileCollisionRadius, monster.PositionX, monster.PositionY, SurvivorDefaults.MonsterCollisionRadius, SurvivorDefaults.MonsterCollisionRadius))
                {
                    continue;
                }

                monster.Hp -= projectile.Damage;
                return true;
            }

            return false;
        }
    }
}
