using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000B9 RID: 185
	internal class PartitionInfo : IDisposable, IPartitionInfo
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x00027A68 File Offset: 0x00026A68
		internal PartitionInfo(ResourcePool rpool)
		{
			this._rpool = rpool;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00027A77 File Offset: 0x00026A77
		internal object RetrieveResource()
		{
			return this._rpool.RetrieveResource();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00027A84 File Offset: 0x00026A84
		internal void StoreResource(IDisposable o)
		{
			this._rpool.StoreResource(o);
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00027A92 File Offset: 0x00026A92
		protected virtual string TracingPartitionString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00027A99 File Offset: 0x00026A99
		string IPartitionInfo.GetTracingPartitionString()
		{
			return this.TracingPartitionString;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00027AA4 File Offset: 0x00026AA4
		public void Dispose()
		{
			if (this._rpool == null)
			{
				return;
			}
			lock (this)
			{
				if (this._rpool != null)
				{
					this._rpool.Dispose();
					this._rpool = null;
				}
			}
		}

		// Token: 0x040011E4 RID: 4580
		private ResourcePool _rpool;
	}
}
