using System;
using System.Collections.Specialized;

namespace System.Web.Helpers
{
	/// <summary>Provides access to unvalidated form values in the <see cref="T:System.Web.HttpRequest" /> object.</summary>
	// Token: 0x02000064 RID: 100
	[Obsolete("Use System.Web.HttpRequest.Unvalidated instead.")]
	public sealed class UnvalidatedRequestValues
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00009B60 File Offset: 0x00007D60
		internal UnvalidatedRequestValues(HttpRequestBase request)
		{
			this._request = request;
		}

		/// <summary>Gets a collection of unvalidated form values that were posted from the browser.</summary>
		/// <returns>An unvalidated collection of form values.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00009B6F File Offset: 0x00007D6F
		public NameValueCollection Form
		{
			get
			{
				return this._request.Unvalidated.Form;
			}
		}

		/// <summary>Gets a collection of unvalidated query-string values.</summary>
		/// <returns>A collection of unvalidated query-string values.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00009B81 File Offset: 0x00007D81
		public NameValueCollection QueryString
		{
			get
			{
				return this._request.Unvalidated.QueryString;
			}
		}

		/// <summary>Gets the specified unvalidated object from the collection of posted values in the <see cref="T:System.Web.HttpRequest" /> object.</summary>
		/// <returns>The specified member, or null if the specified item is not found.</returns>
		// Token: 0x1700007A RID: 122
		public string this[string key]
		{
			get
			{
				return this._request.Unvalidated[key];
			}
		}

		// Token: 0x040000CF RID: 207
		private readonly HttpRequestBase _request;
	}
}
