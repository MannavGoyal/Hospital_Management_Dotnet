namespace HospitalManagement.Web.Models
{
    public partial class TestMaster
    {
        public int TestId { get; set; }

        public string TestName { get; set; } = null!;

        public decimal Price { get; set; }
    }
}