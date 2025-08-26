using AdmissionForm.Models;
using ClosedXML.Excel;

namespace AdmissionForm.Services
{
    public class TransportService : ITransportService
    {
        private readonly List<TransportDetails> _data;
        private readonly string _filePath;

        public TransportService(IWebHostEnvironment env)
        {
            // Store your Excel file inside wwwroot/data/Transport.xlsx
            _filePath = Path.Combine(env.WebRootPath, "data", "transport.xlsx");

            _data = new List<TransportDetails>();

            if (!File.Exists(_filePath))
                return;

            using var workbook = new XLWorkbook(_filePath);
            var worksheet = workbook.Worksheet(1); // First sheet
            var rows = worksheet.RangeUsed()?.RowsUsed();

            if (rows == null) return;

            foreach (var row in rows.Skip(1)) // skip header row
            {
                var details = new TransportDetails
                {
                    BusRoute = row.Cell(1).GetString().Trim(),
                    BusStop = row.Cell(2).GetString().Trim(),
                    BusNo = row.Cell(3).GetString().Trim(),
                    BusTime = row.Cell(4).GetString().Trim()
                };

                _data.Add(details);
            }
        }

        public IEnumerable<string> GetBusRoutes()
        {
            return _data.Select(x => x.BusRoute)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct()
                        .OrderBy(x => x);
        }

        public IEnumerable<string> GetBusStops(string route)
        {
            return _data.Where(x => x.BusRoute == route)
                        .Select(x => x.BusStop)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct()
                        .OrderBy(x => x);
        }

        public IEnumerable<(string BusNo, string BusTime)> GetBusDetails(string route, string stop)
        {
            return _data.Where(x => x.BusRoute == route && x.BusStop == stop)
                        .Select(x => (x.BusNo ?? "", x.BusTime ?? ""))
                        .Distinct();
        }
    }
}
