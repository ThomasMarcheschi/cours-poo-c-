public interface IStreamable
{
    string Plateform { get; set; }

    bool IsAvailableOnStreaming();

    string GetStreamingUrl();

}