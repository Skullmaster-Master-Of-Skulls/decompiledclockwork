using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// <para>Specifies which transfer buttons should be shown in <see cref="T:Telerik.Web.UI.RadListBox" />. Members might be
	/// combined using bitwise operators allowing for custom configurations.</para>
	/// </summary>
	// Token: 0x02001921 RID: 6433
	[Flags]
	public enum ListBoxTransferButtons
	{
		/// <summary>
		/// Displays the transfer to button
		/// </summary>
		// Token: 0x04004704 RID: 18180
		TransferTo = 1,
		/// <summary>
		/// Displays the transfer from button
		/// </summary>
		// Token: 0x04004705 RID: 18181
		TransferFrom = 2,
		/// <summary>
		/// Displays the transfer all to button
		/// </summary>
		// Token: 0x04004706 RID: 18182
		TransferAllTo = 4,
		/// <summary>
		/// Displays the transfer all from button
		/// </summary>
		// Token: 0x04004707 RID: 18183
		TransferAllFrom = 8,
		/// <summary>
		/// Displays all buttons
		/// </summary>
		// Token: 0x04004708 RID: 18184
		All = 15,
		/// <summary>
		/// Displays the transfer to and transfer from buttons only
		/// </summary>
		// Token: 0x04004709 RID: 18185
		Common = 3
	}
}
