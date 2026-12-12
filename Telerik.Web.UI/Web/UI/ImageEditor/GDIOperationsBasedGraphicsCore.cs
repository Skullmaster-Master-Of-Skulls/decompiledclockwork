using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// An implementation of IGraphicsCore that uses IImageOperations internally
	/// </summary>
	// Token: 0x02000EA1 RID: 3745
	public class GDIOperationsBasedGraphicsCore : IGraphicsCore
	{
		/// <summary>
		/// Defines the changes of the pixel opacity of the provided Image
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="opacity">The level of opacity. Should be in the range [0-1].</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED1 RID: 36561 RVA: 0x00202B80 File Offset: 0x00200D80
		public Image ChangeOpacity(Image image, double opacity)
		{
			return this.ApplyOperation(image, new OpacityOperation(opacity));
		}

		/// <summary>
		/// Resizes the original image by shrinking or expanding it by the provided dimensions
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="size">The new dimensions of the image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED2 RID: 36562 RVA: 0x00202B8F File Offset: 0x00200D8F
		public Image Resize(Image image, Size size)
		{
			return this.ApplyOperation(image, new ResizeOperation(size));
		}

		/// <summary>
		/// Flips the image content in the specified direction
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="direction">The direction of the flip change.</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED3 RID: 36563 RVA: 0x00202B9E File Offset: 0x00200D9E
		public Image Flip(Image image, FlipDirection direction)
		{
			return this.ApplyOperation(image, new RotateFlipOperation((direction == FlipDirection.Horizontal) ? RotateFlipType.RotateNoneFlipX : ((direction == FlipDirection.Vertical) ? RotateFlipType.Rotate180FlipX : RotateFlipType.Rotate180FlipNone)));
		}

		/// <summary>
		/// Rotates the image using the enumerated rotation. Currently only rectangular angles' are supported - 90°, 180°, 270°
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="rotate">The rotation direction for the rotation method</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED4 RID: 36564 RVA: 0x00202BBA File Offset: 0x00200DBA
		public Image Rotate(Image image, Rotation rotate)
		{
			return this.ApplyOperation(image, new RotateFlipOperation((rotate == Rotation.Rotate90) ? RotateFlipType.Rotate90FlipNone : ((rotate == Rotation.Rotate180) ? RotateFlipType.Rotate180FlipNone : RotateFlipType.Rotate270FlipNone)));
		}

		/// <summary>
		/// Crops the provided image using the specified rectangular box
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="rectange">The bounding box specifying the cropping area</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED5 RID: 36565 RVA: 0x00202BD6 File Offset: 0x00200DD6
		public Image Crop(Image image, Rectangle rectange)
		{
			return this.ApplyOperation(image, new CropOperation(rectange));
		}

		/// <summary>
		/// Adds text to the image on the provided position.
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="position">The top/left position relative to the original image.</param>
		/// <param name="text">The definition of the test to insert, including the content itself</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED6 RID: 36566 RVA: 0x00202BE5 File Offset: 0x00200DE5
		public Image AddText(Image image, Point position, ImageText text)
		{
			return this.ApplyOperation(image, new AddTextOperation(position, text));
		}

		/// <summary>
		/// Insert another image within the original image at the specified location.
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="position">The top/left coordinates relative to the original image.</param>
		/// <param name="imageToInsert">The image that should be inserted in the original image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED7 RID: 36567 RVA: 0x00202BF5 File Offset: 0x00200DF5
		public Image InsertImage(Image image, Point position, Image imageToInsert)
		{
			return this.ApplyOperation(image, new InsertImageOperation(position, imageToInsert));
		}

		/// <summary>
		/// Converts the image to the specified format. This change may degrade the quality of the image.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="format">The format of the resultant image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED8 RID: 36568 RVA: 0x00202C05 File Offset: 0x00200E05
		public Image ConvertTo(Image original, EditableFormat format)
		{
			return this.ApplyOperation(original, new ConvertToOperation((format == EditableFormat.Png) ? ImageFormat.Png : ((format == EditableFormat.Jpg) ? ImageFormat.Jpeg : ((format == EditableFormat.Gif) ? ImageFormat.Gif : ((format == EditableFormat.Bmp) ? ImageFormat.Bmp : original.RawFormat)))));
		}

		/// <summary>
		/// Applies the provided image operation agaist the original image
		/// </summary>
		/// <param name="image">The original image being the base for the operation</param>
		/// <param name="operation">The operation to apply</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008ED9 RID: 36569 RVA: 0x00202C44 File Offset: 0x00200E44
		public virtual Image ApplyOperation(Image image, IImageOperation operation)
		{
			return operation.Apply(image);
		}
	}
}
