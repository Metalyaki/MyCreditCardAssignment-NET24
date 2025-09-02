using Seido.Utilities.SeedGenerator;

namespace Models;

public class CreditCard : ICreditCard
{
    public virtual Guid CreditCardId { get; set; }
    public virtual string CardNumber { get; set; }
    public virtual string CardHolder { get; set; }
    public virtual string ExpirationDate { get; set; }
    public virtual string EncryptedToken { get; set; } = null;

    public virtual CardIssuer Issuer { get; set; }
    public virtual string IssuerString => Issuer.ToString();

    public CreditCard() { }

    public CreditCard(SeedGenerator seeder)
    {
        CreditCardId = Guid.NewGuid();
        CardNumber = $"{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}";
        CardHolder = seeder.FullName;

        var month = $"{seeder.Next(01, 13):D2}";
        var year = $"{seeder.Next(25, 32)}";
        ExpirationDate = $"{month}/{year}";
        Issuer = seeder.FromEnum<CardIssuer>();

    }
}

