using System;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x02000484 RID: 1156
	[AttributeUsage(AttributeTargets.Class)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ValidationPropertyAttribute : Attribute
	{
		// Token: 0x0600366C RID: 13932 RVA: 0x000EB3E4 File Offset: 0x000EA3E4
		public ValidationPropertyAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x0600366D RID: 13933 RVA: 0x000EB3F3 File Offset: 0x000EA3F3
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x04002582 RID: 9602
		private readonly string name;
	}
}
