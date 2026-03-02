using System;

namespace PoxAndCrown.Runtime.Domain
{
    public class HdlLedger
    {
        public HdlLedger(int h, int d, int l)
        {
            H = h;
            D = d;
            L = l;
        }

        public int H { get; private set; }

        public int D { get; private set; }

        public int L { get; private set; }

        public bool CanSpend(ResourceCost cost)
        {
            return H >= cost.H && D >= cost.D && L >= cost.L;
        }

        public void Spend(ResourceCost cost)
        {
            if (!cost.IsAnyPositive())
            {
                throw new InvalidOperationException("대응 행동은 H/D/L 중 최소 1개를 소모해야 합니다.");
            }

            if (!CanSpend(cost))
            {
                throw new InvalidOperationException("H/D/L 자원이 부족합니다.");
            }

            H -= cost.H;
            D -= cost.D;
            L -= cost.L;
        }
    }
}

