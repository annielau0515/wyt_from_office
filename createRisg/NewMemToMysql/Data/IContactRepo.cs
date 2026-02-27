
using NewMemToMysql.Model;

namespace NewMemToMysql.Data
{
    public interface IContactRepo
    {
        Task<bool> UpsertContactAsync(Contact contact, string token);
    }
}
