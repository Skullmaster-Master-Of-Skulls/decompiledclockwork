using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.ModeChanging" /> event.</summary>
	// Token: 0x02000409 RID: 1033
	public class FormViewModeEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewModeEventArgs" /> class.</summary>
		/// <param name="mode">One of the <see cref="T:System.Web.UI.WebControls.FormViewMode" /> enumeration values.</param>
		/// <param name="cancelingEdit">
		///       <see langword="true" /> to indicate the <see cref="E:System.Web.UI.WebControls.FormView.ModeChanging" /> event was raised as a result of the user canceling an edit operation; otherwise, <see langword="false" />.</param>
		// Token: 0x0600321E RID: 12830 RVA: 0x000A3543 File Offset: 0x000A1743
		public FormViewModeEventArgs(FormViewMode mode, bool cancelingEdit)
			: base(false)
		{
			this._mode = mode;
			this._cancelingEdit = cancelingEdit;
		}

		/// <summary>Gets a value indicating whether the <see cref="E:System.Web.UI.WebControls.FormView.ModeChanging" /> event was raised as a result of the user canceling an edit operation.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate the <see cref="E:System.Web.UI.WebControls.FormView.ModeChanging" /> event was raised as a result of the user canceling an edit operation; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x0600321F RID: 12831 RVA: 0x000A355A File Offset: 0x000A175A
		public bool CancelingEdit
		{
			get
			{
				return this._cancelingEdit;
			}
		}

		/// <summary>Gets or sets the mode to which the <see cref="T:System.Web.UI.WebControls.FormView" /> control is changing.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.FormViewMode" /> enumeration values.</returns>
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06003220 RID: 12832 RVA: 0x000A3562 File Offset: 0x000A1762
		// (set) Token: 0x06003221 RID: 12833 RVA: 0x000A356A File Offset: 0x000A176A
		public FormViewMode NewMode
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

		// Token: 0x04002100 RID: 8448
		private FormViewMode _mode;

		// Token: 0x04002101 RID: 8449
		private bool _cancelingEdit;
	}
}
