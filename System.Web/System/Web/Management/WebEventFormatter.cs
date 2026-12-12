using System;
using System.Text;

namespace System.Web.Management
{
	/// <summary>Formats ASP.NET health monitoring event information.</summary>
	// Token: 0x0200018B RID: 395
	public class WebEventFormatter
	{
		// Token: 0x06001552 RID: 5458 RVA: 0x00041D48 File Offset: 0x0003FF48
		private void AddTab()
		{
			for (int i = this._level; i > 0; i--)
			{
				this._sb.Append(' ', this._tabSize);
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00041D7A File Offset: 0x0003FF7A
		internal WebEventFormatter()
		{
			this._level = 0;
			this._sb = new StringBuilder();
			this._tabSize = 4;
		}

		/// <summary>Appends the specified string and a carriage return to the event information.</summary>
		/// <param name="s">The string to add to the event information.</param>
		// Token: 0x06001554 RID: 5460 RVA: 0x00041D9B File Offset: 0x0003FF9B
		public void AppendLine(string s)
		{
			this.AddTab();
			this._sb.Append(s);
			this._sb.Append('\n');
		}

		/// <summary>Returns the event information in string format.</summary>
		/// <returns>The event information.</returns>
		// Token: 0x06001555 RID: 5461 RVA: 0x00041DBE File Offset: 0x0003FFBE
		public new string ToString()
		{
			return this._sb.ToString();
		}

		/// <summary>Gets or sets the indentation level.</summary>
		/// <returns>The number of tabs used for the indentation level. </returns>
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x00041DCB File Offset: 0x0003FFCB
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x00041DD3 File Offset: 0x0003FFD3
		public int IndentationLevel
		{
			get
			{
				return this._level;
			}
			set
			{
				this._level = Math.Max(value, 0);
			}
		}

		/// <summary>Gets or sets the tab size.</summary>
		/// <returns>The number of spaces in a tab.</returns>
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00041DE2 File Offset: 0x0003FFE2
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x00041DEA File Offset: 0x0003FFEA
		public int TabSize
		{
			get
			{
				return this._tabSize;
			}
			set
			{
				this._tabSize = Math.Max(value, 0);
			}
		}

		// Token: 0x0400163A RID: 5690
		private int _level;

		// Token: 0x0400163B RID: 5691
		private StringBuilder _sb;

		// Token: 0x0400163C RID: 5692
		private int _tabSize;
	}
}
