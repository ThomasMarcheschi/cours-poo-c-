public interface IRevisable
{
    void EffectuerRevision();
    int KmDepuisDerniereRevision { get; }
    void AjouterKilometres(int km);
}