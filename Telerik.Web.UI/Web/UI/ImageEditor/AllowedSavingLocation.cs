using System;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies where the end user can save the edited image
	/// </summary>
	// Token: 0x02000E42 RID: 3650
	public enum AllowedSavingLocation
	{
		/// <summary>
		/// The user can save the image on the client and server machine.
		/// </summary>
		// Token: 0x040026C7 RID: 9927
		ClientAndServer,
		/// <summary>
		/// The user can save image on the client only.
		/// </summary>
		// Token: 0x040026C8 RID: 9928
		Client,
		/// <summary>
		/// The user can save image on the server only.
		/// </summary>
		// Token: 0x040026C9 RID: 9929
		Server
	}
}
