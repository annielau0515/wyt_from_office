using createRisg.Dtos;

namespace createRisg.Data
{
    public interface IMemberRepo
    {
        public List<MemberSearchResultDto> GetMemberSearch(MemberSearchParamDto memberSearch);
        public List<MemberReadDto> GetMemberInfo(string mem_no);
        public void UpdateMemberFlat(string mem_no);
        public Task<bool> UpdateMemberProperty(string mem_no, string staff_name, string action);
    }
}
