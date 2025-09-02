namespace Models;

public enum CardIssuer { AmericanExpress, Visa, MasterCard, DinersClub }
public interface ICreditCard
{
    public Guid CreditCardId { get; set; }
    CardIssuer Issuer { get; set; }
    public string CardNumber { get; set; }
    public string CardHolder { get; set; }
    public string ExpirationDate { get; set; }
    public string EncryptedToken { get; set; }

}