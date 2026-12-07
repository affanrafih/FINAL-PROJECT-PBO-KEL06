namespace Phrasia.Logika;

public class ProgressFileCorruptException : Exception
{
    public ProgressFileCorruptException(string message, Exception inner)
        : base(message, inner)
    {
    }
}