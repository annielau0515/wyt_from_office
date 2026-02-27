
namespace NewMemToMysql.Data
{
    public interface ITokenRepo
    {
        public Task<string> GetToken();
    }
}
