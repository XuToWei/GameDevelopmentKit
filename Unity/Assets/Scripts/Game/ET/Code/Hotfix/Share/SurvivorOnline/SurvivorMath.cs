namespace ET
{
    public static class SurvivorMath
    {
        public static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        public static int Abs(int value)
        {
            return value < 0 ? -value : value;
        }

        public static int Sign(int value)
        {
            if (value < 0)
            {
                return -1;
            }

            if (value > 0)
            {
                return 1;
            }

            return 0;
        }

        public static bool Overlaps(int ax, int ay, int aHalfX, int aHalfY, int bx, int by, int bHalfX, int bHalfY)
        {
            return Abs(ax - bx) <= aHalfX + bHalfX && Abs(ay - by) <= aHalfY + bHalfY;
        }

        public static long DistanceSquared(int ax, int ay, int bx, int by)
        {
            long deltaX = ax - bx;
            long deltaY = ay - by;
            return deltaX * deltaX + deltaY * deltaY;
        }
    }
}
