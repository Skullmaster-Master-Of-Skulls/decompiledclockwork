using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Threading;
using System.Web.Caching;

namespace System.Web.SessionState
{
	// Token: 0x0200011C RID: 284
	internal sealed class InProcSessionStateStore : SessionStateStoreProviderBase
	{
		// Token: 0x0600116E RID: 4462 RVA: 0x000309C4 File Offset: 0x0002EBC4
		public void OnCacheItemRemoved(string key, object value, CacheItemRemovedReason reason)
		{
			PerfCounters.DecrementCounter(AppPerfCounter.SESSIONS_ACTIVE);
			InProcSessionState inProcSessionState = (InProcSessionState)value;
			if ((inProcSessionState._flags & 2) != 0 || (inProcSessionState._flags & 1) != 0)
			{
				return;
			}
			if (reason != CacheItemRemovedReason.Removed)
			{
				if (reason == CacheItemRemovedReason.Expired)
				{
					PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_TIMED_OUT);
				}
			}
			else
			{
				PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_ABANDONED);
			}
			if (this._expireCallback != null)
			{
				string text = key.Substring(InProcSessionStateStore.CACHEKEYPREFIXLENGTH);
				this._expireCallback(text, SessionStateUtility.CreateLegitStoreData(null, inProcSessionState._sessionItems, inProcSessionState._staticObjects, inProcSessionState._timeout));
			}
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00030A44 File Offset: 0x0002EC44
		private string CreateSessionStateCacheKey(string id)
		{
			return "j" + id;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00030A51 File Offset: 0x0002EC51
		public override void Initialize(string name, NameValueCollection config)
		{
			if (string.IsNullOrEmpty(name))
			{
				name = "InProc Session State Provider";
			}
			base.Initialize(name, config);
			this._callback = new CacheItemRemovedCallback(this.OnCacheItemRemoved);
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x00030A7C File Offset: 0x0002EC7C
		public override bool SetItemExpireCallback(SessionStateItemExpireCallback expireCallback)
		{
			this._expireCallback = expireCallback;
			return true;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00006164 File Offset: 0x00004364
		public override void Dispose()
		{
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00006164 File Offset: 0x00004364
		public override void InitializeRequest(HttpContext context)
		{
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00030A88 File Offset: 0x0002EC88
		private SessionStateStoreData DoGet(HttpContext context, string id, bool exclusive, out bool locked, out TimeSpan lockAge, out object lockId, out SessionStateActions actionFlags)
		{
			string text = this.CreateSessionStateCacheKey(id);
			locked = false;
			lockId = null;
			lockAge = TimeSpan.Zero;
			actionFlags = SessionStateActions.None;
			SessionIDManager.CheckIdLength(id, true);
			InProcSessionState inProcSessionState = (InProcSessionState)HttpRuntime.Cache.InternalCache.Get(text);
			if (inProcSessionState == null)
			{
				return null;
			}
			int flags = inProcSessionState._flags;
			if ((flags & 1) != 0 && flags == Interlocked.CompareExchange(ref inProcSessionState._flags, flags & -2, flags))
			{
				actionFlags = SessionStateActions.InitializeItem;
			}
			bool flag;
			if (exclusive)
			{
				flag = true;
				if (!inProcSessionState._locked)
				{
					inProcSessionState._spinLock.AcquireWriterLock();
					try
					{
						if (!inProcSessionState._locked)
						{
							flag = false;
							inProcSessionState._locked = true;
							inProcSessionState._utcLockDate = DateTime.UtcNow;
							inProcSessionState._lockCookie++;
						}
						lockId = inProcSessionState._lockCookie;
						goto IL_0103;
					}
					finally
					{
						inProcSessionState._spinLock.ReleaseWriterLock();
					}
				}
				lockId = inProcSessionState._lockCookie;
			}
			else
			{
				inProcSessionState._spinLock.AcquireReaderLock();
				try
				{
					flag = inProcSessionState._locked;
					lockId = inProcSessionState._lockCookie;
				}
				finally
				{
					inProcSessionState._spinLock.ReleaseReaderLock();
				}
			}
			IL_0103:
			if (flag)
			{
				locked = true;
				lockAge = DateTime.UtcNow - inProcSessionState._utcLockDate;
				return null;
			}
			return SessionStateUtility.CreateLegitStoreData(context, inProcSessionState._sessionItems, inProcSessionState._staticObjects, inProcSessionState._timeout);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00030BF0 File Offset: 0x0002EDF0
		public override SessionStateStoreData GetItem(HttpContext context, string id, out bool locked, out TimeSpan lockAge, out object lockId, out SessionStateActions actionFlags)
		{
			return this.DoGet(context, id, false, out locked, out lockAge, out lockId, out actionFlags);
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00030C02 File Offset: 0x0002EE02
		public override SessionStateStoreData GetItemExclusive(HttpContext context, string id, out bool locked, out TimeSpan lockAge, out object lockId, out SessionStateActions actionFlags)
		{
			return this.DoGet(context, id, true, out locked, out lockAge, out lockId, out actionFlags);
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x00030C14 File Offset: 0x0002EE14
		public override void ReleaseItemExclusive(HttpContext context, string id, object lockId)
		{
			string text = this.CreateSessionStateCacheKey(id);
			int num = (int)lockId;
			SessionIDManager.CheckIdLength(id, true);
			InProcSessionState inProcSessionState = (InProcSessionState)HttpRuntime.Cache.InternalCache.Get(text);
			if (inProcSessionState == null)
			{
				return;
			}
			if (inProcSessionState._locked)
			{
				inProcSessionState._spinLock.AcquireWriterLock();
				try
				{
					if (inProcSessionState._locked && num == inProcSessionState._lockCookie)
					{
						inProcSessionState._locked = false;
					}
				}
				finally
				{
					inProcSessionState._spinLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x00030C9C File Offset: 0x0002EE9C
		public override void SetAndReleaseItemExclusive(HttpContext context, string id, SessionStateStoreData item, object lockId, bool newItem)
		{
			string text = this.CreateSessionStateCacheKey(id);
			bool flag = true;
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			int num = InProcSessionStateStore.NewLockCookie;
			ISessionStateItemCollection sessionStateItemCollection = null;
			HttpStaticObjectsCollection httpStaticObjectsCollection = null;
			SessionIDManager.CheckIdLength(id, true);
			if (item.Items.Count > 0)
			{
				sessionStateItemCollection = item.Items;
			}
			if (!item.StaticObjects.NeverAccessed)
			{
				httpStaticObjectsCollection = item.StaticObjects;
			}
			if (!newItem)
			{
				InProcSessionState inProcSessionState = (InProcSessionState)internalCache.Get(text);
				int num2 = (int)lockId;
				if (inProcSessionState == null)
				{
					return;
				}
				inProcSessionState._spinLock.AcquireWriterLock();
				try
				{
					if (!inProcSessionState._locked || inProcSessionState._lockCookie != num2)
					{
						return;
					}
					if (inProcSessionState._timeout == item.Timeout)
					{
						inProcSessionState.Copy(sessionStateItemCollection, httpStaticObjectsCollection, item.Timeout, false, DateTime.MinValue, num2, inProcSessionState._flags);
						flag = false;
					}
					else
					{
						inProcSessionState._flags |= 2;
						num = num2;
						inProcSessionState._lockCookie = 0;
					}
				}
				finally
				{
					inProcSessionState._spinLock.ReleaseWriterLock();
				}
			}
			if (flag)
			{
				InProcSessionState inProcSessionState2 = new InProcSessionState(sessionStateItemCollection, httpStaticObjectsCollection, item.Timeout, false, DateTime.MinValue, num, 0);
				try
				{
				}
				finally
				{
					internalCache.Insert(text, inProcSessionState2, new CacheInsertOptions
					{
						SlidingExpiration = new TimeSpan(0, inProcSessionState2._timeout, 0),
						Priority = CacheItemPriority.NotRemovable,
						OnRemovedCallback = this._callback
					});
					PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_TOTAL);
					PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_ACTIVE);
				}
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00030E20 File Offset: 0x0002F020
		public override void CreateUninitializedItem(HttpContext context, string id, int timeout)
		{
			string text = this.CreateSessionStateCacheKey(id);
			SessionIDManager.CheckIdLength(id, true);
			InProcSessionState inProcSessionState = new InProcSessionState(null, null, timeout, false, DateTime.MinValue, InProcSessionStateStore.NewLockCookie, 1);
			try
			{
			}
			finally
			{
				if (HttpRuntime.Cache.InternalCache.Add(text, inProcSessionState, new CacheInsertOptions
				{
					SlidingExpiration = new TimeSpan(0, timeout, 0),
					Priority = CacheItemPriority.NotRemovable,
					OnRemovedCallback = this._callback
				}) == null)
				{
					PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_TOTAL);
					PerfCounters.IncrementCounter(AppPerfCounter.SESSIONS_ACTIVE);
				}
			}
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		public override void RemoveItem(HttpContext context, string id, object lockId, SessionStateStoreData item)
		{
			string text = this.CreateSessionStateCacheKey(id);
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			int num = (int)lockId;
			SessionIDManager.CheckIdLength(id, true);
			InProcSessionState inProcSessionState = (InProcSessionState)internalCache.Get(text);
			if (inProcSessionState == null)
			{
				return;
			}
			inProcSessionState._spinLock.AcquireWriterLock();
			try
			{
				if (!inProcSessionState._locked || inProcSessionState._lockCookie != num)
				{
					return;
				}
				inProcSessionState._lockCookie = 0;
			}
			finally
			{
				inProcSessionState._spinLock.ReleaseWriterLock();
			}
			internalCache.Remove(text);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x00030F3C File Offset: 0x0002F13C
		public override void ResetItemTimeout(HttpContext context, string id)
		{
			string text = this.CreateSessionStateCacheKey(id);
			SessionIDManager.CheckIdLength(id, true);
			HttpRuntime.Cache.InternalCache.Get(text);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00030F6A File Offset: 0x0002F16A
		public override SessionStateStoreData CreateNewStoreData(HttpContext context, int timeout)
		{
			return SessionStateUtility.CreateLegitStoreData(context, null, null, timeout);
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00006164 File Offset: 0x00004364
		public override void EndRequest(HttpContext context)
		{
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void TraceSessionStats()
		{
		}

		// Token: 0x040013D9 RID: 5081
		internal static readonly int CACHEKEYPREFIXLENGTH = "j".Length;

		// Token: 0x040013DA RID: 5082
		internal static readonly int NewLockCookie = 1;

		// Token: 0x040013DB RID: 5083
		private CacheItemRemovedCallback _callback;

		// Token: 0x040013DC RID: 5084
		private SessionStateItemExpireCallback _expireCallback;
	}
}
