using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The interface implemened from all <see cref="T:Telerik.Web.UI.RadDataForm" /> events.
	/// </summary>
	// Token: 0x020001D9 RID: 473
	public interface IRadDataFormCommandEvent
	{
		/// <summary>Gets or sets a value, defining whether the command should be canceled.</summary>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060010EE RID: 4334
		// (set) Token: 0x060010EF RID: 4335
		bool Canceled { get; set; }

		/// <summary>
		/// Override to fire the corresponding command.
		/// </summary>
		/// <param name="source">The source control which fires the command.</param>
		// Token: 0x060010F0 RID: 4336
		void ExecuteCommand(object source);
	}
}
