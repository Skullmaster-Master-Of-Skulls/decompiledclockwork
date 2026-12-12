using System;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200071F RID: 1823
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class WebPartDisplayMode
	{
		// Token: 0x06005876 RID: 22646 RVA: 0x00163B8F File Offset: 0x00162B8F
		protected WebPartDisplayMode(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this._name = name;
		}

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06005877 RID: 22647 RVA: 0x00163BB1 File Offset: 0x00162BB1
		public virtual bool AllowPageDesign
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06005878 RID: 22648 RVA: 0x00163BB4 File Offset: 0x00162BB4
		public virtual bool AssociatedWithToolZone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06005879 RID: 22649 RVA: 0x00163BB7 File Offset: 0x00162BB7
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170016ED RID: 5869
		// (get) Token: 0x0600587A RID: 22650 RVA: 0x00163BBF File Offset: 0x00162BBF
		public virtual bool RequiresPersonalization
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x0600587B RID: 22651 RVA: 0x00163BC2 File Offset: 0x00162BC2
		public virtual bool ShowHiddenWebParts
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600587C RID: 22652 RVA: 0x00163BC5 File Offset: 0x00162BC5
		public virtual bool IsEnabled(WebPartManager webPartManager)
		{
			return !this.RequiresPersonalization || webPartManager.Personalization.IsModifiable;
		}

		// Token: 0x04002FE7 RID: 12263
		private string _name;
	}
}
