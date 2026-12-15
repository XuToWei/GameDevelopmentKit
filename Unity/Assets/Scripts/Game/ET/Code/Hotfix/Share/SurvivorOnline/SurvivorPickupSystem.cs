using System.Collections.Generic;

namespace ET
{
    public static class SurvivorPickupSystem
    {
        public static void TickPickups(this SurvivorWorldComponent self)
        {
            self.Runtime.PickupRemovalStateIds.Clear();
            foreach (KeyValuePair<long, SurvivorPickupState> pair in self.Data.Pickups)
            {
                SurvivorPickupState pickup = pair.Value;
                if (self.TryCollectPickup(pickup))
                {
                    self.Runtime.PickupRemovalStateIds.Add(pickup.StateId);
                }
            }

            for (int index = 0; index < self.Runtime.PickupRemovalStateIds.Count; index++)
            {
                self.Data.Pickups.Remove(self.Runtime.PickupRemovalStateIds[index]);
                self.Data.PickupSetRevision++;
            }
        }

        private static bool TryCollectPickup(this SurvivorWorldComponent self, SurvivorPickupState pickup)
        {
            long pickupRangeSquared = (long)SurvivorDefaults.ExperiencePickupRange * SurvivorDefaults.ExperiencePickupRange;
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in self.Data.Players)
            {
                SurvivorPlayerState player = pair.Value;
                if (!player.Alive)
                {
                    continue;
                }

                if (SurvivorMath.DistanceSquared(player.PositionX, player.PositionY, pickup.PositionX, pickup.PositionY) > pickupRangeSquared)
                {
                    continue;
                }

                player.Experience += pickup.Experience;
                return true;
            }

            return false;
        }
    }
}
