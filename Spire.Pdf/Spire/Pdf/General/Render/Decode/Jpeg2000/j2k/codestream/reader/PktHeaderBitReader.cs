using System;
using System.IO;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x0200002D RID: 45
	public class PktHeaderBitReader
	{
		// Token: 0x0600015B RID: 347 RVA: 0x0005E22C File Offset: 0x0005D22C
		internal PktHeaderBitReader(RandomAccessIO A_0)
		{
			this.ᜀ = A_0;
			this.ᜂ = false;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0005E250 File Offset: 0x0005D250
		internal PktHeaderBitReader(MemoryStream A_0)
		{
			this.ᜁ = A_0;
			this.ᜂ = true;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0005E274 File Offset: 0x0005D274
		internal int ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜂ)
					{
						num = 11;
						continue;
					}
					this.ᜃ = (int)this.ᜀ.read();
					num = 4;
					continue;
				case 2:
					if (this.ᜂ)
					{
						num = 9;
						continue;
					}
					this.ᜅ = (int)this.ᜀ.read();
					num = 14;
					continue;
				case 3:
					goto IL_018C;
				case 4:
					goto IL_00A6;
				case 5:
					num = 8;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C0;
					default:
						goto IL_0093;
					}
					break;
				case 7:
					if (this.ᜃ == 255)
					{
						num = 10;
						continue;
					}
					goto IL_01D0;
				case 8:
					if (this.ᜃ != 255)
					{
						num = 13;
						continue;
					}
					this.ᜃ = this.ᜅ;
					this.ᜄ = 7;
					num = 3;
					continue;
				case 9:
					this.ᜅ = this.ᜁ.ReadByte();
					num = 6;
					continue;
				case 10:
					num = 2;
					continue;
				case 11:
					this.ᜃ = this.ᜁ.ReadByte();
					goto IL_01C0;
				case 12:
					goto IL_00A6;
				case 13:
					num = 0;
					continue;
				case 14:
					goto IL_0121;
				}
				if (this.ᜄ == 0)
				{
					num = 5;
					continue;
				}
				goto IL_01D0;
				IL_00A6:
				this.ᜄ = 8;
				num = 7;
				continue;
				IL_01C0:
				num = 12;
			}
			IL_0093:
			if (false)
			{
			}
			if (true)
			{
			}
			IL_0121:
			IL_018C:
			IL_01D0:
			return (this.ᜃ >> (--this.ᜄ & 31)) & 1;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0005E470 File Offset: 0x0005D470
		internal int ᜀ(int A_0)
		{
			int num = 2;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008F;
				case 1:
					if (this.ᜂ)
					{
						num = 6;
						continue;
					}
					this.ᜃ = (int)this.ᜀ.read();
					num = 12;
					continue;
				case 3:
					goto IL_0175;
				case 4:
					if (this.ᜃ != 255)
					{
						num = 14;
						continue;
					}
					this.ᜃ = this.ᜅ;
					this.ᜄ = 7;
					num = 3;
					continue;
				case 5:
					goto IL_0197;
				case 6:
					this.ᜃ = this.ᜁ.ReadByte();
					num = 0;
					continue;
				case 7:
					goto IL_0175;
				case 8:
					goto IL_006C;
				case 9:
					if (this.ᜃ == 255)
					{
						num = 11;
						continue;
					}
					goto IL_0175;
				case 10:
					if (this.ᜂ)
					{
						num = 15;
						continue;
					}
					this.ᜅ = (int)this.ᜀ.read();
					num = 17;
					continue;
				case 11:
					num = 10;
					continue;
				case 12:
					goto IL_008F;
				case 13:
					if (A_0 <= this.ᜄ)
					{
						num = 5;
						continue;
					}
					goto IL_00CB;
				case 14:
					num = 1;
					continue;
				case 15:
					this.ᜅ = this.ᜁ.ReadByte();
					num = 7;
					continue;
				case 16:
					goto IL_00CB;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0175;
					default:
						if (false)
						{
						}
						goto IL_0175;
					}
					break;
				}
				if (A_0 <= this.ᜄ)
				{
					num = 8;
					continue;
				}
				num2 = 0;
				num = 16;
				continue;
				IL_008F:
				this.ᜄ = 8;
				num = 9;
				continue;
				IL_00CB:
				num2 <<= this.ᜄ;
				A_0 -= this.ᜄ;
				num2 |= this.ᜀ(this.ᜄ);
				if (true)
				{
				}
				num = 4;
				continue;
				IL_0175:
				num = 13;
			}
			IL_006C:
			return (this.ᜃ >> ((this.ᜄ -= A_0) & 31)) & ((1 << A_0) - 1);
			IL_0197:
			num2 <<= A_0;
			num2 |= (this.ᜃ >> ((this.ᜄ -= A_0) & 31)) & ((1 << A_0) - 1);
			return num2;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0005E710 File Offset: 0x0005D710
		internal virtual void sync()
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
			this.ᜃ = 0;
			this.ᜄ = 0;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0005E75C File Offset: 0x0005D75C
		internal virtual void setInput(RandomAccessIO in_Renamed)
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
			this.ᜀ = in_Renamed;
			this.ᜃ = 0;
			this.ᜄ = 0;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0005E7AC File Offset: 0x0005D7AC
		internal virtual void setInput(MemoryStream bais)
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
			this.ᜁ = bais;
			this.ᜃ = 0;
			this.ᜄ = 0;
		}

		// Token: 0x040001D4 RID: 468
		internal RandomAccessIO ᜀ;

		// Token: 0x040001D5 RID: 469
		internal MemoryStream ᜁ;

		// Token: 0x040001D6 RID: 470
		internal bool ᜂ;

		// Token: 0x040001D7 RID: 471
		private string[] \u2609\u0089\u0095\u00A0;

		// Token: 0x040001D8 RID: 472
		internal int ᜃ;

		// Token: 0x040001D9 RID: 473
		internal int ᜄ;

		// Token: 0x040001DA RID: 474
		internal int ᜅ;
	}
}
