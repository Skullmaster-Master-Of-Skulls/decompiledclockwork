using System;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x020003B3 RID: 947
	[AttributeUsage(AttributeTargets.Class)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ConstructorNeedsTagAttribute : Attribute
	{
		// Token: 0x06002E3A RID: 11834 RVA: 0x000CF521 File Offset: 0x000CE521
		public ConstructorNeedsTagAttribute()
		{
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x000CF529 File Offset: 0x000CE529
		public ConstructorNeedsTagAttribute(bool needsTag)
		{
			this.needsTag = needsTag;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x000CF538 File Offset: 0x000CE538
		public bool NeedsTag
		{
			get
			{
				return this.needsTag;
			}
		}

		// Token: 0x0400217B RID: 8571
		private bool needsTag;
	}
}
