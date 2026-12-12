using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of an HTTP request <see cref="P:System.Web.HttpRequest.Form" /> field to a parameter object.</summary>
	// Token: 0x020003FC RID: 1020
	[DefaultProperty("FormField")]
	public class FormParameter : Parameter
	{
		/// <summary>Initializes a new unnamed instance of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> class.</summary>
		// Token: 0x06003126 RID: 12582 RVA: 0x00090A88 File Offset: 0x0008EC88
		public FormParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> class, using the specified string to identify which form variable field to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="formField">The name of the form variable that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06003127 RID: 12583 RVA: 0x000A011F File Offset: 0x0009E31F
		public FormParameter(string name, string formField)
			: base(name)
		{
			this.FormField = formField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> class, using the specified string to identify which form variable field to bind to. </summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="dbType">The database type of the parameter.</param>
		/// <param name="formField">The name of the form variable that the parameter object is bound to. </param>
		// Token: 0x06003128 RID: 12584 RVA: 0x000A012F File Offset: 0x0009E32F
		public FormParameter(string name, DbType dbType, string formField)
			: base(name, dbType)
		{
			this.FormField = formField;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> class, using the specified string to identify which form variable to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />. </param>
		/// <param name="formField">The name of the form variable that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06003129 RID: 12585 RVA: 0x000A0140 File Offset: 0x0009E340
		public FormParameter(string name, TypeCode type, string formField)
			: base(name, type)
		{
			this.FormField = formField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> class with the values of the instance specified by the <paramref name="original" /> parameter.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.FormParameter" /> instance that the current instance is initialized from. </param>
		// Token: 0x0600312A RID: 12586 RVA: 0x000A0151 File Offset: 0x0009E351
		protected FormParameter(FormParameter original)
			: base(original)
		{
			this.FormField = original.FormField;
			this.ValidateInput = original.ValidateInput;
		}

		/// <summary>Gets or sets the name of the form variable that the parameter binds to.</summary>
		/// <returns>A string that identifies the form variable to which the parameter binds.</returns>
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000A0174 File Offset: 0x0009E374
		// (set) Token: 0x0600312C RID: 12588 RVA: 0x000A01A1 File Offset: 0x0009E3A1
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("FormParameter_FormField")]
		public string FormField
		{
			get
			{
				object obj = base.ViewState["FormField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.FormField != value)
				{
					base.ViewState["FormField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.FormParameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FormParameter" /> that is an exact duplicate of the current one.</returns>
		// Token: 0x0600312D RID: 12589 RVA: 0x000A01C8 File Offset: 0x0009E3C8
		protected override Parameter Clone()
		{
			return new FormParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.FormParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">A <see cref="T:System.Web.UI.Control" /> that is associated with the page where the <see cref="T:System.Web.UI.WebControls.FormParameter" /> is used. </param>
		/// <returns>An object that represents the updated and current value of the parameter. If the context or the request is null (<see langword="Nothing" /> in Visual Basic), the <see cref="M:System.Web.UI.WebControls.FormParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method returns null.</returns>
		// Token: 0x0600312E RID: 12590 RVA: 0x000A01D0 File Offset: 0x0009E3D0
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			NameValueCollection nameValueCollection = (this.ValidateInput ? context.Request.Form : context.Request.Unvalidated.Form);
			return nameValueCollection[this.FormField];
		}

		/// <summary>Gets or sets a value that indicates whether the client input in the parameter is validated.</summary>
		/// <returns>
		///     <see langword="true" /> if client input is validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x0600312F RID: 12591 RVA: 0x000A021C File Offset: 0x0009E41C
		// (set) Token: 0x06003130 RID: 12592 RVA: 0x000A0245 File Offset: 0x0009E445
		[WebCategory("Behavior")]
		[WebSysDescription("Parameter_ValidateInput")]
		[DefaultValue(true)]
		public bool ValidateInput
		{
			get
			{
				object obj = base.ViewState["ValidateInput"];
				return obj == null || (bool)obj;
			}
			set
			{
				if (this.ValidateInput != value)
				{
					base.ViewState["ValidateInput"] = value;
					base.OnParameterChanged();
				}
			}
		}
	}
}
