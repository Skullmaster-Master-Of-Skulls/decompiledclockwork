using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Specifies the different way of presenting the document at the client browser.
	/// </summary>
	// Token: 0x02000DFD RID: 3581
	public enum HttpReadType
	{
		/// <summary>
		/// Send the generated document to the client browser and will open document inside browser or using application associated with .pdf extension externally.
		/// </summary>
		// Token: 0x040054A3 RID: 21667
		Open,
		/// <summary>
		/// Send the generated document to the client browser and presents an option to save the document to disk or open inside the browser.
		/// </summary>
		// Token: 0x040054A4 RID: 21668
		Save
	}
}
