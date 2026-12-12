using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ItemCommand" /> event.</summary>
	// Token: 0x020003FE RID: 1022
	public class FormViewCommandEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewCommandEventArgs" /> class.</summary>
		/// <param name="commandSource">The source of the command.</param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains event data.</param>
		// Token: 0x060031ED RID: 12781 RVA: 0x000A3399 File Offset: 0x000A1599
		public FormViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		/// <summary>Gets the control that raised the event.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the control that raised the event.</returns>
		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000A33A9 File Offset: 0x000A15A9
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
		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x000A33B1 File Offset: 0x000A15B1
		// (set) Token: 0x060031F0 RID: 12784 RVA: 0x000A33B9 File Offset: 0x000A15B9
		public bool Handled { get; set; }

		// Token: 0x040020EB RID: 8427
		private object _commandSource;
	}
}
