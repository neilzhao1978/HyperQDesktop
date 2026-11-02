namespace HyperQAnalysisRest
{
	public class Lead
	{
		public string Name { get; set; }

		public float Amount { get; set; }

		public Lead(string name, float amount)
		{
			Name = name;
			Amount = amount;
		}
	}
}
