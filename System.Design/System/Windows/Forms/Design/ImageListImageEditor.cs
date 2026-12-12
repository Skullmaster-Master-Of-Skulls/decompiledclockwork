using System;
using System.Collections;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides an editor that can perform default file searching for bitmap (.bmp) files.</summary>
	// Token: 0x020002F6 RID: 758
	public class ImageListImageEditor : ImageEditor
	{
		/// <summary>Gets an array of supported image types.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> representing supported image types.</returns>
		// Token: 0x06001E3F RID: 7743 RVA: 0x000B6EF5 File Offset: 0x000B50F5
		protected override Type[] GetImageExtenders()
		{
			return ImageListImageEditor.imageExtenders;
		}

		/// <summary>Edits the specified object value using the edit style provided by the <see cref="M:System.Drawing.Design.ImageEditor.GetEditStyle(System.ComponentModel.ITypeDescriptorContext)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">An <see cref="T:System.IServiceProvider" /> through which editing services can be obtained.</param>
		/// <param name="value">An <see cref="T:System.Object" /> being edited.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the new value. If the value of the object has not changed, the <see cref="M:System.Windows.Forms.Design.ImageListImageEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method returns the object that was passed to it.</returns>
		// Token: 0x06001E40 RID: 7744 RVA: 0x000B6EFC File Offset: 0x000B50FC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			ArrayList arrayList = new ArrayList();
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.fileDialog == null)
					{
						this.fileDialog = new OpenFileDialog();
						this.fileDialog.Multiselect = true;
						string text = ImageEditor.CreateFilterEntry(this);
						for (int i = 0; i < this.GetImageExtenders().Length; i++)
						{
							ImageEditor imageEditor = (ImageEditor)Activator.CreateInstance(this.GetImageExtenders()[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
							Type type = base.GetType();
							Type type2 = imageEditor.GetType();
							if (!type.Equals(type2) && imageEditor != null && type.IsInstanceOfType(imageEditor))
							{
								text = text + "|" + ImageEditor.CreateFilterEntry(imageEditor);
							}
						}
						this.fileDialog.Filter = text;
					}
					IntPtr focus = UnsafeNativeMethods.GetFocus();
					try
					{
						if (this.fileDialog.ShowDialog() == DialogResult.OK)
						{
							foreach (string text2 in this.fileDialog.FileNames)
							{
								FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
								ImageListImage imageListImage = this.LoadImageFromStream(fileStream, text2.EndsWith(".ico"));
								imageListImage.Name = Path.GetFileName(text2);
								arrayList.Add(imageListImage);
							}
						}
					}
					finally
					{
						if (focus != IntPtr.Zero)
						{
							UnsafeNativeMethods.SetFocus(new HandleRef(null, focus));
						}
					}
				}
				return arrayList;
			}
			return value;
		}

		/// <summary>Gets the description for the default file-list filter provided by this editor.</summary>
		/// <returns>The description for the default file-list filter.</returns>
		// Token: 0x06001E41 RID: 7745 RVA: 0x000B707C File Offset: 0x000B527C
		protected override string GetFileDialogDescription()
		{
			return SR.GetString("imageFileDescription");
		}

		/// <summary>Gets a value indicating whether this editor supports painting a representation of an object's value.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>
		///   <see langword="true" /> if <see cref="M:System.Drawing.Design.ImageEditor.PaintValue(System.Drawing.Design.PaintValueEventArgs)" /> is implemented; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E42 RID: 7746 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000B7088 File Offset: 0x000B5288
		private ImageListImage LoadImageFromStream(Stream stream, bool imageIsIcon)
		{
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, (int)stream.Length);
			MemoryStream memoryStream = new MemoryStream(array);
			return ImageListImage.ImageListImageFromStream(memoryStream, imageIsIcon);
		}

		/// <summary>Paints a value indicated by the specified <see cref="T:System.Drawing.Design.PaintValueEventArgs" />.</summary>
		/// <param name="e">A <see cref="T:System.Drawing.Design.PaintValueEventArgs" /> indicating what to paint and where to paint it.</param>
		// Token: 0x06001E44 RID: 7748 RVA: 0x000B70C0 File Offset: 0x000B52C0
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Value is ImageListImage)
			{
				e = new PaintValueEventArgs(e.Context, ((ImageListImage)e.Value).Image, e.Graphics, e.Bounds);
			}
			base.PaintValue(e);
		}

		// Token: 0x040017C6 RID: 6086
		internal static Type[] imageExtenders = new Type[] { typeof(BitmapEditor) };

		// Token: 0x040017C7 RID: 6087
		private OpenFileDialog fileDialog;
	}
}
