public interface IServiceable
{
    int KmSinceLastService { get; set; }
    void PerformService();
    void AddKilometers(int kms);
}