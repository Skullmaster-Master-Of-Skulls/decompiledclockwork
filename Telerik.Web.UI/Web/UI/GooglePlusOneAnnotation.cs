using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls the annotation type for the Google PlusOne Standard button. Depends on the size of the button.
	/// </summary>
	// Token: 0x02000F0A RID: 3850
	public enum GooglePlusOneAnnotation
	{
		/// <summary>
		/// Displays number and profile pictures of the users.
		/// </summary>
		/// <value>Numeric value is 0</value>
		// Token: 0x04002A23 RID: 10787
		Inline,
		/// <summary>
		/// Displays the number of users to the right or above the button (depending on its size)
		/// </summary>
		/// <value>Numeric value is 0</value>
		// Token: 0x04002A24 RID: 10788
		Bubble,
		/// <summary>
		/// Not additional annotations are rendered.
		/// </summary>
		/// <value>Numeric value is 0</value>
		// Token: 0x04002A25 RID: 10789
		None = 3
	}
}
