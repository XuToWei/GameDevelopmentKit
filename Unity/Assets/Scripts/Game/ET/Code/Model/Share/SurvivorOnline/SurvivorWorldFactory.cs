using System.Collections.Generic;
using ReactiveBinding;

namespace ET
{
    public static class SurvivorWorldFactory
    {
        public static SurvivorWorldData CreateWorld(string roomCode)
        {
            return new SurvivorWorldData
            {
                ServerTick = 0,
                NextStateId = 1,
                HostPlayerId = 0,
                RandomState = roomCode.GetHashCode(),
                RoomCode = roomCode,
                Phase = SurvivorRoomPhase.Lobby,
                Players = new VersionSyncDictionary<long, SurvivorPlayerState>(),
                Monsters = new VersionSyncDictionary<long, SurvivorMonsterState>(),
                Projectiles = new VersionSyncDictionary<long, SurvivorProjectileState>(),
                Pickups = new VersionSyncDictionary<long, SurvivorPickupState>(),
            };
        }

        public static SurvivorPlayerState CreatePlayer(long stateId, long playerId, string displayName)
        {
            SurvivorPlayerState player = new SurvivorPlayerState
            {
                StateId = stateId,
                PlayerId = playerId,
                DisplayName = displayName,
            };
            ResetPlayerForLobby(player);
            return player;
        }

        public static void ResetForLobby(SurvivorWorldData world)
        {
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in world.Players)
            {
                ResetPlayerForLobby(pair.Value);
            }

            world.Monsters.Clear();
            world.Projectiles.Clear();
            world.Pickups.Clear();
            world.ServerTick = 0;
            world.RandomState = world.RoomCode.GetHashCode();
            world.PlayerSetRevision++;
            world.MonsterSetRevision++;
            world.ProjectileSetRevision++;
            world.PickupSetRevision++;
            world.Phase = SurvivorRoomPhase.Lobby;
        }

        public static void ResetPlayerForLobby(SurvivorPlayerState player)
        {
            player.LastInputSequence = 0;
            player.PositionX = 0;
            player.PositionY = 0;
            player.MoveX = 0;
            player.MoveY = 0;
            player.Hp = SurvivorDefaults.PlayerMaxHp;
            player.MaxHp = SurvivorDefaults.PlayerMaxHp;
            player.Level = 1;
            player.Experience = 0;
            player.AutoFireCooldown = 0;
            player.SwordWaveCooldown = 0;
            player.SwordWaveRevision = 0;
            player.Alive = true;
            player.AutoFireLevel = 0;
            player.PowerShotLevel = 0;
            player.SwiftStepLevel = 0;
            player.UnspentSkillPoints = 0;
            player.SkillChoice1 = SurvivorSkillType.None;
            player.SkillChoice2 = SurvivorSkillType.None;
            player.SkillChoice3 = SurvivorSkillType.None;
            player.SkillChoiceRevision = 0;
        }

        public static SurvivorMonsterState CreateMonster(long stateId, int positionX, int positionY)
        {
            return new SurvivorMonsterState
            {
                StateId = stateId,
                TargetPlayerId = 0,
                ConfigId = 1,
                PositionX = positionX,
                PositionY = positionY,
                Hp = SurvivorDefaults.MonsterMaxHp,
                MaxHp = SurvivorDefaults.MonsterMaxHp,
                Alive = true,
            };
        }

        public static SurvivorProjectileState CreateProjectile(
            long stateId,
            long ownerPlayerId,
            int positionX,
            int positionY,
            int velocityX,
            int velocityY,
            int damage)
        {
            return new SurvivorProjectileState
            {
                StateId = stateId,
                OwnerPlayerId = ownerPlayerId,
                PositionX = positionX,
                PositionY = positionY,
                VelocityX = velocityX,
                VelocityY = velocityY,
                Damage = damage,
                RemainingTicks = SurvivorDefaults.ProjectileLifetimeTicks,
            };
        }

        public static SurvivorPickupState CreatePickup(long stateId, int positionX, int positionY, int experience)
        {
            return new SurvivorPickupState
            {
                StateId = stateId,
                PositionX = positionX,
                PositionY = positionY,
                Experience = experience,
            };
        }
    }
}
