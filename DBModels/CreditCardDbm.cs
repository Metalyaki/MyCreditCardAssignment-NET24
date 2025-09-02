using Models;
using Seido.Utilities.SeedGenerator;


namespace DBModels;

public sealed class CreditCardDbm : CreditCard
{
    public override Guid CreditCardId { get; set; }

    public CreditCardDbm(SeedGenerator seeder) : base(seeder) { }

    
}