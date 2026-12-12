using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D27 RID: 3367
	public class ByteOutputBuffer
	{
		// Token: 0x060065EF RID: 26095 RVA: 0x0051793C File Offset: 0x0051693C
		public ByteOutputBuffer()
		{
			this.ᜀ = new byte[256];
		}

		// Token: 0x060065F0 RID: 26096 RVA: 0x00517960 File Offset: 0x00516960
		public ByteOutputBuffer(int size)
		{
			this.ᜀ = new byte[size];
		}

		// Token: 0x060065F1 RID: 26097 RVA: 0x00517980 File Offset: 0x00516980
		public void write(int b)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A3;
				case 1:
				{
					byte[] array = this.ᜀ;
					this.ᜀ = new byte[this.ᜀ.Length + 512];
					Array.Copy(array, 0, this.ᜀ, 0, this.ᜁ);
					goto IL_008E;
				}
				}
				if (true)
				{
				}
				if (this.ᜁ != this.ᜀ.Length)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				IL_008E:
				num = 0;
			}
			IL_00A3:
			this.ᜀ[this.ᜁ++] = (byte)b;
		}

		// Token: 0x060065F2 RID: 26098 RVA: 0x00517A4C File Offset: 0x00516A4C
		public virtual void toByteArray(int off, int len, byte[] outbuf, int outoff)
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
			Array.Copy(this.ᜀ, off, outbuf, outoff, len);
		}

		// Token: 0x060065F3 RID: 26099 RVA: 0x00517A98 File Offset: 0x00516A98
		public virtual int size()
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
			return this.ᜁ;
		}

		// Token: 0x060065F4 RID: 26100 RVA: 0x00517ADC File Offset: 0x00516ADC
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
		}

		// Token: 0x060065F5 RID: 26101 RVA: 0x00517B20 File Offset: 0x00516B20
		public virtual int getByte(int pos)
		{
			if (pos >= this.ᜁ)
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
					if (true)
					{
					}
					break;
				}
				throw new ArgumentException();
			}
			return (int)(this.ᜀ[pos] & byte.MaxValue);
		}

		// Token: 0x04004C3F RID: 19519
		private long \u2460\u0091\u0086\u00A3;

		// Token: 0x04004C40 RID: 19520
		private string[] \u2593\u0096\u009C\u00A9;

		// Token: 0x04004C41 RID: 19521
		private int \u25D8\u0085\u009F\u0092;

		// Token: 0x04004C42 RID: 19522
		private byte \u2593\u0083\u00AC\u008B;

		// Token: 0x04004C43 RID: 19523
		public const int BUF_INC = 512;

		// Token: 0x04004C44 RID: 19524
		public const int BUF_DEF_LEN = 256;

		// Token: 0x04004C45 RID: 19525
		internal byte[] ᜀ;

		// Token: 0x04004C46 RID: 19526
		internal int ᜁ;
	}
}
