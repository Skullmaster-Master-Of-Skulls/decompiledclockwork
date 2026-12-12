using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Logging;
using Hangfire.Server;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	// Token: 0x02000034 RID: 52
	public abstract class JobStorage
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000063CC File Offset: 0x000045CC
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00006428 File Offset: 0x00004628
		public static JobStorage Current
		{
			get
			{
				object lockObject = JobStorage.LockObject;
				JobStorage current;
				lock (lockObject)
				{
					if (JobStorage._current == null)
					{
						throw new InvalidOperationException("JobStorage.Current property value has not been initialized. You must set it before using Hangfire Client or Server API.");
					}
					current = JobStorage._current;
				}
				return current;
			}
			set
			{
				object lockObject = JobStorage.LockObject;
				lock (lockObject)
				{
					JobStorage._current = value;
				}
			}
		}

		// Token: 0x06000196 RID: 406
		public abstract IMonitoringApi GetMonitoringApi();

		// Token: 0x06000197 RID: 407
		public abstract IStorageConnection GetConnection();

		// Token: 0x06000198 RID: 408 RVA: 0x00006470 File Offset: 0x00004670
		public virtual IEnumerable<IServerComponent> GetComponents()
		{
			return Enumerable.Empty<IServerComponent>();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00006478 File Offset: 0x00004678
		public virtual IEnumerable<IStateHandler> GetStateHandlers()
		{
			return Enumerable.Empty<IStateHandler>();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00006480 File Offset: 0x00004680
		public virtual void WriteOptionsToLog(ILog logger)
		{
		}

		// Token: 0x0400006F RID: 111
		private static readonly object LockObject = new object();

		// Token: 0x04000070 RID: 112
		private static JobStorage _current;
	}
}
