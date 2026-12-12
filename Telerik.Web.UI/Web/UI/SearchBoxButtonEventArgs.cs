using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadSearchBox.ButtonCommand" /> event of the <see cref="T:Telerik.Web.UI.RadSearchBox" /> control.
	/// </summary>
	// Token: 0x02000EE2 RID: 3810
	public class SearchBoxButtonEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.SearchBoxButtonEventArgs" /> class.
		/// </summary>
		/// <param name="commandName">The commandName of the referenced button.</param>
		/// <param name="commandArgument">The commandArgument of the referenced button.</param>
		// Token: 0x060090AF RID: 37039 RVA: 0x00209B69 File Offset: 0x00207D69
		public SearchBoxButtonEventArgs(string commandName, string commandArgument)
		{
			this.CommandName = commandName;
			this.CommandArgument = commandArgument;
		}

		/// <summary>
		/// Gets or sets the commandName of the button in the <see cref="T:Telerik.Web.UI.RadSearchBox" /> control when the event is raised.
		/// </summary>
		/// <value>The commandName of the referenced button in the <see cref="T:Telerik.Web.UI.RadSearchBox" /> control when the event is raised.</value>
		// Token: 0x17002DD0 RID: 11728
		// (get) Token: 0x060090B0 RID: 37040 RVA: 0x00209B7F File Offset: 0x00207D7F
		// (set) Token: 0x060090B1 RID: 37041 RVA: 0x00209B87 File Offset: 0x00207D87
		public string CommandName { get; set; }

		/// <summary>
		/// Gets or sets the commandArgument of the referenced button in the <see cref="T:Telerik.Web.UI.RadSearchBox" /> control when the event is raised.
		/// </summary>
		/// <value>The commandArgument of the referenced button in the <see cref="T:Telerik.Web.UI.RadSearchBox" /> control when the event is raised.</value>
		// Token: 0x17002DD1 RID: 11729
		// (get) Token: 0x060090B2 RID: 37042 RVA: 0x00209B90 File Offset: 0x00207D90
		// (set) Token: 0x060090B3 RID: 37043 RVA: 0x00209B98 File Offset: 0x00207D98
		public string CommandArgument { get; set; }
	}
}
