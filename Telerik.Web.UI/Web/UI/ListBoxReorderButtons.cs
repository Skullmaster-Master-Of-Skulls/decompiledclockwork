using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// <para>Specifies which reorder buttons should be shown in <see cref="T:Telerik.Web.UI.RadListBox" />. Members might be
	/// combined using bitwise operators allowing for custom configurations.</para>
	/// </summary>
	/// <remarks>
	///
	/// </remarks>
	// Token: 0x0200191C RID: 6428
	[Flags]
	public enum ListBoxReorderButtons
	{
		/// <summary>
		/// Displays the move up button
		/// </summary>
		// Token: 0x040046E8 RID: 18152
		MoveUp = 1,
		/// <summary>
		/// Displays the move down button
		/// </summary>
		// Token: 0x040046E9 RID: 18153
		MoveDown = 2,
		/// <summary>
		/// Displays the move to top button
		/// </summary>
		// Token: 0x040046EA RID: 18154
		MoveToTop = 4,
		/// <summary>
		/// Displays the move to down button
		/// </summary>
		// Token: 0x040046EB RID: 18155
		MoveToBottom = 8,
		/// <summary>
		/// Displays all buttons
		/// </summary>
		// Token: 0x040046EC RID: 18156
		All = 15,
		/// <summary>
		/// Displays the move up and the move down buttons only
		/// </summary>
		// Token: 0x040046ED RID: 18157
		Common = 3
	}
}
