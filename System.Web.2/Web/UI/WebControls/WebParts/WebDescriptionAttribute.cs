using System;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000702 RID: 1794
	[AttributeUsage(AttributeTargets.Property)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebDescriptionAttribute : Attribute
	{
		// Token: 0x0600577B RID: 22395 RVA: 0x00160F75 File Offset: 0x0015FF75
		public WebDescriptionAttribute()
			: this(string.Empty)
		{
		}

		// Token: 0x0600577C RID: 22396 RVA: 0x00160F82 File Offset: 0x0015FF82
		public WebDescriptionAttribute(string description)
		{
			this._description = description;
		}

		// Token: 0x1700168F RID: 5775
		// (get) Token: 0x0600577D RID: 22397 RVA: 0x00160F91 File Offset: 0x0015FF91
		public virtual string Description
		{
			get
			{
				return this.DescriptionValue;
			}
		}

		// Token: 0x17001690 RID: 5776
		// (get) Token: 0x0600577E RID: 22398 RVA: 0x00160F99 File Offset: 0x0015FF99
		// (set) Token: 0x0600577F RID: 22399 RVA: 0x00160FA1 File Offset: 0x0015FFA1
		protected string DescriptionValue
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x06005780 RID: 22400 RVA: 0x00160FAC File Offset: 0x0015FFAC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebDescriptionAttribute webDescriptionAttribute = obj as WebDescriptionAttribute;
			return webDescriptionAttribute != null && webDescriptionAttribute.Description == this.Description;
		}

		// Token: 0x06005781 RID: 22401 RVA: 0x00160FDC File Offset: 0x0015FFDC
		public override int GetHashCode()
		{
			return this.Description.GetHashCode();
		}

		// Token: 0x06005782 RID: 22402 RVA: 0x00160FE9 File Offset: 0x0015FFE9
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebDescriptionAttribute.Default);
		}

		// Token: 0x04002FA3 RID: 12195
		public static readonly WebDescriptionAttribute Default = new WebDescriptionAttribute();

		// Token: 0x04002FA4 RID: 12196
		private string _description;
	}
}
