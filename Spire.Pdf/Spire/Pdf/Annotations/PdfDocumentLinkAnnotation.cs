using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents annotation object with holds link on another location within a document.
	/// </summary>
	// Token: 0x020000BC RID: 188
	public class PdfDocumentLinkAnnotation : PdfLinkAnnotation
	{
		/// <summary>
		/// Gets or sets the destination of the annotation.
		/// </summary>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0009DEAC File Offset: 0x0009CEAC
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0009DEF0 File Offset: 0x0009CEF0
		public PdfDestination Destination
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
				int num = 5;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0042;
					case 1:
						this.ᜀ = value;
						num2 = 2;
						continue;
					case 2:
						goto IL_005B;
					case 4:
						if (this.ᜀ != value)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					if (value == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 4;
					}
				}
				IL_0042:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005B:
					break;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("잂\ue084\uf486ﶈ\ue28a\ue38c\uee8e\ue590朗杖練", num));
				}
			}
		}

		/// <summary>
		/// Initializes new  instance.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		// Token: 0x060006B7 RID: 1719 RVA: 0x0009DFA8 File Offset: 0x0009CFA8
		public PdfDocumentLinkAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		/// <summary>
		/// Initializes new  instance.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="destination">Destination of the annotation.</param>
		// Token: 0x060006B8 RID: 1720 RVA: 0x0009DFBC File Offset: 0x0009CFBC
		public PdfDocumentLinkAnnotation(RectangleF rectangle, PdfDestination destination)
		{
			int num = 1;
			base..ctor(rectangle);
			if (destination == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("᭾\ue480\uf082\uf184\uee86\ue788\uea8a歷\ue68eﺐﶒ", num));
			}
			this.Destination = destination;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0009DFFC File Offset: 0x0009CFFC
		protected override void Save()
		{
			int num = 7;
			for (;;)
			{
				base.Save();
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜀ != null)
						{
							num2 = 1;
							continue;
						}
						return;
					case 1:
						base.Dictionary.ᜀ(PdfNamedAction.b("솄\ue286愈ﾊ", num), this.ᜀ);
						num2 = 2;
						continue;
					case 2:
						goto IL_0064;
					}
					break;
				}
			}
			IL_0064:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
		}

		// Token: 0x04000647 RID: 1607
		private bool \u2460\u009C\u00A2\u0081;

		// Token: 0x04000648 RID: 1608
		private bool \u2609\u00A0\u0085\u00A3;

		// Token: 0x04000649 RID: 1609
		private byte \u25D8\u008D\u008E\u0082;

		// Token: 0x0400064A RID: 1610
		private new PdfDestination ᜀ;
	}
}
