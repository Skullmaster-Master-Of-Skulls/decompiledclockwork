using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents base class for link annotations with associated action.
	/// </summary>
	// Token: 0x020000B6 RID: 182
	public abstract class PdfActionLinkAnnotation : PdfLinkAnnotation
	{
		/// <summary>
		/// Gets or sets the action for the link annotation.
		/// </summary>
		/// <value>The action to be executed when the link is activated.</value>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0009CD70 File Offset: 0x0009BD70
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x0009CDB4 File Offset: 0x0009BDB4
		public virtual PdfAction Action
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				int num = 14;
				if (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜀ = value;
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("춋\ued8d\ue48fﮑﮓ\uf895", num));
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		// Token: 0x0600068F RID: 1679 RVA: 0x0009CE18 File Offset: 0x0009BE18
		public PdfActionLinkAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">Bounds specifies the location of the drawn text.</param>
		/// <param name="action">The  specifies an action to be executed when the link is activated.</param>
		// Token: 0x06000690 RID: 1680 RVA: 0x0009CE2C File Offset: 0x0009BE2C
		public PdfActionLinkAnnotation(RectangleF rectangle, PdfAction action)
		{
			int num = 4;
			base..ctor(rectangle);
			if (action == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue381\ue783\uf285\ue187\ue589\ue28b", num));
			}
			this.ᜀ = action;
		}

		// Token: 0x04000627 RID: 1575
		private float \u2609\u00A7\u009B\u0090;

		// Token: 0x04000628 RID: 1576
		private int \u25D9\u0091\u0086ª;

		// Token: 0x04000629 RID: 1577
		private byte \u2593\u0080\u00A6\u009B;

		// Token: 0x0400062A RID: 1578
		private new PdfAction ᜀ;
	}
}
