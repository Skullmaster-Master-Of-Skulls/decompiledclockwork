using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F4 RID: 756
	internal class ImageListActionList : DesignerActionList
	{
		// Token: 0x06001E2B RID: 7723 RVA: 0x000B6CDF File Offset: 0x000B4EDF
		public ImageListActionList(ImageListDesigner designer)
			: base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x000B6CF4 File Offset: 0x000B4EF4
		public void ChooseImages()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Images");
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000B6D0D File Offset: 0x000B4F0D
		// (set) Token: 0x06001E2E RID: 7726 RVA: 0x000B6D1F File Offset: 0x000B4F1F
		public ColorDepth ColorDepth
		{
			get
			{
				return ((ImageList)base.Component).ColorDepth;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["ColorDepth"].SetValue(base.Component, value);
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x000B6D47 File Offset: 0x000B4F47
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x000B6D59 File Offset: 0x000B4F59
		public Size ImageSize
		{
			get
			{
				return ((ImageList)base.Component).ImageSize;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["ImageSize"].SetValue(base.Component, value);
			}
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000B6D84 File Offset: 0x000B4F84
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionPropertyItem("ImageSize", SR.GetString("ImageListActionListImageSizeDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ImageListActionListImageSizeDescription")),
				new DesignerActionPropertyItem("ColorDepth", SR.GetString("ImageListActionListColorDepthDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ImageListActionListColorDepthDescription")),
				new DesignerActionMethodItem(this, "ChooseImages", SR.GetString("ImageListActionListChooseImagesDisplayName"), SR.GetString("LinksCategoryName"), SR.GetString("ImageListActionListChooseImagesDescription"), true)
			};
		}

		// Token: 0x040017C3 RID: 6083
		private ImageListDesigner _designer;
	}
}
