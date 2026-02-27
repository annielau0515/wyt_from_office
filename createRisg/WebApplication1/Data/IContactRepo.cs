
using createRisg.Model;

namespace createRisg.Data
{
    public interface IContactRepo
    {
        Task<bool> UpsertContactAsync(Contact contact, string token);
        Task<bool> PhoneExistsAsync(string phone);
        Task<IEnumerable<dynamic>> GetContactsInfo(string phone, string memberNo, string chineseName);
        Task<IEnumerable<dynamic>> GetContactsIPOSInfo(string phone, string memberNo, string chineseName, string englishName);
        Task<IEnumerable<dynamic>> GetTcmInfo(string phone, string memberNo, string chineseName, string IDNo);
    }
}
