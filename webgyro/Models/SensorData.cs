namespace webgyro.Models
{
    public class SensorData
    {
        public int Id { get; set; }

        public int Pir { get; set; }

        public float Distance { get; set; }

        public float GyroX { get; set; }

        public float GyroY { get; set; }

        public float GyroZ { get; set; }

        public string Time { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
