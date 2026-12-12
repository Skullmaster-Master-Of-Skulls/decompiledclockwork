using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a view data dictionary.</summary>
	// Token: 0x020000D8 RID: 216
	public interface IViewDataContainer
	{
		/// <summary>Gets or sets the view data dictionary.</summary>
		/// <returns>The view data dictionary.</returns>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600058C RID: 1420
		// (set) Token: 0x0600058D RID: 1421
		ViewDataDictionary ViewData { get; set; }
	}
}
