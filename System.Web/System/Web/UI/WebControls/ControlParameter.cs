using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of a property of a <see cref="T:System.Web.UI.Control" /> to a parameter object. </summary>
	// Token: 0x020003A5 RID: 933
	[DefaultProperty("ControlID")]
	public class ControlParameter : Parameter
	{
		/// <summary>Initializes a new unnamed instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class.</summary>
		// Token: 0x06002C69 RID: 11369 RVA: 0x00090A88 File Offset: 0x0008EC88
		public ControlParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class, using the specified control name to identify which control to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="controlID">The name of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C6A RID: 11370 RVA: 0x00090A90 File Offset: 0x0008EC90
		public ControlParameter(string name, string controlID)
			: base(name)
		{
			this.ControlID = controlID;
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class, using the specified property name and control name to identify which control to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="controlID">The name of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		/// <param name="propertyName">The name of the property on the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C6B RID: 11371 RVA: 0x00090AA0 File Offset: 0x0008ECA0
		public ControlParameter(string name, string controlID, string propertyName)
			: base(name)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class by using the specified parameter name, database type, control ID, and property name. </summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="dbType">The data type of the parameter.</param>
		/// <param name="controlID">The name of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />.</param>
		/// <param name="propertyName">The name of the property of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />.</param>
		// Token: 0x06002C6C RID: 11372 RVA: 0x00090AB7 File Offset: 0x0008ECB7
		public ControlParameter(string name, DbType dbType, string controlID, string propertyName)
			: base(name, dbType)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class, using the specified property name and control name to identify which control to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />. </param>
		/// <param name="controlID">The name of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		/// <param name="propertyName">The name of the property of the control that the parameter is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C6D RID: 11373 RVA: 0x00090AD0 File Offset: 0x0008ECD0
		public ControlParameter(string name, TypeCode type, string controlID, string propertyName)
			: base(name, type)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> class with values from the specified instance.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.ControlParameter" /> instance from which the current instance is initialized. </param>
		// Token: 0x06002C6E RID: 11374 RVA: 0x00090AE9 File Offset: 0x0008ECE9
		protected ControlParameter(ControlParameter original)
			: base(original)
		{
			this.ControlID = original.ControlID;
			this.PropertyName = original.PropertyName;
		}

		/// <summary>Specifies the name of the control that the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> object binds to.</summary>
		/// <returns>A <see langword="string" /> that represents the name of a Web server control.</returns>
		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x00090B0C File Offset: 0x0008ED0C
		// (set) Token: 0x06002C70 RID: 11376 RVA: 0x00090B39 File Offset: 0x0008ED39
		[DefaultValue("")]
		[IDReferenceProperty]
		[RefreshProperties(RefreshProperties.All)]
		[TypeConverter(typeof(ControlIDConverter))]
		[WebCategory("Control")]
		[WebSysDescription("ControlParameter_ControlID")]
		public string ControlID
		{
			get
			{
				object obj = base.ViewState["ControlID"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.ControlID != value)
				{
					base.ViewState["ControlID"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Gets or sets the property name of the control identified by the <see cref="P:System.Web.UI.WebControls.ControlParameter.ControlID" /> property that the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> object binds to.</summary>
		/// <returns>A <see langword="string" /> that represents the name of a control's property that the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> binds to.</returns>
		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x00090B60 File Offset: 0x0008ED60
		// (set) Token: 0x06002C72 RID: 11378 RVA: 0x00090B8D File Offset: 0x0008ED8D
		[DefaultValue("")]
		[TypeConverter(typeof(ControlPropertyNameConverter))]
		[WebCategory("Control")]
		[WebSysDescription("ControlParameter_PropertyName")]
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

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.ControlParameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ControlParameter" /> that is an exact duplicate of the current one.</returns>
		// Token: 0x06002C73 RID: 11379 RVA: 0x00090BB4 File Offset: 0x0008EDB4
		protected override Parameter Clone()
		{
			return new ControlParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.ControlParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> that the parameter is bound to. </param>
		/// <returns>An <see cref="T:System.Object" /> that represents the updated and current value of the parameter.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.WebControls.ControlParameter.ControlID" /> property is not set.- or -The <see cref="P:System.Web.UI.WebControls.ControlParameter.PropertyName" /> property is not set and the <see cref="T:System.Web.UI.Control" /> identified by the <see cref="P:System.Web.UI.WebControls.ControlParameter.ControlID" /> property is not decorated with a <see cref="T:System.Web.UI.ControlValuePropertyAttribute" /> attribute. </exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <see cref="M:System.Web.UI.Control.FindControl(System.String)" /> does not return the specified control.- or -The control identified by the <see cref="P:System.Web.UI.WebControls.ControlParameter.ControlID" /> property does not support the property named by <see cref="P:System.Web.UI.WebControls.ControlParameter.PropertyName" />. </exception>
		// Token: 0x06002C74 RID: 11380 RVA: 0x00090BBC File Offset: 0x0008EDBC
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (control == null)
			{
				return null;
			}
			string controlID = this.ControlID;
			string text = this.PropertyName;
			if (controlID.Length == 0)
			{
				throw new ArgumentException(SR.GetString("ControlParameter_ControlIDNotSpecified", new object[] { base.Name }));
			}
			Control control2 = DataBoundControlHelper.FindControl(control, controlID);
			if (control2 == null)
			{
				throw new InvalidOperationException(SR.GetString("ControlParameter_CouldNotFindControl", new object[] { controlID, base.Name }));
			}
			ControlValuePropertyAttribute controlValuePropertyAttribute = (ControlValuePropertyAttribute)TypeDescriptor.GetAttributes(control2)[typeof(ControlValuePropertyAttribute)];
			if (text.Length == 0)
			{
				if (controlValuePropertyAttribute == null || string.IsNullOrEmpty(controlValuePropertyAttribute.Name))
				{
					throw new InvalidOperationException(SR.GetString("ControlParameter_PropertyNameNotSpecified", new object[] { controlID, base.Name }));
				}
				text = controlValuePropertyAttribute.Name;
			}
			object obj = DataBinder.Eval(control2, text);
			if (controlValuePropertyAttribute != null && string.Equals(controlValuePropertyAttribute.Name, text, StringComparison.OrdinalIgnoreCase) && controlValuePropertyAttribute.DefaultValue != null && controlValuePropertyAttribute.DefaultValue.Equals(obj))
			{
				return null;
			}
			return obj;
		}
	}
}
