using System;

namespace Telerik.Web.UI.ExportInfrastructure
{
	/// <summary>
	/// This enumeration lists all possible width/height units
	/// </summary>
	// Token: 0x02000A57 RID: 2647
	public enum ExportUnitType
	{
		/// <summary>
		/// The default fixed unit for the given output format. Twip for Docx, ExcelColumnWidth for Excel, etc.
		/// </summary>
		// Token: 0x040018EF RID: 6383
		FormatDefault,
		// Token: 0x040018F0 RID: 6384
		Point,
		// Token: 0x040018F1 RID: 6385
		Pixel
	}
}
