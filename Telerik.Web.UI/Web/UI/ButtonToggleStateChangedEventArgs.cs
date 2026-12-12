using System;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the ToggleStateChanged event.
	/// </summary>
	// Token: 0x02000A29 RID: 2601
	public class ButtonToggleStateChangedEventArgs : CommandEventArgs
	{
		/// <summary>
		/// Initializes a new instance of the ButtonToggleStateChangedEventArgs class with the specified arguments.
		/// </summary>
		/// <param name="commandName">The name of the command.</param>
		/// <param name="commandArgument">The object containing the arguments for the command.</param>
		/// <param name="selectedToggleStateIndex">The current ToggleState index of the RadButton control.</param>
		/// <param name="selectedToggleState">The currently selected ToggleState of the RadButton control.</param>
		// Token: 0x0600629E RID: 25246 RVA: 0x00173811 File Offset: 0x00171A11
		public ButtonToggleStateChangedEventArgs(string commandName, object commandArgument, int selectedToggleStateIndex, RadButtonToggleState selectedToggleState)
			: base(commandName, commandArgument)
		{
			this._selectedToggleStateIndex = selectedToggleStateIndex;
			this._selectedToggleState = selectedToggleState;
		}

		/// <summary>
		/// Initializes a new instance of the ButtonToggleStateChangedEventArgs class with another ButtonToggleStateChangedEventArgs object.
		/// </summary>
		/// <param name="e">A ButtonToggleStateChangedEventArgs that contains the event data. </param>
		// Token: 0x0600629F RID: 25247 RVA: 0x0017382A File Offset: 0x00171A2A
		public ButtonToggleStateChangedEventArgs(ButtonToggleStateChangedEventArgs e)
			: this(e.CommandName, e.CommandArgument, e.SelectedToggleStateIndex, e.SelectedToggleState)
		{
		}

		/// <summary>
		/// Gets or sets the currently selected index of the RadButton control firing the event.
		/// </summary>
		// Token: 0x17002057 RID: 8279
		// (get) Token: 0x060062A0 RID: 25248 RVA: 0x0017384A File Offset: 0x00171A4A
		// (set) Token: 0x060062A1 RID: 25249 RVA: 0x00173852 File Offset: 0x00171A52
		public int SelectedToggleStateIndex
		{
			get
			{
				return this._selectedToggleStateIndex;
			}
			set
			{
				this._selectedToggleStateIndex = value;
			}
		}

		/// <summary>
		/// Gets or sets the currently selected RadButtonToggleState of the RadButton control firing the event.
		/// </summary>
		// Token: 0x17002058 RID: 8280
		// (get) Token: 0x060062A2 RID: 25250 RVA: 0x0017385B File Offset: 0x00171A5B
		// (set) Token: 0x060062A3 RID: 25251 RVA: 0x00173863 File Offset: 0x00171A63
		public RadButtonToggleState SelectedToggleState
		{
			get
			{
				return this._selectedToggleState;
			}
			set
			{
				this._selectedToggleState = value;
			}
		}

		// Token: 0x0400180E RID: 6158
		private int _selectedToggleStateIndex;

		// Token: 0x0400180F RID: 6159
		private RadButtonToggleState _selectedToggleState;
	}
}
