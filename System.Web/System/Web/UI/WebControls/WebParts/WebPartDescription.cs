using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides information about a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that you can display in a catalog of Web Parts controls without having to create an instance of the control.</summary>
	// Token: 0x02000590 RID: 1424
	public class WebPartDescription
	{
		// Token: 0x060047EA RID: 18410 RVA: 0x000030B5 File Offset: 0x000012B5
		private WebPartDescription()
		{
		}

		/// <summary>Initializes a new instance of the class by using several strings that contain description information for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="id">The value to assign to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDescription.ID" />. </param>
		/// <param name="title">The value to assign to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDescription.Title" />. </param>
		/// <param name="description">The value to assign to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDescription.Description" />.  </param>
		/// <param name="imageUrl">The value to assign to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartDescription.CatalogIconImageUrl" />. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="id" /> or <paramref name="title" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060047EB RID: 18411 RVA: 0x000EC6A4 File Offset: 0x000EA8A4
		public WebPartDescription(string id, string title, string description, string imageUrl)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			if (string.IsNullOrEmpty(title))
			{
				throw new ArgumentNullException("title");
			}
			this._id = id;
			this._title = title;
			this._description = ((description != null) ? description : string.Empty);
			this._imageUrl = ((imageUrl != null) ? imageUrl : string.Empty);
		}

		/// <summary>Initializes a new instance of the class when a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control instance is available.</summary>
		/// <param name="part">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control whose information is contained in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" />. </param>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.Control.ID" /> property of <paramref name="part" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060047EC RID: 18412 RVA: 0x000EC710 File Offset: 0x000EA910
		public WebPartDescription(WebPart part)
		{
			string id = part.ID;
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException(SR.GetString("WebPartManager_NoWebPartID"), "part");
			}
			this._id = id;
			string displayTitle = part.DisplayTitle;
			this._title = ((displayTitle != null) ? displayTitle : string.Empty);
			string description = part.Description;
			this._description = ((description != null) ? description : string.Empty);
			string catalogIconImageUrl = part.CatalogIconImageUrl;
			this._imageUrl = ((catalogIconImageUrl != null) ? catalogIconImageUrl : string.Empty);
			this._part = part;
		}

		/// <summary>Gets a URL containing the path to an image used as an icon for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that contains a URL; the default value is an empty string ("").</returns>
		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x060047ED RID: 18413 RVA: 0x000EC79D File Offset: 0x000EA99D
		public string CatalogIconImageUrl
		{
			get
			{
				return this._imageUrl;
			}
		}

		/// <summary>Gets the text of a description for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that contains the description for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control; the default value is an empty string ("").</returns>
		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x060047EE RID: 18414 RVA: 0x000EC7A5 File Offset: 0x000EA9A5
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		/// <summary>Gets the ID of a corresponding <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that contains the ID of the control.</returns>
		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x060047EF RID: 18415 RVA: 0x000EC7AD File Offset: 0x000EA9AD
		public string ID
		{
			get
			{
				return this._id;
			}
		}

		/// <summary>Gets the title text of a corresponding <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>A string that contains the title of the corresponding control. The default value is a calculated string supplied by the .NET Framework.</returns>
		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x060047F0 RID: 18416 RVA: 0x000EC7B5 File Offset: 0x000EA9B5
		public string Title
		{
			get
			{
				return this._title;
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x060047F1 RID: 18417 RVA: 0x000EC7BD File Offset: 0x000EA9BD
		internal WebPart WebPart
		{
			get
			{
				return this._part;
			}
		}

		// Token: 0x04002713 RID: 10003
		private string _id;

		// Token: 0x04002714 RID: 10004
		private string _title;

		// Token: 0x04002715 RID: 10005
		private string _description;

		// Token: 0x04002716 RID: 10006
		private string _imageUrl;

		// Token: 0x04002717 RID: 10007
		private WebPart _part;
	}
}
