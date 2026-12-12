using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of an ASP.NET Profile property to a parameter object. </summary>
	// Token: 0x020004A3 RID: 1187
	[DefaultProperty("PropertyName")]
	public class ProfileParameter : Parameter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> class.</summary>
		// Token: 0x06003B82 RID: 15234 RVA: 0x00090A88 File Offset: 0x0008EC88
		public ProfileParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> class, using the specified property name to identify which ASP.NET Profile property to bind to.</summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="propertyName">The name of the ASP.NET Profile property that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />.</param>
		// Token: 0x06003B83 RID: 15235 RVA: 0x000C14C8 File Offset: 0x000BF6C8
		public ProfileParameter(string name, string propertyName)
			: base(name)
		{
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> class, using the specified property name to identify which ASP.NET Profile property to bind to.</summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />.</param>
		/// <param name="propertyName">The name of the ASP.NET Profile property that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />.</param>
		// Token: 0x06003B84 RID: 15236 RVA: 0x000C14D8 File Offset: 0x000BF6D8
		public ProfileParameter(string name, TypeCode type, string propertyName)
			: base(name, type)
		{
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> class, using the specified property name to identify which ASP.NET Profile property to bind to. </summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="dbType">The database type that the parameter represents. </param>
		/// <param name="propertyName">The name of the ASP.NET Profile property that the parameter object is bound to.</param>
		// Token: 0x06003B85 RID: 15237 RVA: 0x000C14E9 File Offset: 0x000BF6E9
		public ProfileParameter(string name, DbType dbType, string propertyName)
			: base(name, dbType)
		{
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> class with the values of the instance specified by the <paramref name="original" /> parameter.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> instance from which the current instance is initialized.</param>
		// Token: 0x06003B86 RID: 15238 RVA: 0x000C14FA File Offset: 0x000BF6FA
		protected ProfileParameter(ProfileParameter original)
			: base(original)
		{
			this.PropertyName = original.PropertyName;
		}

		/// <summary>Gets or sets the name of the ASP.NET Profile property that the parameter binds to.</summary>
		/// <returns>A string that identifies the ASP.NET Profile property that the parameter binds to.</returns>
		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06003B87 RID: 15239 RVA: 0x000C1510 File Offset: 0x000BF710
		// (set) Token: 0x06003B88 RID: 15240 RVA: 0x000C153D File Offset: 0x000BF73D
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("ProfileParameter_PropertyName")]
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

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> object that is an exact duplicate of the current one.</returns>
		// Token: 0x06003B89 RID: 15241 RVA: 0x000C1564 File Offset: 0x000BF764
		protected override Parameter Clone()
		{
			return new ProfileParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">A <see cref="T:System.Web.UI.Control" /> that is associated with the Web Form where the <see cref="T:System.Web.UI.WebControls.ProfileParameter" /> is used.</param>
		/// <returns>An object that represents the updated and current value of the parameter. If the context or the ASP.NET Profile is null (<see langword="Nothing" /> in Visual Basic), the <see cref="M:System.Web.UI.WebControls.ProfileParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method returns null.</returns>
		// Token: 0x06003B8A RID: 15242 RVA: 0x000C156C File Offset: 0x000BF76C
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Profile == null)
			{
				return null;
			}
			return DataBinder.Eval(context.Profile, this.PropertyName);
		}
	}
}
