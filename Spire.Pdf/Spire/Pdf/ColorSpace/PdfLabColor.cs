using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a calibrated Lab color, based on a Lab colorspace. 
	/// </summary>
	// Token: 0x02000E12 RID: 3602
	public class PdfLabColor : PdfComplexColor
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The ColorSpace.</param>
		// Token: 0x06006B14 RID: 27412 RVA: 0x0056BC3C File Offset: 0x0056AC3C
		public PdfLabColor(PdfColorSpaces colorspace)
			: base(colorspace)
		{
		}

		/// <summary>
		/// Gets or sets the a* component for this color. 
		/// </summary>
		/// <value>The a* component of this color.</value>
		/// <remarks>The range for this value is defined by the Range property of the underlying Lab colorspace. </remarks>
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06006B15 RID: 27413 RVA: 0x0056BC50 File Offset: 0x0056AC50
		// (set) Token: 0x06006B16 RID: 27414 RVA: 0x0056BC94 File Offset: 0x0056AC94
		public double A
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
				for (;;)
				{
					PdfLabColorSpace pdfLabColorSpace = base.ColorSpace as PdfLabColorSpace;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A7;
						case 1:
							if (pdfLabColorSpace.Range != null)
							{
								if (true)
								{
								}
								num2 = 5;
								continue;
							}
							goto IL_00CC;
						case 2:
							if (value > pdfLabColorSpace.Range[1])
							{
								num2 = 0;
								continue;
							}
							goto IL_00CC;
						case 3:
							if (value >= pdfLabColorSpace.Range[0])
							{
								num2 = 4;
								continue;
							}
							goto IL_0064;
						case 4:
							num2 = 2;
							continue;
						case 5:
							goto IL_00A9;
						}
						break;
						IL_00A9:
						num2 = 3;
						continue;
						IL_00CC:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
							goto IL_00E2;
						}
					}
				}
				IL_0064:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("춋", num), PdfNamedAction.b("춋꺍ﾏ\uf491뒓\uf595\uf797\uf699\uf39b\uec9d肟쾡톣향\udca7誩캫쮭邯\udbb1\udab3隵첷특\ud9bb麽늿ꏁ\uaac3ꇅ귇\ueac9\ua8cbꯍ뛏믑뫓돕볗龎뻛\ua7dd샟雡賣菥죧ꛩ跫賭탯釱鯳髵韷裹迻軽懿愁愃⠅", num));
				IL_00A7:
				goto IL_0064;
				IL_00E2:
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the b* component for this color. 
		/// </summary>
		/// <value>The b* component of this color.</value>
		/// <remarks>The range for this value is defined by the Range property of the underlying Lab colorspace. </remarks>
		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06006B17 RID: 27415 RVA: 0x0056BD90 File Offset: 0x0056AD90
		// (set) Token: 0x06006B18 RID: 27416 RVA: 0x0056BDD4 File Offset: 0x0056ADD4
		public double B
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
				int num = 5;
				for (;;)
				{
					PdfLabColorSpace pdfLabColorSpace = base.ColorSpace as PdfLabColorSpace;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (pdfLabColorSpace.Range != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00BE;
						case 1:
							if (value > pdfLabColorSpace.Range[3])
							{
								num2 = 5;
								continue;
							}
							goto IL_00BE;
						case 2:
							num2 = 1;
							continue;
						case 3:
							if (value >= pdfLabColorSpace.Range[2])
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 4:
							goto IL_009B;
						case 5:
							goto IL_0099;
						}
						break;
						IL_009B:
						num2 = 3;
						continue;
						IL_00BE:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009B;
						default:
							goto IL_00DC;
						}
					}
				}
				IL_0059:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("솂", num), PdfNamedAction.b("솂ꖄ\ue886\uef88ꮊ\uee8c\ue08e\ufd90ﲒ\ue794랖\uf498\uee9a\uee9c\ueb9e膠솢삤螦삨얪趬\udbae\ud9b0횲閴얶\ud8b8햺\udabc\udabe\ue1c0Ꟃꃄꇆꃈꗊ\ua8ccꯎ\uf1d0뇒곔\uf7d6귘돚룜\uffde균苢蟤쟦諨蓪臬胮菰胲藴零髸黺폼", num));
				IL_0099:
				goto IL_0059;
				IL_00DC:
				if (false)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the l component for this color. 
		/// </summary>
		/// <value>The l component of this color. </value>
		/// <remarks>The acceptable range for this value is [0.0 100.0]. 0.0 means the darkest color that can be achieved, and 100.0 means the lightest color. </remarks>
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06006B19 RID: 27417 RVA: 0x0056BECC File Offset: 0x0056AECC
		// (set) Token: 0x06006B1A RID: 27418 RVA: 0x0056BF10 File Offset: 0x0056AF10
		public double L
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
				int num = 17;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						while (value <= 100.0)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00A7;
							}
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_0085;
					case 3:
						num2 = 1;
						continue;
					}
					if (value < 0.0)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 3;
				}
				IL_0047:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쎎", num), PdfNamedAction.b("쎎놐ﺒ\ue094\ue496\ued98뮚ﾜ爵膠솢삤펦\udea8캪좬솮醰莲閴횶ힸ\udfba鶼躾\uf1c0\uf3c2", num));
				IL_0085:
				goto IL_0047;
				IL_00A7:
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		// Token: 0x0400550B RID: 21771
		private double ᜀ;

		// Token: 0x0400550C RID: 21772
		private double ᜁ;

		// Token: 0x0400550D RID: 21773
		private int \u2609\u0090\u008A\u0097;

		// Token: 0x0400550E RID: 21774
		private string \u25D9\u009E\u0096\u009B;

		// Token: 0x0400550F RID: 21775
		private int[] \u2609\u00AF\u0095\u00A2;

		// Token: 0x04005510 RID: 21776
		private int \u2593\u00AD\u009C\u00A1;

		// Token: 0x04005511 RID: 21777
		private double ᜂ;
	}
}
