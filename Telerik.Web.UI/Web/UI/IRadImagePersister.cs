using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an object which can handle image data's storage and retrieval
	/// </summary>
	// Token: 0x020000A6 RID: 166
	public interface IRadImagePersister
	{
		/// <summary>
		/// Generates an Uri at which the image's data can be accessed
		/// </summary>
		/// <param name="imageHandlerUrl">URL of the HTTPHandler from which image data
		/// should be served</param>
		/// <returns>Generated Uri</returns>
		// Token: 0x0600067A RID: 1658
		string GenerateBinaryImageUrl(string imageHandlerUrl);

		/// <summary>
		/// Saves a image's data to storage
		/// </summary>
		/// <param name="image">Image's binary data</param>
		// Token: 0x0600067B RID: 1659
		void SaveImage(byte[] image);

		/// <summary>
		/// Retrieves image binary data from storage 
		/// </summary>
		/// <returns>image's data</returns>
		// Token: 0x0600067C RID: 1660
		BinaryImageDataContainer LoadImage();
	}
}
