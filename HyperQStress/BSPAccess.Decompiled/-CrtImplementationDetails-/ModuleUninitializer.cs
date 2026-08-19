using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Threading;

namespace _003CCrtImplementationDetails_003E
{
	internal class ModuleUninitializer : Stack
	{
		private static object @lock;

		internal static _003CCrtImplementationDetails_003E.ModuleUninitializer _ModuleUninitializer;

		[SecuritySafeCritical]
		internal void AddHandler(EventHandler handler)
		{
			bool mustReleaseLock = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				Monitor.Enter(@lock, ref mustReleaseLock);
				RuntimeHelpers.PrepareDelegate(handler);
				Push(handler);
			}
			finally
			{
				if (mustReleaseLock)
				{
					Monitor.Exit(@lock);
				}
			}
		}

		[SecurityCritical]
		static ModuleUninitializer()
		{
			@lock = new object();
			_ModuleUninitializer = new _003CCrtImplementationDetails_003E.ModuleUninitializer();
		}

		[SecuritySafeCritical]
		private ModuleUninitializer()
		{
			EventHandler singletonHandler = SingletonDomainUnload;
			AppDomain.CurrentDomain.DomainUnload += singletonHandler;
			AppDomain.CurrentDomain.ProcessExit += singletonHandler;
		}

		[SecurityCritical]
		[PrePrepareMethod]
		private void SingletonDomainUnload(object source, EventArgs arguments)
		{
			bool mustReleaseLock = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				Monitor.Enter(@lock, ref mustReleaseLock);
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						((EventHandler)enumerator.Current)(source, arguments);
					}
				}
				finally
				{
					IEnumerator enumerator2 = enumerator;
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (mustReleaseLock)
				{
					Monitor.Exit(@lock);
				}
			}
		}
	}
}
