using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Laws;

namespace PoxAndCrown.Tests.EditMode
{
    public class LawEffectApplierTests
    {
        [Test]
        public void AggregateModifiers_ThreeLaws_ReturnsSummedModifiers()
        {
            LawRuntimeState state = new LawRuntimeState(new HdlLedger(20, 20, 20));
            state.ActivateLaw(LawDefinitionSO.CreateForTests("LAW_1", "법안1", new ResourceCost(1, 0, 0), -3, -1, 2));
            state.ActivateLaw(LawDefinitionSO.CreateForTests("LAW_2", "법안2", new ResourceCost(0, 1, 1), -2, -2, -1));
            state.ActivateLaw(LawDefinitionSO.CreateForTests("LAW_3", "법안3", new ResourceCost(2, 0, 0), 1, -1, 0));

            LawModifiers modifiers = LawEffectApplier.GetAggregateModifiers(state);

            Assert.AreEqual(-4, modifiers.IngressModifier);
            Assert.AreEqual(-4, modifiers.SpreadModifier);
            Assert.AreEqual(1, modifiers.ComplianceModifier);
        }
    }
}

