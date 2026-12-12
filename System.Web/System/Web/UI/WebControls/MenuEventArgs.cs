using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Menu.MenuItemClick" /> and <see cref="E:System.Web.UI.WebControls.Menu.MenuItemDataBound" /> events of a <see cref="T:System.Web.UI.WebControls.Menu" /> control. This class cannot be inherited. </summary>
	// Token: 0x0200046B RID: 1131
	public sealed class MenuEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuEventArgs" /> class using the specified menu item, command source, and event arguments.</summary>
		/// <param name="item">For the <see cref="E:System.Web.UI.WebControls.Menu.MenuItemClick" /> event, this parameter represents the menu item clicked by the user. For the <see cref="E:System.Web.UI.WebControls.Menu.MenuItemDataBound" /> event, this parameter represents the menu item being bound to data.</param>
		/// <param name="commandSource">The <see cref="T:System.Object" /> that raised the event.</param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains the command name and command argument values for the menu item.</param>
		// Token: 0x0600377F RID: 14207 RVA: 0x000B4599 File Offset: 0x000B2799
		public MenuEventArgs(MenuItem item, object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this._item = item;
			this._commandSource = commandSource;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MenuEventArgs" /> class using the specified menu item.</summary>
		/// <param name="item">For the <see cref="E:System.Web.UI.WebControls.Menu.MenuItemClick" /> event, this parameter represents the menu item clicked by the user. For the <see cref="E:System.Web.UI.WebControls.Menu.MenuItemDataBound" /> event, this parameter represents the menu item being bound to data.</param>
		// Token: 0x06003780 RID: 14208 RVA: 0x000B45B0 File Offset: 0x000B27B0
		public MenuEventArgs(MenuItem item)
			: this(item, null, new CommandEventArgs(string.Empty, null))
		{
		}

		/// <summary>Gets the <see cref="T:System.Object" /> that raised the event.</summary>
		/// <returns>The <see cref="T:System.Object" /> that raised the event.</returns>
		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06003781 RID: 14209 RVA: 0x000B45C5 File Offset: 0x000B27C5
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		/// <summary>Gets the menu item associated with the event raised.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.MenuItem" /> that represents the menu item associated with the event raised.</returns>
		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06003782 RID: 14210 RVA: 0x000B45CD File Offset: 0x000B27CD
		public MenuItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x04002259 RID: 8793
		private MenuItem _item;

		// Token: 0x0400225A RID: 8794
		private object _commandSource;
	}
}
