using System.Collections.Generic;

namespace ET
{
    public static class SurvivorPlayerMovementSystem
    {
        public static void TickPlayerMovement(this SurvivorWorldComponent self)
        {
            foreach (KeyValuePair<long, SurvivorPlayerState> pair in self.Data.Players)
            {
                SurvivorPlayerState player = pair.Value;
                if (!player.Alive)
                {
                    continue;
                }

                player.PositionX += player.MoveX * player.MovePerTick() / SurvivorDefaults.InputScale;
                player.PositionY += player.MoveY * player.MovePerTick() / SurvivorDefaults.InputScale;
                player.PositionX = SurvivorDefaults.ClampPlayerPosition(player.PositionX);
                player.PositionY = SurvivorDefaults.ClampPlayerPosition(player.PositionY);
            }
        }
    }
}
