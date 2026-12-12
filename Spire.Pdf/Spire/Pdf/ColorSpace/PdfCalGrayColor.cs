using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a calibrated gray color, based on a CalGray colorspace. 
	/// </summary>
	// Token: 0x02000E13 RID: 3603
	public class PdfCalGrayColor : PdfComplexColor
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The color space.</param>
		// Token: 0x06006B1B RID: 27419 RVA: 0x0056BFD4 File Offset: 0x0056AFD4
		public PdfCalGrayColor(PdfColorSpaces colorspace)
			: base(colorspace)
		{
		}

		/// <summary>
		/// Gets or sets the gray level for this color. 
		/// </summary>
		/// <value>The gray level of this color.</value>
		/// <remarks>The acceptable range for this value is [0.0 1.0]. 
		/// 0.0 means the darkest color that can be achieved, and 1.0 means the lightest color. </remarks>
		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06006B1C RID: 27420 RVA: 0x0056BFE8 File Offset: 0x0056AFE8
		// (set) Token: 0x06006B1D RID: 27421 RVA: 0x0056C02C File Offset: 0x0056B02C
		public double Gray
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
				int num = 0;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 1:
						goto IL_0061;
					case 2:
						if (value > 1.0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00AD;
					case 3:
						goto IL_00AB;
					}
					if (value < 0.0)
					{
						break;
					}
					num2 = 1;
				}
				IL_006D:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("㥽\uf27f\ue381ﶃ", num), PdfNamedAction.b("㥽\uf27f\ue381ﶃꚅ\ue487\uef89懲\ueb8dﲏ늑煉\ue395\ueb97\uee99벛ﲝ얟芡욣쎥\udca7\udda9즫쮭\udeaf銱蒳隵\ud9b7풹\ud8bb麽\uf1bf", num));
				IL_00AB:
				goto IL_006D;
				IL_00AD:
				this.ᜀ = value;
			}
		}

		// Token: 0x04005512 RID: 21778
		private float \u2593\u008E\u00A0\u0094;

		// Token: 0x04005513 RID: 21779
		private byte[] \u2460\u00AF\u0091\u0088;

		// Token: 0x04005514 RID: 21780
		private double ᜀ;
	}
}
