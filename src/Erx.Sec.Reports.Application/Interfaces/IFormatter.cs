namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IFormatter
    {
        decimal Decimal(string number);
        decimal Decimal(decimal number);
    }
}
