using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F4E RID: 3918
	public abstract class LookUpTable16 : LookUpTable
	{
		// Token: 0x06007461 RID: 29793 RVA: 0x005E1404 File Offset: 0x005E0404
		public override string ToString()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("\uda80쾂\uea84\ue886\ue288\ude8aﶌ\udb8e\uf090\uf192璉\uf296ꢘ궚붜", num));
			stringBuilder.Append(PdfNamedAction.b("\uec80\ue282ﶄ몆ꦈ", num) + this.dwMaxOutput);
			stringBuilder.Append(PdfNamedAction.b("궀ꎂ\ueb84\ue286\ue788ﾊﾌ\ue68e\uf490\ue092ꢔ랖", num) + this.dwMaxOutput);
			return stringBuilder.Append(PdfNamedAction.b("\udc80", num)).ToString();
		}

		// Token: 0x06007462 RID: 29794 RVA: 0x005E14C0 File Offset: 0x005E04C0
		public virtual string toStringWholeLut()
		{
			int num = 17;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("풎\udd90ﲒ杖ﲖ처\ueb9a즜ﺞ쎠쾢삤隦龨", num) + LookUpTable.eol);
				stringBuilder.Append(PdfNamedAction.b("\ue28e\uf090\ueb92떔\uf896\uec98\uef9a\ued9c\uea9e햠莢颤螦", num) + this.dwMaxOutput + LookUpTable.eol);
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						stringBuilder.Append(PdfNamedAction.b("\ue38e\ue490\ue792캔", num) + 10 * num2 + PdfNamedAction.b("튎놐ꦒ떔", num));
						int num4 = 0;
						num3 = 7;
						continue;
					}
					case 1:
						goto IL_00D8;
					case 2:
					{
						int num4;
						if (num4 >= this.dwNumInput % 10)
						{
							num3 = 4;
							continue;
						}
						stringBuilder.Append(this.lut[10 * num2 + num4] + PdfNamedAction.b("꾎", num));
						num4++;
						num3 = 5;
						continue;
					}
					case 3:
						goto IL_00D8;
					case 4:
						goto IL_016E;
					case 5:
						goto IL_0142;
					case 6:
						goto IL_0213;
					case 7:
						goto IL_0142;
					case 8:
						goto IL_024D;
					case 9:
						goto IL_0213;
					case 10:
					{
						if (num2 >= this.dwNumInput / 10)
						{
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						stringBuilder.Append(PdfNamedAction.b("\ue38e\ue490\ue792캔", num) + 10 * num2 + PdfNamedAction.b("튎놐ꦒ떔", num));
						int num4 = 0;
						num3 = 6;
						continue;
					}
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024D;
						default:
						{
							if (false)
							{
							}
							int num4;
							if (num4 >= 10)
							{
								num3 = 8;
								continue;
							}
							stringBuilder.Append(this.lut[10 * num2 + num4]).Append(PdfNamedAction.b("꾎", num));
							num4++;
							num3 = 9;
							continue;
						}
						}
						break;
					}
					break;
					IL_00D8:
					num3 = 10;
					continue;
					IL_0142:
					num3 = 2;
					continue;
					IL_0213:
					num3 = 11;
					continue;
					IL_024D:
					stringBuilder.Append(LookUpTable.eol);
					num2++;
					num3 = 3;
				}
			}
			IL_016E:
			stringBuilder.Append(LookUpTable.eol + LookUpTable.eol);
			return stringBuilder.ToString();
		}

		// Token: 0x06007463 RID: 29795 RVA: 0x005E1738 File Offset: 0x005E0738
		public static LookUpTable16 createInstance(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
		{
			while (curve.count == 1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return new LookUpTable16Gamma(curve, dwNumInput, dwMaxOutput);
			}
			return new LookUpTable16Interp(curve, dwNumInput, dwMaxOutput);
		}

		// Token: 0x06007464 RID: 29796 RVA: 0x005E1790 File Offset: 0x005E0790
		protected internal LookUpTable16(int dwNumInput, int dwMaxOutput)
			: base(null, dwNumInput)
		{
			this.lut = new short[dwNumInput];
			this.dwMaxOutput = dwMaxOutput;
		}

		// Token: 0x06007465 RID: 29797 RVA: 0x005E17B8 File Offset: 0x005E07B8
		protected internal LookUpTable16(ICCCurveType curve, int dwNumInput, int dwMaxOutput)
			: base(curve, dwNumInput)
		{
			this.dwMaxOutput = dwMaxOutput;
			this.lut = new short[dwNumInput];
		}

		// Token: 0x06007466 RID: 29798 RVA: 0x005E17E0 File Offset: 0x005E07E0
		public short elementAt(int index)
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

		// Token: 0x04005FFC RID: 24572
		protected internal int dwMaxOutput;

		// Token: 0x04005FFD RID: 24573
		private byte[] \u2460\u0086\u00AD\u0098;

		// Token: 0x04005FFE RID: 24574
		private int \u2593\u00A7\u008F\u0095;

		// Token: 0x04005FFF RID: 24575
		protected internal short[] lut;
	}
}
