using System;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides a data-binding handler for a calendar.</summary>
	// Token: 0x02000093 RID: 147
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class CalendarDataBindingHandler : DataBindingHandler
	{
		/// <summary>Sets the calendar's date to the current day if the <see cref="P:System.Web.UI.WebControls.Calendar.SelectedDate" /> property is data-bound.</summary>
		/// <param name="designerHost">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> for the document that contains the control.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to which data binding will be added.</param>
		// Token: 0x0600046B RID: 1131 RVA: 0x0001404C File Offset: 0x0001224C
		public override void DataBindControl(IDesignerHost designerHost, Control control)
		{
			Calendar calendar = (Calendar)control;
			DataBinding dataBinding = ((IDataBindingsAccessor)calendar).DataBindings["SelectedDate"];
			if (dataBinding != null)
			{
				calendar.SelectedDate = DateTime.Today;
			}
		}
	}
}
