using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.DisplayModeChanging" /> cancelable event.</summary>
	// Token: 0x02000593 RID: 1427
	public class WebPartDisplayModeCancelEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeCancelEventArgs" /> class. </summary>
		/// <param name="newDisplayMode">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> to apply to a Web Parts control. </param>
		// Token: 0x06004800 RID: 18432 RVA: 0x000EC94D File Offset: 0x000EAB4D
		public WebPartDisplayModeCancelEventArgs(WebPartDisplayMode newDisplayMode)
		{
			this._newDisplayMode = newDisplayMode;
		}

		/// <summary>Gets or sets the display mode to apply to a Web Parts control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> to apply to a Web Parts control.</returns>
		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x000EC95C File Offset: 0x000EAB5C
		// (set) Token: 0x06004802 RID: 18434 RVA: 0x000EC964 File Offset: 0x000EAB64
		public WebPartDisplayMode NewDisplayMode
		{
			get
			{
				return this._newDisplayMode;
			}
			set
			{
				this._newDisplayMode = value;
			}
		}

		// Token: 0x0400271A RID: 10010
		private WebPartDisplayMode _newDisplayMode;
	}
}
