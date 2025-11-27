using GasStationWPF1.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GasStationWPF1.Services
{
    public interface IDataService
    {
        Task<List<GasStation>> GetStationsAsync();
        Task AddStationAsync(GasStation station);
        Task UpdateStationAsync(GasStation station);
        Task DeleteStationAsync(GasStation station);
    }
}