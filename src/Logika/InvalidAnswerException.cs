namespace Phrasia.Logika;

public class InvalidAnswerException : Exception
{
	public InvalidAnswerException(string message)
		: base(message)
	{
	}
}