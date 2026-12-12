using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartAdding" /> event. </summary>
	// Token: 0x02000578 RID: 1400
	public class WebPartAddingEventArgs : WebPartCancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartAddingEventArgs" /> class. </summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> (or server or user control) to be added to a Web page or opened on a page.</param>
		/// <param name="zone">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" />  that <paramref name="webPart" /> is being added to.</param>
		/// <param name="zoneIndex">An integer that represents the ordinal position that <paramref name="webPart" /> occupies in <paramref name="zone" />, relative to other controls in <paramref name="zone" />.</param>
		// Token: 0x0600472B RID: 18219 RVA: 0x000EA422 File Offset: 0x000E8622
		public WebPartAddingEventArgs(WebPart webPart, WebPartZoneBase zone, int zoneIndex)
			: base(webPart)
		{
			this._zone = zone;
			this._zoneIndex = zoneIndex;
		}

		/// <summary>Gets or sets the Web Parts zone that the Web Parts control is being added to.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> that the Web Parts control is being added to.</returns>
		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x0600472C RID: 18220 RVA: 0x000EA439 File Offset: 0x000E8639
		// (set) Token: 0x0600472D RID: 18221 RVA: 0x000EA441 File Offset: 0x000E8641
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

		/// <summary>Gets or sets the index position of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control within its zone.</summary>
		/// <returns>The numerical order of a control within its zone. The first control in a zone has an index value of zero.</returns>
		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x0600472E RID: 18222 RVA: 0x000EA44A File Offset: 0x000E864A
		// (set) Token: 0x0600472F RID: 18223 RVA: 0x000EA452 File Offset: 0x000E8652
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

		// Token: 0x040026DF RID: 9951
		private WebPartZoneBase _zone;

		// Token: 0x040026E0 RID: 9952
		private int _zoneIndex;
	}
}
