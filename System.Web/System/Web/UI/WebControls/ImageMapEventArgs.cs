using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.ImageMap.Click" /> event of an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control.</summary>
	// Token: 0x02000445 RID: 1093
	public class ImageMapEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ImageMapEventArgs" /> class.</summary>
		/// <param name="value">The <see cref="T:System.String" /> object assigned to the <see cref="P:System.Web.UI.WebControls.HotSpot.PostBackValue" /> property of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object that was clicked. </param>
		// Token: 0x06003501 RID: 13569 RVA: 0x000AC2CD File Offset: 0x000AA4CD
		public ImageMapEventArgs(string value)
		{
			this._postBackValue = value;
		}

		/// <summary>Gets the <see cref="T:System.String" /> assigned to the <see cref="P:System.Web.UI.WebControls.HotSpot.PostBackValue" /> property of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object that was clicked.</summary>
		/// <returns>The <see cref="T:System.String" /> assigned to the <see cref="P:System.Web.UI.WebControls.HotSpot.PostBackValue" /> property of the <see cref="T:System.Web.UI.WebControls.HotSpot" /> object that was clicked.</returns>
		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x000AC2DC File Offset: 0x000AA4DC
		public string PostBackValue
		{
			get
			{
				return this._postBackValue;
			}
		}

		// Token: 0x040021B4 RID: 8628
		private string _postBackValue;
	}
}
