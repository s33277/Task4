namespace LegacyRenewalApp.Calculators;

public interface IFeeCalculator
{
    FeeResult Calculate(string normalizedPlanCode, string normalizedPaymentMethod, decimal subtotalAfterDiscount,
        bool includePremiumSupport);
}