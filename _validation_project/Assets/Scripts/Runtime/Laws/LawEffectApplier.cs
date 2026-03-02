namespace PoxAndCrown.Runtime.Laws
{
    public static class LawEffectApplier
    {
        public static LawModifiers GetAggregateModifiers(LawRuntimeState lawState)
        {
            LawModifiers sum = new LawModifiers();
            if (lawState == null)
            {
                return sum;
            }

            for (int i = 0; i < lawState.ActiveLaws.Count; i++)
            {
                sum.IngressModifier += lawState.ActiveLaws[i].IngressModifier;
                sum.SpreadModifier += lawState.ActiveLaws[i].SpreadModifier;
                sum.ComplianceModifier += lawState.ActiveLaws[i].ComplianceModifier;
            }

            return sum;
        }
    }
}

