namespace HyperQAnalysis.Printouts
{
	/// <summary>
	/// Contract implemented by PrintPlugin.dll (project PrintPlugin in this solution).
	/// PrintManager loads the assembly from the exe folder and discovers the
	/// implementation by type scan — no magic strings.
	/// </summary>
	public interface IPrintPlugin
	{
		void Show(PrintForm hostPrintForm);

		void AutoPrint(PrintForm hostPrintForm);
	}
}
