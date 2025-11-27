using MySql.Data.MySqlClient;
using GasStationWPF1.Models;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media.Imaging;

namespace GasStationWPF1.Services
{
    public class DatabaseService
    {
        private readonly string connectionString =
            "server=127.0.0.1;port=3306;database=GasFinder;uid=root;pwd=;";

        /// <summary>
        /// Обновляет ВСЕ записи, вставляя фото-заглушку.
        /// </summary>
        public void UpdatePlaceholderForAll(string imagePath)
        {
            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Файл изображения не найден.", imagePath);

            byte[] imgBytes = File.ReadAllBytes(imagePath);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string sql = "UPDATE gas_stations SET image = @img";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@img", MySqlDbType.LongBlob).Value = imgBytes;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<GasStation> GetGasStations()
        {
            List<GasStation> stations = new List<GasStation>();
            string query = "SELECT id, name, address, fuel_type, price, promotion, image FROM gas_stations";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GasStation gs = new GasStation
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.GetString("name"),
                            Address = reader.GetString("address"),
                            FuelType = reader.GetString("fuel_type"),
                            Price = reader.GetDouble("price"),
                            Promotion = reader.GetString("promotion")
                        };

                        if (!reader.IsDBNull(reader.GetOrdinal("image")))
                        {
                            byte[] data = (byte[])reader["image"];
                            gs.Image = BytesToImage(data);
                        }

                        stations.Add(gs);
                    }
                }
            }

            return stations;
        }

        private BitmapImage BytesToImage(byte[] data)
        {
            if (data == null || data.Length == 0)
                return null;

            BitmapImage img = new BitmapImage();
            using (MemoryStream ms = new MemoryStream(data))
            {
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.StreamSource = ms;
                img.EndInit();
            }
            img.Freeze();
            return img;
        }
    }
}