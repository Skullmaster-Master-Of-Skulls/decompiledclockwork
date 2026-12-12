using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an HTML-encoded string that should not be encoded again.</summary>
	// Token: 0x02000141 RID: 321
	public sealed class MvcHtmlString : HtmlString
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.MvcHtmlString" /> class.</summary>
		/// <param name="value">The string to create. If no value is assigned, the object is created using an empty-string value.</param>
		// Token: 0x0600083B RID: 2107 RVA: 0x00016967 File Offset: 0x00014B67
		public MvcHtmlString(string value)
			: base(value ?? string.Empty)
		{
			this._value = value ?? string.Empty;
		}

		/// <summary>Creates an HTML-encoded string using the specified text value.</summary>
		/// <returns>An HTML-encoded string.</returns>
		/// <param name="value">The value of the string to create .</param>
		// Token: 0x0600083C RID: 2108 RVA: 0x00016989 File Offset: 0x00014B89
		public static MvcHtmlString Create(string value)
		{
			return new MvcHtmlString(value);
		}

		/// <summary>Determines whether the specified string contains content or is either null or empty.</summary>
		/// <returns>true if the string is null or empty; otherwise, false.</returns>
		/// <param name="value">The string.</param>
		// Token: 0x0600083D RID: 2109 RVA: 0x00016991 File Offset: 0x00014B91
		public static bool IsNullOrEmpty(MvcHtmlString value)
		{
			return value == null || value._value.Length == 0;
		}

		/// <summary>Contains an empty HTML string.</summary>
		// Token: 0x04000248 RID: 584
		public static readonly MvcHtmlString Empty = MvcHtmlString.Create(string.Empty);

		// Token: 0x04000249 RID: 585
		private readonly string _value;
	}
}
