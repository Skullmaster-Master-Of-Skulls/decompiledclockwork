using System;
using System.Drawing;
using System.Web;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Defines the methods and properties that an image provider, for the RadImageEditor's intermediary <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects, must implement so that the ImageEditor instance will perform server image operations correctly.
	/// </summary>
	// Token: 0x02000E8C RID: 3724
	public interface ICacheImageProvider
	{
		/// <summary>
		/// Stores an image, generates key that corresponds to the stored image, and returns the key.
		/// </summary>
		/// <param name="image">The EditableImage object to store.</param>
		/// <returns>The key that corresponds to the stored editable image.</returns>
		// Token: 0x06008D26 RID: 36134
		string Store(EditableImage image);

		/// <summary>
		/// Retrieves an EditableImage from the provider. 
		/// </summary>
		/// <param name="key">The key that corresponds to the editable image.</param>
		/// <returns>An <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> object that corresponds to the <paramref name="key" /> passed.</returns>
		// Token: 0x06008D27 RID: 36135
		EditableImage Retrieve(string key);

		/// <summary>
		/// Loads an image from the specified location. This image will be used to create an <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> object.
		/// </summary>
		/// <param name="imageUrl">The path to the image to load.</param>
		/// <param name="physicalPath">The physical path to the image to load.</param>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> to which the application belongs.</param>
		/// <returns>Returns the <see cref="T:System.Drawing.Image" /> object loaded from the specified location.</returns>
		// Token: 0x06008D28 RID: 36136
		Image LoadImage(string imageUrl, string physicalPath, HttpContext context);

		/// <summary>
		/// Saves the image in persistent storage location.
		/// </summary>
		/// <param name="editableImage">The EditableImage object to store.</param>
		/// <param name="physicalPath">The physical path (including the file name) where the image will be stored.</param>
		/// <param name="imageUrl">The path (relative) to the image that is currently loaded in the ImageEditor. If new image name was specified when saving the image, it will be reflected in the imageUrl.</param>
		/// <param name="overwrite">Bool value indicating whether or not the existing image (if it exists) will be overwritten.</param>
		/// <returns>Returns <c>string.Empty</c> if the saving was successful.
		/// <para>
		/// <c>"FileExists"</c> - if overwriting is not allowed and the file exists.
		/// <c>"MessageCannotWriteToFolder"</c> - if there are not enough permissions to write the file.
		/// </para>
		/// </returns>
		// Token: 0x06008D29 RID: 36137
		string SaveImage(EditableImage editableImage, string physicalPath, string imageUrl, bool overwrite);

		/// <summary>
		/// Clears all images currently saved by the provider.
		/// </summary>
		// Token: 0x06008D2A RID: 36138
		void ClearImages();

		/// <summary>
		/// Clears the images in the provider up to the image key passed. 
		/// <para>
		/// The clearing is done from the first image that was placed by the provider, up to the one corresponding to the key. 
		/// The image that corresponds to the key is not cleared.
		/// </para>
		/// </summary>
		/// <param name="imageKey">The key up to which the images are cleared.</param>
		// Token: 0x06008D2B RID: 36139
		void ClearImages(string imageKey);

		/// <summary>
		/// Gets or sets the location where the <see cref="T:Telerik.Web.UI.ImageEditor.EditableImage" /> objects will be stored.
		/// This property is set by the <see cref="T:Telerik.Web.UI.RadImageEditor" /> instance.
		/// <para>
		/// When implementing the property in a class, providing an Auto-Implemented property is enough for the provider to work correctly.
		/// </para>
		/// </summary>
		// Token: 0x17002C8C RID: 11404
		// (get) Token: 0x06008D2C RID: 36140
		// (set) Token: 0x06008D2D RID: 36141
		ImageStorage Storage { get; set; }

		/// <summary>
		/// Gets or sets a unique key that used to associate the current <see cref="T:Telerik.Web.UI.RadImageEditor" /> instance with the images stored by the provider.
		/// This property is set by the <see cref="T:Telerik.Web.UI.RadImageEditor" /> instance.
		/// <para>
		/// The <see cref="T:Telerik.Web.UI.RadImageEditor" /> class provides exactly the same property, and the provider and the corresponding ImageEditor instance have the same value. 
		/// </para>
		/// <para>
		/// When implementing the property in a class, providing an Auto-Implemented property is enough for the provider to work correctly. 
		/// The property should not be set, since it is set by the corresponding ImageEditor instance.
		/// </para>
		/// </summary>
		// Token: 0x17002C8D RID: 11405
		// (get) Token: 0x06008D2E RID: 36142
		// (set) Token: 0x06008D2F RID: 36143
		string ImageStorageKey { get; set; }
	}
}
