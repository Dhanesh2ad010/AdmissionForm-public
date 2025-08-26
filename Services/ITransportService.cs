namespace AdmissionForm.Services
{
    public interface ITransportService
    {
        IEnumerable<string> GetBusRoutes();
        IEnumerable<string> GetBusStops(string route);
        IEnumerable<(string BusNo, string BusTime)> GetBusDetails(string route, string stop);
    }
}
