using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000392 RID: 914
	internal class TableLayoutPanelResizeGlyph : Glyph
	{
		// Token: 0x0600254A RID: 9546 RVA: 0x000E99F0 File Offset: 0x000E7BF0
		internal TableLayoutPanelResizeGlyph(Rectangle controlBounds, TableLayoutStyle style, Cursor hitTestCursor, Behavior behavior)
			: base(behavior)
		{
			this.bounds = controlBounds;
			this.hitTestCursor = hitTestCursor;
			this.style = style;
			if (style is ColumnStyle)
			{
				this.type = TableLayoutPanelResizeGlyph.TableLayoutResizeType.Column;
				return;
			}
			this.type = TableLayoutPanelResizeGlyph.TableLayoutResizeType.Row;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x000E9A26 File Offset: 0x000E7C26
		public override Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x000E9A2E File Offset: 0x000E7C2E
		public TableLayoutStyle Style
		{
			get
			{
				return this.style;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000E9A36 File Offset: 0x000E7C36
		public TableLayoutPanelResizeGlyph.TableLayoutResizeType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000E9A3E File Offset: 0x000E7C3E
		public override Cursor GetHitTest(Point p)
		{
			if (this.bounds.Contains(p))
			{
				return this.hitTestCursor;
			}
			return null;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00003937 File Offset: 0x00001B37
		public override void Paint(PaintEventArgs pe)
		{
		}

		// Token: 0x04001B33 RID: 6963
		private Rectangle bounds;

		// Token: 0x04001B34 RID: 6964
		private Cursor hitTestCursor;

		// Token: 0x04001B35 RID: 6965
		private TableLayoutStyle style;

		// Token: 0x04001B36 RID: 6966
		private TableLayoutPanelResizeGlyph.TableLayoutResizeType type;

		// Token: 0x020005AB RID: 1451
		public enum TableLayoutResizeType
		{
			// Token: 0x040022AC RID: 8876
			Column,
			// Token: 0x040022AD RID: 8877
			Row
		}
	}
}
