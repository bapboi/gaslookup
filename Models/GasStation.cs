namespace gastrackerapp.Models
{
    public class GasStation
    {
        public string Station { get; set; }
        public double Price { get; set; }
        public string Address { get; set; }
        public bool IsCash { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
