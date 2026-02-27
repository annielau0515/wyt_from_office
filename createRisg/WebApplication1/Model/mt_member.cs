namespace createRisg.Model
{
    public partial class mt_member
    {
        public string? mem_no_card { get; set; } = null;
        public string? prefix { get; set; } = null;
        public int mem_type_id { get; set; } = 0;
        public int? mem_id { get; set; }    //
        public string? mem_no { get; set; } = null;
        public string cname { get; set; } = null;
        public string? ename { get; set; } = null;
        public int? birth_year { get; set; } = 0;
        public int birth_month { get; set; } = 0;
        //public int birth_day { get; set; }
        public string? tel_mobile { get; set; } = null;
        public string? Email { get; set; } = null;
        public string? staff_name { get; set; } = null;
        public DateTime join_date { get; set; }
        //public DateTime exp_date { get; set; }
        //public DateTime crt_datetime { get; set; }
        //public DateTime upd_datetime { get; set; }
        public string? address { get; set; } = null;
        public string? crt_shopid { get; set; } = null;
        public string? upd_shopid { get; set; } = null;
        //public DateTime upgrade_datetime { get; set; }
        public int sex_id { get; set; } = 0;
        public int? age_range_id { get; set; } = 0;
        public int region_id { get; set; } = 0;
        //public DateTime age_last_modified { get; set; }
        //public int prefix_mobile { get; set; } = 0;
        public string prefix_mobile { get; set; } = "";
        //public DateTime last_modified { get; set; }
        public bool promotion_message { get; set; } = true;
        public string? insert_inv_type { get; set; } = "";
    }
}
