using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x0200005C RID: 92
	public class ICCCurveType : ICCTag
	{
		// Token: 0x0600022C RID: 556 RVA: 0x0006D2DC File Offset: 0x0006C2DC
		public override string ToString()
		{
			int num = 6;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("\udf83", num)).Append(base.ToString()).Append(PdfNamedAction.b("ꒃ\ue885\ued87\ue489\uf88bﲍ憐\uf791\ue793뚕ꖗ몙", num)).Append(Convert.ToString(this.nEntries))
				.Append(PdfNamedAction.b("ꢃꚅ\ue487\uef89\ue28b\ue98d\ue48f晴뒓ꮕ뢗", num) + Convert.ToString(this.entry_Renamed_Field.Length) + PdfNamedAction.b("ꒃꢅꚇꒉ겋", num));
			return stringBuilder.Append(PdfNamedAction.b("\ud983", num)).ToString();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0006D3B0 File Offset: 0x0006C3B0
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
			return (double)entry / 65535.0;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0006D3F8 File Offset: 0x0006C3F8
		public static short DoubleToCurve(double entry)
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
			return (short)Math.Floor(entry * 65535.0 + 0.5);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0006D450 File Offset: 0x0006C450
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
			return (double)entry / 256.0;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0006D498 File Offset: 0x0006C498
		protected internal ICCCurveType(int signature, byte[] data, int offset, int length)
			: base(signature, data, offset, offset + 8)
		{
			this.type = ICCProfile.getInt(data, offset);
			this.reserved = ICCProfile.getInt(data, offset + 4);
			this.nEntries = ICCProfile.getInt(data, offset + 8);
			this.entry_Renamed_Field = new int[this.nEntries];
			for (int i = 0; i < this.nEntries; i++)
			{
				this.entry_Renamed_Field[i] = (int)ICCProfile.getShort(data, offset + 12 + i * 2) & 65535;
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0006D520 File Offset: 0x0006C520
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

		// Token: 0x06000232 RID: 562 RVA: 0x0006D564 File Offset: 0x0006C564
		// Note: this type is marked as 'beforefieldinit'.
		static ICCCurveType()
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
			ICCCurveType.ᜀ = Environment.NewLine;
		}

		// Token: 0x04000451 RID: 1105
		private static readonly string ᜀ;

		// Token: 0x04000452 RID: 1106
		private int[] \u2460\u00A2\u00AE\u0088;

		// Token: 0x04000453 RID: 1107
		public new int type;

		// Token: 0x04000454 RID: 1108
		private long[] \u25D8\u007F\u00AB\u0082;

		// Token: 0x04000455 RID: 1109
		private byte \u25D8\u0097\u0091\u0097;

		// Token: 0x04000456 RID: 1110
		public int reserved;

		// Token: 0x04000457 RID: 1111
		private bool \u25D8\u009F\u0088\u0093;

		// Token: 0x04000458 RID: 1112
		private string \u2593\u009A\u008A\u009A;

		// Token: 0x04000459 RID: 1113
		private float[] \u25D9\u0083\u00AE\u008A;

		// Token: 0x0400045A RID: 1114
		public int nEntries;

		// Token: 0x0400045B RID: 1115
		public int[] entry_Renamed_Field;
	}
}
