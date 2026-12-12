using System;

namespace System.Web.UI
{
	/// <summary>Defines the properties that allow the designer to access information about a user control at design time.</summary>
	// Token: 0x020002BB RID: 699
	public interface IUserControlDesignerAccessor
	{
		/// <summary>When implemented, gets or sets text between the opening and closing tags of a user control.</summary>
		/// <returns>The text placed between the opening and closing tags of a user control.</returns>
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001FCB RID: 8139
		// (set) Token: 0x06001FCC RID: 8140
		string InnerText { get; set; }

		/// <summary>When implemented, gets or sets the full tag name of the user control.</summary>
		/// <returns>The full tag name of the user control.</returns>
		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001FCD RID: 8141
		// (set) Token: 0x06001FCE RID: 8142
		string TagName { get; set; }
	}
}
