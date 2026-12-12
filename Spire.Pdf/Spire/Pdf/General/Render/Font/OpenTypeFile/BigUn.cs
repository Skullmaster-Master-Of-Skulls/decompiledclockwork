using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200036D RID: 877
	public struct BigUn
	{
		// Token: 0x0600148A RID: 5258 RVA: 0x00104DD4 File Offset: 0x00103DD4
		private BigUn(char A_0)
		{
			this.ᜀ = (uint)A_0;
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00104DE8 File Offset: 0x00103DE8
		private BigUn(uint A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00104DFC File Offset: 0x00103DFC
		private BigUn(char A_0, char A_1)
		{
			this.ᜀ = (uint)BigUn.SurrogatePairToUnicodeScalar(A_0, A_1);
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00104E1C File Offset: 0x00103E1C
		public static bool IsHighSurrogate(char c)
		{
			if (c < '\ud800')
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return false;
				}
			}
			if (true)
			{
			}
			return c <= '\udbff';
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00104E70 File Offset: 0x00103E70
		public static bool IsLowSurrogate(char c)
		{
			if (c < '\udc00')
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return false;
				}
			}
			if (true)
			{
			}
			return c <= '\udfff';
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00104EC4 File Offset: 0x00103EC4
		public static BigUn SurrogatePairToUnicodeScalar(char SurrogateHigh, char SurrogateLow)
		{
			int num = 9;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!BigUn.IsLowSurrogate(SurrogateLow))
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00AE;
				case 1:
					goto IL_0039;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					}
					goto Block_1;
				}
				goto IL_0029;
				IL_0031:
				num2 = 1;
				continue;
				IL_0029:
				if (!BigUn.IsHighSurrogate(SurrogateHigh))
				{
					goto IL_0031;
				}
				num2 = 0;
			}
			IL_0039:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("풆ﲈ力ﾌ\ue08e\uf690\uf292\ue194\uf296톘\uf29a煮\uf79e", num));
			Block_1:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("풆ﲈ力ﾌ\ue08e\uf690\uf292\ue194\uf296햘\uf49a\uea9c", num));
			IL_00AE:
			uint num3 = (uint)((SurrogateHigh - '\ud800') * 'Ѐ' + (SurrogateLow - '\udc00')) + 65536U;
			return (BigUn)num3;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00104FA4 File Offset: 0x00103FA4
		public static explicit operator uint(BigUn char32)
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
			return char32.ᜀ;
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00104FE8 File Offset: 0x00103FE8
		public static explicit operator BigUn(uint char32)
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
			return new BigUn(char32);
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0010502C File Offset: 0x0010402C
		public static bool operator <(BigUn bg1, BigUn bg2)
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
			return bg1.ᜀ < bg2.ᜀ;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00105078 File Offset: 0x00104078
		public static bool operator >(BigUn bg1, BigUn bg2)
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
			return bg1.ᜀ > bg2.ᜀ;
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x001050C4 File Offset: 0x001040C4
		public static bool operator ==(BigUn bg1, BigUn bg2)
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
			return bg1.ᜀ == bg2.ᜀ;
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00105110 File Offset: 0x00104110
		public static bool operator !=(BigUn bg1, BigUn bg2)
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
			return bg1.ᜀ != bg2.ᜀ;
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00105160 File Offset: 0x00104160
		public override bool Equals(object o)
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
			return this == (BigUn)o;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x001051AC File Offset: 0x001041AC
		public override int GetHashCode()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.GetHashCode();
		}

		// Token: 0x0400142F RID: 5167
		private int \u25D8\u009D\u00A0\u0087;

		// Token: 0x04001430 RID: 5168
		private byte[] \u2460\u00AE\u0087\u00A9;

		// Token: 0x04001431 RID: 5169
		private float \u25D8\u00AD\u00A5\u0085;

		// Token: 0x04001432 RID: 5170
		private string \u2593\u0099\u00AC\u00AF;

		// Token: 0x04001433 RID: 5171
		private long \u2593\u00AD\u007F\u00A4;

		// Token: 0x04001434 RID: 5172
		private uint ᜀ;
	}
}
