namespace FinalProjectMod10App
{
    public class Subcontractor : Contractor
    {
        public int Shift { get; set; } // 1 = Day, 2 = Night
        public double HourlyPayRate { get; set; }

        public Subcontractor() { }

        public Subcontractor(string name, int number, System.DateTime startDate, int shift, double hourlyRate)
            : base(name, number, startDate)
        {
            Shift = shift;
            HourlyPayRate = hourlyRate;
        }

        public float ComputePay(float hoursWorked)
        {
            double pay = HourlyPayRate * hoursWorked;
            if (Shift == 2) // night shift
            {
                pay += pay * 0.03; // 3% shift differential
            }
            return (float)pay;
        }
    }
}
