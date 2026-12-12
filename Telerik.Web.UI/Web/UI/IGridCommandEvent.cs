using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface that provides the basic functionality needed for a class to be used to
	/// send information to Command event handler.
	/// </summary>
	// Token: 0x020004B2 RID: 1202
	public interface IGridCommandEvent
	{
		/// <summary>Gets or sets a value, defining whether the command should be canceled.</summary>
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06002ACE RID: 10958
		// (set) Token: 0x06002ACF RID: 10959
		bool Canceled { get; set; }

		/// <summary>Override to fire the corresponding command.</summary>
		// Token: 0x06002AD0 RID: 10960
		void ExecuteCommand(object source);
	}
}
