using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace ET.Client
{
    [EntitySystemOf(typeof(SurvivorViewEntityManagerComponent))]
    [ETReactiveSystem]
    public static partial class SurvivorViewEntityManagerComponentSystem
    {
        [EntitySystem]
        private static void Awake(this SurvivorViewEntityManagerComponent self)
        {
            self.Client = self.GetParent<SurvivorClientComponent>();
            self.Runtime = new SurvivorViewEntityManagerRuntime();
        }

        [EntitySystem]
        private static void Update(this SurvivorViewEntityManagerComponent self)
        {
            self.ObserveChanges();
        }

        [EntitySystem]
        private static void Destroy(this SurvivorViewEntityManagerComponent self)
        {
            self.ResetReactive();
            self.Runtime = null;
            self.Client = null;
            self.WorldGeneration = 0;
        }

        [ETReactiveBind(
            nameof(SurvivorViewEntityManagerComponent.WorldGeneration),
            nameof(SurvivorViewEntityManagerComponent.PlayerSetRevision),
            nameof(SurvivorViewEntityManagerComponent.MonsterSetRevision),
            nameof(SurvivorViewEntityManagerComponent.ProjectileSetRevision),
            nameof(SurvivorViewEntityManagerComponent.PickupSetRevision))]
        private static void OnMembershipChanged(this SurvivorViewEntityManagerComponent self)
        {
            if (self.Runtime.AppliedWorldGeneration != self.WorldGeneration)
            {
                self.ClearViewEntries();
                self.Runtime.AppliedWorldGeneration = self.WorldGeneration;
            }

            self.ReconcileViewEntities();
        }

        private static void ReconcileViewEntities(this SurvivorViewEntityManagerComponent self)
        {
            if (!self.Client.HasBaseline)
            {
                self.ClearViewEntries();
                return;
            }

            SurvivorWorldData world = self.Client.WorldComponent.Data;
            self.Runtime.SeenStateIds.Clear();
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in world.Players)
            {
                self.SyncViewEntry<SurvivorPlayerEntry, SurvivorPlayerState>(pair.Value, pair.Value.StateId, ShowPlayerViewAsync);
            }

            foreach (KeyValuePair<long, SurvivorMonsterState> pair in world.Monsters)
            {
                self.SyncViewEntry<SurvivorMonsterEntry, SurvivorMonsterState>(pair.Value, pair.Value.StateId, ShowMonsterViewAsync);
            }

            foreach (KeyValuePair<long, SurvivorProjectileState> pair in world.Projectiles)
            {
                self.SyncViewEntry<SurvivorProjectileEntry, SurvivorProjectileState>(pair.Value, pair.Value.StateId, ShowProjectileViewAsync);
            }

            foreach (KeyValuePair<long, SurvivorPickupState> pair in world.Pickups)
            {
                self.SyncViewEntry<SurvivorPickupEntry, SurvivorPickupState>(pair.Value, pair.Value.StateId, ShowPickupViewAsync);
            }

            self.RemoveMissingViewEntries();
        }

        private static void SyncViewEntry<TEntry, TState>(this SurvivorViewEntityManagerComponent self, TState state, long stateId, Func<TEntry, UniTask> showAsync) where TEntry : Entity, IAwake<TState>, ISurvivorViewEntry<TState>
        {
            self.Runtime.SeenStateIds.Add(stateId);
            TEntry entry = self.Client.GetChild<TEntry>(stateId);
            if (entry != null)
            {
                entry.State = state;
                return;
            }

            showAsync(self.Client.AddChildWithId<TEntry, TState>(stateId, state)).Forget();
        }

        private static void RemoveMissingViewEntries(this SurvivorViewEntityManagerComponent self)
        {
            self.Runtime.RemovalStateIds.Clear();
            foreach (Entity entry in self.Client.Children.Values)
            {
                if (IsManagedEntry(entry) && !self.Runtime.SeenStateIds.Contains(entry.Id))
                {
                    self.Runtime.RemovalStateIds.Add(entry.Id);
                }
            }

            for (int index = 0; index < self.Runtime.RemovalStateIds.Count; index++)
            {
                self.Client.RemoveChild(self.Runtime.RemovalStateIds[index]);
            }
        }

        private static void ClearViewEntries(this SurvivorViewEntityManagerComponent self)
        {
            self.Runtime.SeenStateIds.Clear();
            self.RemoveMissingViewEntries();
        }

        private static bool IsManagedEntry(Entity entity)
        {
            return entity is SurvivorPlayerEntry ||
                    entity is SurvivorMonsterEntry ||
                    entity is SurvivorProjectileEntry ||
                    entity is SurvivorPickupEntry;
        }

        private static async UniTask ShowPlayerViewAsync(SurvivorPlayerEntry entry)
        {
            EntityRef<SurvivorPlayerEntry> entryRef = entry;
            try
            {
                SurvivorPlayerUGFEntity playerView = entry.AddComponent<SurvivorPlayerUGFEntity>();
                await playerView.ShowEntityAsync(UGFEntityId.SurvivorPlayer);
                entry = entryRef;
                if (entry == null)
                {
                    return;
                }

                SurvivorHealthBarUGFEntity healthBar = entry.AddComponent<SurvivorHealthBarUGFEntity, bool>(true);
                await healthBar.ShowEntityAsync(UGFEntityId.SurvivorPickup);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private static async UniTask ShowMonsterViewAsync(SurvivorMonsterEntry entry)
        {
            EntityRef<SurvivorMonsterEntry> entryRef = entry;
            try
            {
                SurvivorMonsterUGFEntity monsterView = entry.AddComponent<SurvivorMonsterUGFEntity>();
                await monsterView.ShowEntityAsync(UGFEntityId.SurvivorMonster);
                entry = entryRef;
                if (entry == null)
                {
                    return;
                }

                SurvivorHealthBarUGFEntity healthBar = entry.AddComponent<SurvivorHealthBarUGFEntity, bool>(false);
                await healthBar.ShowEntityAsync(UGFEntityId.SurvivorPickup);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private static async UniTask ShowProjectileViewAsync(SurvivorProjectileEntry entry)
        {
            try
            {
                SurvivorProjectileUGFEntity projectileView = entry.AddComponent<SurvivorProjectileUGFEntity>();
                await projectileView.ShowEntityAsync(UGFEntityId.SurvivorProjectile);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private static async UniTask ShowPickupViewAsync(SurvivorPickupEntry entry)
        {
            try
            {
                SurvivorPickupUGFEntity pickupView = entry.AddComponent<SurvivorPickupUGFEntity>();
                await pickupView.ShowEntityAsync(UGFEntityId.SurvivorPickup);
            }
            catch (OperationCanceledException)
            {
            }
        }

        public static void CreateDamageNumber(this SurvivorViewEntityManagerComponent self, int damage, float positionX, float positionY)
        {
            SurvivorDamageNumberEntry entry = self.AddChild<SurvivorDamageNumberEntry, int, float, float>(damage, positionX, positionY);
            ShowDamageNumberViewAsync(entry).Forget();
        }

        private static async UniTask ShowDamageNumberViewAsync(SurvivorDamageNumberEntry entry)
        {
            try
            {
                SurvivorDamageNumberUGFEntity damageView = entry.AddComponent<SurvivorDamageNumberUGFEntity>();
                await damageView.ShowEntityAsync(UGFEntityId.SurvivorPickup);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
