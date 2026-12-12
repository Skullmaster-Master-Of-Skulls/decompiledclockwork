using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to represent a HTTP header value element.
	/// </summary>
	// Token: 0x02000121 RID: 289
	internal sealed class HttpHeaderValueElement
	{
		/// <summary>
		/// Internal constructor to create a new instance of <see cref="T:Microsoft.Data.OData.HttpHeaderValueElement" />.
		/// </summary>
		/// <param name="name">The name of the preference.</param>
		/// <param name="value">The value of the preference.</param>
		/// <param name="parameters">The enumeration of preference parameter key value pairs.</param>
		// Token: 0x060007BA RID: 1978 RVA: 0x00019D5F File Offset: 0x00017F5F
		public HttpHeaderValueElement(string name, string value, IEnumerable<KeyValuePair<string, string>> parameters)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<KeyValuePair<string, string>>>(parameters, "parameters");
			this.Name = name;
			this.Value = value;
			this.Parameters = parameters;
		}

		/// <summary>
		/// The name of the preference.
		/// </summary>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x00019D92 File Offset: 0x00017F92
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x00019D9A File Offset: 0x00017F9A
		public string Name { get; private set; }

		/// <summary>
		/// The value of the preference.
		/// </summary>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x00019DA3 File Offset: 0x00017FA3
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x00019DAB File Offset: 0x00017FAB
		public string Value { get; private set; }

		/// <summary>
		/// The enumeration of preference parameter key value pairs.
		/// </summary>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x00019DB4 File Offset: 0x00017FB4
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00019DBC File Offset: 0x00017FBC
		public IEnumerable<KeyValuePair<string, string>> Parameters { get; private set; }

		/// <summary>
		/// Converts the current <see cref="T:Microsoft.Data.OData.HttpHeaderValueElement" /> to string.
		/// </summary>
		/// <returns>The string for <see cref="T:Microsoft.Data.OData.HttpHeaderValueElement" />.</returns>
		// Token: 0x060007C1 RID: 1985 RVA: 0x00019DC8 File Offset: 0x00017FC8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			HttpHeaderValueElement.AppendNameValuePair(stringBuilder, this.Name, this.Value);
			foreach (KeyValuePair<string, string> keyValuePair in this.Parameters)
			{
				stringBuilder.Append(";");
				HttpHeaderValueElement.AppendNameValuePair(stringBuilder, keyValuePair.Key, keyValuePair.Value);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Appends the <paramref name="name" /> and <paramref name="value" /> to <paramref name="stringBuilder" /> as name=value.
		/// </summary>
		/// <param name="stringBuilder">The string builder to append to.</param>
		/// <param name="name">The name to append.</param>
		/// <param name="value">The value to append.</param>
		// Token: 0x060007C2 RID: 1986 RVA: 0x00019E4C File Offset: 0x0001804C
		private static void AppendNameValuePair(StringBuilder stringBuilder, string name, string value)
		{
			stringBuilder.Append(name);
			if (value != null)
			{
				stringBuilder.Append("=");
				stringBuilder.Append(value);
			}
		}
	}
}
