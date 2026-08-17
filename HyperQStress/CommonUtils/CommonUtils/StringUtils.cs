namespace CommonUtils
{
	public class StringUtils
	{
		public static bool TextEquals(string textA, string textB)
		{
			return textA.ToUpper().Equals(textB.ToUpper());
		}
	}
}
