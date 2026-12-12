using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines the delimter when <see cref="T:Telerik.Web.UI.RadGrid" /> exports to CSV.
	/// </summary>
	// Token: 0x020010FD RID: 4349
	public enum GridCsvDelimiter
	{
		// Token: 0x04002EB8 RID: 11960
		[Description("Environment.NewLine")]
		NewLine,
		// Token: 0x04002EB9 RID: 11961
		[Description("Semicolon {;}")]
		Semicolon,
		// Token: 0x04002EBA RID: 11962
		[Description("Colon {:}")]
		Colon,
		// Token: 0x04002EBB RID: 11963
		[Description("Comma {,}")]
		Comma,
		// Token: 0x04002EBC RID: 11964
		[Description("Tab {t}")]
		Tab,
		// Token: 0x04002EBD RID: 11965
		[Description("Vertical Bar {|}")]
		VerticalBar
	}
}
