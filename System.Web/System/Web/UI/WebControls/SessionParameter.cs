using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of a session variable to a parameter object. </summary>
	// Token: 0x020004C5 RID: 1221
	[DefaultProperty("SessionField")]
	public class SessionParameter : Parameter
	{
		/// <summary>Initializes a new unnamed instance of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> class.</summary>
		// Token: 0x06003CB2 RID: 15538 RVA: 0x00090A88 File Offset: 0x0008EC88
		public SessionParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> class, using the specified string to identify which session state name/value pair to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="sessionField">The name of the <see cref="T:System.Web.SessionState.HttpSessionState" /> name/value pair that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06003CB3 RID: 15539 RVA: 0x000C44E2 File Offset: 0x000C26E2
		public SessionParameter(string name, string sessionField)
			: base(name)
		{
			this.SessionField = sessionField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> class, by using the specified name and type, and binding the parameter to the specified session state name/value pair. This constructor is for database types.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="dbType">The database type that the parameter represents.</param>
		/// <param name="sessionField">The name of the <see cref="T:System.Web.SessionState.HttpSessionState" /> name/value pair that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06003CB4 RID: 15540 RVA: 0x000C44F2 File Offset: 0x000C26F2
		public SessionParameter(string name, DbType dbType, string sessionField)
			: base(name, dbType)
		{
			this.SessionField = sessionField;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> class, using the specified string to identify which session state name/value pair to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />. </param>
		/// <param name="sessionField">The name of the <see cref="T:System.Web.SessionState.HttpSessionState" /> name/value pair that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06003CB5 RID: 15541 RVA: 0x000C4503 File Offset: 0x000C2703
		public SessionParameter(string name, TypeCode type, string sessionField)
			: base(name, type)
		{
			this.SessionField = sessionField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> class with the values of the instance specified by the <paramref name="original" /> parameter.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.SessionParameter" /> from which the current instance is initialized. </param>
		// Token: 0x06003CB6 RID: 15542 RVA: 0x000C4514 File Offset: 0x000C2714
		protected SessionParameter(SessionParameter original)
			: base(original)
		{
			this.SessionField = original.SessionField;
		}

		/// <summary>Gets or sets the name of the session variable that the parameter binds to.</summary>
		/// <returns>A string that identifies the <see cref="T:System.Web.SessionState.HttpSessionState" /> that the parameter binds to.</returns>
		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x000C452C File Offset: 0x000C272C
		// (set) Token: 0x06003CB8 RID: 15544 RVA: 0x000C4559 File Offset: 0x000C2759
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("SessionParameter_SessionField")]
		public string SessionField
		{
			get
			{
				object obj = base.ViewState["SessionField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.SessionField != value)
				{
					base.ViewState["SessionField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.SessionParameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.SessionParameter" /> that is an exact duplicate of the current one.</returns>
		// Token: 0x06003CB9 RID: 15545 RVA: 0x000C4580 File Offset: 0x000C2780
		protected override Parameter Clone()
		{
			return new SessionParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">A <see cref="T:System.Web.UI.Control" /> that is associated with the Web Forms page where the <see cref="T:System.Web.UI.WebControls.SessionParameter" /> is used. </param>
		/// <returns>An object that represents the updated and current value of the parameter. If the context or the request is <see langword="null" />, the <see cref="M:System.Web.UI.WebControls.SessionParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method returns <see langword="null" />.</returns>
		// Token: 0x06003CBA RID: 15546 RVA: 0x000C4588 File Offset: 0x000C2788
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Session == null)
			{
				return null;
			}
			return context.Session[this.SessionField];
		}
	}
}
