namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Represents a shape editor control.
	/// </summary>
	// Token: 0x0200176D RID: 5997
	[global::System.ComponentModel.ToolboxItem(false)]
	internal partial class RadShapeEditorControl : global::System.Windows.Forms.UserControl
	{
		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		// Token: 0x0600EA11 RID: 59921 RVA: 0x00354A0C File Offset: 0x00352C0C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		// Token: 0x0600EA12 RID: 59922 RVA: 0x00354A2C File Offset: 0x00352C2C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.contextMenuPoint = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.menuItemRemovePoint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemConvert = new global::System.Windows.Forms.ToolStripMenuItem();
			this.anchorStylesToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemAnchorLeft = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemAnchorRight = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemAnchorTop = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemAnchorBottom = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuLine = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.menuItemRemoveLine = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemConvertLine = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemAddPoint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.snapToToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLeftTopCorner = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemRightTopCorner = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLeftBottomCorner = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemRightBottomCorner = new global::System.Windows.Forms.ToolStripMenuItem();
			this.menuItemLocked = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuPoint.SuspendLayout();
			this.contextMenuLine.SuspendLayout();
			base.SuspendLayout();
			this.contextMenuPoint.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.menuItemRemovePoint, this.menuItemConvert, this.anchorStylesToolStripMenuItem, this.snapToToolStripMenuItem, this.menuItemLocked });
			this.contextMenuPoint.Name = "contextMenuPoint";
			this.contextMenuPoint.Size = new global::System.Drawing.Size(202, 136);
			this.menuItemRemovePoint.Name = "menuItemRemovePoint";
			this.menuItemRemovePoint.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemRemovePoint.Text = "Remove Point";
			this.menuItemConvert.Name = "menuItemConvert";
			this.menuItemConvert.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemConvert.Text = "Convert to Bezier Curve";
			this.anchorStylesToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.menuItemAnchorLeft, this.menuItemAnchorRight, this.menuItemAnchorTop, this.menuItemAnchorBottom });
			this.anchorStylesToolStripMenuItem.Name = "anchorStylesToolStripMenuItem";
			this.anchorStylesToolStripMenuItem.Size = new global::System.Drawing.Size(201, 22);
			this.anchorStylesToolStripMenuItem.Text = "Anchor styles";
			this.menuItemAnchorLeft.Name = "menuItemAnchorLeft";
			this.menuItemAnchorLeft.Size = new global::System.Drawing.Size(152, 22);
			this.menuItemAnchorLeft.Text = "Left";
			this.menuItemAnchorRight.Name = "menuItemAnchorRight";
			this.menuItemAnchorRight.Size = new global::System.Drawing.Size(152, 22);
			this.menuItemAnchorRight.Text = "Right";
			this.menuItemAnchorTop.Name = "menuItemAnchorTop";
			this.menuItemAnchorTop.Size = new global::System.Drawing.Size(152, 22);
			this.menuItemAnchorTop.Text = "Top";
			this.menuItemAnchorBottom.Name = "menuItemAnchorBottom";
			this.menuItemAnchorBottom.Size = new global::System.Drawing.Size(152, 22);
			this.menuItemAnchorBottom.Text = "Bottom";
			this.contextMenuLine.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.menuItemRemoveLine, this.menuItemConvertLine, this.menuItemAddPoint });
			this.contextMenuLine.Name = "contextMenuLine";
			this.contextMenuLine.Size = new global::System.Drawing.Size(202, 70);
			this.menuItemRemoveLine.Name = "menuItemRemoveLine";
			this.menuItemRemoveLine.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemRemoveLine.Text = "Remove Line";
			this.menuItemConvertLine.Name = "menuItemConvertLine";
			this.menuItemConvertLine.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemConvertLine.Text = "Convert to Bezier Curve";
			this.menuItemAddPoint.Name = "menuItemAddPoint";
			this.menuItemAddPoint.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemAddPoint.Text = "Add Point";
			this.snapToToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.menuItemLeftTopCorner, this.menuItemRightTopCorner, this.menuItemLeftBottomCorner, this.menuItemRightBottomCorner });
			this.snapToToolStripMenuItem.Name = "snapToToolStripMenuItem";
			this.snapToToolStripMenuItem.Size = new global::System.Drawing.Size(201, 22);
			this.snapToToolStripMenuItem.Text = "Snap to";
			this.menuItemLeftTopCorner.Name = "menuItemLeftTopCorner";
			this.menuItemLeftTopCorner.Size = new global::System.Drawing.Size(177, 22);
			this.menuItemLeftTopCorner.Text = "LeftTop Corner";
			this.menuItemRightTopCorner.Name = "menuItemRightTopCorner";
			this.menuItemRightTopCorner.Size = new global::System.Drawing.Size(177, 22);
			this.menuItemRightTopCorner.Text = "RightTop Corner";
			this.menuItemLeftBottomCorner.Name = "menuItemLeftBottomCorner";
			this.menuItemLeftBottomCorner.Size = new global::System.Drawing.Size(177, 22);
			this.menuItemLeftBottomCorner.Text = "LeftBottom Corner";
			this.menuItemRightBottomCorner.Name = "menuItemRightBottomCorner";
			this.menuItemRightBottomCorner.Size = new global::System.Drawing.Size(177, 22);
			this.menuItemRightBottomCorner.Text = "RightBottomCorner";
			this.menuItemLocked.Name = "menuItemLocked";
			this.menuItemLocked.Size = new global::System.Drawing.Size(201, 22);
			this.menuItemLocked.Text = "Locked";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Name = "RadShapeEditorControl";
			base.Load += new global::System.EventHandler(this.RadShapeEditorControl_Load);
			base.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.RadShapeEditorControl_MouseDown);
			base.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.RadShapeEditorControl_MouseMove);
			base.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.RadShapeEditorControl_MouseUp);
			this.contextMenuPoint.ResumeLayout(false);
			this.contextMenuLine.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		/// <summary> 
		/// Required designer variable.
		/// </summary>
		// Token: 0x04004351 RID: 17233
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04004352 RID: 17234
		private global::System.Windows.Forms.ContextMenuStrip contextMenuPoint;

		// Token: 0x04004353 RID: 17235
		private global::System.Windows.Forms.ContextMenuStrip contextMenuLine;

		// Token: 0x04004354 RID: 17236
		private global::System.Windows.Forms.ToolStripMenuItem menuItemRemovePoint;

		// Token: 0x04004355 RID: 17237
		private global::System.Windows.Forms.ToolStripMenuItem menuItemConvert;

		// Token: 0x04004356 RID: 17238
		private global::System.Windows.Forms.ToolStripMenuItem anchorStylesToolStripMenuItem;

		// Token: 0x04004357 RID: 17239
		private global::System.Windows.Forms.ToolStripMenuItem menuItemAnchorLeft;

		// Token: 0x04004358 RID: 17240
		private global::System.Windows.Forms.ToolStripMenuItem menuItemAnchorRight;

		// Token: 0x04004359 RID: 17241
		private global::System.Windows.Forms.ToolStripMenuItem menuItemAnchorTop;

		// Token: 0x0400435A RID: 17242
		private global::System.Windows.Forms.ToolStripMenuItem menuItemAnchorBottom;

		// Token: 0x0400435B RID: 17243
		private global::System.Windows.Forms.ToolStripMenuItem menuItemRemoveLine;

		// Token: 0x0400435C RID: 17244
		private global::System.Windows.Forms.ToolStripMenuItem menuItemAddPoint;

		// Token: 0x0400435D RID: 17245
		private global::System.Windows.Forms.ToolStripMenuItem menuItemConvertLine;

		// Token: 0x0400435E RID: 17246
		private global::System.Windows.Forms.ToolStripMenuItem snapToToolStripMenuItem;

		// Token: 0x0400435F RID: 17247
		private global::System.Windows.Forms.ToolStripMenuItem menuItemLeftTopCorner;

		// Token: 0x04004360 RID: 17248
		private global::System.Windows.Forms.ToolStripMenuItem menuItemRightTopCorner;

		// Token: 0x04004361 RID: 17249
		private global::System.Windows.Forms.ToolStripMenuItem menuItemLeftBottomCorner;

		// Token: 0x04004362 RID: 17250
		private global::System.Windows.Forms.ToolStripMenuItem menuItemRightBottomCorner;

		// Token: 0x04004363 RID: 17251
		private global::System.Windows.Forms.ToolStripMenuItem menuItemLocked;
	}
}
