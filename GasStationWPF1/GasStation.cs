using System.Windows.Media.Imaging;

namespace GasStationWPF1.Models
{
    public class GasStation
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string FuelType { get; set; }
        public double Price { get; set; }
        public string Promotion { get; set; }
        public BitmapImage Image { get; set; }
    }
}