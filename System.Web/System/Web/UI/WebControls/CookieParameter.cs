using System;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of a client-side HTTP cookie to a parameter object. The parameter can be used in a parameterized query or command to select, filter, or update data.</summary>
	// Token: 0x020003A6 RID: 934
	[DefaultProperty("CookieName")]
	public class CookieParameter : Parameter
	{
		/// <summary>Initializes a new unnamed instance of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> class.</summary>
		// Token: 0x06002C75 RID: 11381 RVA: 0x00090A88 File Offset: 0x0008EC88
		public CookieParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> class, using the specified string to identify which HTTP cookie to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="cookieName">The name of the HTTP cookie that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C76 RID: 11382 RVA: 0x00090CC6 File Offset: 0x0008EEC6
		public CookieParameter(string name, string cookieName)
			: base(name)
		{
			this.CookieName = cookieName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> class that has the specified name and database type and that is bound to the specified HTTP cookie.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="dbType">The database type that the parameter represents. </param>
		/// <param name="cookieName">The name of the HTTP cookie that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C77 RID: 11383 RVA: 0x00090CD6 File Offset: 0x0008EED6
		public CookieParameter(string name, DbType dbType, string cookieName)
			: base(name, dbType)
		{
			this.CookieName = cookieName;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> class, using the specified string to identify which HTTP cookie to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />. </param>
		/// <param name="cookieName">The name of the HTTP cookie that the parameter object is bound to. The default is <see cref="F:System.String.Empty" />. </param>
		// Token: 0x06002C78 RID: 11384 RVA: 0x00090CE7 File Offset: 0x0008EEE7
		public CookieParameter(string name, TypeCode type, string cookieName)
			: base(name, type)
		{
			this.CookieName = cookieName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> class with the values of the instance specified by the <paramref name="original" /> parameter.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.CookieParameter" /> from which the current instance is initialized. </param>
		// Token: 0x06002C79 RID: 11385 RVA: 0x00090CF8 File Offset: 0x0008EEF8
		protected CookieParameter(CookieParameter original)
			: base(original)
		{
			this.CookieName = original.CookieName;
			this.ValidateInput = original.ValidateInput;
		}

		/// <summary>Gets or sets the name of the HTTP cookie that the parameter binds to.</summary>
		/// <returns>A string that identifies the client-side HTTP cookie that the parameter binds to.</returns>
		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x00090D1C File Offset: 0x0008EF1C
		// (set) Token: 0x06002C7B RID: 11387 RVA: 0x00090D49 File Offset: 0x0008EF49
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("CookieParameter_CookieName")]
		public string CookieName
		{
			get
			{
				object obj = base.ViewState["CookieName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.CookieName != value)
				{
					base.ViewState["CookieName"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.CookieParameter" /> instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.CookieParameter" /> that is an exact duplicate of the current one.</returns>
		// Token: 0x06002C7C RID: 11388 RVA: 0x00090D70 File Offset: 0x0008EF70
		protected override Parameter Clone()
		{
			return new CookieParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> of the request.</param>
		/// <param name="control">A <see cref="T:System.Web.UI.Control" /> that is associated with the Web Forms page where the <see cref="T:System.Web.UI.WebControls.CookieParameter" /> is used. </param>
		/// <returns>An object that represents the updated and current value of the parameter. If the context or the request is <see langword="null" />, the <see cref="M:System.Web.UI.WebControls.CookieParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method returns null.</returns>
		// Token: 0x06002C7D RID: 11389 RVA: 0x00090D78 File Offset: 0x0008EF78
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			HttpCookieCollection httpCookieCollection = (this.ValidateInput ? context.Request.Cookies : context.Request.Unvalidated.Cookies);
			HttpCookie httpCookie = httpCookieCollection[this.CookieName];
			if (httpCookie == null)
			{
				return null;
			}
			return httpCookie.Value;
		}

		/// <summary>Gets or sets a value that specifies whether the parameter's value is validated.</summary>
		/// <returns>
		///     <see langword="true" /> if the parameter's value is validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002C7E RID: 11390 RVA: 0x00090DD0 File Offset: 0x0008EFD0
		// (set) Token: 0x06002C7F RID: 11391 RVA: 0x00090DF9 File Offset: 0x0008EFF9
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
