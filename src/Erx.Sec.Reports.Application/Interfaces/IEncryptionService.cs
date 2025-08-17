using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IEncryptionService
    {
        string Encrypt(string key, string plainText);
        string Decrypt(string key, string cipherText);
        Task<string> GetPassphraseAsync(string token);
        Task<string> CreatePassphraseAsync(string token);
    }
}
