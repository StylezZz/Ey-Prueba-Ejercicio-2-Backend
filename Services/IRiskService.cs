namespace BackendEjercicio2.Services
{
    public interface IRiskService
    {
        Task<object> RunRiskAsync(int providerId);
        Task<object> RunRiskBySourceAsync(int providerId, string source);
    }
}
