namespace FinalProjectMod10App
{
    public class Contractor
    {
        public string ContractorName { get; set; } = string.Empty;
        public int ContractorNumber { get; set; }
        public System.DateTime StartDate { get; set; }

        public Contractor() { }

        public Contractor(string name, int number, System.DateTime startDate)
        {
            ContractorName = name;
            ContractorNumber = number;
            StartDate = startDate;
        }
    }
}
