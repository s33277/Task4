namespace LegacyRenewalApp.Calculators;

public interface IDiscountCalculator
{
    DiscountResult Calculate(Customer customer, SubscriptionPlan subscriptionPlan, int seatCount, decimal baseAmount, bool useLoyaltyPoints);
}