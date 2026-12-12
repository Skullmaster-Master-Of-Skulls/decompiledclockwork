using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemCommand" /> event.</summary>
	// Token: 0x020003D6 RID: 982
	public class DetailsViewCommandEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewCommandEventArgs" /> class.</summary>
		/// <param name="commandSource">The source of the command.</param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains event data.</param>
		// Token: 0x06003013 RID: 12307 RVA: 0x0009E095 File Offset: 0x0009C295
		public DetailsViewCommandEventArgs(object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this._commandSource = commandSource;
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>An instance of the <see cref="T:System.Object" /> class that represents the source of the command.</returns>
		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x0009E0A5 File Offset: 0x0009C2A5
		public object CommandSource
		{
			get
			{
				return this._commandSource;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control has handled the event.</summary>
		/// <returns>
		///     <see langword="true" /> if data-bound event code was skipped or has finished running; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x0009E0AD File Offset: 0x0009C2AD
		// (set) Token: 0x06003016 RID: 12310 RVA: 0x0009E0B5 File Offset: 0x0009C2B5
		public bool Handled { get; set; }

		// Token: 0x04002069 RID: 8297
		private object _commandSource;
	}
}
