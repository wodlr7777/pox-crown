using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Laws;

namespace PoxAndCrown.Tests.EditMode
{
    public class HdlConsumptionRulesTests
    {
        [Test]
        public void ActivateLaw_ZeroCost_ThrowsInvalidOperationException()
        {
            LawRuntimeState state = new LawRuntimeState(new HdlLedger(10, 10, 10));
            LawDefinitionSO invalidLaw = LawDefinitionSO.CreateForTests(
                "LAW_INVALID",
                "무소모 법안",
                ResourceCost.Zero,
                0,
                0,
                0);

            Assert.Throws<System.InvalidOperationException>(() => state.ActivateLaw(invalidLaw));
        }

        [Test]
        public void ApplyChoice_ZeroCostResponse_ThrowsInvalidOperationException()
        {
            HdlLedger ledger = new HdlLedger(10, 10, 10);
            EventEffectInterpreter interpreter = new EventEffectInterpreter(ledger);
            EventEffectDefinition effect = new EventEffectDefinition(EventEffectType.AdjustInfectionPressure, "P-1", 5, ResourceCost.Zero);

            Assert.Throws<System.InvalidOperationException>(() => interpreter.ApplyEffect(effect, null));
        }
    }
}

