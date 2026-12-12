using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// A straight-forward implementation of the IGraphicsCore using GDI+
	/// </summary>
	// Token: 0x02000EA4 RID: 3748
	public class GDIGraphicsCore : IGraphicsCore
	{
		/// <summary>
		/// Defines the changes of the pixel opacity of the provided Image
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="opacity">The level of opacity. Should be in the range [0-1].</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F02 RID: 36610 RVA: 0x00203270 File Offset: 0x00201470
		public virtual Image ChangeOpacity(Image original, double opacity)
		{
			Bitmap bitmap = new Bitmap(original.Width, original.Height);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				ColorMatrix colorMatrix = new ColorMatrix();
				colorMatrix.Matrix33 = (float)opacity;
				ImageAttributes imageAttributes = new ImageAttributes();
				imageAttributes.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
				graphics.DrawImage(original, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, imageAttributes);
			}
			return bitmap;
		}

		/// <summary>
		/// Resizes the original image by shrinking or expanding it by the provided dimensions
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="size">The new dimensions of the image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F03 RID: 36611 RVA: 0x002032FC File Offset: 0x002014FC
		public virtual Image Resize(Image original, Size size)
		{
			return this.Resize(original, size, InterpolationMode.HighQualityBicubic);
		}

		/// <summary>
		/// Resize the image using a specific interpolation mode.
		/// </summary>
		/// <param name="originalImg">The original image to resize.</param>
		/// <param name="newSize">The new image size.</param>
		/// <param name="intMode">The interpolation mode to use. All modes except NearestNeighbor will cause a small loss (1-2 px) of image data around the edges of the original image.</param>
		/// <returns>The resized image. If the new size is identical to the original size, then the original image is returned.</returns>
		// Token: 0x06008F04 RID: 36612 RVA: 0x00203308 File Offset: 0x00201508
		public virtual Image Resize(Image originalImg, Size newSize, InterpolationMode intMode)
		{
			int width = newSize.Width;
			int height = newSize.Height;
			if (width > 0 && height > 0 && (originalImg.Width != width || originalImg.Height != height))
			{
				Bitmap bitmap = (EditableImage.CheckPixelFormat(originalImg) ? new Bitmap(width, height, originalImg.PixelFormat) : new Bitmap(width, height));
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.InterpolationMode = intMode;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					if (intMode != InterpolationMode.NearestNeighbor)
					{
						RectangleF rectangleF = new RectangleF(-0.5f, -0.5f, (float)(newSize.Width + 1), (float)(newSize.Height + 1));
						graphics.DrawImage(originalImg, rectangleF);
					}
					else
					{
						graphics.DrawImage(originalImg, new Rectangle(new Point(0, 0), newSize), new Rectangle(new Point(0, 0), originalImg.Size), GraphicsUnit.Pixel);
					}
					originalImg = bitmap;
				}
				return bitmap;
			}
			return new Bitmap(originalImg);
		}

		/// <summary>
		/// Flips the image content in the specified direction
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="direction">The direction of the flip change.</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F05 RID: 36613 RVA: 0x00203408 File Offset: 0x00201608
		public virtual Image Flip(Image original, FlipDirection direction)
		{
			return this.RotateFlip(original, (direction == FlipDirection.Horizontal) ? RotateFlipType.RotateNoneFlipX : ((direction == FlipDirection.Vertical) ? RotateFlipType.Rotate180FlipX : RotateFlipType.Rotate180FlipNone));
		}

		/// <summary>
		/// Rotates the image using the enumerated rotation. Currently only rectangular angles' are supported - 90°, 180°, 270°
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="rotate">The rotation direction for the rotation method</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F06 RID: 36614 RVA: 0x0020341F File Offset: 0x0020161F
		public virtual Image Rotate(Image original, Rotation rotate)
		{
			return this.RotateFlip(original, (rotate == Rotation.Rotate90) ? RotateFlipType.Rotate90FlipNone : ((rotate == Rotation.Rotate180) ? RotateFlipType.Rotate180FlipNone : RotateFlipType.Rotate270FlipNone));
		}

		// Token: 0x06008F07 RID: 36615 RVA: 0x00203438 File Offset: 0x00201638
		private Image RotateFlip(Image original, RotateFlipType type)
		{
			Bitmap bitmap = new Bitmap(original);
			bitmap.RotateFlip(type);
			return bitmap;
		}

		/// <summary>
		/// Crops the provided image using the specified rectangular box
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="rectangle">The bounding box specifying the cropping area</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F08 RID: 36616 RVA: 0x00203454 File Offset: 0x00201654
		public virtual Image Crop(Image original, Rectangle rectangle)
		{
			rectangle.Width = Math.Min(original.Width, rectangle.Width);
			rectangle.Height = Math.Min(original.Height, rectangle.Height);
			Bitmap bitmap = (EditableImage.CheckPixelFormat(original) ? new Bitmap(rectangle.Width, rectangle.Height, original.PixelFormat) : new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format32bppPArgb));
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.DrawImage(original, new Rectangle(0, 0, rectangle.Width, rectangle.Height), rectangle, GraphicsUnit.Pixel);
			}
			return bitmap;
		}

		/// <summary>
		/// Adds text to the image on the provided position.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="position">The top/left position relative to the original image.</param>
		/// <param name="text">The definition of the test to insert, including the content itself</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F09 RID: 36617 RVA: 0x00203528 File Offset: 0x00201728
		public virtual Image AddText(Image original, Point position, ImageText text)
		{
			Bitmap bitmap = new Bitmap(original);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
				graphics.DrawString(text.Value, new Font(text.FontFamily, text.Size, GraphicsUnit.Pixel), new SolidBrush(ColorTranslator.FromHtml(text.Color)), position);
			}
			return bitmap;
		}

		/// <summary>
		/// Insert another image within the original image at the specified location.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="position">The top/left coordinates relative to the original image.</param>
		/// <param name="imageToInsert">The image that should be inserted in the original image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F0A RID: 36618 RVA: 0x0020359C File Offset: 0x0020179C
		public virtual Image InsertImage(Image original, Point position, Image imageToInsert)
		{
			Image image3;
			using (Bitmap bitmap = new Bitmap(original))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					graphics.CompositingQuality = CompositingQuality.HighQuality;
					graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
					using (Image image = new Bitmap(imageToInsert))
					{
						graphics.DrawImage(image, new Rectangle(position.X, position.Y, image.Width, image.Height));
					}
					Image image2 = Image.FromHbitmap(bitmap.GetHbitmap());
					image3 = image2;
				}
			}
			return image3;
		}

		/// <summary>
		/// Converts the image to the specified format. This change may degrade the quality of the image.
		/// </summary>
		/// <param name="original">The original image being the base for the operation</param>
		/// <param name="format">The format of the resultant image</param>
		/// <returns>The resultant image of the applied graphics method</returns>
		// Token: 0x06008F0B RID: 36619 RVA: 0x00203664 File Offset: 0x00201864
		public virtual Image ConvertTo(Image original, EditableFormat format)
		{
			Image image = original;
			if (format == EditableFormat.Gif)
			{
				OctreeQuantizer octreeQuantizer = new OctreeQuantizer(255, 8);
				image = octreeQuantizer.Quantize(original);
			}
			MemoryStream memoryStream = new MemoryStream();
			image.Save(memoryStream, (format == EditableFormat.Png) ? ImageFormat.Png : ((format == EditableFormat.Jpg) ? ImageFormat.Jpeg : ((format == EditableFormat.Gif) ? ImageFormat.Gif : ((format == EditableFormat.Bmp) ? ImageFormat.Bmp : original.RawFormat))));
			return new Bitmap(memoryStream);
		}
	}
}
