using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Represents a single user interface (UI) entity managed by an <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" />.</summary>
	// Token: 0x0200037F RID: 895
	public abstract class Glyph
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> class.</summary>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />. Can be <see langword="null" />.</param>
		// Token: 0x060024EB RID: 9451 RVA: 0x000E5FFC File Offset: 0x000E41FC
		protected Glyph(Behavior behavior)
		{
			this.behavior = behavior;
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />, or <see langword="null" /> if there is no behavior.</returns>
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060024EC RID: 9452 RVA: 0x000E600B File Offset: 0x000E420B
		public virtual Behavior Behavior
		{
			get
			{
				return this.behavior;
			}
		}

		/// <summary>Gets the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> representing the bounds of the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</returns>
		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x0009B807 File Offset: 0x00099A07
		public virtual Rectangle Bounds
		{
			get
			{
				return Rectangle.Empty;
			}
		}

		/// <summary>Provides hit test logic.</summary>
		/// <param name="p">A point to hit-test.</param>
		/// <returns>A <see cref="T:System.Windows.Forms.Cursor" /> if the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated with <paramref name="p" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x060024EE RID: 9454
		public abstract Cursor GetHitTest(Point p);

		/// <summary>Provides paint logic.</summary>
		/// <param name="pe">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
		// Token: 0x060024EF RID: 9455
		public abstract void Paint(PaintEventArgs pe);

		/// <summary>Changes the <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
		/// <param name="behavior">A <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> to associate with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</param>
		// Token: 0x060024F0 RID: 9456 RVA: 0x000E6013 File Offset: 0x000E4213
		protected void SetBehavior(Behavior behavior)
		{
			this.behavior = behavior;
		}

		// Token: 0x04001AC7 RID: 6855
		private Behavior behavior;
	}
}
