using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200061F RID: 1567
	[DefaultProperty("PropertyName")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ProfileParameter : Parameter
	{
		// Token: 0x06004DC1 RID: 19905 RVA: 0x0013B7AF File Offset: 0x0013A7AF
		public ProfileParameter()
		{
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x0013B7B7 File Offset: 0x0013A7B7
		public ProfileParameter(string name, string propertyName)
			: base(name)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x0013B7C7 File Offset: 0x0013A7C7
		public ProfileParameter(string name, TypeCode type, string propertyName)
			: base(name, type)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x0013B7D8 File Offset: 0x0013A7D8
		public ProfileParameter(string name, DbType dbType, string propertyName)
			: base(name, dbType)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x0013B7E9 File Offset: 0x0013A7E9
		protected ProfileParameter(ProfileParameter original)
			: base(original)
		{
			this.PropertyName = original.PropertyName;
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06004DC6 RID: 19910 RVA: 0x0013B800 File Offset: 0x0013A800
		// (set) Token: 0x06004DC7 RID: 19911 RVA: 0x0013B82D File Offset: 0x0013A82D
		[DefaultValue("")]
		[WebSysDescription("ProfileParameter_PropertyName")]
		[WebCategory("Parameter")]
		public string PropertyName
		{
			get
			{
				object obj = base.ViewState["PropertyName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.PropertyName != value)
				{
					base.ViewState["PropertyName"] = value;
					base.OnParameterChanged();
				}
			}
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x0013B854 File Offset: 0x0013A854
		protected override Parameter Clone()
		{
			return new ProfileParameter(this);
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x0013B85C File Offset: 0x0013A85C
		protected override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Profile == null)
			{
				return null;
			}
			return DataBinder.Eval(context.Profile, this.PropertyName);
		}
	}
}
