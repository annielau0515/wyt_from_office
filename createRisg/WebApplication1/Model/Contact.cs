namespace createRisg.Model
{
    public partial class Contact
    {
        public string phone { get; set; }
        public string optIn { get; set; }
        public string email { get; set; } = string.Empty;
        public DateTime dateOfBirth { get; set; } 
        public string gender { get; set; }
        public string maritalStatus { get; set; }
        public string address { get; set; } = string.Empty;
        public string mobileSmsOptIn { get; set; }
        public string phoneCallFlag { get; set; }
        public string chineseName { get; set; } = string.Empty;
        public string englishName { get; set; } = string.Empty;
        public string? memberNo { get; set; }
        public string memberTypeDesc { get; set; }
        public float? memPointApps { get; set; }
        public float? memPointRetail { get; set; }
        public decimal? tierAccumulatedSpending { get; set; }
        public string memCreatedShopId { get; set; } = string.Empty;
        public string ageRangeId { get; set; }
        public string memStatusId { get; set; }
        public string? posPatientNo { get; set; }
        public string? tcmPatientNo { get; set; }
        public string hashedPhone { get; set; } = string.Empty;
        public string sourceMemNo { get; set; } = string.Empty;
        public string newMemNo { get; set; } = string.Empty;
        public string patientAge { get; set; }
        public string patientAgeGroup { get; set; } 
        public DateTime memberTierExpiryDate { get; set; }
        public string region { get; set; } = string.Empty;
        public string district { get; set; } = string.Empty;
        public string memBodYear { get; set; }
        public string memBodMonth { get; set; }
        public string memBodDay { get; set; }
        public DateTime memJoinDate { get; set; }
        public DateTime? tcmJoinDate { get; set; }
        public string shoplineCustomerId { get; set; } = string.Empty;
        public DateTime lastModified { get; set; }
        public DateTime? tierChangeTime { get; set; }
        public DateTime? tierDowngradeDate { get; set; }
        public DateTime? tierUpgradeDate { get; set; }

        
        // add property
        public string? insertSource {  get; set; }
        public string? insertInvType {  get; set; }
        public string? updateSource {  get; set; }
        public string? updShopId {  get; set; }
        public string? crtStaffId {  get; set; }
        public string? updStaffId {  get; set; }
        
    }
}
