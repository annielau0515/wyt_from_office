namespace createRisg.Dtos
{
    public class MemberUpdateDto
    {
        public string mem_no { get; set; }  // read-only
        public string mem_type_id { get; set; } // read-only
        public string cname { get; set; }
        public int sex_id { get; set; }
        public int birth_month { get; set; }
        public int? birth_year { get; set; }
        public int age_range_id { get; set; }
        public string? email { get; set; }
        public string prefix_mobile { get; set; }
        public string tel_mobile { get; set; }
        public int region_id { get; set; }
        public string address { get; set; }
        public DateTime? join_date { get; set; }    // read-only
        public string upd_usr { get; set; }
        public DateTime upd_datetime { get; set; } // update at backend
        public string upd_shopid { get; set; }
        public DateTime last_modified { get; set; }
        public string shopline_process_code { get; set; } = "UPDATE_PENDING";
    }
}
