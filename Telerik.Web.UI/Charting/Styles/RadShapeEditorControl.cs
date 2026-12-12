using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Represents a shape editor control.
	/// </summary>
	// Token: 0x0200176D RID: 5997
	[ToolboxItem(false)]
	internal partial class RadShapeEditorControl : UserControl
	{
		// Token: 0x170046F5 RID: 18165
		// (get) Token: 0x0600E9F9 RID: 59897 RVA: 0x003534F3 File Offset: 0x003516F3
		public List<ShapePoint> Points
		{
			get
			{
				return this.points;
			}
		}

		// Token: 0x170046F6 RID: 18166
		// (get) Token: 0x0600E9FA RID: 59898 RVA: 0x003534FB File Offset: 0x003516FB
		// (set) Token: 0x0600E9FB RID: 59899 RVA: 0x00353503 File Offset: 0x00351703
		public Rectangle Dimension
		{
			get
			{
				return this.dimension;
			}
			set
			{
				this.dimension = value;
			}
		}

		// Token: 0x0600E9FC RID: 59900 RVA: 0x0035350C File Offset: 0x0035170C
		public RadShapeEditorControl()
		{
			this.dimensionPoints = new ShapePoint[4];
			for (int i = 0; i < 4; i++)
			{
				this.dimensionPoints[i] = new ShapePoint();
			}
			this.InitializeComponent();
			base.SetStyle(ControlStyles.ContainerControl | ControlStyles.UserPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.contextMenuPoint.RenderMode = ToolStripRenderMode.Professional;
			((ToolStripProfessionalRenderer)this.contextMenuPoint.Renderer).ColorTable.UseSystemColors = true;
			this.contextMenuLine.RenderMode = ToolStripRenderMode.Professional;
			((ToolStripProfessionalRenderer)this.contextMenuLine.Renderer).ColorTable.UseSystemColors = true;
			this.menuItemAddPoint.Click += this.menuItemAddPoint_Click;
			this.menuItemConvert.Click += this.menuItemConvert_Click;
			this.menuItemRemovePoint.Click += this.menuItemRemovePoint_Click;
			this.menuItemRemoveLine.Click += this.menuItemRemoveLine_Click;
			this.menuItemAnchorLeft.Click += this.menuItemAnchorLeft_Click;
			this.menuItemAnchorRight.Click += this.menuItemAnchorRight_Click;
			this.menuItemAnchorTop.Click += this.menuItemAnchorTop_Click;
			this.menuItemAnchorBottom.Click += this.menuItemAnchorBottom_Click;
			this.menuItemConvertLine.Click += this.menuItemConvert_Click;
			this.menuItemLeftTopCorner.Click += this.menuItemLeftTopCorner_Click;
			this.menuItemLeftBottomCorner.Click += this.menuItemLeftBottomCorner_Click;
			this.menuItemRightTopCorner.Click += this.menuItemRightTopCorner_Click;
			this.menuItemRightBottomCorner.Click += this.menuItemRightBottomCorner_Click;
			this.menuItemLocked.Click += this.menuItemLocked_Click;
		}

		// Token: 0x0600E9FD RID: 59901 RVA: 0x00353704 File Offset: 0x00351904
		protected override void OnPaint(PaintEventArgs e)
		{
			using (HatchBrush hatchBrush = new HatchBrush(HatchStyle.DottedGrid, Color.LightGray, Color.White))
			{
				e.Graphics.FillRectangle(hatchBrush, base.ClientRectangle);
			}
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Width--;
			clientRectangle.Height--;
			e.Graphics.DrawRectangle(SystemPens.ControlDark, clientRectangle);
			using (HatchBrush hatchBrush2 = new HatchBrush(HatchStyle.DottedGrid, Color.DarkGray, Color.LightGray))
			{
				e.Graphics.FillRectangle(hatchBrush2, this.Dimension);
			}
			Rectangle rectangle = this.dimension;
			int num = rectangle.Left + rectangle.Width / 2;
			int num2 = rectangle.Top + rectangle.Height / 2;
			e.Graphics.DrawRectangle(Pens.Black, rectangle);
			e.Graphics.FillRectangle(Brushes.Black, num - 4, rectangle.Y - 4, 8, 4);
			e.Graphics.FillRectangle(Brushes.Black, num - 4, rectangle.Bottom, 8, 4);
			e.Graphics.FillRectangle(Brushes.Black, rectangle.X - 4, num2 - 4, 4, 8);
			e.Graphics.FillRectangle(Brushes.Black, rectangle.Right, num2 - 4, 4, 8);
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (Brush brush = new SolidBrush(Color.Red))
			{
				using (Pen pen = new Pen(Color.Black, 2f))
				{
					using (Pen pen2 = new Pen(Color.Blue, 2f))
					{
						using (Brush brush2 = new SolidBrush(Color.Blue))
						{
							using (Pen pen3 = new Pen(Color.Green))
							{
								using (Brush brush3 = new SolidBrush(Color.Green))
								{
									for (int i = 0; i < this.points.Count; i++)
									{
										ShapePoint shapePoint = this.points[i];
										ShapePoint shapePoint2 = ((i < this.points.Count - 1) ? this.points[i + 1] : this.points[0]);
										Pen pen4 = ((this.point == shapePoint) ? pen2 : pen);
										if (shapePoint.Bezier)
										{
											e.Graphics.DrawBezier(pen4, shapePoint.GetPoint(), shapePoint.ControlPoint1.GetPoint(), shapePoint.ControlPoint2.GetPoint(), shapePoint2.GetPoint());
											e.Graphics.DrawLine(pen3, shapePoint.GetPoint(), shapePoint.ControlPoint1.GetPoint());
											e.Graphics.DrawLine(pen3, shapePoint2.GetPoint(), shapePoint.ControlPoint2.GetPoint());
											e.Graphics.FillEllipse((shapePoint.ControlPoint1 == this.point || shapePoint.ControlPoint1.Selected) ? brush2 : brush3, shapePoint.ControlPoint1.GetBounds(8));
											e.Graphics.FillEllipse((shapePoint.ControlPoint2 == this.point || shapePoint.ControlPoint2.Selected) ? brush2 : brush3, shapePoint.ControlPoint2.GetBounds(8));
										}
										else
										{
											e.Graphics.DrawLine((shapePoint == this.point) ? pen2 : pen, shapePoint.GetPoint(), shapePoint2.GetPoint());
										}
										e.Graphics.FillEllipse((shapePoint == this.point || shapePoint.Selected) ? brush2 : brush, shapePoint.GetBounds(8));
										e.Graphics.FillEllipse((shapePoint2 == this.point || shapePoint2.Selected) ? brush2 : brush, shapePoint2.GetBounds(8));
									}
									if (this.mouseDown)
									{
										rectangle = new Rectangle((this.downPoint.X < this.curPoint.X) ? this.downPoint.X : this.curPoint.X, (this.downPoint.Y < this.curPoint.Y) ? this.downPoint.Y : this.curPoint.Y, Math.Abs(this.downPoint.X - this.curPoint.X), Math.Abs(this.downPoint.Y - this.curPoint.Y));
										pen2.Width = 1f;
										e.Graphics.DrawRectangle(pen2, rectangle);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600E9FE RID: 59902 RVA: 0x00353C80 File Offset: 0x00351E80
		private void RadShapeEditorControl_Load(object sender, EventArgs e)
		{
			if (this.points.Count == 0)
			{
				this.Dimension = new Rectangle(base.ClientRectangle.X + 20, base.ClientRectangle.Y + 20, base.ClientRectangle.Width - 40, base.ClientRectangle.Height - 40);
				this.points.Add(new ShapePoint(this.Dimension.X, this.Dimension.Y));
				this.points.Add(new ShapePoint(this.Dimension.Right, this.Dimension.Y));
				this.points.Add(new ShapePoint(this.Dimension.Right, this.Dimension.Bottom));
				this.points.Add(new ShapePoint(this.Dimension.X, this.Dimension.Bottom));
			}
			if (this.propertyGrid != null)
			{
				this.propertyGrid.PropertyValueChanged += this.propertyGrid_PropertyValueChanged;
			}
		}

		// Token: 0x0600E9FF RID: 59903 RVA: 0x00353DC4 File Offset: 0x00351FC4
		private void RadShapeEditorControl_MouseDown(object sender, MouseEventArgs e)
		{
			this.mouseDown = true;
			this.downPoint = new Point(e.X, e.Y);
			this.curPoint = this.downPoint;
			this.point = null;
			foreach (ShapePoint shapePoint in this.points)
			{
				if (shapePoint.IsVisible(e.X, e.Y, 8))
				{
					this.pointType = RadShapeEditorControl.PointTypes.Point;
					this.point = shapePoint;
					break;
				}
				if (shapePoint.Bezier)
				{
					if (shapePoint.ControlPoint1.IsVisible(e.X, e.Y, 8))
					{
						this.pointType = RadShapeEditorControl.PointTypes.ControlPoint;
						this.point = shapePoint.ControlPoint1;
						break;
					}
					if (shapePoint.ControlPoint2.IsVisible(e.X, e.Y, 8))
					{
						this.pointType = RadShapeEditorControl.PointTypes.ControlPoint;
						this.point = shapePoint.ControlPoint2;
						break;
					}
				}
			}
			if (this.point == null)
			{
				for (int i = 0; i < this.points.Count; i++)
				{
					ShapePoint shapePoint2 = this.points[i];
					ShapePoint shapePoint3 = ((i < this.points.Count - 1) ? this.points[i + 1] : this.points[0]);
					if (shapePoint2.IsVisible(shapePoint3, new Point(e.X, e.Y), 3))
					{
						this.pointType = RadShapeEditorControl.PointTypes.Line;
						this.point = shapePoint2;
						break;
					}
				}
			}
			if (this.point != null)
			{
				this.propertyGrid.SelectedObject = this.point;
			}
			else
			{
				this.propertyGrid.SelectedObject = null;
			}
			this.Refresh();
			if (e.Button == MouseButtons.Left && (this.point == null || !this.point.Selected))
			{
				foreach (ShapePoint shapePoint4 in this.points)
				{
					shapePoint4.Selected = false;
					shapePoint4.ControlPoint1.Selected = false;
					shapePoint4.ControlPoint2.Selected = false;
				}
			}
			if (this.point != null)
			{
				this.mouseDown = false;
			}
			if (e.Button == MouseButtons.Right && this.point != null)
			{
				if (this.pointType == RadShapeEditorControl.PointTypes.Point && this.point is ShapePoint)
				{
					this.menuItemAnchorLeft.Checked = (this.point.Anchor & AnchorStyles.Left) != AnchorStyles.None;
					this.menuItemAnchorRight.Checked = (this.point.Anchor & AnchorStyles.Right) != AnchorStyles.None;
					this.menuItemAnchorTop.Checked = (this.point.Anchor & AnchorStyles.Top) != AnchorStyles.None;
					this.menuItemAnchorBottom.Checked = (this.point.Anchor & AnchorStyles.Bottom) != AnchorStyles.None;
					if (this.points.Count <= 2)
					{
						this.menuItemRemoveLine.Enabled = false;
						this.menuItemRemovePoint.Enabled = false;
					}
					this.menuItemLocked.Checked = this.point.Locked;
					if ((this.point as ShapePoint).Bezier)
					{
						this.contextMenuPoint.Items[1].Text = "Convert to Line";
					}
					else
					{
						this.contextMenuPoint.Items[1].Text = "Convert to Bezier Curve";
					}
					this.contextMenuPoint.Show(base.PointToScreen(new Point(e.X, e.Y)));
					return;
				}
				if (this.pointType == RadShapeEditorControl.PointTypes.Line)
				{
					if ((this.point as ShapePoint).Bezier)
					{
						this.contextMenuLine.Items[1].Text = "Convert to Line";
					}
					else
					{
						this.contextMenuLine.Items[1].Text = "Convert to Bezier Curve";
					}
					this.contextMenuLine.Show(base.PointToScreen(new Point(e.X, e.Y)));
				}
			}
		}

		// Token: 0x0600EA00 RID: 59904 RVA: 0x003541E0 File Offset: 0x003523E0
		private void RadShapeEditorControl_MouseMove(object sender, MouseEventArgs e)
		{
			this.oldCurPoint = this.curPoint;
			this.curPoint = new Point(e.X, e.Y);
			if (e.Button == MouseButtons.Left && this.oldCurPoint != this.curPoint)
			{
				if (this.point != null && this.pointType != RadShapeEditorControl.PointTypes.Line && !this.point.Locked)
				{
					this.point.X = (float)((e.X < 0) ? 0 : e.X);
					this.point.Y = (float)((e.Y < 0) ? 0 : e.Y);
					this.propertyGrid.Refresh();
				}
				if (!this.mouseDown)
				{
					int num = this.curPoint.X - this.oldCurPoint.X;
					int num2 = this.curPoint.Y - this.oldCurPoint.Y;
					foreach (ShapePoint shapePoint in this.points)
					{
						if (shapePoint != this.point && shapePoint.Selected && !shapePoint.Locked)
						{
							shapePoint.X += (float)num;
							shapePoint.Y += (float)num2;
						}
						if (shapePoint.Bezier)
						{
							if (shapePoint.ControlPoint1.Selected && !shapePoint.ControlPoint1.Locked)
							{
								shapePoint.ControlPoint1.X += (float)num;
								shapePoint.ControlPoint1.Y += (float)num2;
							}
							if (shapePoint.ControlPoint2.Selected && !shapePoint.ControlPoint2.Locked)
							{
								shapePoint.ControlPoint2.X += (float)num;
								shapePoint.ControlPoint2.Y += (float)num2;
							}
						}
					}
				}
				this.Refresh();
			}
		}

		// Token: 0x0600EA01 RID: 59905 RVA: 0x003543E8 File Offset: 0x003525E8
		private void RadShapeEditorControl_MouseUp(object sender, MouseEventArgs e)
		{
			if (this.mouseDown)
			{
				this.mouseDown = false;
				Rectangle rectangle = new Rectangle((this.downPoint.X < this.curPoint.X) ? this.downPoint.X : this.curPoint.X, (this.downPoint.Y < this.curPoint.Y) ? this.downPoint.Y : this.curPoint.Y, Math.Abs(this.downPoint.X - this.curPoint.X), Math.Abs(this.downPoint.Y - this.curPoint.Y));
				foreach (ShapePoint shapePoint in this.points)
				{
					shapePoint.Selected = this.point == null && rectangle.Contains(shapePoint.GetPoint());
					if (shapePoint.Bezier)
					{
						shapePoint.ControlPoint1.Selected = this.point == null && rectangle.Contains(shapePoint.ControlPoint1.GetPoint());
						shapePoint.ControlPoint2.Selected = this.point == null && rectangle.Contains(shapePoint.ControlPoint2.GetPoint());
					}
					else
					{
						shapePoint.ControlPoint1.Selected = false;
						shapePoint.ControlPoint2.Selected = false;
					}
				}
				this.Refresh();
			}
		}

		// Token: 0x0600EA02 RID: 59906 RVA: 0x00354584 File Offset: 0x00352784
		private void propertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
		{
			if (this.propertyGrid.SelectedObject is ShapePoint)
			{
				int num = this.points.IndexOf(this.point as ShapePoint);
				this.points[num] = this.propertyGrid.SelectedObject as ShapePoint;
				this.point = this.points[num];
			}
			this.Refresh();
		}

		// Token: 0x0600EA03 RID: 59907 RVA: 0x003545EE File Offset: 0x003527EE
		private void menuItemAnchorLeft_Click(object sender, EventArgs e)
		{
			this.point.Anchor ^= AnchorStyles.Left;
			this.propertyGrid.Refresh();
		}

		// Token: 0x0600EA04 RID: 59908 RVA: 0x0035460E File Offset: 0x0035280E
		private void menuItemAnchorRight_Click(object sender, EventArgs e)
		{
			this.point.Anchor ^= AnchorStyles.Right;
			this.propertyGrid.Refresh();
		}

		// Token: 0x0600EA05 RID: 59909 RVA: 0x0035462E File Offset: 0x0035282E
		private void menuItemAnchorTop_Click(object sender, EventArgs e)
		{
			this.point.Anchor ^= AnchorStyles.Top;
			this.propertyGrid.Refresh();
		}

		// Token: 0x0600EA06 RID: 59910 RVA: 0x0035464E File Offset: 0x0035284E
		private void menuItemAnchorBottom_Click(object sender, EventArgs e)
		{
			this.point.Anchor ^= AnchorStyles.Bottom;
			this.propertyGrid.Refresh();
		}

		// Token: 0x0600EA07 RID: 59911 RVA: 0x0035466E File Offset: 0x0035286E
		private void menuItemRemoveLine_Click(object sender, EventArgs e)
		{
			if (this.points.Count > 2)
			{
				this.points.Remove(this.point as ShapePoint);
				this.point = null;
				this.propertyGrid.SelectedObject = null;
				this.Refresh();
			}
		}

		// Token: 0x0600EA08 RID: 59912 RVA: 0x003546AE File Offset: 0x003528AE
		private void menuItemRemovePoint_Click(object sender, EventArgs e)
		{
			if (this.points.Count > 2)
			{
				this.points.Remove(this.point as ShapePoint);
				this.point = null;
				this.propertyGrid.SelectedObject = null;
				this.Refresh();
			}
		}

		// Token: 0x0600EA09 RID: 59913 RVA: 0x003546F0 File Offset: 0x003528F0
		private void menuItemConvert_Click(object sender, EventArgs e)
		{
			(this.point as ShapePoint).Bezier = !(this.point as ShapePoint).Bezier;
			if ((this.point as ShapePoint).Bezier)
			{
				int num = this.points.IndexOf(this.point as ShapePoint) + 1;
				if (num >= this.points.Count)
				{
					num = 0;
				}
				ShapePoint shapePoint = this.points[num];
				(this.point as ShapePoint).CreateBezier(shapePoint);
			}
			this.propertyGrid.Refresh();
			this.Refresh();
		}

		// Token: 0x0600EA0A RID: 59914 RVA: 0x0035478C File Offset: 0x0035298C
		private void menuItemAddPoint_Click(object sender, EventArgs e)
		{
			int num = this.points.IndexOf(this.point as ShapePoint) + 1;
			if (num >= this.points.Count)
			{
				num = 0;
			}
			this.points.Insert(num, new ShapePoint(this.downPoint.X, this.downPoint.Y));
			this.point = this.points[num];
			this.propertyGrid.SelectedObject = this.point;
			this.Refresh();
		}

		// Token: 0x0600EA0B RID: 59915 RVA: 0x00354814 File Offset: 0x00352A14
		private void menuItemLeftTopCorner_Click(object sender, EventArgs e)
		{
			this.point.X = (float)this.dimension.X;
			this.point.Y = (float)this.dimension.Y;
			this.point.Anchor = AnchorStyles.Top | AnchorStyles.Left;
			this.point.Locked = true;
			this.Refresh();
		}

		// Token: 0x0600EA0C RID: 59916 RVA: 0x00354870 File Offset: 0x00352A70
		private void menuItemRightTopCorner_Click(object sender, EventArgs e)
		{
			this.point.X = (float)this.dimension.Right;
			this.point.Y = (float)this.dimension.Y;
			this.point.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			this.point.Locked = true;
			this.Refresh();
		}

		// Token: 0x0600EA0D RID: 59917 RVA: 0x003548CC File Offset: 0x00352ACC
		private void menuItemLeftBottomCorner_Click(object sender, EventArgs e)
		{
			this.point.X = (float)this.dimension.X;
			this.point.Y = (float)this.dimension.Bottom;
			this.point.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			this.point.Locked = true;
			this.Refresh();
		}

		// Token: 0x0600EA0E RID: 59918 RVA: 0x00354928 File Offset: 0x00352B28
		private void menuItemRightBottomCorner_Click(object sender, EventArgs e)
		{
			this.point.X = (float)this.dimension.Right;
			this.point.Y = (float)this.dimension.Bottom;
			this.point.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			this.point.Locked = true;
			this.Refresh();
		}

		// Token: 0x0600EA0F RID: 59919 RVA: 0x00354982 File Offset: 0x00352B82
		private void menuItemLocked_Click(object sender, EventArgs e)
		{
			this.point.Locked = !this.point.Locked;
		}

		// Token: 0x0600EA10 RID: 59920 RVA: 0x003549A0 File Offset: 0x00352BA0
		public CustomShape GetShape()
		{
			CustomShape customShape = new CustomShape();
			customShape.Dimension = this.Dimension;
			foreach (ShapePoint shapePoint in this.Points)
			{
				customShape.Points.Add(shapePoint);
			}
			return customShape;
		}

		// Token: 0x04004347 RID: 17223
		public PropertyGrid propertyGrid;

		// Token: 0x04004348 RID: 17224
		private ShapePoint[] dimensionPoints;

		// Token: 0x04004349 RID: 17225
		private ShapePointBase point;

		// Token: 0x0400434A RID: 17226
		private RadShapeEditorControl.PointTypes pointType;

		// Token: 0x0400434B RID: 17227
		private Point downPoint;

		// Token: 0x0400434C RID: 17228
		private Point curPoint;

		// Token: 0x0400434D RID: 17229
		private Point oldCurPoint;

		// Token: 0x0400434E RID: 17230
		private bool mouseDown;

		// Token: 0x0400434F RID: 17231
		private List<ShapePoint> points = new List<ShapePoint>();

		// Token: 0x04004350 RID: 17232
		private Rectangle dimension = new Rectangle(10, 10, 100, 100);

		// Token: 0x0200176E RID: 5998
		private enum PointTypes
		{
			// Token: 0x04004365 RID: 17253
			Point,
			// Token: 0x04004366 RID: 17254
			ControlPoint,
			// Token: 0x04004367 RID: 17255
			Line
		}
	}
}
