namespace MusicJam.Runtime.Responses;

public class AcceptResponse
{
    public int Cost { get; set; }
    
    public string Category { get; set; }
    
    public string Requested { get; set; }
    
    public string CorrectAnswer { get; set; }
}