using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartMoving" /> event. </summary>
	// Token: 0x020005A8 RID: 1448
	public class WebPartMovingEventArgs : WebPartCancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartMovingEventArgs" /> class. </summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control being moved.</param>
		/// <param name="zone">The target <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> to which <paramref name="webPart" /> is being moved.</param>
		/// <param name="zoneIndex">An integer that indicates the index of <paramref name="webPart" /> relative to other controls within <paramref name="zone" />.</param>
		// Token: 0x06004952 RID: 18770 RVA: 0x000F3C12 File Offset: 0x000F1E12
		public WebPartMovingEventArgs(WebPart webPart, WebPartZoneBase zone, int zoneIndex)
			: base(webPart)
		{
			this._zone = zone;
			this._zoneIndex = zoneIndex;
		}

		/// <summary>Gets or sets the Web Parts zone to which the Web Parts control is being moved.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> to which the Web Parts control is being moved.</returns>
		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x06004953 RID: 18771 RVA: 0x000F3C29 File Offset: 0x000F1E29
		// (set) Token: 0x06004954 RID: 18772 RVA: 0x000F3C31 File Offset: 0x000F1E31
		public WebPartZoneBase Zone
		{
			get
			{
				return this._zone;
			}
			set
			{
				this._zone = value;
			}
		}

		/// <summary>Gets or sets the index position of a Web Parts control within its zone.</summary>
		/// <returns>The numerical order of a control within its zone. The first control in a zone has an index value of zero.</returns>
		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x06004955 RID: 18773 RVA: 0x000F3C3A File Offset: 0x000F1E3A
		// (set) Token: 0x06004956 RID: 18774 RVA: 0x000F3C42 File Offset: 0x000F1E42
		public int ZoneIndex
		{
			get
			{
				return this._zoneIndex;
			}
			set
			{
				this._zoneIndex = value;
			}
		}

		// Token: 0x04002798 RID: 10136
		private WebPartZoneBase _zone;

		// Token: 0x04002799 RID: 10137
		private int _zoneIndex;
	}
}
