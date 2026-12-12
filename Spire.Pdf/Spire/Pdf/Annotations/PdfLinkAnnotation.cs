using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the base class for link annotations.
	/// </summary>
	// Token: 0x020000B5 RID: 181
	public abstract class PdfLinkAnnotation : PdfAnnotation
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0009CB04 File Offset: 0x0009BB04
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0009CB48 File Offset: 0x0009BB48
		public PdfHighlightMode HighlightMode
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
				int num = 9;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
				string text = this.ᜀ(this.ᜀ);
				base.Dictionary.ᜀ(PdfNamedAction.b("쾆", num), text);
			}
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		// Token: 0x06000689 RID: 1673 RVA: 0x0009CBBC File Offset: 0x0009BBBC
		public PdfLinkAnnotation()
		{
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		// Token: 0x0600068A RID: 1674 RVA: 0x0009CBD0 File Offset: 0x0009BBD0
		public PdfLinkAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0009CBE4 File Offset: 0x0009BBE4
		protected override void Initialize()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("\udb87ﾉ\uee8b揄\ue98f\ue291\uf193", num), new spr\u2017(PdfNamedAction.b("쒇\ue389\ue28b\ue58d", num)));
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0009CC5C File Offset: 0x0009BC5C
		private string ᜀ(PdfHighlightMode A_0)
		{
			int num = 9;
			string text;
			for (;;)
			{
				text = null;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DE;
					case 1:
						goto IL_0070;
					case 2:
						return text;
					case 3:
						goto IL_00B8;
					case 4:
						goto IL_008F;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 6:
						switch (A_0)
						{
						case PdfHighlightMode.NoHighlighting:
							text = PdfNamedAction.b("즆", num);
							num2 = 4;
							continue;
						case PdfHighlightMode.Invert:
							text = PdfNamedAction.b("캆", num);
							num2 = 2;
							continue;
						case PdfHighlightMode.Outline:
							text = PdfNamedAction.b("좆", num);
							num2 = 1;
							continue;
						case PdfHighlightMode.Push:
							text = PdfNamedAction.b("힆", num);
							num2 = 0;
							continue;
						default:
							num2 = 5;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0070:
			IL_008F:
			IL_00B8:
			return text;
			IL_00DE:
			if (true)
			{
			}
			return text;
		}

		// Token: 0x04000624 RID: 1572
		private long \u2609\u00A2\u00A3\u0082;

		// Token: 0x04000625 RID: 1573
		private bool[] \u2609\u007F\u0081\u008D;

		// Token: 0x04000626 RID: 1574
		private new PdfHighlightMode ᜀ;
	}
}
