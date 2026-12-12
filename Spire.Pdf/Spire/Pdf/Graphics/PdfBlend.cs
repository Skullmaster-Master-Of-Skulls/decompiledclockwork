using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements blend brush setting and functions.
	/// </summary>
	// Token: 0x02000F10 RID: 3856
	public sealed class PdfBlend : PdfBlendBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060072DA RID: 29402 RVA: 0x005D1DC4 File Offset: 0x005D0DC4
		public PdfBlend()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="count">The number of elements in the Factors and Positions arrays.</param>
		// Token: 0x060072DB RID: 29403 RVA: 0x005D1DD8 File Offset: 0x005D0DD8
		public PdfBlend(int count)
			: base(count)
		{
		}

		/// <summary>
		/// Gets or sets the factors array.
		/// </summary>
		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060072DC RID: 29404 RVA: 0x005D1DEC File Offset: 0x005D0DEC
		// (set) Token: 0x060072DD RID: 29405 RVA: 0x005D1E30 File Offset: 0x005D0E30
		public float[] Factors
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
				int num = 4;
				while (value == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("쒁\ue583\ue585ﲇ\ue589ﺋﶍ", num));
					}
				}
				this.ᜀ = base.SetArray(value) as float[];
			}
		}

		// Token: 0x060072DE RID: 29406 RVA: 0x005D1EA0 File Offset: 0x005D0EA0
		internal PdfColorBlend ᜀ(PdfRGBColor[] A_0, PdfColorSpace A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				PdfRGBColor[] array;
				float[] array2;
				PdfColorBlend pdfColorBlend;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 9;
							continue;
						}
						PdfRGBColor pdfRGBColor;
						PdfRGBColor pdfRGBColor2;
						array[num3] = PdfBlendBase.ᜀ((double)this.ᜀ[num3], pdfRGBColor, pdfRGBColor2, A_1);
						num3++;
						num2 = 10;
						continue;
					}
					case 1:
						goto IL_01EE;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0203;
						default:
							goto IL_019D;
						}
						break;
					case 3:
						goto IL_0137;
					case 4:
						if (base.Positions == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01EE;
					case 5:
						array2 = new float[]
						{
							0f,
							base.Positions[0],
							1f
						};
						array = new PdfRGBColor[]
						{
							A_0[0],
							A_0[0],
							A_0[1]
						};
						num2 = 3;
						continue;
					case 6:
						goto IL_0164;
					case 7:
					{
						float[] array3 = new float[1];
						base.Positions = array3;
						num2 = 1;
						continue;
					}
					case 9:
						goto IL_0182;
					case 10:
						goto IL_0164;
					case 11:
					{
						if (true)
						{
						}
						if (array2.Length == 1)
						{
							num2 = 5;
							continue;
						}
						PdfRGBColor pdfRGBColor = A_0[0];
						PdfRGBColor pdfRGBColor2 = A_0[1];
						array = new PdfRGBColor[base.Count];
						int num3 = 0;
						int count = base.Count;
						num2 = 6;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
					IL_0164:
					num2 = 0;
					continue;
					IL_0203:
					num2 = 11;
					continue;
					IL_01EE:
					pdfColorBlend = new PdfColorBlend(base.Count);
					array2 = base.Positions;
					array = null;
					goto IL_0203;
				}
				IL_0137:
				IL_0182:
				goto IL_024F;
				IL_019D:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue684\ue886\ue588\ue48a\uf88cﶎ\ue290", num));
				IL_024F:
				pdfColorBlend.Positions = array2;
				pdfColorBlend.Colors = array;
				return pdfColorBlend;
			}
			}
		}

		// Token: 0x060072DF RID: 29407 RVA: 0x005D210C File Offset: 0x005D110C
		internal PdfBlend ᜀ()
		{
			PdfBlend pdfBlend;
			for (;;)
			{
				pdfBlend = base.MemberwiseClone() as PdfBlend;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A3;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0070;
						}
						break;
					case 1:
						pdfBlend.Factors = this.ᜀ.Clone() as float[];
						goto IL_00A3;
					case 2:
						if (this.ᜀ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0070;
					case 3:
						pdfBlend.Positions = base.Positions.Clone() as float[];
						num = 4;
						continue;
					case 4:
						return pdfBlend;
					case 5:
						if (base.Positions != null)
						{
							num = 3;
							continue;
						}
						return pdfBlend;
					}
					break;
					IL_0070:
					num = 5;
					continue;
					IL_00A3:
					num = 0;
				}
			}
			return pdfBlend;
		}

		// Token: 0x04005E5A RID: 24154
		private float \u2609\u0080\u0089\u00A7;

		// Token: 0x04005E5B RID: 24155
		private float[] \u2460\u008E\u007F\u00AE;

		// Token: 0x04005E5C RID: 24156
		private string \u2609\u00A3\u009F\u0087;

		// Token: 0x04005E5D RID: 24157
		private byte[] \u25D8\u0087\u0084\u00A4;

		// Token: 0x04005E5E RID: 24158
		private new float[] ᜀ;
	}
}
