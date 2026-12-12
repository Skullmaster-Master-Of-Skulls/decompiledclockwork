using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents an ICC color, based on an ICC colorspace.
	/// </summary>
	// Token: 0x02000E18 RID: 3608
	public class PdfICCColor : PdfComplexColor
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The colorspace.</param>
		// Token: 0x06006B3B RID: 27451 RVA: 0x0056CF44 File Offset: 0x0056BF44
		public PdfICCColor(PdfColorSpaces colorspace)
			: base(colorspace)
		{
			this.ᜁ = colorspace as PdfICCColorSpace;
		}

		/// <summary>
		/// Gets or sets the color components. 
		/// </summary>
		/// <value>An array of values that describe the color in the ICC colorspace. </value>
		/// <remarks>The length of this array must match the value of ColorComponents property on the underlying ICC colorspace. </remarks>
		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06006B3C RID: 27452 RVA: 0x0056CF64 File Offset: 0x0056BF64
		// (set) Token: 0x06006B3D RID: 27453 RVA: 0x0056CFA8 File Offset: 0x0056BFA8
		public double[] ColorComponents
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
				int num = 10;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0062;
					case 1:
					{
						PdfICCColorSpace pdfICCColorSpace;
						if (value.Length != (int)pdfICCColorSpace.ColorComponents)
						{
							num2 = 3;
							continue;
						}
						goto IL_00D7;
					}
					case 3:
						goto IL_00B3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					if (value == null)
					{
						num2 = 0;
					}
					else
					{
						PdfICCColorSpace pdfICCColorSpace = base.ColorSpace as PdfICCColorSpace;
						num2 = 1;
					}
				}
				IL_0062:
				throw new ArgumentNullException(PdfNamedAction.b("쮇\ue589\ue08b\ue18d\ue28f톑ﮓﮕ\ue897\uf599\uf29bﮝ캟횡힣", num), PdfNamedAction.b("쮇\ue589\ue08b\ue18d\ue28f톑ﮓﮕ\ue897\uf599\uf29bﮝ캟횡힣蚥즧\ud8a9\udeab쾭즯銱ힳힵ횷풹펻쪽\ue0bfꃁꇃ\ue6c5ꛇ뿉ꃋꋍﻏ", num));
				IL_00B3:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쮇\ue589\ue08b\ue18d\ue28f톑ﮓﮕ\ue897\uf599\uf29bﮝ캟횡힣", num), PdfNamedAction.b("즇\uf889ﺋ\uef8d\ue98f늑\uf893\uf395\uf697ﶙ\ue89b\uf69d肟쾡톣향\udca7誩솫쾭쒯톱\udcb3隵첷특\ud9bb麽꺿럁꧃꓅귇룉\ueccbꇍ뛏\uf2d1럓맕듗뗙껛ﻝ菟跡解雥蟧蓩觫胭蓯臱퓳鋵鷷鳹闻都旿昁␃椅昇⨉砋昍甏㈑愓砕簗缙減爝够䬡䨣䄥\u0827挩漫洭\u102f儱嬳娵圷䠹伻丽ℿ⅁⅃桅", num));
				IL_00D7:
				this.ᜀ = value;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06006B3E RID: 27454 RVA: 0x0056D094 File Offset: 0x0056C094
		internal PdfICCColorSpace ColorSpaces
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
				return this.ᜁ;
			}
		}

		// Token: 0x04005530 RID: 21808
		private byte \u25D9\u008B\u0092\u009F;

		// Token: 0x04005531 RID: 21809
		private double[] ᜀ;

		// Token: 0x04005532 RID: 21810
		private float \u2609\u0082\u0085\u008E;

		// Token: 0x04005533 RID: 21811
		private float[] \u2609\u00A8\u00A2\u0093;

		// Token: 0x04005534 RID: 21812
		private byte[] \u2593\u00AD\u00A5\u00AF;

		// Token: 0x04005535 RID: 21813
		private PdfICCColorSpace ᜁ;
	}
}
