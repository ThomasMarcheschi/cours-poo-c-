public interface IRateable
{
    int Rating { get; set; }
    string Comment { get; set; }
    void Rate(int rating);
    void GetComment();
}