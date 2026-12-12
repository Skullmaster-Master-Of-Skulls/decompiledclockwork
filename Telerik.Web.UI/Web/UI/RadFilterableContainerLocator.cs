using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents a helper used to get a reference to the current filterable container.
	/// </summary>
	// Token: 0x020018C1 RID: 6337
	public class RadFilterableContainerLocator
	{
		/// <summary>
		/// Search for IRadFilterableContainer control.
		/// </summary>
		/// <param name="control">instance of control from which search will start</param>
		/// <param name="controlId">id of the IRadFilterableContainer container control</param>
		/// <param name="controlsToEscape">List of controls ID's not to be included in search result</param>
		/// <returns>IRadFilterableContainer istance if found, otherwise null</returns>
		// Token: 0x0600F565 RID: 62821 RVA: 0x0037BD20 File Offset: 0x00379F20
		public virtual IRadFilterableContainer RetrieveFilterableContainer(Control control, string controlId, List<string> controlsToEscape)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control", "Invalid first function argument.");
			}
			IRadFilterableContainer radFilterableContainer;
			if (!string.IsNullOrEmpty(controlId))
			{
				radFilterableContainer = ChildControlHelper.FindControlRecursive(control, controlId, controlsToEscape) as IRadFilterableContainer;
			}
			else
			{
				radFilterableContainer = null;
			}
			return radFilterableContainer;
		}

		/// <summary>
		/// Search for IDataSource control.
		/// </summary>
		/// <param name="control">instance of control from which search will start</param>
		/// <param name="controlId">id of the IDataSource control</param>
		/// <param name="controlsToEscape">List of controls ID's not to be included in search result</param>
		/// <returns>IDataSource istance if found, otherwise null</returns>
		// Token: 0x0600F566 RID: 62822 RVA: 0x0037BD5C File Offset: 0x00379F5C
		public virtual IDataSource RetrieveDataSourceControl(Control control, string controlId, List<string> controlsToEscape)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control", "Invalid first function argument.");
			}
			IDataSource dataSource;
			if (!string.IsNullOrEmpty(controlId))
			{
				dataSource = ChildControlHelper.FindControlRecursive(control, controlId, controlsToEscape) as IDataSource;
			}
			else
			{
				dataSource = null;
			}
			return dataSource;
		}
	}
}
