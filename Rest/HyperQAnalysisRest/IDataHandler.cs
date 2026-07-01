using HyperQAnalysisRest.Events;

namespace HyperQAnalysisRest
{
	public interface IDataHandler
	{
		bool Init();

		void UpdateData(BaseEvent e);
	}
}
