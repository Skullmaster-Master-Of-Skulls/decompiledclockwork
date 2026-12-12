using System;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x02000450 RID: 1104
	[AttributeUsage(AttributeTargets.Class)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PartialCachingAttribute : Attribute
	{
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600348A RID: 13450 RVA: 0x000E3B04 File Offset: 0x000E2B04
		public int Duration
		{
			get
			{
				return this._duration;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600348B RID: 13451 RVA: 0x000E3B0C File Offset: 0x000E2B0C
		public string VaryByParams
		{
			get
			{
				return this._varyByParams;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600348C RID: 13452 RVA: 0x000E3B14 File Offset: 0x000E2B14
		public string VaryByControls
		{
			get
			{
				return this._varyByControls;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600348D RID: 13453 RVA: 0x000E3B1C File Offset: 0x000E2B1C
		public string VaryByCustom
		{
			get
			{
				return this._varyByCustom;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600348E RID: 13454 RVA: 0x000E3B24 File Offset: 0x000E2B24
		public string SqlDependency
		{
			get
			{
				return this._sqlDependency;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x000E3B2C File Offset: 0x000E2B2C
		public bool Shared
		{
			get
			{
				return this._shared;
			}
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000E3B34 File Offset: 0x000E2B34
		public PartialCachingAttribute(int duration)
		{
			this._duration = duration;
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x000E3B43 File Offset: 0x000E2B43
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom)
		{
			this._duration = duration;
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x000E3B68 File Offset: 0x000E2B68
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, bool shared)
		{
			this._duration = duration;
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._shared = shared;
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x000E3B95 File Offset: 0x000E2B95
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, bool shared)
		{
			this._duration = duration;
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._shared = shared;
			this._sqlDependency = sqlDependency;
		}

		// Token: 0x040024C2 RID: 9410
		private int _duration;

		// Token: 0x040024C3 RID: 9411
		private string _varyByParams;

		// Token: 0x040024C4 RID: 9412
		private string _varyByControls;

		// Token: 0x040024C5 RID: 9413
		private string _varyByCustom;

		// Token: 0x040024C6 RID: 9414
		private string _sqlDependency;

		// Token: 0x040024C7 RID: 9415
		private bool _shared;
	}
}
