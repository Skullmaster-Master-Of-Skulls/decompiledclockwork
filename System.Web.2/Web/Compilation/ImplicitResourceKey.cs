using System;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x02000174 RID: 372
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ImplicitResourceKey
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x00048F6B File Offset: 0x00047F6B
		public ImplicitResourceKey()
		{
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00048F73 File Offset: 0x00047F73
		public ImplicitResourceKey(string filter, string keyPrefix, string property)
		{
			this._filter = filter;
			this._keyPrefix = keyPrefix;
			this._property = property;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00048F90 File Offset: 0x00047F90
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x00048F98 File Offset: 0x00047F98
		public string Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00048FA1 File Offset: 0x00047FA1
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x00048FA9 File Offset: 0x00047FA9
		public string KeyPrefix
		{
			get
			{
				return this._keyPrefix;
			}
			set
			{
				this._keyPrefix = value;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00048FB2 File Offset: 0x00047FB2
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x00048FBA File Offset: 0x00047FBA
		public string Property
		{
			get
			{
				return this._property;
			}
			set
			{
				this._property = value;
			}
		}

		// Token: 0x04001652 RID: 5714
		private string _filter;

		// Token: 0x04001653 RID: 5715
		private string _keyPrefix;

		// Token: 0x04001654 RID: 5716
		private string _property;
	}
}
