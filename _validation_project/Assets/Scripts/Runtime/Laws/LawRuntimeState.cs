using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Runtime.Laws
{
    public class LawRuntimeState
    {
        private readonly HdlLedger _ledger;
        private readonly List<LawDefinitionSO> _activeLaws = new List<LawDefinitionSO>();

        public LawRuntimeState(HdlLedger ledger)
        {
            _ledger = ledger;
        }

        public IReadOnlyList<LawDefinitionSO> ActiveLaws => _activeLaws;

        public void ActivateLaw(LawDefinitionSO law)
        {
            if (law == null)
            {
                throw new ArgumentNullException(nameof(law));
            }

            if (!law.WeeklyHdlCost.IsAnyPositive())
            {
                throw new InvalidOperationException("법안 활성화는 H/D/L 중 최소 1개를 소모해야 합니다.");
            }

            _ledger.Spend(law.WeeklyHdlCost);
            _activeLaws.Add(law);
        }

        public void ConsumeWeeklyCosts()
        {
            for (int i = 0; i < _activeLaws.Count; i++)
            {
                LawDefinitionSO law = _activeLaws[i];
                _ledger.Spend(law.WeeklyHdlCost);
            }
        }
    }
}

