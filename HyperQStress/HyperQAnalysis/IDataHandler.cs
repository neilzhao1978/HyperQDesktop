using HyperQAnalysis.Events;

namespace HyperQAnalysis
{
	public interface IDataHandler
	{
		bool Init();

		bool Load(string testID);

		void UpdateData(BaseEvent e);
	}
}
