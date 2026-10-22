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

		/// <summary>
		/// Headless 保存PDF for HyperQReportCli: writes the Excel report to
		/// <paramref name="excelOutputPath"/> and, unless <paramref name="pdfOutputPath"/>
		/// is null, the same single print job (summary page + report pages) into that PDF.
		/// No dialogs; failures are thrown. Returns false when the PDF was not produced.
		/// </summary>
		bool ExportReport(PrintForm hostPrintForm, string excelOutputPath, string pdfOutputPath);
	}
}
