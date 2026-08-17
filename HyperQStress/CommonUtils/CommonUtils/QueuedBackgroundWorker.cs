using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace CommonUtils
{
	public class QueuedBackgroundWorker : Component
	{
		private delegate RunWorkerCompletedWithUserStateEventArgs OperationHandlerDelegate(OperationInfo opInfo);

		private class OperationRequest
		{
			internal readonly object UserState;

			internal readonly AsyncOperation AsyncOperation;

			internal readonly OperationHandlerDelegate OperationHandler;

			private bool _cancelPending;

			internal bool CancelPending => _cancelPending;

			internal OperationRequest(object userState, OperationHandlerDelegate operationHandler)
			{
				UserState = userState;
				OperationHandler = operationHandler;
				AsyncOperation = AsyncOperationManager.CreateOperation(this);
			}

			internal void Cancel()
			{
				_cancelPending = true;
			}
		}

		private class OperationInfo
		{
			private OperationRequest _request;

			private RunWorkerCompletedWithUserStateEventArgs _result;

			internal OperationRequest OperationRequest => _request;

			internal RunWorkerCompletedWithUserStateEventArgs OperationResult
			{
				get
				{
					if (_result == null)
					{
						throw new InvalidOperationException("The operation result has not been set yet.");
					}
					return _result;
				}
				set
				{
					if (_result != null)
					{
						throw new InvalidOperationException("The operation result has already been set.");
					}
					_result = value;
				}
			}

			internal OperationInfo(OperationRequest request)
			{
				_request = request;
			}
		}

		private Queue<OperationInfo> _operationQueue = new Queue<OperationInfo>();

		private Hashtable _userStateToOperationMap = new Hashtable();

		private object _collectionsLock = new object();

		private bool _supportsProgress;

		private bool _supportsCancellation;

		private bool _cancelAllPending;

		private bool _isRunning;

		private ProgressChangedEventHandler _operationProgressChanged;

		private object _operationProgressChangedLock = new object();

		private DoWorkEventHandler _doWork;

		private object _doWorkLock = new object();

		private RunWorkerCompletedEventHandler _operationCompleted;

		private object _operationCompletedLock = new object();

		[Browsable(false)]
		public bool IsBusy => _isRunning;

		[Browsable(false)]
		public int Count => _operationQueue.Count;

		public bool SupportsCancellation => _supportsCancellation;

		public bool SupportsProgressReports => _supportsProgress;

		public event ProgressChangedEventHandler ProgressChanged
		{
			add
			{
				lock (_operationProgressChangedLock)
				{
					_operationProgressChanged = (ProgressChangedEventHandler)Delegate.Combine(_operationProgressChanged, value);
				}
			}
			remove
			{
				lock (_operationProgressChangedLock)
				{
					_operationProgressChanged = (ProgressChangedEventHandler)Delegate.Remove(_operationProgressChanged, value);
				}
			}
		}

		public event DoWorkEventHandler DoWork
		{
			add
			{
				lock (_doWorkLock)
				{
					_doWork = (DoWorkEventHandler)Delegate.Combine(_doWork, value);
				}
			}
			remove
			{
				lock (_doWorkLock)
				{
					_doWork = (DoWorkEventHandler)Delegate.Remove(_doWork, value);
				}
			}
		}

		public event RunWorkerCompletedEventHandler RunWorkerCompleted
		{
			add
			{
				lock (_operationCompletedLock)
				{
					_operationCompleted = (RunWorkerCompletedEventHandler)Delegate.Combine(_operationCompleted, value);
				}
			}
			remove
			{
				lock (_operationCompletedLock)
				{
					_operationCompleted = (RunWorkerCompletedEventHandler)Delegate.Remove(_operationCompleted, value);
				}
			}
		}

		public QueuedBackgroundWorker()
			: this(supportsProgress: false, supportsCancellation: false)
		{
		}

		public QueuedBackgroundWorker(bool supportsProgress, bool supportsCancellation)
		{
			_supportsProgress = supportsProgress;
			_supportsCancellation = supportsCancellation;
		}

		public void ReportProgress(int percentComplete, object userState)
		{
			if (!_supportsProgress)
			{
				throw new InvalidOperationException("This instance of the QueuedBackgroundWorker does not support progress notification.");
			}
			OperationInfo operationInfo;
			lock (_collectionsLock)
			{
				operationInfo = _userStateToOperationMap[userState] as OperationInfo;
			}
			if (operationInfo != null)
			{
				RaiseProgressChangedEventFromAsyncContext(percentComplete, userState, operationInfo);
			}
		}

		private void RaiseProgressChangedEventFromAsyncContext(int percentComplete, object userState, OperationInfo opInfo)
		{
			ProgressChangedEventArgs arg = new ProgressChangedEventArgs(percentComplete, userState);
			opInfo.OperationRequest.AsyncOperation.Post(RaiseProgressChangedEventFromClientContext, arg);
		}

		private void RaiseProgressChangedEventFromClientContext(object state)
		{
			ProgressChangedEventArgs e = (ProgressChangedEventArgs)state;
			Delegate[] invocationList;
			lock (_operationProgressChangedLock)
			{
				invocationList = _operationProgressChanged.GetInvocationList();
			}
			Delegate[] array = invocationList;
			for (int i = 0; i < array.Length; i++)
			{
				ProgressChangedEventHandler progressChangedEventHandler = (ProgressChangedEventHandler)array[i];
				try
				{
					progressChangedEventHandler(this, e);
				}
				catch
				{
				}
			}
		}

		public void CancelAsync(object userState)
		{
			if (!_supportsCancellation)
			{
				throw new InvalidOperationException("This instance of the QueuedBackgroundWorker does not support cancellation.");
			}
			GetOperationForUserKey(userState)?.OperationRequest.Cancel();
		}

		public void CancelAllAsync()
		{
			if (!_supportsCancellation)
			{
				throw new InvalidOperationException("This instance of the QueuedBackgroundWorker does not support cancellation.");
			}
			lock (_collectionsLock)
			{
				_cancelAllPending = true;
				foreach (object key in _userStateToOperationMap.Keys)
				{
					if (_userStateToOperationMap[key] is OperationInfo operationInfo)
					{
						operationInfo.OperationRequest.Cancel();
					}
				}
			}
		}

		public bool IsCancellationPending(object userState)
		{
			if (!_supportsCancellation)
			{
				return false;
			}
			if (_cancelAllPending)
			{
				return true;
			}
			return GetOperationForUserKey(userState)?.OperationRequest.CancelPending ?? false;
		}

		private OperationInfo GetOperationForUserKey(object userKey)
		{
			lock (_collectionsLock)
			{
				return _userStateToOperationMap[userKey] as OperationInfo;
			}
		}

		private void RaiseDoWorkEventFromAsyncContext(DoWorkEventArgs eventArgs)
		{
			Delegate[] invocationList;
			lock (_doWorkLock)
			{
				invocationList = _doWork.GetInvocationList();
			}
			Delegate[] array = invocationList;
			for (int i = 0; i < array.Length; i++)
			{
				((DoWorkEventHandler)array[i])(this, eventArgs);
			}
		}

		public void RunWorkerAsync(object userState)
		{
			_isRunning = true;
			if (userState == null)
			{
				throw new ArgumentNullException("userState cannot be null.");
			}
			OperationRequest operationRequest = new OperationRequest(userState, OperationHandler);
			OperationInfo operationInfo = new OperationInfo(operationRequest);
			int count;
			lock (_collectionsLock)
			{
				if (_userStateToOperationMap.ContainsKey(userState))
				{
					throw new InvalidOperationException("The specified userKey has already been used to identify a pending operation.  Each userState parameter must be unique.");
				}
				count = _operationQueue.Count;
				_operationQueue.Enqueue(operationInfo);
				_userStateToOperationMap[userState] = operationInfo;
			}
			if (count == 0)
			{
				operationRequest.OperationHandler.BeginInvoke(operationInfo, OperationHandlerDone, operationInfo);
			}
		}

		private void RaiseWorkCompletedEventFromAsyncContext(OperationInfo opInfo)
		{
			_isRunning = false;
			opInfo.OperationRequest.AsyncOperation.PostOperationCompleted(RaiseWorkCompletedEventFromClientContext, opInfo);
		}

		private void RaiseWorkCompletedEventFromClientContext(object state)
		{
			OperationInfo operationInfo = (OperationInfo)state;
			RunWorkerCompletedWithUserStateEventArgs operationResult = operationInfo.OperationResult;
			if (_operationCompleted != null)
			{
				Delegate[] invocationList;
				lock (_operationCompletedLock)
				{
					invocationList = _operationCompleted.GetInvocationList();
				}
				Delegate[] array = invocationList;
				for (int i = 0; i < array.Length; i++)
				{
					RunWorkerCompletedEventHandler runWorkerCompletedEventHandler = (RunWorkerCompletedEventHandler)array[i];
					try
					{
						runWorkerCompletedEventHandler(this, operationResult);
					}
					catch
					{
					}
				}
			}
			OperationRequest operationRequest = operationInfo.OperationRequest;
			OperationInfo operationInfo2 = null;
			lock (_collectionsLock)
			{
				if (_operationQueue.Peek() != operationInfo || !_userStateToOperationMap.ContainsKey(operationRequest.UserState))
				{
					throw new InvalidOperationException("Something freaky happened.");
				}
				_operationQueue.Dequeue();
				_userStateToOperationMap.Remove(operationInfo);
				if (_operationQueue.Count > 0)
				{
					operationInfo2 = _operationQueue.Peek();
				}
				else
				{
					_cancelAllPending = false;
				}
			}
			operationInfo2?.OperationRequest.OperationHandler.BeginInvoke(operationInfo2, OperationHandlerDone, operationInfo2);
		}

		private RunWorkerCompletedWithUserStateEventArgs OperationHandler(OperationInfo opInfo)
		{
			object userState = opInfo.OperationRequest.UserState;
			DoWorkEventArgs doWorkEventArgs = new DoWorkEventArgs(userState);
			try
			{
				RaiseDoWorkEventFromAsyncContext(doWorkEventArgs);
				if (doWorkEventArgs.Cancel)
				{
					opInfo.OperationRequest.Cancel();
					return new RunWorkerCompletedWithUserStateEventArgs(null, null, canceled: true, userState);
				}
				return new RunWorkerCompletedWithUserStateEventArgs(doWorkEventArgs.Result, null, canceled: false, userState);
			}
			catch (Exception error)
			{
				return new RunWorkerCompletedWithUserStateEventArgs(null, error, canceled: false, userState);
			}
		}

		private void OperationHandlerDone(IAsyncResult ar)
		{
			OperationInfo operationInfo = (OperationInfo)ar.AsyncState;
			operationInfo.OperationResult = operationInfo.OperationRequest.OperationHandler.EndInvoke(ar);
			RaiseWorkCompletedEventFromAsyncContext(operationInfo);
		}

		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					CancelAllAsync();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}
	}
}
