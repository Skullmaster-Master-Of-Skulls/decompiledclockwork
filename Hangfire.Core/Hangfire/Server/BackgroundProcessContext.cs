using System;
using System.Collections.Generic;
using System.Threading;
using Hangfire.Annotations;

namespace Hangfire.Server
{
	// Token: 0x0200006E RID: 110
	public class BackgroundProcessContext
	{
		// Token: 0x0600039C RID: 924 RVA: 0x00008D34 File Offset: 0x00006F34
		public BackgroundProcessContext([NotNull] string serverId, [NotNull] JobStorage storage, [NotNull] IDictionary<string, object> properties, CancellationToken cancellationToken)
		{
			if (serverId == null)
			{
				throw new ArgumentNullException("serverId");
			}
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			this.ServerId = serverId;
			this.Storage = storage;
			this.Properties = new Dictionary<string, object>(properties, StringComparer.OrdinalIgnoreCase);
			this.CancellationToken = cancellationToken;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00008DA8 File Offset: 0x00006FA8
		[NotNull]
		public string ServerId { get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00008DB0 File Offset: 0x00006FB0
		[NotNull]
		public IReadOnlyDictionary<string, object> Properties { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00008DB8 File Offset: 0x00006FB8
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00008DC0 File Offset: 0x00006FC0
		public CancellationToken CancellationToken { get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00008DC8 File Offset: 0x00006FC8
		public bool IsShutdownRequested
		{
			get
			{
				return this.CancellationToken.IsCancellationRequested;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00008DE8 File Offset: 0x00006FE8
		public void Wait(TimeSpan timeout)
		{
			this.CancellationToken.WaitHandle.WaitOne(timeout);
		}
	}
}
