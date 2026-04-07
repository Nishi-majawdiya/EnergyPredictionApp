namespace EnergyPredictionApp.Models
{
    public class EnergyRecord
    {
        public int Id { get; set; }

        public float Temperature { get; set; }
        public float Hour { get; set; }
        public float DayOfWeek { get; set; }
        public float Appliances { get; set; }
        public float EnergyConsumption { get; set; }
    }
}