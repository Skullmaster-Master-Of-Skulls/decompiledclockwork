using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Associates a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> with its control.</summary>
	// Token: 0x02000376 RID: 886
	public class ControlBodyGlyph : ComponentGlyph
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.ControlBodyGlyph" /> class.</summary>
		/// <param name="bounds">A <see cref="T:System.Drawing.Rectangle" /> that represents the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="cursor">A <see cref="T:System.Windows.Forms.Cursor" /> that represents the cursor to display when the mouse pointer is over the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="relatedComponent">The component with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		/// <param name="designer">A <see cref="T:System.Windows.Forms.Design.ControlDesigner" /> with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		// Token: 0x0600247A RID: 9338 RVA: 0x000E1E05 File Offset: 0x000E0005
		public ControlBodyGlyph(Rectangle bounds, Cursor cursor, IComponent relatedComponent, ControlDesigner designer)
			: base(relatedComponent, new ControlDesigner.TransparentBehavior(designer))
		{
			this.bounds = bounds;
			this.hitTestCursor = cursor;
			this.component = relatedComponent;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.ControlBodyGlyph" /> class.</summary>
		/// <param name="bounds">A <see cref="T:System.Drawing.Rectangle" /> that represents the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="cursor">A <see cref="T:System.Windows.Forms.Cursor" /> that represents the cursor to display when the mouse pointer is over the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		/// <param name="relatedComponent">The component with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		// Token: 0x0600247B RID: 9339 RVA: 0x000E1E2A File Offset: 0x000E002A
		public ControlBodyGlyph(Rectangle bounds, Cursor cursor, IComponent relatedComponent, Behavior behavior)
			: base(relatedComponent, behavior)
		{
			this.bounds = bounds;
			this.hitTestCursor = cursor;
			this.component = relatedComponent;
		}

		/// <summary>Indicates whether a mouse click at the specified point should be handled by the <see cref="T:System.Windows.Forms.Design.Behavior.ControlBodyGlyph" />.</summary>
		/// <param name="p">A point to hit test.</param>
		/// <returns>A <see cref="T:System.Windows.Forms.Cursor" /> if the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated with <paramref name="p" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x0600247C RID: 9340 RVA: 0x000E1E4C File Offset: 0x000E004C
		public override Cursor GetHitTest(Point p)
		{
			bool flag = !(this.component is Control) || ((Control)this.component).Visible;
			if (flag && this.bounds.Contains(p))
			{
				return this.hitTestCursor;
			}
			return null;
		}

		/// <summary>Gets the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> representing the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</returns>
		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x000E1E93 File Offset: 0x000E0093
		public override Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x04001A6A RID: 6762
		private Rectangle bounds;

		// Token: 0x04001A6B RID: 6763
		private Cursor hitTestCursor;

		// Token: 0x04001A6C RID: 6764
		private IComponent component;
	}
}
