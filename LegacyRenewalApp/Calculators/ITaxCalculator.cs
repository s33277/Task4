namespace LegacyRenewalApp.Calculators;

public interface ITaxCalculator
{
    decimal CalculateTax(decimal taxBase, string country);
}