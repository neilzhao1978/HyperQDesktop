using System;
using System.ComponentModel;

namespace CommonUtils
{
	public class RunWorkerCompletedWithUserStateEventArgs : RunWorkerCompletedEventArgs
	{
		public RunWorkerCompletedWithUserStateEventArgs(object result, Exception error, bool canceled, object userState)
			: base(result, error, canceled)
		{
			Type[] types = new Type[3]
			{
				typeof(Exception),
				typeof(bool),
				typeof(object)
			};
			typeof(AsyncCompletedEventArgs).GetConstructor(types).Invoke(this, new object[3] { error, canceled, userState });
		}
	}
}
