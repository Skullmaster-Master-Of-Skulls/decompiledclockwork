using System;
using System.ComponentModel;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000333 RID: 819
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
	internal sealed class SRDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x06002066 RID: 8294 RVA: 0x000C4636 File Offset: 0x000C2836
		public SRDisplayNameAttribute(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x000C463F File Offset: 0x000C283F
		public override string DisplayName
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DisplayNameValue = SR.GetString(base.DisplayName);
				}
				return base.DisplayName;
			}
		}

		// Token: 0x040018DA RID: 6362
		private bool replaced;
	}
}
