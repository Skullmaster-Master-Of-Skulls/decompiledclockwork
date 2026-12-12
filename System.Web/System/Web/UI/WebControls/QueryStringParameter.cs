using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of an HTTP request query-string field to a parameter object. </summary>
	// Token: 0x020004A6 RID: 1190
	[DefaultProperty("QueryStringField")]
	public class QueryStringParameter : Parameter
	{
		/// <summary>Initializes a new unnamed instance of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> class.</summary>
		// Token: 0x06003B8F RID: 15247 RVA: 0x00090A88 File Offset: 0x0008EC88
		public QueryStringParameter()
		{
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> class, using the specified string to identify which query-string field to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="queryStringField">The name of the query-string field that the parameter object is bound to. The default is an empty string (""). </param>
		// Token: 0x06003B90 RID: 15248 RVA: 0x000C174A File Offset: 0x000BF94A
		public QueryStringParameter(string name, string queryStringField)
			: base(name)
		{
			this.QueryStringField = queryStringField;
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> class, using the specified query-string field and the data type of the parameter.</summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="dbType">The data type of the parameter.</param>
		/// <param name="queryStringField">The name of the query-string field that the parameter object is bound to. The default is an empty string ("").</param>
		// Token: 0x06003B91 RID: 15249 RVA: 0x000C175A File Offset: 0x000BF95A
		public QueryStringParameter(string name, DbType dbType, string queryStringField)
			: base(name, dbType)
		{
			this.QueryStringField = queryStringField;
		}

		/// <summary>Initializes a new named and strongly typed instance of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> class, using the specified string to identify which query-string field to bind to.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type that the parameter represents. The default is <see cref="F:System.TypeCode.Object" />. </param>
		/// <param name="queryStringField">The name of the query-string field that the parameter object is bound to. The default is an empty string (""). </param>
		// Token: 0x06003B92 RID: 15250 RVA: 0x000C176B File Offset: 0x000BF96B
		public QueryStringParameter(string name, TypeCode type, string queryStringField)
			: base(name, type)
		{
			this.QueryStringField = queryStringField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> class, using the values of the instance that is specified by the <paramref name="original" /> parameter.</summary>
		/// <param name="original">A <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> instance from which the current instance is initialized. </param>
		// Token: 0x06003B93 RID: 15251 RVA: 0x000C177C File Offset: 0x000BF97C
		protected QueryStringParameter(QueryStringParameter original)
			: base(original)
		{
			this.QueryStringField = original.QueryStringField;
			this.ValidateInput = original.ValidateInput;
		}

		/// <summary>Gets or sets the name of the query-string field that the parameter binds to.</summary>
		/// <returns>The name of the query-string field that the parameter binds to.</returns>
		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x000C17A0 File Offset: 0x000BF9A0
		// (set) Token: 0x06003B95 RID: 15253 RVA: 0x000C17CD File Offset: 0x000BF9CD
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("QueryStringParameter_QueryStringField")]
		public string QueryStringField
		{
			get
			{
				object obj = base.ViewState["QueryStringField"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.QueryStringField != value)
				{
					base.ViewState["QueryStringField"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> instance.</summary>
		/// <returns>A duplicate of the current instance.</returns>
		// Token: 0x06003B96 RID: 15254 RVA: 0x000C17F4 File Offset: 0x000BF9F4
		protected override Parameter Clone()
		{
			return new QueryStringParameter(this);
		}

		/// <summary>Updates and returns the value of the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> object.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> instance of the request.</param>
		/// <param name="control">A Web server control that is associated with the ASP.NET Web page where the <see cref="T:System.Web.UI.WebControls.QueryStringParameter" /> object is used.
		///       Note   This parameter is not used.</param>
		/// <returns>An object that represents the current value of the parameter. If the context or the request is <see langword="null" />, the <see cref="M:System.Web.UI.WebControls.QueryStringParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method returns <see langword="null" />. </returns>
		// Token: 0x06003B97 RID: 15255 RVA: 0x000C17FC File Offset: 0x000BF9FC
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null)
			{
				return null;
			}
			NameValueCollection nameValueCollection = (this.ValidateInput ? context.Request.QueryString : context.Request.Unvalidated.QueryString);
			return nameValueCollection[this.QueryStringField];
		}

		/// <summary>Gets or sets whether the value of the query string parameter is being validated or not.</summary>
		/// <returns>
		///     <see langword="true" /> if the value of the query parameter is being validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x000C1848 File Offset: 0x000BFA48
		// (set) Token: 0x06003B99 RID: 15257 RVA: 0x000C1871 File Offset: 0x000BFA71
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
