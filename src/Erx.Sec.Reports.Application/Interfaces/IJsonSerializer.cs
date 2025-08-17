namespace Erx.Sec.Reports.Application.Interfaces
{
    public interface IJsonSerializer
    {
        string Serialize<T>(T value);
        T Deserialize<T>(string json);
        bool TryDeserialize<T>(string json, out T result);
    }
}
