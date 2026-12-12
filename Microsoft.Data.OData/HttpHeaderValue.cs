using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Extension methods for http header values.
	/// </summary>
	// Token: 0x02000122 RID: 290
	internal sealed class HttpHeaderValue : Dictionary<string, HttpHeaderValueElement>
	{
		/// <summary>
		/// Constructs a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValue" />.
		/// </summary>
		// Token: 0x060007C3 RID: 1987 RVA: 0x00019E6D File Offset: 0x0001806D
		internal HttpHeaderValue()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>
		/// Returns the HTTP header value string which can be used to set the header on the requst and response messages.
		/// </summary>
		/// <returns>Returns the HTTP header value string which can be used to set the header on the requst and response messages.</returns>
		// Token: 0x060007C4 RID: 1988 RVA: 0x00019E84 File Offset: 0x00018084
		public override string ToString()
		{
			if (base.Count != 0)
			{
				return string.Join(",", base.Values.Select<HttpHeaderValueElement, string>((HttpHeaderValueElement element) => element.ToString()).ToArray<string>());
			}
			return null;
		}
	}
}
