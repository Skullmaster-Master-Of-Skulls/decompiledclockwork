using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface defining a spam protector
	/// </summary>
	// Token: 0x020016BF RID: 5823
	internal interface ISpamProtector
	{
		/// <summary>
		/// Gets an indicator whether the user is validated or not
		/// </summary>
		// Token: 0x170044E3 RID: 17635
		// (get) Token: 0x0600E0BE RID: 57534
		bool IsValid { get; }

		/// <summary>
		/// Add the child controls for this spam protector to the main container with controls
		/// </summary>
		/// <param name="container">The main container with controls</param>
		// Token: 0x0600E0BF RID: 57535
		void AddChildControls(Control container);

		/// <summary>
		/// Load the post back data for the spam protector
		/// </summary>
		/// <param name="container">The main container with controls</param>
		// Token: 0x0600E0C0 RID: 57536
		void LoadPostBackData(Control container);

		/// <summary>
		/// Validate the post back data
		/// </summary>
		// Token: 0x0600E0C1 RID: 57537
		void ValidatePostBackData();

		/// <summary>
		/// Customize ASP.NET PreRender event
		/// </summary>
		// Token: 0x0600E0C2 RID: 57538
		void PreRenderHandler();

		/// <summary>
		/// Is the spam protector visible in the captcha control or not.
		/// </summary>
		// Token: 0x170044E4 RID: 17636
		// (get) Token: 0x0600E0C3 RID: 57539
		// (set) Token: 0x0600E0C4 RID: 57540
		bool Visible { get; set; }
	}
}
