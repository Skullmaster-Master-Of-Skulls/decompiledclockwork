using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowCommand" /> event.</summary>
	// Token: 0x02000417 RID: 1047
	public class GridViewCommandEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewCommandEventArgs" /> class using the specified row, source of the command, and event arguments.</summary>
		/// <param name="row">A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the row containing the button.</param>
		/// <param name="commandSource">The source of the command.</param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> object that contains event data.</param>
		// Token: 0x06003361 RID: 13153 RVA: 0x000A8B72 File Offset: 0x000A6D72
		public GridViewCommandEventArgs(GridViewRow row, object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this._row = row;
			this._commandSource = commandSource;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewCommandEventArgs" /> class using the specified source of the command and event arguments.</summary>
		/// <param name="commandSource">The source of the command.</param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> object that contains event data.</param>
		// Token: 0x06003362 RID: 13154 RVA: 0x000A8B89 File Offset: 0x000A6D89
		public GridViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>A instance of the <see cref="T:System.Object" /> class that represents the source of the command.</returns>
		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06003363 RID: 13155 RVA: 0x000A8B99 File Offset: 0x000A6D99
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control has handled the event.</summary>
		/// <returns>
		///     <see langword="true" /> if data-bound event code was skipped or has finished; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003364 RID: 13156 RVA: 0x000A8BA1 File Offset: 0x000A6DA1
		// (set) Token: 0x06003365 RID: 13157 RVA: 0x000A8BA9 File Offset: 0x000A6DA9
		public bool Handled { get; set; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06003366 RID: 13158 RVA: 0x000A8BB2 File Offset: 0x000A6DB2
		internal GridViewRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x0400215C RID: 8540
		private GridViewRow _row;

		// Token: 0x0400215D RID: 8541
		private object _commandSource;
	}
}
