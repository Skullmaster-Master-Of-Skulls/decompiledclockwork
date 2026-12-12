using System;
using System.Data.Common;

namespace System.Data.Sql
{
	// Token: 0x02000296 RID: 662
	public sealed class SqlNotificationRequest
	{
		// Token: 0x06002253 RID: 8787 RVA: 0x0028BAE8 File Offset: 0x0028AEE8
		public SqlNotificationRequest()
			: this(null, null, 0)
		{
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x0028BB08 File Offset: 0x0028AF08
		public SqlNotificationRequest(string userData, string options, int timeout)
		{
			this.UserData = userData;
			this.Timeout = timeout;
			this.Options = options;
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x0028BB38 File Offset: 0x0028AF38
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x0028BB58 File Offset: 0x0028AF58
		public string Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Service");
				}
				this._options = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x0028BB98 File Offset: 0x0028AF98
		// (set) Token: 0x06002258 RID: 8792 RVA: 0x0028BBB8 File Offset: 0x0028AFB8
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				if (0 > value)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "Timeout");
				}
				this._timeout = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x0028BBE8 File Offset: 0x0028AFE8
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x0028BC08 File Offset: 0x0028B008
		public string UserData
		{
			get
			{
				return this._userData;
			}
			set
			{
				if (value != null && 65535 < value.Length)
				{
					throw ADP.ArgumentOutOfRange(string.Empty, "UserData");
				}
				this._userData = value;
			}
		}

		// Token: 0x04001660 RID: 5728
		private string _userData;

		// Token: 0x04001661 RID: 5729
		private string _options;

		// Token: 0x04001662 RID: 5730
		private int _timeout;
	}
}
