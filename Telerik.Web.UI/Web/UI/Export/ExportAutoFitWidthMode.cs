using System;

namespace Telerik.Web.UI.Export
{
	/// <summary>
	/// Enumeration determining the autofit of Excel exported columns. Values are based on the Auto-fit methods of Telerik Document Processing Library <a href="https://docs.telerik.com/devtools/document-processing/libraries/radspreadprocessing/working-with-rows-and-columns/resizing#auto-fit-columns-width">https://docs.telerik.com/devtools/document-processing/libraries/radspreadprocessing/working-with-rows-and-columns/resizing#auto-fit-columns-width</a>
	/// </summary>
	// Token: 0x02000044 RID: 68
	public enum ExportAutoFitWidthMode
	{
		// Token: 0x0400004B RID: 75
		Disabled,
		// Token: 0x0400004C RID: 76
		AutoFitExpandOnly,
		// Token: 0x0400004D RID: 77
		AutoFitAll,
		// Token: 0x0400004E RID: 78
		ExpandToFitNumberValuesWidth
	}
}
