using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The interface implemened from all <see cref="T:Telerik.Web.UI.RadListView" /> events.
	/// </summary>
	// Token: 0x02001942 RID: 6466
	public interface IRadListViewCommandEvent
	{
		/// <summary>Gets or sets a value, defining whether the command should be canceled.</summary>
		// Token: 0x17004BA7 RID: 19367
		// (get) Token: 0x0600FA65 RID: 64101
		// (set) Token: 0x0600FA66 RID: 64102
		bool Canceled { get; set; }

		/// <summary>
		/// Override to fire the corresponding command.
		/// </summary>
		/// <param name="source">The source control which fires the command.</param>
		// Token: 0x0600FA67 RID: 64103
		void ExecuteCommand(object source);
	}
}
