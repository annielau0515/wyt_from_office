namespace createRisg.Dtos
{
    public class MemberReadDto
    {
        public string? mem_type_id { get; set; }
        public string? member_type_desc { get; set; }
        public string mem_no { get; set; }
        public string? cname { get; set; }
        public int? birth_month { get; set; }
        public int? birth_year { get; set; }
        public string? prefix_mobile { get; set; }
        public string? tel_mobile { get; set; }  
        public int? sex_id { get; set; }
        public int? age_range_id { get; set; }
        public string? email { get; set; }
        public int? region_id { get; set; }
        public string? address {  get; set; }
        public DateTime? join_date { get; set; }
        public bool? promotion_message { get; set; }
        public string? crt_shopid {  get; set; }
        public DateTime? membership_expired_date {  get; set; }
        public decimal? amount_total {  get; set; }
        public decimal? point_bal {  get; set; }
        public string? mem_status_id {  get; set; }
    }
}
