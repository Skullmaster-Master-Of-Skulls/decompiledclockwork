using System;
using System.Web.UI;

namespace Telerik.Web.UI.PersistenceFramework
{
	/// <summary>
	/// State Persister Interface that should be implemented by each control's StatePerister class. ReadSettings / ApplySettings methods can be generated using T4 Template.
	/// </summary>
	// Token: 0x02000193 RID: 403
	public interface IStatePersister
	{
		/// <summary>
		/// Saves the state of the corresponding control using the assigned StateSerializer and StateStorageProvider
		/// </summary>
		/// <remarks>This method should raise StateSaving event</remarks>
		/// <param name="c">RadControl instance which state should be saved</param>
		/// <param name="key">The identifier under which the state will be saved.</param>
		// Token: 0x06000DB7 RID: 3511
		void SaveState(Control c, string key);

		/// <summary>
		/// Loads the state to the corresponding control using the assigned StateSerializer and StateStorageProvider
		/// </summary>
		/// <remarks>
		/// 	<para>This method should be usable only when StateSerializer and StateStorageProvider are assigned to the StatePersister.</para>
		/// 	<para>This method should raise StateLoading event</para>
		/// </remarks>
		/// <param name="c">Control that should receive the provided state</param>
		/// <param name="key">The identifier under which the state is saved.</param>
		// Token: 0x06000DB8 RID: 3512
		void LoadState(Control c, string key);

		/// <summary>
		/// Loads the state to the provided control
		/// </summary>
		/// <remarks>This method should raise StateLoading event</remarks>
		/// <param name="c">Control that should receive the provided state</param>
		/// <param name="state"><see cref="T:Telerik.Web.UI.RadControlState" /> instance that will be applied to the provided control</param>
		// Token: 0x06000DB9 RID: 3513
		void LoadState(Control c, RadControlState state);

		/// <summary>
		/// Reads the control's settings. This method will be generated using T4 Template.
		/// </summary>
		/// <param name="c">RadControl instance which state should be saved</param>
		// Token: 0x06000DBA RID: 3514
		void ReadSettings(Control c);

		/// <summary>
		/// Applies the control's settings. This method will be generated using T4 Template.
		/// </summary>
		/// <param name="c">Control that should receive the provided state</param>
		// Token: 0x06000DBB RID: 3515
		void ApplySettings(Control c);
	}
}
