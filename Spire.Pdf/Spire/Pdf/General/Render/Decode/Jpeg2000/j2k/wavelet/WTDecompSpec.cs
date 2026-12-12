using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet
{
	// Token: 0x02000E77 RID: 3703
	public class WTDecompSpec
	{
		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06006D46 RID: 27974 RVA: 0x0058D184 File Offset: 0x0058C184
		public virtual int MainDefDecompType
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
				return this.ᜁ;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06006D47 RID: 27975 RVA: 0x0058D1C8 File Offset: 0x0058C1C8
		public virtual int MainDefLevels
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
		}

		// Token: 0x06006D48 RID: 27976 RVA: 0x0058D20C File Offset: 0x0058C20C
		public WTDecompSpec(int nc, int dec, int lev)
		{
			this.ᜁ = dec;
			this.ᜂ = lev;
			this.ᜀ = new byte[nc];
		}

		// Token: 0x06006D49 RID: 27977 RVA: 0x0058D23C File Offset: 0x0058C23C
		public virtual void setMainCompDefDecompType(int n, int dec, int lev)
		{
			int num = 12;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0120;
				case 1:
					this.ᜃ[n] = ((dec >= 0) ? dec : this.ᜁ);
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 2:
					this.ᜃ = new int[this.ᜀ.Length];
					this.ᜄ = new int[this.ᜀ.Length];
					num2 = 3;
					continue;
				case 3:
					goto IL_00E9;
				case 4:
					num2 = 8;
					continue;
				case 6:
					if (this.ᜃ == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E9;
				case 7:
					goto IL_005F;
				case 8:
					if (lev < 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0067;
				}
				if (dec < 0)
				{
					num2 = 4;
					continue;
				}
				IL_0067:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜀ[n] = 1;
					break;
				}
				num2 = 6;
				continue;
				IL_00E9:
				num2 = 1;
			}
			IL_005F:
			throw new ArgumentException();
			IL_0120:
			this.ᜄ[n] = ((lev >= 0) ? lev : this.ᜂ);
			throw new NotImplementedError(PdfNamedAction.b("즉曆ﲍ\ue28f\uf791望\ue295\uf497\ue399낛뺝즟첡蒣\ueca5\ue2a7颩鲫麭肯麱钳ힵ풷횹鲻\uddbd꾿꿁듃꧅ꛇ꿉ꋋ뫍ꏏ\uf2d1뗓룕볗龎\ua8db럝賟蟡韣웥藧鿩鿫髭탯髱闳胵鷷\udaf9裻雽旿∁眃朅攇漉Ⰻ樍甏焑笓笕栗甙漛眝吟䬡䬣䠥\u0827帩唫席唯ሱ唳堵尷ᨹ刻䬽ⴿ⁁⅃㑅桇╉⩋湍㱏㝑≓㍕㑗⥙", num));
		}

		// Token: 0x06006D4A RID: 27978 RVA: 0x0058D398 File Offset: 0x0058C398
		public virtual byte getDecSpecType(int n)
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
			return this.ᜀ[n];
		}

		// Token: 0x06006D4B RID: 27979 RVA: 0x0058D3DC File Offset: 0x0058C3DC
		public virtual int getDecompType(int n)
		{
			int num = 1;
			for (;;)
			{
				byte b = this.ᜀ[n];
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (b)
						{
						case 0:
							goto IL_009E;
						case 1:
							goto IL_005E;
						case 2:
							goto IL_0058;
						case 3:
							goto IL_0098;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0096;
					}
					break;
				}
			}
			IL_0058:
			throw new NotImplementedError();
			IL_005E:
			return this.ᜃ[n];
			IL_0096:
			throw new ApplicationException(PdfNamedAction.b("㙾\uef80\uf782\ue084\uf586\ue788\uea8a\ue18c꾎\udb90\ud992ꞔꞖꦘꮚ붜爵펠톢쪤햦", num));
			IL_0098:
			throw new NotImplementedError();
			IL_009E:
			return this.ᜁ;
		}

		// Token: 0x06006D4C RID: 27980 RVA: 0x0058D4A4 File Offset: 0x0058C4A4
		public virtual int getLevels(int n)
		{
			int num = 13;
			for (;;)
			{
				byte b = this.ᜀ[n];
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0096;
					case 2:
						if (true)
						{
						}
						switch (b)
						{
						case 0:
							goto IL_009E;
						case 1:
							goto IL_0066;
						case 2:
							goto IL_0060;
						case 3:
							goto IL_0098;
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0060:
			throw new NotImplementedError();
			IL_0066:
			return this.ᜄ[n];
			IL_0096:
			throw new ApplicationException(PdfNamedAction.b("슊\ue38cﮎ\uf490\ue192ﮔ\uf696\uf598뮚힜햞鎠鎢閤鞦覨캪\udfac\uddae\udeb0솲", num));
			IL_0098:
			throw new NotImplementedError();
			IL_009E:
			return this.ᜂ;
		}

		// Token: 0x04005A44 RID: 23108
		public const int WT_DECOMP_DYADIC = 0;

		// Token: 0x04005A45 RID: 23109
		public const int WT_DECOMP_SPACL = 2;

		// Token: 0x04005A46 RID: 23110
		public const int WT_DECOMP_PACKET = 1;

		// Token: 0x04005A47 RID: 23111
		public const byte DEC_SPEC_MAIN_DEF = 0;

		// Token: 0x04005A48 RID: 23112
		public const byte DEC_SPEC_COMP_DEF = 1;

		// Token: 0x04005A49 RID: 23113
		public const byte DEC_SPEC_TILE_DEF = 2;

		// Token: 0x04005A4A RID: 23114
		public const byte DEC_SPEC_TILE_COMP = 3;

		// Token: 0x04005A4B RID: 23115
		private int[] \u25D8\u0088\u008A\u008F;

		// Token: 0x04005A4C RID: 23116
		private byte[] ᜀ;

		// Token: 0x04005A4D RID: 23117
		private int ᜁ;

		// Token: 0x04005A4E RID: 23118
		private int ᜂ;

		// Token: 0x04005A4F RID: 23119
		private int[] ᜃ;

		// Token: 0x04005A50 RID: 23120
		private int[] ᜄ;
	}
}
