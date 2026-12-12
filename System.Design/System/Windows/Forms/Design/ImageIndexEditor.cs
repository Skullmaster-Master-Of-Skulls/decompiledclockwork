using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F2 RID: 754
	internal class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06001E15 RID: 7701 RVA: 0x000B6806 File Offset: 0x000B4A06
		public ImageIndexEditor()
		{
			this.imageEditor = (UITypeEditor)TypeDescriptor.GetEditor(typeof(Image), typeof(UITypeEditor));
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x000B683D File Offset: 0x000B4A3D
		internal UITypeEditor ImageEditor
		{
			get
			{
				return this.imageEditor;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x000B6845 File Offset: 0x000B4A45
		internal string ParentImageListProperty
		{
			get
			{
				return this.parentImageListProperty;
			}
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000B6850 File Offset: 0x000B4A50
		protected virtual Image GetImage(ITypeDescriptorContext context, int index, string key, bool useIntIndex)
		{
			Image image = null;
			object obj = context.Instance;
			if (obj is object[])
			{
				return null;
			}
			if (index >= 0 || key != null)
			{
				PropertyDescriptor propertyDescriptor = null;
				if (this.currentImageListPropRef != null)
				{
					propertyDescriptor = this.currentImageListPropRef.Target as PropertyDescriptor;
				}
				if (this.currentImageList == null || obj != this.currentInstance || (propertyDescriptor != null && (ImageList)propertyDescriptor.GetValue(this.currentInstance) != this.currentImageList))
				{
					this.currentInstance = obj;
					PropertyDescriptor propertyDescriptor2 = ImageListUtils.GetImageListProperty(context.PropertyDescriptor, ref obj);
					while (obj != null && propertyDescriptor2 == null)
					{
						PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
						foreach (object obj2 in properties)
						{
							PropertyDescriptor propertyDescriptor3 = (PropertyDescriptor)obj2;
							if (typeof(ImageList).IsAssignableFrom(propertyDescriptor3.PropertyType))
							{
								propertyDescriptor2 = propertyDescriptor3;
								break;
							}
						}
						if (propertyDescriptor2 == null)
						{
							PropertyDescriptor propertyDescriptor4 = properties[this.ParentImageListProperty];
							if (propertyDescriptor4 != null)
							{
								obj = propertyDescriptor4.GetValue(obj);
							}
							else
							{
								obj = null;
							}
						}
					}
					if (propertyDescriptor2 != null)
					{
						this.currentImageList = (ImageList)propertyDescriptor2.GetValue(obj);
						this.currentImageListPropRef = new WeakReference(propertyDescriptor2);
						this.currentInstance = obj;
					}
				}
				if (this.currentImageList != null)
				{
					if (useIntIndex)
					{
						if (this.currentImageList != null && index < this.currentImageList.Images.Count)
						{
							index = ((index > 0) ? index : 0);
							image = this.currentImageList.Images[index];
						}
					}
					else
					{
						image = this.currentImageList.Images[key];
					}
				}
				else
				{
					image = null;
				}
			}
			return image;
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000B6A00 File Offset: 0x000B4C00
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return this.imageEditor != null && this.imageEditor.GetPaintValueSupported(context);
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x000B6A18 File Offset: 0x000B4C18
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (this.ImageEditor != null)
			{
				Image image = null;
				if (e.Value is int)
				{
					image = this.GetImage(e.Context, (int)e.Value, null, true);
				}
				else if (e.Value is string)
				{
					image = this.GetImage(e.Context, -1, (string)e.Value, false);
				}
				if (image != null)
				{
					this.ImageEditor.PaintValue(new PaintValueEventArgs(e.Context, image, e.Graphics, e.Bounds));
				}
			}
		}

		// Token: 0x040017BB RID: 6075
		protected ImageList currentImageList;

		// Token: 0x040017BC RID: 6076
		protected WeakReference currentImageListPropRef;

		// Token: 0x040017BD RID: 6077
		protected object currentInstance;

		// Token: 0x040017BE RID: 6078
		protected UITypeEditor imageEditor;

		// Token: 0x040017BF RID: 6079
		protected string parentImageListProperty = "Parent";

		// Token: 0x040017C0 RID: 6080
		protected string imageListPropertyName;
	}
}
