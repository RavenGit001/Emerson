namespace Agent_Web_App.RequestDto
{
    public class AgencyRequestDto
    {
        public string AgencyName { get; set; }
        public string PlsAgencyNumber { get; set; }
        public string HwidPls { get; set; }
        public string Address { get; set; }

        public DateTime? StartOfOperations { get; set; }
        public DateTime? RftiDate { get; set; }
        public DateTime? AaFrom { get; set; }
        public DateTime? AaTo { get; set; }
        public string AaMonth { get; set; }

        public DateTime? SuretyBondFrom { get; set; }
        public DateTime? SuretyBondTo { get; set; }
        public string SbMonth { get; set; }
        public string SbPolicyNumber { get; set; }

        public DateTime? OrDate { get; set; }
        public string OrNumber { get; set; }

        public string Status { get; set; }
        public string Type { get; set; }
        public string Municipality { get; set; }
        public string Tin { get; set; }
        public string ContactNo { get; set; }
        public string CivilStatus { get; set; }
        public string Occupation { get; set; }
        public DateTime? Birthdate { get; set; }
        public string Gender { get; set; }
        public string Zipcode { get; set; }
        public string Email { get; set; }
        public string MiddleName { get; set; }
        public DateTime? AaDateSigned { get; set; }

        public string TransferOfSiteHistory { get; set; }
        public string TransferOfOwnershipHistory { get; set; }
        public string BlockingUnblocking { get; set; }
        public string Remarks { get; set; }
        public string No { get; set; }
    }
}
