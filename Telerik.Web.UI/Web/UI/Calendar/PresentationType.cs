using System;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Describes how <strong>RadCalendar</strong> will handle its layout, and how will
	/// react to user interaction. Interactive - user is allowed to select dates, navigate,
	/// etc. Preview - does not allow user interaction, for presentation purposes only.
	/// </summary>
	// Token: 0x02000FF3 RID: 4083
	public enum PresentationType
	{
		/// <summary>
		/// Interactive - user is allowed to select dates, navigate, etc.
		/// </summary>
		/// <value>1</value>
		// Token: 0x04002CB2 RID: 11442
		Interactive = 1,
		/// <summary>
		/// Preview - does not allow user interaction, for presentation purposes only.
		/// </summary>
		/// <value>2</value>
		// Token: 0x04002CB3 RID: 11443
		Preview
	}
}
