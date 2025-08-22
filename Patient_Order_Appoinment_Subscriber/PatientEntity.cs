namespace Patient_Order_Appoinment_Subscriber
{
    public class PatientEntity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string PatientCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    }
}
