using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000386 RID: 902
	internal class MiniLockedBorderGlyph : SelectionGlyphBase
	{
		// Token: 0x06002505 RID: 9477 RVA: 0x000E64EA File Offset: 0x000E46EA
		internal MiniLockedBorderGlyph(Rectangle controlBounds, SelectionBorderGlyphType type, Behavior behavior, bool primarySelection)
			: base(behavior)
		{
			this.InitializeGlyph(controlBounds, type, primarySelection);
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000E6500 File Offset: 0x000E4700
		private void InitializeGlyph(Rectangle controlBounds, SelectionBorderGlyphType type, bool primarySelection)
		{
			this.hitTestCursor = Cursors.Default;
			this.rules = SelectionRules.None;
			int num = 1;
			this.type = type;
			this.bounds = DesignerUtils.GetBoundsForSelectionType(controlBounds, type, num);
			this.hitBounds = this.bounds;
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000E6542 File Offset: 0x000E4742
		public override void Paint(PaintEventArgs pe)
		{
			pe.Graphics.FillRectangle(new SolidBrush(SystemColors.ControlText), this.bounds);
		}

		// Token: 0x04001AD7 RID: 6871
		private SelectionBorderGlyphType type;
	}
}
