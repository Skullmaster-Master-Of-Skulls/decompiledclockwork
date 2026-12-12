using System;
using System.Drawing;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies methods that change the graphics of an image. The operations should not change the original image, but rather provide an altered version as a result.
	/// </summary>
	// Token: 0x02000EA0 RID: 3744
	public interface IGraphicsCore
	{
		/// <summary>
		/// Defines the changes of the pixel opacity of the provided Image
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="opacity">The level of opacity. Should be in the range [0-1].</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008EC9 RID: 36553
		Image ChangeOpacity(Image original, double opacity);

		/// <summary>
		/// Resizes the original image by shrinking or expanding it by the provided dimensions
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="size">The new dimensions of the image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECA RID: 36554
		Image Resize(Image original, Size size);

		/// <summary>
		/// Flips the image content in the specified direction
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="direction">The direction of the flip change.</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECB RID: 36555
		Image Flip(Image original, FlipDirection direction);

		/// <summary>
		/// Rotates the image using the enumerated rotation. Currently only rectangular angles' are supported - 90°, 180°, 270°
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="rotate">The rotation direction for the rotation method</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECC RID: 36556
		Image Rotate(Image original, Rotation rotate);

		/// <summary>
		/// Crops the provided image using the specified rectangular box
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="rectange">The bounding box specifying the cropping area</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECD RID: 36557
		Image Crop(Image original, Rectangle rectange);

		/// <summary>
		/// Adds text to the image on the provided position.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="position">The top/left position relative to the original image.</param>
		/// <param name="text">The definition of the test to insert, including the content itself</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECE RID: 36558
		Image AddText(Image original, Point position, ImageText text);

		/// <summary>
		/// Insert another image within the original image at the specified location.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="position">The top/left coordinates relative to the original image.</param>
		/// <param name="imageToInsert">The image that should be inserted in the original image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ECF RID: 36559
		Image InsertImage(Image original, Point position, Image imageToInsert);

		/// <summary>
		/// Converts the image to the specified format. This change may degrade the quality of the image.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="format">The format of the resultant image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED0 RID: 36560
		Image ConvertTo(Image original, EditableFormat format);
	}
}
