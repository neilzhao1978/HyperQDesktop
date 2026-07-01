namespace HyperQAnalysisRest.Printouts
{
	public class HyperQSummaryManager : PrintManager
	{
		public override void PostPopulateData(BasePrintForm printForm)
		{
			if (printForm is HyperQSummaryForm)
			{
				((HyperQSummaryForm)printForm).UpdatePositive();
			}
		}
	}
}
