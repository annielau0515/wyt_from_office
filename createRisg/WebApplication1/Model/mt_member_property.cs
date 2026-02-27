namespace createRisg.Model
{
    public class mt_member_property
    {
        public string mem_no { get; set; }
        public string? created_user { get; set; }
        public DateTime? created_datetime { get; set; }
        public string? amended_user {  get; set; }
        public DateTime? amended_datetime { get; set; }
        public string? deleted { get; set; } = "N";
        public DateTime? last_modified { get; set; }
        public string? property_name { get; set; }
        public double? value_numeric { get; set; }
        public DateTime? value_datetime { get; set; }
        public bool? value_boolean { get; set; }
        public string? value_string { get; set; }
    }
}
