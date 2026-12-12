using System;
using System.IO;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x0200001B RID: 27
	public class FileCodestreamWriter : CodestreamWriter
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00046224 File Offset: 0x00045224
		public override int MaxAvailableBytes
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
				return this.maxBytes - this.ᜂ;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0004626C File Offset: 0x0004526C
		public override int Length
		{
			get
			{
				if (this.MaxAvailableBytes < 0)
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
						return this.maxBytes;
					}
				}
				if (true)
				{
				}
				return this.ᜂ;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000462C0 File Offset: 0x000452C0
		public override int OffLastROIPkt
		{
			get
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
				return this.ᜆ;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00046304 File Offset: 0x00045304
		public FileCodestreamWriter(FileInfo file, int mb)
			: base(mb)
		{
			this.ᜁ = new BufferedStream(new FileStream(file.FullName, FileMode.Create), FileCodestreamWriter.DEF_BUF_LEN);
			this.ᜀ();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0004633C File Offset: 0x0004533C
		public FileCodestreamWriter(string fname, int mb)
			: base(mb)
		{
			this.ᜁ = new BufferedStream(new FileStream(fname, FileMode.Create), FileCodestreamWriter.DEF_BUF_LEN);
			this.ᜀ();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00046370 File Offset: 0x00045370
		public FileCodestreamWriter(Stream os, int mb)
			: base(mb)
		{
			this.ᜁ = os;
			this.ᜀ();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00046394 File Offset: 0x00045394
		public override int writePacketHead(byte[] head, int hlen, bool sim, bool sop, bool eph)
		{
			int num = 13;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (num2 > 0)
					{
						num = 7;
						continue;
					}
					return num2;
				case 1:
					this.ᜃ[4] = (byte)(this.ᜅ >> 8);
					this.ᜃ[5] = (byte)this.ᜅ;
					this.ᜁ.Write(this.ᜃ, 0, 6);
					this.ᜅ++;
					num = 6;
					continue;
				case 2:
					goto IL_00BD;
				case 3:
					num = 15;
					continue;
				case 4:
					if (!sim)
					{
						num = 3;
						continue;
					}
					return num2;
				case 5:
					this.ᜁ.Write(this.ᜄ, 0, 2);
					num = 10;
					continue;
				case 6:
					if (this.ᜅ > 65535)
					{
						num = 12;
						continue;
					}
					goto IL_019B;
				case 7:
					num = 16;
					continue;
				case 8:
					if (eph)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_01FB;
				case 9:
					return num2;
				case 10:
					goto IL_01FB;
				case 11:
					num2 = this.MaxAvailableBytes;
					num = 2;
					continue;
				case 12:
					this.ᜅ = 0;
					num = 14;
					continue;
				case 14:
					goto IL_019B;
				case 15:
					if (this.MaxAvailableBytes < num2)
					{
						num = 11;
						continue;
					}
					goto IL_00BD;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0209;
					default:
						if (false)
						{
						}
						if (sop)
						{
							num = 1;
							continue;
						}
						goto IL_019B;
					}
					break;
				}
				num2 = hlen + (sop ? 6 : 0) + (eph ? 2 : 0);
				num = 4;
				continue;
				IL_00BD:
				num = 0;
				continue;
				IL_019B:
				this.ᜁ.Write(head, 0, hlen);
				this.ᜂ += num2;
				num = 8;
				continue;
				IL_0209:
				num = 9;
				continue;
				IL_01FB:
				this.ᜇ += num2;
				goto IL_0209;
			}
			return num2;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000465B8 File Offset: 0x000455B8
		public override int writePacketBody(byte[] body, int blen, bool sim, bool roiInPkt, int roiLen)
		{
			int num;
			for (;;)
			{
				IL_0038:
				num = blen;
				for (;;)
				{
					IL_003A:
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return num;
						case 1:
							return num;
						case 2:
							this.ᜆ += this.ᜇ + roiLen;
							this.ᜇ = num - roiLen;
							num2 = 0;
							continue;
						case 3:
							this.ᜁ.Write(body, 0, num);
							num2 = 4;
							continue;
						case 4:
							goto IL_0055;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003A;
							default:
								if (false)
								{
								}
								goto IL_014A;
							}
							break;
						case 6:
							if (this.MaxAvailableBytes < num)
							{
								num2 = 7;
								continue;
							}
							goto IL_014A;
						case 7:
							num = this.MaxAvailableBytes;
							num2 = 5;
							continue;
						case 8:
							if (blen > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0055;
						case 9:
							if (!sim)
							{
								num2 = 11;
								continue;
							}
							return num;
						case 10:
							if (roiInPkt)
							{
								num2 = 2;
								continue;
							}
							this.ᜇ += num;
							num2 = 1;
							continue;
						case 11:
							num = blen;
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_0038;
						IL_0055:
						this.ᜂ += num;
						num2 = 10;
						continue;
						IL_014A:
						num2 = 8;
					}
				}
			}
			return num;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00046734 File Offset: 0x00045734
		public override void close()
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
			this.ᜁ.WriteByte((byte)spr\u238D.ᜀ(-39, 8));
			this.ᜁ.WriteByte(217);
			this.ᜂ += 2;
			this.ᜁ.Close();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000467AC File Offset: 0x000457AC
		public override void commitBitstreamHeader(HeaderEncoder he)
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
			this.ᜂ += he.Length;
			he.writeTo(this.ᜁ);
			this.ᜅ = 0;
			this.ᜇ += he.Length;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00046820 File Offset: 0x00045820
		private void ᜀ()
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
			this.ᜃ = new byte[6];
			this.ᜃ[0] = byte.MaxValue;
			this.ᜃ[1] = (byte)spr\u238D.ᜀ(-111L);
			this.ᜃ[2] = 0;
			this.ᜃ[3] = 4;
			this.ᜄ = new byte[2];
			this.ᜄ[0] = byte.MaxValue;
			this.ᜄ[1] = (byte)spr\u238D.ᜀ(-110L);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000468C4 File Offset: 0x000458C4
		// Note: this type is marked as 'beforefieldinit'.
		static FileCodestreamWriter()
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
			FileCodestreamWriter.DEF_BUF_LEN = 1024;
		}

		// Token: 0x040000F5 RID: 245
		private const int ᜀ = 65535;

		// Token: 0x040000F6 RID: 246
		private string[] \u2593\u008F\u009C\u00A6;

		// Token: 0x040000F7 RID: 247
		private Stream ᜁ;

		// Token: 0x040000F8 RID: 248
		internal int ᜂ;

		// Token: 0x040000F9 RID: 249
		public static int DEF_BUF_LEN;

		// Token: 0x040000FA RID: 250
		private float[] \u25D9\u0093\u00A6\u00AE;

		// Token: 0x040000FB RID: 251
		private int \u2593\u008A\u0081\u00B0;

		// Token: 0x040000FC RID: 252
		private int \u2593\u00A7\u00A9\u00A1;

		// Token: 0x040000FD RID: 253
		internal byte[] ᜃ;

		// Token: 0x040000FE RID: 254
		internal byte[] ᜄ;

		// Token: 0x040000FF RID: 255
		private byte \u2593\u009C\u0093\u0090;

		// Token: 0x04000100 RID: 256
		internal int ᜅ;

		// Token: 0x04000101 RID: 257
		private int ᜆ;

		// Token: 0x04000102 RID: 258
		private int ᜇ;
	}
}
