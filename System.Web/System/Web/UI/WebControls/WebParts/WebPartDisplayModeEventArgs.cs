using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.DisplayModeChanged" /> event. </summary>
	// Token: 0x02000596 RID: 1430
	public class WebPartDisplayModeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayModeEventArgs" /> class. </summary>
		/// <param name="oldDisplayMode">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> applied to the Web Parts control before the display mode is changed.  </param>
		// Token: 0x06004818 RID: 18456 RVA: 0x000ECB87 File Offset: 0x000EAD87
		public WebPartDisplayModeEventArgs(WebPartDisplayMode oldDisplayMode)
		{
			this._oldDisplayMode = oldDisplayMode;
		}

		/// <summary>Gets or sets the former display mode for a Web Part control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDisplayMode" /> applied to a Web Parts control before the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.DisplayModeChanged" /> event.</returns>
		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x06004819 RID: 18457 RVA: 0x000ECB96 File Offset: 0x000EAD96
		// (set) Token: 0x0600481A RID: 18458 RVA: 0x000ECB9E File Offset: 0x000EAD9E
		public WebPartDisplayMode OldDisplayMode
		{
			get
			{
				return this._oldDisplayMode;
			}
			set
			{
				this._oldDisplayMode = value;
			}
		}

		// Token: 0x0400271D RID: 10013
		private WebPartDisplayMode _oldDisplayMode;
	}
}
