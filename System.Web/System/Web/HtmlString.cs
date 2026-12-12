using System;

namespace System.Web
{
	/// <summary>Represents an HTML-encoded string that should not be encoded again.</summary>
	// Token: 0x02000076 RID: 118
	public class HtmlString : IHtmlString
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HtmlString" /> class.</summary>
		/// <param name="value">
		///       An HTML-encoded string that should not be encoded again.</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x0000CB25 File Offset: 0x0000AD25
		public HtmlString(string value)
		{
			this._htmlString = value;
		}

		/// <summary>Returns an HTML-encoded string.</summary>
		/// <returns>An HTML-encoded string.</returns>
		// Token: 0x060006CF RID: 1743 RVA: 0x0000CB34 File Offset: 0x0000AD34
		public string ToHtmlString()
		{
			return this._htmlString;
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x060006D0 RID: 1744 RVA: 0x0000CB34 File Offset: 0x0000AD34
		public override string ToString()
		{
			return this._htmlString;
		}

		// Token: 0x04000232 RID: 562
		private string _htmlString;
	}
}
