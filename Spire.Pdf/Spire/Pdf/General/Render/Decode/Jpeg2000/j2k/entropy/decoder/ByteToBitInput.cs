using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D1A RID: 3354
	public class ByteToBitInput
	{
		// Token: 0x06006593 RID: 26003 RVA: 0x0050D7C8 File Offset: 0x0050C7C8
		public ByteToBitInput(ByteInputBuffer in_Renamed)
		{
			this.ᜀ = in_Renamed;
		}

		// Token: 0x06006594 RID: 26004 RVA: 0x0050D7EC File Offset: 0x0050C7EC
		public int readBit()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0066;
				case 1:
					if (true)
					{
					}
					num = 5;
					continue;
				case 2:
					this.ᜁ = this.ᜀ.read();
					this.ᜂ = 7;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 4:
					goto IL_00B1;
				case 5:
					if ((this.ᜁ & 255) != 255)
					{
						num = 2;
						continue;
					}
					this.ᜁ = this.ᜀ.read();
					this.ᜂ = 6;
					num = 0;
					continue;
				}
				if (this.ᜂ >= 0)
				{
					break;
				}
				num = 1;
			}
			IL_0066:
			IL_00B1:
			return (this.ᜁ >> (this.ᜂ-- & 31)) & 1;
		}

		// Token: 0x06006595 RID: 26005 RVA: 0x0050D8F8 File Offset: 0x0050C8F8
		public virtual bool checkBytePadding()
		{
			int num = 18;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ != -1)
					{
						num = 11;
						continue;
					}
					return false;
				case 1:
					return true;
				case 2:
					this.ᜁ = this.ᜀ.read();
					this.ᜂ = 6;
					num = 7;
					continue;
				case 3:
				{
					int num2 = this.ᜁ & ((1 << this.ᜂ + 1) - 1);
					num = 10;
					continue;
				}
				case 4:
					if (this.ᜂ == 0)
					{
						num = 17;
						continue;
					}
					goto IL_0122;
				case 5:
					if (this.ᜂ >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_01C7;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_013E;
					default:
						if (false)
						{
						}
						if (this.ᜁ == 255)
						{
							if (true)
							{
							}
							num = 16;
							continue;
						}
						goto IL_0122;
					}
					break;
				case 7:
					goto IL_00FB;
				case 8:
					return true;
				case 9:
					if (this.ᜀ.read() != -1)
					{
						goto IL_013E;
					}
					return false;
				case 10:
				{
					int num2;
					if (num2 != 85 >> 7 - this.ᜂ)
					{
						num = 12;
						continue;
					}
					goto IL_01C7;
				}
				case 11:
					num = 6;
					continue;
				case 12:
					return true;
				case 13:
					if ((this.ᜁ & 255) == 255)
					{
						num = 2;
						continue;
					}
					goto IL_00FB;
				case 14:
					if ((this.ᜀ.read() & 255) >= 128)
					{
						num = 1;
						continue;
					}
					return false;
				case 15:
					num = 13;
					continue;
				case 16:
					num = 4;
					continue;
				case 17:
					num = 14;
					continue;
				}
				if (this.ᜂ < 0)
				{
					num = 15;
					continue;
				}
				IL_00FB:
				num = 5;
				continue;
				IL_0122:
				num = 9;
				continue;
				IL_013E:
				num = 8;
				continue;
				IL_01C7:
				num = 0;
			}
			return true;
		}

		// Token: 0x06006596 RID: 26006 RVA: 0x0050DB34 File Offset: 0x0050CB34
		internal void ᜀ()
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
			this.ᜂ = -1;
		}

		// Token: 0x06006597 RID: 26007 RVA: 0x0050DB80 File Offset: 0x0050CB80
		internal void ᜀ(byte[] A_0, int A_1, int A_2)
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
			this.ᜀ.setByteArray(A_0, A_1, A_2);
			this.ᜁ = 0;
			this.ᜂ = -1;
		}

		// Token: 0x04004B9E RID: 19358
		internal ByteInputBuffer ᜀ;

		// Token: 0x04004B9F RID: 19359
		private bool[] \u25D8\u00AE\u0080\u009B;

		// Token: 0x04004BA0 RID: 19360
		private int \u2593\u0093\u00A6\u00A6;

		// Token: 0x04004BA1 RID: 19361
		private byte[] \u2593ª\u008D\u0088;

		// Token: 0x04004BA2 RID: 19362
		internal int ᜁ;

		// Token: 0x04004BA3 RID: 19363
		private string[] \u25D8\u00A0\u0083\u00A6;

		// Token: 0x04004BA4 RID: 19364
		private float[] \u25D9\u0088\u00A5\u00A9;

		// Token: 0x04004BA5 RID: 19365
		private long \u2460\u00A1\u008B\u0090;

		// Token: 0x04004BA6 RID: 19366
		internal int ᜂ = -1;
	}
}
