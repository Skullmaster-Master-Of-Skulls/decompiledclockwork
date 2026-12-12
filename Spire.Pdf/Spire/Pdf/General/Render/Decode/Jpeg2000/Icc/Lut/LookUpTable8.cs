using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F4B RID: 3915
	public abstract class LookUpTable8 : LookUpTable
	{
		// Token: 0x0600745A RID: 29786 RVA: 0x005E1040 File Offset: 0x005E0040
		public override string ToString()
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("\ud882즄\ue886\ue688\ue08a\ud88cﾎ얐\uf292\uf794ﮖﲘꎚ붜", num));
			stringBuilder.Append(PdfNamedAction.b("\uee82\ue484ﾆ뒈ꮊ", num) + this.dwMaxOutput);
			stringBuilder.Append(PdfNamedAction.b("꾂ꖄ\ue986\uec88\ue58a歷ﶎ\uf890\uf692\ue694ꪖ릘", num) + this.dwMaxOutput);
			return stringBuilder.Append(PdfNamedAction.b("\ude82", num)).ToString();
		}

		// Token: 0x0600745B RID: 29787 RVA: 0x005E10FC File Offset: 0x005E00FC
		public virtual string toStringWholeLut()
		{
			int num = 14;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("삋\ue18dﾏ撚솓\ue695첗ﮙﺛ\uf29d얟骡", num) + LookUpTable.eol);
				stringBuilder.Append(PdfNamedAction.b("\ue18b\uef8d\ue88f\udd91\ue193\ue295\ue897\uef99\ue89b뺝鶟芡", num) + this.dwMaxOutput + LookUpTable.eol);
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0087;
					case 1:
						goto IL_008F;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							goto IL_00B9;
						}
						break;
					case 3:
						if (true)
						{
						}
						goto IL_0087;
					}
					break;
					IL_0087:
					num3 = 1;
					continue;
					IL_008F:
					if (num2 >= this.dwNumInput)
					{
						num3 = 2;
					}
					else
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							PdfNamedAction.b("\ue08bﮍ\ue48f즑", num),
							num2,
							PdfNamedAction.b("톋꺍궏늑", num),
							this.lut[num2],
							LookUpTable.eol
						}));
						num2++;
						num3 = 0;
					}
				}
			}
			IL_00B9:
			if (false)
			{
			}
			return stringBuilder.Append(PdfNamedAction.b("톋", num)).ToString();
		}

		// Token: 0x0600745C RID: 29788 RVA: 0x005E1250 File Offset: 0x005E0250
		protected internal LookUpTable8(int dwNumInput, byte dwMaxOutput)
			: base(null, dwNumInput)
		{
			this.lut = new byte[dwNumInput];
			this.dwMaxOutput = dwMaxOutput;
		}

		// Token: 0x0600745D RID: 29789 RVA: 0x005E1278 File Offset: 0x005E0278
		protected internal LookUpTable8(ICCCurveType curve, int dwNumInput, byte dwMaxOutput)
			: base(curve, dwNumInput)
		{
			this.dwMaxOutput = dwMaxOutput;
			this.lut = new byte[dwNumInput];
		}

		// Token: 0x0600745E RID: 29790 RVA: 0x005E12A0 File Offset: 0x005E02A0
		public byte elementAt(int index)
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

		// Token: 0x04005FF6 RID: 24566
		private long \u25D8\u00A9\u00A2\u008D;

		// Token: 0x04005FF7 RID: 24567
		private long \u25D9\u009E\u007F\u0088;

		// Token: 0x04005FF8 RID: 24568
		private byte[] \u2593\u0080\u007F\u007F;

		// Token: 0x04005FF9 RID: 24569
		protected internal byte dwMaxOutput;

		// Token: 0x04005FFA RID: 24570
		private long[] \u25D9\u0085\u00AD\u008D;

		// Token: 0x04005FFB RID: 24571
		protected internal byte[] lut;
	}
}
