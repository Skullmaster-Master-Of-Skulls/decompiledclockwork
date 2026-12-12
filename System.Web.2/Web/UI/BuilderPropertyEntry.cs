using System;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x0200039F RID: 927
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BuilderPropertyEntry : PropertyEntry
	{
		// Token: 0x06002D3E RID: 11582 RVA: 0x000CA88A File Offset: 0x000C988A
		internal BuilderPropertyEntry()
		{
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x000CA892 File Offset: 0x000C9892
		// (set) Token: 0x06002D40 RID: 11584 RVA: 0x000CA89A File Offset: 0x000C989A
		public ControlBuilder Builder
		{
			get
			{
				return this._builder;
			}
			set
			{
				this._builder = value;
			}
		}

		// Token: 0x040020EA RID: 8426
		private ControlBuilder _builder;
	}
}
