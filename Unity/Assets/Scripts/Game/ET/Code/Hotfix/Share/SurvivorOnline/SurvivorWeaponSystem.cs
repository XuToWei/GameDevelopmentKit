using System;
using System.Collections.Generic;

namespace ET
{
    public static class SurvivorWeaponSystem
    {
        public static void TickWeapons(this SurvivorWorldComponent self)
        {
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in self.Data.Players)
            {
                SurvivorPlayerState player = pair.Value;
                if (!player.Alive)
                {
                    continue;
                }

                self.TickSwordWave(player);
                self.TickAutoFire(player);
            }
        }

        private static void TickSwordWave(this SurvivorWorldComponent self, SurvivorPlayerState player)
        {
            if (player.SwordWaveCooldown > 0)
            {
                player.SwordWaveCooldown--;
            }

            if (player.SwordWaveCooldown > 0)
            {
                return;
            }

            foreach (KeyValuePair<long, SurvivorMonsterState> pair in self.Data.Monsters)
            {
                SurvivorMonsterState monster = pair.Value;
                if (!monster.Alive)
                {
                    continue;
                }

                if (!SurvivorMath.Overlaps(player.PositionX, player.PositionY, SurvivorDefaults.SwordWaveRangeX, SurvivorDefaults.SwordWaveRangeY, monster.PositionX, monster.PositionY, SurvivorDefaults.MonsterCollisionRadius, SurvivorDefaults.MonsterCollisionRadius))
                {
                    continue;
                }

                monster.Hp -= SurvivorDefaults.SwordWaveDamage;
            }

            player.SwordWaveRevision++;
            player.SwordWaveCooldown = SurvivorDefaults.SwordWaveIntervalTicks;
        }

        private static void TickAutoFire(this SurvivorWorldComponent self, SurvivorPlayerState player)
        {
            if (player.AutoFireLevel <= 0)
            {
                return;
            }

            if (player.AutoFireCooldown > 0)
            {
                player.AutoFireCooldown--;
            }

            if (player.AutoFireCooldown > 0)
            {
                return;
            }

            SurvivorMonsterState targetMonster = self.FindNearestMonster(player);
            if (targetMonster == null)
            {
                return;
            }

            int deltaX = targetMonster.PositionX - player.PositionX;
            int deltaY = targetMonster.PositionY - player.PositionY;
            CalculateAutoFireVelocity(deltaX, deltaY, out int velocityX, out int velocityY);
            self.SpawnProjectile(player, velocityX, velocityY);
            player.AutoFireCooldown = player.AutoFireIntervalTicks();
        }

        private static SurvivorMonsterState FindNearestMonster(this SurvivorWorldComponent self, SurvivorPlayerState player)
        {
            SurvivorMonsterState targetMonster = null;
            long nearestDistanceSquared = long.MaxValue;
            foreach (KeyValuePair<long, SurvivorMonsterState> pair in self.Data.Monsters)
            {
                SurvivorMonsterState monster = pair.Value;
                if (!monster.Alive)
                {
                    continue;
                }

                long distanceSquared = SurvivorMath.DistanceSquared(monster.PositionX, monster.PositionY, player.PositionX, player.PositionY);
                if (distanceSquared > nearestDistanceSquared ||
                    distanceSquared == nearestDistanceSquared && targetMonster != null && monster.StateId >= targetMonster.StateId)
                {
                    continue;
                }

                nearestDistanceSquared = distanceSquared;
                targetMonster = monster;
            }

            return targetMonster;
        }

        private static void CalculateAutoFireVelocity(int deltaX, int deltaY, out int velocityX, out int velocityY)
        {
            if (deltaX == 0 && deltaY == 0)
            {
                velocityX = SurvivorDefaults.ProjectileMovePerTick;
                velocityY = 0;
                return;
            }

            double distance = Math.Sqrt((long)deltaX * deltaX + (long)deltaY * deltaY);
            velocityX = (int)Math.Round(deltaX * SurvivorDefaults.ProjectileMovePerTick / distance, MidpointRounding.AwayFromZero);
            velocityY = (int)Math.Round(deltaY * SurvivorDefaults.ProjectileMovePerTick / distance, MidpointRounding.AwayFromZero);
        }

        private static void SpawnProjectile(this SurvivorWorldComponent self, SurvivorPlayerState player, int velocityX, int velocityY)
        {
            long stateId = self.AllocateStateId();
            self.Data.Projectiles.Add(
                stateId,
                SurvivorWorldFactory.CreateProjectile(
                    stateId,
                    player.PlayerId,
                    player.PositionX,
                    player.PositionY,
                    velocityX,
                    velocityY,
                    player.ProjectileDamage()));
            self.Data.ProjectileSetRevision++;
        }
    }
}
