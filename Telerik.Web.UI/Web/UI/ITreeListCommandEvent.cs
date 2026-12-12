using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An interface representing all command events in <see cref="T:Telerik.Web.UI.RadTreeList" />.
	/// </summary>
	// Token: 0x0200120A RID: 4618
	public interface ITreeListCommandEvent
	{
		/// <summary>Gets or sets a value, defining whether the command should be canceled.</summary>
		// Token: 0x17003DA4 RID: 15780
		// (get) Token: 0x0600BF04 RID: 48900
		// (set) Token: 0x0600BF05 RID: 48901
		bool Canceled { get; set; }

		/// <summary>Override to fire the corresponding command.</summary>
		// Token: 0x0600BF06 RID: 48902
		void ExecuteCommand(object source);
	}
}
