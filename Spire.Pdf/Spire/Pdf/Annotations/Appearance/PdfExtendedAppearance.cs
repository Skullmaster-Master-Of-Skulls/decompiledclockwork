using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations.Appearance
{
	/// <summary>
	/// Represents extended appearance of the annotation. It has two states such as On state and Off state.
	/// </summary>
	// Token: 0x02000D34 RID: 3380
	public class PdfExtendedAppearance : sprℓ
	{
		/// <summary>
		/// Gets the normal appearance of the annotation.
		/// </summary>
		/// <value>The  object specifies the normal appearance of the annotation.</value>
		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06006662 RID: 26210 RVA: 0x0052B7B0 File Offset: 0x0052A7B0
		public PdfAppearanceState Normal
		{
			get
			{
				int num = 19;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0080;
					case 2:
						this.ᜀ = new PdfAppearanceState();
						this.ᜃ.ᜁ(PdfNamedAction.b("\udf90", num), new spr\u1736(this.ᜀ));
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜀ != null)
					{
						goto IL_009E;
					}
					num2 = 2;
				}
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				IL_009E:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the appearance when mouse is hovered.
		/// </summary>
		/// <value>The  object specifies the annotation appearance when the mouse is hovered on it.</value>
		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06006663 RID: 26211 RVA: 0x0052B864 File Offset: 0x0052A864
		public PdfAppearanceState MouseHover
		{
			get
			{
				int num = 13;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜂ = new PdfAppearanceState();
						this.ᜃ.ᜁ(PdfNamedAction.b("\ud98a", num), new spr\u1736(this.ᜂ));
						num2 = 2;
						continue;
					case 2:
						goto IL_0080;
					}
					if (true)
					{
					}
					if (this.ᜂ != null)
					{
						goto IL_009E;
					}
					num2 = 0;
				}
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				IL_009E:
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the pressed state annotation.
		/// </summary>
		/// <value>The appearance in pressed state.</value>
		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06006664 RID: 26212 RVA: 0x0052B918 File Offset: 0x0052A918
		public PdfAppearanceState Pressed
		{
			get
			{
				int num = 6;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0078;
					case 2:
						this.ᜁ = new PdfAppearanceState();
						this.ᜃ.ᜁ(PdfNamedAction.b("삃", num), new spr\u1736(this.ᜁ));
						num2 = 1;
						continue;
					}
					if (this.ᜁ != null)
					{
						goto IL_009E;
					}
					num2 = 2;
				}
				IL_0078:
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
				IL_009E:
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06006666 RID: 26214 RVA: 0x0052B9EC File Offset: 0x0052A9EC
		spr\u23E2 sprℓ.Element
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜃ;
			}
		}

		// Token: 0x04004D12 RID: 19730
		private PdfAppearanceState ᜀ;

		// Token: 0x04004D13 RID: 19731
		private int[] \u2593\u008F\u00AC\u0093;

		// Token: 0x04004D14 RID: 19732
		private PdfAppearanceState ᜁ;

		// Token: 0x04004D15 RID: 19733
		private bool[] \u25D9\u00A1\u009D\u00B0;

		// Token: 0x04004D16 RID: 19734
		private PdfAppearanceState ᜂ;

		// Token: 0x04004D17 RID: 19735
		private spr\u1C3E ᜃ = new spr\u1C3E();
	}
}
