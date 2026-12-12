using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F46 RID: 3910
	public abstract class LookUpTable32 : LookUpTable
	{
		// Token: 0x06007444 RID: 29764 RVA: 0x005DEE9C File Offset: 0x005DDE9C
		public override string ToString()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("햍\udc8f\ufd91ﮓﶕ춗\uea99좛ﾝ슟캡솣閥骧誩", num));
			stringBuilder.Append(PdfNamedAction.b("\ue38d\uf18f\uea91ꦓ뚕", num) + this.dwMaxOutput);
			stringBuilder.Append(PdfNamedAction.b("ꊍ낏ﲑ\uf193\uf895\uec97\ue899\uf59bﮝ펟龡蒣", num) + this.dwNumInput);
			return stringBuilder.Append(PdfNamedAction.b("펍", num)).ToString();
		}

		// Token: 0x06007445 RID: 29765 RVA: 0x005DEF58 File Offset: 0x005DDF58
		public virtual string toStringWholeLut()
		{
			int num = 0;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("╽챿\ued81\ueb83\ued85\udd87憎\ud88b\uef8d\uf28fﺑ\uf193ꖕꪗ", num) + LookUpTable.eol);
				stringBuilder.Append(PdfNamedAction.b("\u137d\ue17f嬨ꒃ\ue985ﶇﺉﲋﮍ\ue48f늑ꦓ뚕", num) + this.dwMaxOutput + LookUpTable.eol);
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00D8;
					case 1:
						goto IL_00D6;
					case 2:
					{
						if (num2 >= this.dwNumInput / 10)
						{
							if (true)
							{
							}
							num3 = 3;
							continue;
						}
						stringBuilder.Append(PdfNamedAction.b("ች\uf57f\uf681\udf83", num) + 10 * num2 + PdfNamedAction.b("⍽ꁿ뢁ꒃ", num));
						int num4 = 0;
						num3 = 7;
						continue;
					}
					case 3:
					{
						stringBuilder.Append(PdfNamedAction.b("ች\uf57f\uf681\udf83", num) + 10 * num2 + PdfNamedAction.b("⍽ꁿ뢁ꒃ", num));
						int num4 = 0;
						num3 = 1;
						continue;
					}
					case 4:
						stringBuilder.Append(LookUpTable.eol);
						num2++;
						num3 = 8;
						continue;
					case 5:
						goto IL_0147;
					case 6:
						goto IL_0169;
					case 7:
						goto IL_0234;
					case 8:
						goto IL_00D8;
					case 9:
					{
						int num4;
						if (num4 >= this.dwNumInput % 10)
						{
							num3 = 6;
							continue;
						}
						stringBuilder.Append(this.lut[10 * num2 + num4] + PdfNamedAction.b("幽", num));
						num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D6;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					}
					case 10:
					{
						int num4;
						if (num4 >= 10)
						{
							num3 = 4;
							continue;
						}
						stringBuilder.Append(this.lut[10 * num2 + num4] + PdfNamedAction.b("幽", num));
						num4++;
						num3 = 11;
						continue;
					}
					case 11:
						goto IL_0234;
					}
					break;
					IL_00D8:
					num3 = 2;
					continue;
					IL_0147:
					num3 = 9;
					continue;
					IL_00D6:
					goto IL_0147;
					IL_0234:
					num3 = 10;
				}
			}
			IL_0169:
			stringBuilder.Append(LookUpTable.eol + LookUpTable.eol);
			return stringBuilder.ToString();
		}

		// Token: 0x06007446 RID: 29766 RVA: 0x005DF1D8 File Offset: 0x005DE1D8
		public static LookUpTable32 createInstance(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
		{
			if (curve.count == 1)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002B;
					}
				}
				IL_002B:
				if (false)
				{
				}
				if (true)
				{
				}
				return new LookUpTable32Gamma(curve, dwNumInput, dwMaxOutput);
			}
			return new LookUpTable32Interp(curve, dwNumInput, dwMaxOutput);
		}

		// Token: 0x06007447 RID: 29767 RVA: 0x005DF230 File Offset: 0x005DE230
		protected internal LookUpTable32(int dwNumInput, int dwMaxOutput)
			: base(null, dwNumInput)
		{
			this.lut = new int[dwNumInput];
			this.dwMaxOutput = dwMaxOutput;
		}

		// Token: 0x06007448 RID: 29768 RVA: 0x005DF258 File Offset: 0x005DE258
		protected internal LookUpTable32(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
			: base(curve, dwNumInput)
		{
			this.dwMaxOutput = dwMaxOutput;
			this.lut = new int[dwNumInput];
		}

		// Token: 0x06007449 RID: 29769 RVA: 0x005DF280 File Offset: 0x005DE280
		public int elementAt(int index)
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
			return this.lut[index];
		}

		// Token: 0x04005FBF RID: 24511
		protected internal int dwMaxOutput;

		// Token: 0x04005FC0 RID: 24512
		private byte[] \u2460\u00A5\u00B0\u008D;

		// Token: 0x04005FC1 RID: 24513
		private long[] \u25D9\u0097\u0093\u00A4;

		// Token: 0x04005FC2 RID: 24514
		private int[] \u2593\u0080\u008F\u008A;

		// Token: 0x04005FC3 RID: 24515
		private float \u25D9\u00AF\u008D\u0083;

		// Token: 0x04005FC4 RID: 24516
		private bool[] \u25D8\u00A3\u0085\u00A8;

		// Token: 0x04005FC5 RID: 24517
		public int[] lut;
	}
}
