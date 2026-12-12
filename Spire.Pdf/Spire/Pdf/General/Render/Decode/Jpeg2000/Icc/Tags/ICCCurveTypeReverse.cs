using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000058 RID: 88
	public class ICCCurveTypeReverse : ICCTag
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0006CD2C File Offset: 0x0006BD2C
		public override string ToString()
		{
			int num = 19;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("쪐", num)).Append(base.ToString()).Append(ICCCurveTypeReverse.ᜀ);
				stringBuilder.Append(PdfNamedAction.b("ﾐ\ue692\uf894랖ﲘ\uf59a\ue99c\ued9e좠욢횤螦钨讪", num) + Convert.ToString(this.nEntries) + ICCCurveTypeReverse.ᜀ);
				stringBuilder.Append(PdfNamedAction.b("\uf590\uf292\ue194\uf696릘\uf79a\uf89c\uf19e욠힢춤螦钨讪", num) + Convert.ToString(this.entry_Renamed_Field.Length) + ICCCurveTypeReverse.ᜀ);
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= this.nEntries)
						{
							num3 = 2;
							continue;
						}
						stringBuilder.Append(ICCProfile.toHexString(this.entry_Renamed_Field[num2]) + ICCCurveTypeReverse.ᜀ);
						num2++;
						num3 = 3;
						continue;
					case 1:
						if (true)
						{
						}
						goto IL_00B7;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B7;
						default:
							goto IL_00F6;
						}
						break;
					case 3:
						goto IL_00B7;
					}
					break;
					IL_00B7:
					num3 = 0;
				}
			}
			IL_00F6:
			if (false)
			{
			}
			return stringBuilder.Append(PdfNamedAction.b("첐", num)).ToString();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0006CE80 File Offset: 0x0006BE80
		public static double CurveToDouble(int entry)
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
			return ICCCurveType.CurveToDouble(entry);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0006CEC4 File Offset: 0x0006BEC4
		public static short DoubleToCurve(int entry)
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
			return ICCCurveType.DoubleToCurve((double)entry);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0006CF08 File Offset: 0x0006BF08
		public static double CurveGammaToDouble(int entry)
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
			return ICCCurveType.CurveGammaToDouble(entry);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0006CF4C File Offset: 0x0006BF4C
		protected internal ICCCurveTypeReverse(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			this.nEntries = ICCProfile.getInt(data, offset + 8);
			this.entry_Renamed_Field = new int[this.nEntries];
			for (int i = 0; i < this.nEntries; i++)
			{
				this.entry_Renamed_Field[this.nEntries - 1 + i] = (int)ICCProfile.getShort(data, offset + 12 + i * 2) & 65535;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0006CFDC File Offset: 0x0006BFDC
		public int entry(int i)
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
			return this.entry_Renamed_Field[i];
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0006D020 File Offset: 0x0006C020
		// Note: this type is marked as 'beforefieldinit'.
		static ICCCurveTypeReverse()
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
			ICCCurveTypeReverse.ᜀ = Environment.NewLine;
		}

		// Token: 0x04000435 RID: 1077
		private float \u25D8\u009A\u0097\u008C;

		// Token: 0x04000436 RID: 1078
		private bool \u2593\u009E\u00A0\u0083;

		// Token: 0x04000437 RID: 1079
		private string \u2609\u00AB\u0083\u009C;

		// Token: 0x04000438 RID: 1080
		private static readonly string ᜀ;

		// Token: 0x04000439 RID: 1081
		public new int type;

		// Token: 0x0400043A RID: 1082
		public int reserved;

		// Token: 0x0400043B RID: 1083
		public int nEntries;

		// Token: 0x0400043C RID: 1084
		public int[] entry_Renamed_Field;
	}
}
