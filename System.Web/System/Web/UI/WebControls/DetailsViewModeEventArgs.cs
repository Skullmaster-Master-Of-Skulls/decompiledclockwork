using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event.</summary>
	// Token: 0x020003E1 RID: 993
	public class DetailsViewModeEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewModeEventArgs" /> class.</summary>
		/// <param name="mode">One of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> enumeration values.</param>
		/// <param name="cancelingEdit">
		///       <see langword="true" /> to indicate the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event was raised as a result of the user canceling an edit operation; otherwise, <see langword="false" />.</param>
		// Token: 0x06003044 RID: 12356 RVA: 0x0009E23F File Offset: 0x0009C43F
		public DetailsViewModeEventArgs(DetailsViewMode mode, bool cancelingEdit)
			: base(false)
		{
			this._mode = mode;
			this._cancelingEdit = cancelingEdit;
		}

		/// <summary>Gets a value indicating whether the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event was raised as a result of the user canceling an edit operation.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event was raised as a result of the user canceling an edit operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x0009E256 File Offset: 0x0009C456
		public bool CancelingEdit
		{
			get
			{
				return this._cancelingEdit;
			}
		}

		/// <summary>Gets or sets the mode to which the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is changing.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> enumeration values.</returns>
		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x0009E25E File Offset: 0x0009C45E
		// (set) Token: 0x06003047 RID: 12359 RVA: 0x0009E266 File Offset: 0x0009C466
		public DetailsViewMode NewMode
		{
			get
			{
				return this._mode;
			}
			set
			{
				this._mode = value;
			}
		}

		// Token: 0x0400207E RID: 8318
		private DetailsViewMode _mode;

		// Token: 0x0400207F RID: 8319
		private bool _cancelingEdit;
	}
}
