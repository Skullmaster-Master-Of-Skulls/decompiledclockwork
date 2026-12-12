using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines common user interface (UI) properties used by ASP.NET <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. </summary>
	// Token: 0x02000546 RID: 1350
	public interface IWebPart
	{
		/// <summary>Gets or sets the URL to an image that represents a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a catalog of controls.</summary>
		/// <returns>A string that represents the URL to an image used to represent the control in a catalog. The default value is an empty string ("").</returns>
		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060044C9 RID: 17609
		// (set) Token: 0x060044CA RID: 17610
		string CatalogIconImageUrl { get; set; }

		/// <summary>Gets or sets a brief phrase that summarizes what a control does, for use in ToolTips and catalogs of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		/// <returns>A string that briefly summarizes the control's functionality. The default value is an empty string ("").</returns>
		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060044CB RID: 17611
		// (set) Token: 0x060044CC RID: 17612
		string Description { get; set; }

		/// <summary>Gets a string that is concatenated with the <see cref="P:System.Web.UI.WebControls.WebParts.IWebPart.Title" /> property value to form a complete title for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that serves as a subtitle for the control. The default value is an empty string ("").</returns>
		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060044CD RID: 17613
		string Subtitle { get; }

		/// <summary>Gets or sets the title of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that contains the title of the control. The default value is an empty string ("").</returns>
		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060044CE RID: 17614
		// (set) Token: 0x060044CF RID: 17615
		string Title { get; set; }

		/// <summary>Gets or sets the URL to an image used to represent a Web Parts control in the control's own title bar.</summary>
		/// <returns>A string that represents the URL to an image. The default value is an empty string ("").</returns>
		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060044D0 RID: 17616
		// (set) Token: 0x060044D1 RID: 17617
		string TitleIconImageUrl { get; set; }

		/// <summary>Gets or sets a URL to supplemental information about a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that represents a URL to more information about a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. The default value is an empty string ("").</returns>
		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060044D2 RID: 17618
		// (set) Token: 0x060044D3 RID: 17619
		string TitleUrl { get; set; }
	}
}
