using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a calibrated RGB color, based on a CalRGB colorspace. 
	/// </summary>
	// Token: 0x02000E11 RID: 3601
	public class PdfCalRGBColor : PdfComplexColor
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The colorspace</param>
		// Token: 0x06006B0D RID: 27405 RVA: 0x0056B90C File Offset: 0x0056A90C
		public PdfCalRGBColor(PdfColorSpaces colorspace)
			: base(colorspace)
		{
		}

		/// <summary>
		/// Gets or sets the Blue value.
		/// </summary>
		/// <value>The blue level of this color.</value>
		/// <remarks>The acceptable range for this value is [0.0 1.0]. 0.0 means the darkest color that can be achieved, and 1.0 means the lightest. </remarks>
		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06006B0E RID: 27406 RVA: 0x0056B920 File Offset: 0x0056A920
		// (set) Token: 0x06006B0F RID: 27407 RVA: 0x0056B964 File Offset: 0x0056A964
		public double Blue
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
				return this.ᜂ;
			}
			set
			{
				int num = 18;
				int num2 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B3;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (value > 1.0)
							{
								num2 = 3;
								continue;
							}
							goto IL_00B3;
						case 1:
							num2 = 0;
							continue;
						case 3:
							goto IL_00B1;
						}
						if (value < 0.0)
						{
							goto IL_006D;
						}
						num2 = 1;
						break;
					}
				}
				IL_006D:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("튏ﺑ\ue193\uf395", num), PdfNamedAction.b("튏ﺑ\ue193\uf395뢗\uf699鍊\ue89d얟캡蒣쮥\udda7\ud9a9\ud8ab躭튯ힱ钳풵\uddb7캹쮻\udbbdꖿ곁\ue4c3\uf6c5\ue8c7ꯉꋋ\uaacd\uf0cf\ue3d1", num));
				IL_00B1:
				goto IL_006D;
				IL_00B3:
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the green level for this color. 
		/// </summary>
		/// <value>The green level of this color. </value>
		/// <remarks>The acceptable range for this value is [0.0 1.0]. 0.0 means the darkest color that can be achieved, and 1.0 means the lightest color. </remarks>
		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06006B10 RID: 27408 RVA: 0x0056BA2C File Offset: 0x0056AA2C
		// (set) Token: 0x06006B11 RID: 27409 RVA: 0x0056BA70 File Offset: 0x0056AA70
		public double Green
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
			set
			{
				int num = 1;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value <= 1.0)
						{
							goto IL_00B0;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 1:
						num2 = 0;
						continue;
					case 3:
						goto IL_00AE;
					}
					if (value < 0.0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0049:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("㡾\uf380\ue682\ue084\ue986", num), PdfNamedAction.b("㡾\uf380\ue682\ue084\ue986ꦈ\ue78a\ue88c年\uf490ﾒ떔殺\uec98\ue89a\ue99c뾞쎠욢薤얦첨\udfaa\udaac쪮풰\uddb2閴螶馸\udaba펼\udbbe\ue1c0\uf2c2", num));
				IL_00AE:
				goto IL_0049;
				IL_00B0:
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the red level for this color.
		/// </summary>
		/// <value>The red level of this color.</value>
		/// <remarks>The acceptable range for this value is [0.0 1.0]. 0.0 means the darkest color that can be achieved, and 1.0 means the lightest color. </remarks>
		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06006B12 RID: 27410 RVA: 0x0056BB34 File Offset: 0x0056AB34
		// (set) Token: 0x06006B13 RID: 27411 RVA: 0x0056BB78 File Offset: 0x0056AB78
		public double Red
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
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value <= 1.0)
						{
							goto IL_00B0;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 2:
						num2 = 1;
						continue;
					case 3:
						goto IL_00AE;
					}
					if (value < 0.0)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 2;
				}
				IL_0051:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ude8b\ueb8d\uf48f", num), PdfNamedAction.b("\ude8b\ueb8d\uf48f늑\uf893\uf395\uee97ﾙ\uf09b뺝춟힡힣튥袧좩즫躭튯ힱ삳솵\uddb7\udfb9튻麽\uf0bf\ue2c1ꗃ\ua8c5곇\ueac9\ufdcb", num));
				IL_00AE:
				goto IL_0051;
				IL_00B0:
				this.ᜀ = value;
			}
		}

		// Token: 0x04005504 RID: 21764
		private double ᜀ;

		// Token: 0x04005505 RID: 21765
		private double ᜁ;

		// Token: 0x04005506 RID: 21766
		private byte \u2609\u008E\u0081\u0097;

		// Token: 0x04005507 RID: 21767
		private float[] \u2460\u0085\u0085\u009D;

		// Token: 0x04005508 RID: 21768
		private int \u2460\u0095\u009F\u00A3;

		// Token: 0x04005509 RID: 21769
		private int \u2593\u00A6\u0098\u0087;

		// Token: 0x0400550A RID: 21770
		private double ᜂ;
	}
}
