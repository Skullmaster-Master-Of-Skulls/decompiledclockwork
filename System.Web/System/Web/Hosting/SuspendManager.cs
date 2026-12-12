using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x02000793 RID: 1939
	internal sealed class SuspendManager
	{
		// Token: 0x06005C8A RID: 23690 RVA: 0x00140293 File Offset: 0x0013E493
		public void RegisterObject(ISuspendibleRegisteredObject o)
		{
			this._registeredObjects[o] = null;
		}

		// Token: 0x06005C8B RID: 23691 RVA: 0x001402A2 File Offset: 0x0013E4A2
		public void UnregisterObject(ISuspendibleRegisteredObject o)
		{
			((IDictionary<ISuspendibleRegisteredObject, object>)this._registeredObjects).Remove(o);
		}

		// Token: 0x06005C8C RID: 23692 RVA: 0x001402B4 File Offset: 0x0013E4B4
		public object Suspend()
		{
			ICollection<ISuspendibleRegisteredObject> keys = this._registeredObjects.Keys;
			return SuspendManager.SuspendImpl(keys);
		}

		// Token: 0x06005C8D RID: 23693 RVA: 0x001402D4 File Offset: 0x0013E4D4
		private static SuspendManager.SuspendState SuspendImpl(ICollection<ISuspendibleRegisteredObject> allRegisteredObjects)
		{
			CountdownEvent countdownEvent = new CountdownEvent(2);
			SuspendManager.SuspendState suspendState = new SuspendManager.SuspendState(allRegisteredObjects);
			if (allRegisteredObjects.Count > 0)
			{
				ThreadPool.UnsafeQueueUserWorkItem(delegate(object _)
				{
					suspendState.Suspend();
					countdownEvent.Signal();
				}, null);
			}
			else
			{
				countdownEvent.Signal();
			}
			ThreadPool.UnsafeQueueUserWorkItem(delegate(object _)
			{
				HttpWriter.ReleaseAllPooledBuffers();
				CacheStoreProvider internalCache = HttpRuntime.Cache.GetInternalCache(false);
				CacheStoreProvider objectCache = HttpRuntime.Cache.GetObjectCache(false);
				if (internalCache != null)
				{
					internalCache.Trim(0);
				}
				if (objectCache != null && !objectCache.Equals(internalCache))
				{
					objectCache.Trim(0);
				}
				HttpApplicationFactory.TrimApplicationInstances(true);
				countdownEvent.Signal();
			}, null);
			if (Debug.IsDebuggerPresent())
			{
				countdownEvent.Wait();
			}
			else
			{
				countdownEvent.Wait(SuspendManager._suspendMethodTimeout);
			}
			return suspendState;
		}

		// Token: 0x06005C8E RID: 23694 RVA: 0x00140367 File Offset: 0x0013E567
		public void Resume(object state)
		{
			((SuspendManager.SuspendState)state).Resume();
		}

		// Token: 0x040030C3 RID: 12483
		private static readonly TimeSpan _suspendMethodTimeout = TimeSpan.FromSeconds(5.0);

		// Token: 0x040030C4 RID: 12484
		private readonly ConcurrentDictionary<ISuspendibleRegisteredObject, object> _registeredObjects = new ConcurrentDictionary<ISuspendibleRegisteredObject, object>();

		// Token: 0x02000A50 RID: 2640
		internal sealed class SuspendState
		{
			// Token: 0x06006EB7 RID: 28343 RVA: 0x0018A8CC File Offset: 0x00188ACC
			public SuspendState(ICollection<ISuspendibleRegisteredObject> suspendibleObjects)
			{
				this._suspendibleObjects = suspendibleObjects;
				this._resumeCallbacks = new List<Action>(suspendibleObjects.Count);
			}

			// Token: 0x06006EB8 RID: 28344 RVA: 0x0018A8EC File Offset: 0x00188AEC
			public void Suspend()
			{
				foreach (ISuspendibleRegisteredObject suspendibleRegisteredObject in this._suspendibleObjects)
				{
					Action action = suspendibleRegisteredObject.Suspend();
					lock (this)
					{
						if (this._resumeWasCalled)
						{
							if (action != null)
							{
								SuspendManager.SuspendState.InvokeResumeCallbackAsync(action);
							}
							break;
						}
						if (action != null)
						{
							this._resumeCallbacks.Add(action);
						}
					}
				}
			}

			// Token: 0x06006EB9 RID: 28345 RVA: 0x0018A984 File Offset: 0x00188B84
			public void Resume()
			{
				lock (this)
				{
					this._resumeWasCalled = true;
					foreach (Action action in this._resumeCallbacks)
					{
						SuspendManager.SuspendState.InvokeResumeCallbackAsync(action);
					}
				}
			}

			// Token: 0x06006EBA RID: 28346 RVA: 0x0018AA00 File Offset: 0x00188C00
			private static void InvokeResumeCallbackAsync(Action callback)
			{
				ThreadPool.UnsafeQueueUserWorkItem(SuspendManager.SuspendState._quwiThunk, callback);
			}

			// Token: 0x04003B5F RID: 15199
			private static readonly WaitCallback _quwiThunk = delegate(object state)
			{
				((Action)state)();
			};

			// Token: 0x04003B60 RID: 15200
			private readonly ICollection<ISuspendibleRegisteredObject> _suspendibleObjects;

			// Token: 0x04003B61 RID: 15201
			private readonly List<Action> _resumeCallbacks;

			// Token: 0x04003B62 RID: 15202
			private bool _resumeWasCalled;
		}
	}
}
