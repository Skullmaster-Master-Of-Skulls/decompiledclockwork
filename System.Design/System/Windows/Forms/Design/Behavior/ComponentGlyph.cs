using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Associates a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> with its component.</summary>
	// Token: 0x02000377 RID: 887
	public class ComponentGlyph : Glyph
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.ComponentGlyph" /> class.</summary>
		/// <param name="relatedComponent">The component with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		/// <param name="behavior">The <see cref="T:System.Windows.Forms.Design.Behavior.Behavior" /> with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		// Token: 0x0600247E RID: 9342 RVA: 0x000E1E9B File Offset: 0x000E009B
		public ComponentGlyph(IComponent relatedComponent, Behavior behavior)
			: base(behavior)
		{
			this.relatedComponent = relatedComponent;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.ComponentGlyph" /> class.</summary>
		/// <param name="relatedComponent">The component with which the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated.</param>
		// Token: 0x0600247F RID: 9343 RVA: 0x000E1EAB File Offset: 0x000E00AB
		public ComponentGlyph(IComponent relatedComponent)
			: base(null)
		{
			this.relatedComponent = relatedComponent;
		}

		/// <summary>Gets the component that is associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> .</summary>
		/// <returns>An <see cref="T:System.ComponentModel.IComponent" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</returns>
		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002480 RID: 9344 RVA: 0x000E1EBB File Offset: 0x000E00BB
		public IComponent RelatedComponent
		{
			get
			{
				return this.relatedComponent;
			}
		}

		/// <summary>Indicates whether a mouse click at the specified point should be handled by the <see cref="T:System.Windows.Forms.Design.Behavior.ComponentGlyph" />.</summary>
		/// <param name="p">A point to hit-test.</param>
		/// <returns>A <see cref="T:System.Windows.Forms.Cursor" /> if the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is associated with <paramref name="p" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x06002481 RID: 9345 RVA: 0x00003598 File Offset: 0x00001798
		public override Cursor GetHitTest(Point p)
		{
			return null;
		}

		/// <summary>Provides paint logic.</summary>
		/// <param name="pe">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> containing the <see cref="P:System.Windows.Forms.Design.Behavior.BehaviorService.AdornerWindowGraphics" /> of the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" />.</param>
		// Token: 0x06002482 RID: 9346 RVA: 0x00003937 File Offset: 0x00001B37
		public override void Paint(PaintEventArgs pe)
		{
		}

		// Token: 0x04001A6D RID: 6765
		private IComponent relatedComponent;
	}
}
