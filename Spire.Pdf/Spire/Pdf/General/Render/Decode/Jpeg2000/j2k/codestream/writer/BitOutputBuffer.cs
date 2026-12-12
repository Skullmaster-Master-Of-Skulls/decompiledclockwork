using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x0200001C RID: 28
	public class BitOutputBuffer
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0004690C File Offset: 0x0004590C
		public virtual int Length
		{
			get
			{
				if (this.ᜂ == 8)
				{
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
						break;
					}
					return this.ᜁ;
				}
				return this.ᜁ + 1;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00046964 File Offset: 0x00045964
		public virtual byte[] Buffer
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
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000469A8 File Offset: 0x000459A8
		public BitOutputBuffer()
		{
			this.ᜀ = new byte[32];
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000469D0 File Offset: 0x000459D0
		public virtual void reset()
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
			this.ᜁ = 0;
			this.ᜂ = 8;
			ArrayUtil.byteArraySet(this.ᜀ, 0);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00046A28 File Offset: 0x00045A28
		public void writeBit(int bit)
		{
			for (;;)
			{
				byte[] array = this.ᜀ;
				int num = this.ᜁ;
				array[num] |= (byte)(bit << --this.ᜂ);
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜀ[this.ᜁ] != (byte)spr\u238D.ᜀ(255L))
						{
							num2 = 5;
							continue;
						}
						this.ᜂ = 7;
						num2 = 3;
						continue;
					case 1:
						goto IL_007F;
					case 2:
					{
						byte[] array2 = this.ᜀ;
						this.ᜀ = new byte[array2.Length + 16];
						Array.Copy(array2, 0, this.ᜀ, 0, array2.Length);
						num2 = 7;
						continue;
					}
					case 3:
						if (true)
						{
						}
						goto IL_007F;
					case 4:
						if (this.ᜁ == this.ᜀ.Length)
						{
							num2 = 2;
							continue;
						}
						goto IL_015F;
					case 5:
						IL_013E:
						this.ᜂ = 8;
						num2 = 1;
						continue;
					case 6:
						return;
					case 7:
						goto IL_015F;
					case 8:
						if (this.ᜂ > 0)
						{
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
					IL_007F:
					this.ᜁ++;
					num2 = 4;
					continue;
					IL_015F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013E;
					default:
						goto IL_0175;
					}
				}
			}
			return;
			IL_0175:
			if (false)
			{
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00046BB0 File Offset: 0x00045BB0
		public void writeBits(int bits, int n)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ[this.ᜁ] != (byte)spr\u238D.ᜀ(255L))
					{
						num = 16;
						continue;
					}
					this.ᜂ = 7;
					num = 13;
					continue;
				case 1:
				{
					n -= this.ᜂ;
					byte[] array = this.ᜀ;
					int num2 = this.ᜁ;
					array[num2] |= (byte)(bits >> n);
					num = 19;
					continue;
				}
				case 2:
					return;
				case 4:
					this.ᜂ = 8;
					num = 20;
					continue;
				case 5:
					goto IL_03C3;
				case 6:
					goto IL_0232;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F6;
					default:
						if (false)
						{
						}
						goto IL_03A0;
					}
					break;
				case 8:
					goto IL_011B;
				case 9:
				{
					if (true)
					{
					}
					byte[] array2 = this.ᜀ;
					this.ᜀ = new byte[array2.Length + 16];
					Array.Copy(array2, 0, this.ᜀ, 0, array2.Length);
					goto IL_02F6;
				}
				case 10:
					if (n > 0)
					{
						num = 24;
						continue;
					}
					goto IL_03A0;
				case 11:
					goto IL_03C3;
				case 12:
				{
					if (n < this.ᜂ)
					{
						num = 26;
						continue;
					}
					n -= this.ᜂ;
					byte[] array3 = this.ᜀ;
					int num3 = this.ᜁ;
					array3[num3] |= (byte)((bits >> n) & ~(1 << this.ᜂ));
					num = 17;
					continue;
				}
				case 13:
					goto IL_0232;
				case 14:
					goto IL_011B;
				case 15:
					num = 0;
					continue;
				case 16:
					this.ᜂ = 8;
					num = 6;
					continue;
				case 17:
					if (this.ᜀ[this.ᜁ] != (byte)spr\u238D.ᜀ(255L))
					{
						num = 25;
						continue;
					}
					this.ᜂ = 7;
					num = 8;
					continue;
				case 18:
					goto IL_036E;
				case 19:
					if (this.ᜀ[this.ᜁ] != (byte)spr\u238D.ᜀ(255L))
					{
						num = 4;
						continue;
					}
					this.ᜂ = 7;
					num = 18;
					continue;
				case 20:
					goto IL_036E;
				case 21:
					goto IL_0167;
				case 22:
					if (n >= this.ᜂ)
					{
						num = 1;
						continue;
					}
					goto IL_018E;
				case 23:
					if (this.ᜂ == 0)
					{
						num = 15;
						continue;
					}
					return;
				case 24:
				{
					this.ᜂ -= n;
					byte[] array4 = this.ᜀ;
					int num4 = this.ᜁ;
					array4[num4] |= (byte)((bits & ((1 << n) - 1)) << this.ᜂ);
					num = 7;
					continue;
				}
				case 25:
					this.ᜂ = 8;
					num = 14;
					continue;
				case 26:
					goto IL_018E;
				}
				if ((this.ᜀ.Length - this.ᜁ << 3) - 8 + this.ᜂ <= n + 2)
				{
					num = 9;
					continue;
				}
				goto IL_0167;
				IL_011B:
				this.ᜁ++;
				num = 5;
				continue;
				IL_0167:
				num = 22;
				continue;
				IL_018E:
				num = 10;
				continue;
				IL_0232:
				this.ᜁ++;
				num = 2;
				continue;
				IL_02F6:
				num = 21;
				continue;
				IL_036E:
				this.ᜁ++;
				num = 11;
				continue;
				IL_03A0:
				num = 23;
				continue;
				IL_03C3:
				num = 12;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00046FA8 File Offset: 0x00045FA8
		public virtual byte[] toByteArray(byte[] data)
		{
			int num = 1;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_004F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (this.ᜂ != 8)
						{
							num = 7;
							continue;
						}
						num = 5;
						continue;
					}
					break;
				case 3:
					num = 2;
					continue;
				case 4:
					goto IL_0047;
				case 5:
					num2 = this.ᜁ;
					goto IL_00DF;
				case 6:
					num2 = this.ᜁ + 1;
					goto IL_00DF;
				case 7:
					num = 6;
					continue;
				}
				IL_003A:
				if (data == null)
				{
					num = 3;
					continue;
				}
				goto IL_0047;
				goto IL_003A;
				IL_0047:
				num = 0;
				continue;
				IL_00DF:
				data = new byte[num2];
				num = 4;
			}
			IL_004F:
			if (true)
			{
			}
			Array.Copy(this.ᜀ, 0, data, 0, (this.ᜂ == 8) ? this.ᜁ : (this.ᜁ + 1));
			return data;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000470B4 File Offset: 0x000460B4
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
			return string.Concat(new object[]
			{
				PdfNamedAction.b("\ue182\uec84\uf386愈ꮊ戴ﶎ\uf890\ue792\ue194\uf296\uf798뮚ꂜ뾞", num),
				this.ᜁ * 8 + (8 - this.ᜂ),
				PdfNamedAction.b("꾂ꖄ\ue486ﲈ力\uef8c\uf68e\ue590\uf692떔ꪖ릘", num),
				this.ᜁ,
				PdfNamedAction.b("꾂ꖄ\ue686ﾈ\ue98a\ue48cﮎ\ue290뎒ꢔ랖", num),
				this.ᜂ
			});
		}

		// Token: 0x04000103 RID: 259
		public const int SZ_INCR = 16;

		// Token: 0x04000104 RID: 260
		private float[] \u2609\u008A\u007F\u0091;

		// Token: 0x04000105 RID: 261
		public const int SZ_INIT = 32;

		// Token: 0x04000106 RID: 262
		internal byte[] ᜀ;

		// Token: 0x04000107 RID: 263
		internal int ᜁ;

		// Token: 0x04000108 RID: 264
		internal int ᜂ = 8;
	}
}
