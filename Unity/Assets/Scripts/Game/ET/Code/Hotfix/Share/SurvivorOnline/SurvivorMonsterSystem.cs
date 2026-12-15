using System.Collections.Generic;

namespace ET
{
    public static class SurvivorMonsterSystem
    {
        public static void SpawnMonster(this SurvivorWorldComponent self)
        {
            if (self.Data.Players.Count == 0)
            {
                return;
            }

            ChooseSpawnPosition(self, out int spawnPositionX, out int spawnPositionY);
            long stateId = self.AllocateStateId();
            SurvivorMonsterState monster = SurvivorWorldFactory.CreateMonster(stateId, spawnPositionX, spawnPositionY);
            self.Data.Monsters.Add(stateId, monster);
            self.Data.MonsterSetRevision++;
            self.AttachMonsterReaction(monster);
        }

        public static void TickMonsterMovementAndContact(this SurvivorWorldComponent self)
        {
            foreach (KeyValuePair<long, SurvivorMonsterState> pair in self.Data.Monsters)
            {
                SurvivorMonsterState monster = pair.Value;
                if (!monster.Alive)
                {
                    continue;
                }

                SurvivorPlayerState targetPlayer = self.FindNearestAlivePlayer(monster);
                if (targetPlayer == null)
                {
                    continue;
                }

                monster.TargetPlayerId = targetPlayer.PlayerId;
                int targetDeltaX = targetPlayer.PositionX - monster.PositionX;
                int targetDeltaY = targetPlayer.PositionY - monster.PositionY;
                monster.PositionX += SurvivorMath.Sign(targetDeltaX) * SurvivorDefaults.MonsterMovePerTick;
                monster.PositionY += SurvivorMath.Sign(targetDeltaY) * SurvivorDefaults.MonsterMovePerTick;
                if (SurvivorMath.Overlaps(monster.PositionX, monster.PositionY, SurvivorDefaults.MonsterCollisionRadius, SurvivorDefaults.MonsterCollisionRadius, targetPlayer.PositionX, targetPlayer.PositionY, SurvivorDefaults.PlayerCollisionRadius, SurvivorDefaults.PlayerCollisionRadius))
                {
                    targetPlayer.Hp -= SurvivorDefaults.MonsterContactDamagePerTick;
                }
            }
        }

        private static SurvivorPlayerState FindNearestAlivePlayer(this SurvivorWorldComponent self, SurvivorMonsterState monster)
        {
            SurvivorPlayerState targetPlayer = null;
            int nearestDistance = int.MaxValue;
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in self.Data.Players)
            {
                SurvivorPlayerState player = pair.Value;
                if (!player.Alive)
                {
                    continue;
                }

                int distance = SurvivorMath.Abs(player.PositionX - monster.PositionX) +
                        SurvivorMath.Abs(player.PositionY - monster.PositionY);
                if (distance >= nearestDistance)
                {
                    continue;
                }

                nearestDistance = distance;
                targetPlayer = player;
            }

            return targetPlayer;
        }

        private static void ChooseSpawnPosition(SurvivorWorldComponent self, out int spawnPositionX, out int spawnPositionY)
        {
            int extent = SurvivorDefaults.SpawnDistance;
            if ((self.NextRandom() & 1) == 0)
            {
                spawnPositionX = (self.NextRandom() & 1) == 0 ? -extent : extent;
                spawnPositionY = self.NextRandom() % (extent * 2 + 1) - extent;
                return;
            }

            spawnPositionX = self.NextRandom() % (extent * 2 + 1) - extent;
            spawnPositionY = (self.NextRandom() & 1) == 0 ? -extent : extent;
        }
    }
}
