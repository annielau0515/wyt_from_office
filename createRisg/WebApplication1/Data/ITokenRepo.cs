using createRisg.Dtos;

namespace createRisg.Data
{
    public interface ITokenRepo
    {
        public Task<string> GetToken();
    }
}
