using System;

namespace PoxAndCrown.Runtime.Domain
{
    [Serializable]
    public struct ResourceCost
    {
        public static readonly ResourceCost Zero = new ResourceCost(0, 0, 0);

        public ResourceCost(int h, int d, int l)
        {
            H = h;
            D = d;
            L = l;
        }

        public int H;
        public int D;
        public int L;

        public bool IsAnyPositive()
        {
            return H > 0 || D > 0 || L > 0;
        }
    }
}

