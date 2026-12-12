using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io
{
	// Token: 0x02000D89 RID: 3465
	public abstract class BufferedRandomAccessFile : RandomAccessIO, EndianType
	{
		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060067AA RID: 26538 RVA: 0x0054239C File Offset: 0x0054139C
		public virtual int Pos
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
				return this.offset + this.position;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060067AB RID: 26539 RVA: 0x005423E4 File Offset: 0x005413E4
		public virtual int ByteOrdering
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
				return this.byte_Ordering;
			}
		}

		// Token: 0x060067AC RID: 26540 RVA: 0x00542428 File Offset: 0x00541428
		protected internal BufferedRandomAccessFile(FileInfo file, string mode, int bufferSize)
		{
			int num = 0;
			this.ᜁ = true;
			base..ctor();
			this.ᜀ = file.Name;
			if (!mode.Equals(PdfNamedAction.b("౽\uf77f", num)))
			{
				if (!mode.Equals(PdfNamedAction.b("౽\uf77f\ua981", num)))
				{
					goto IL_00F5;
				}
			}
			this.ᜁ = false;
			if (mode.Equals(PdfNamedAction.b("౽\uf77f", num)))
			{
				bool flag = File.Exists(file.FullName) || Directory.Exists(file.FullName);
				if (flag)
				{
					if (File.Exists(file.FullName))
					{
						File.Delete(file.FullName);
					}
					else if (Directory.Exists(file.FullName))
					{
						Directory.Delete(file.FullName);
					}
				}
			}
			mode = PdfNamedAction.b("౽\uf77f", num);
			IL_00F5:
			this.ᜂ = spr\u238D.ᜅ.ᜀ(file, mode);
			this.byteBuffer = new byte[bufferSize];
			this.readNewBuffer(0);
		}

		// Token: 0x060067AD RID: 26541 RVA: 0x0054254C File Offset: 0x0054154C
		protected internal BufferedRandomAccessFile(FileInfo file, string mode)
			: this(file, mode, 512)
		{
		}

		// Token: 0x060067AE RID: 26542 RVA: 0x00542568 File Offset: 0x00541568
		protected internal BufferedRandomAccessFile(string name, string mode, int bufferSize)
			: this(new FileInfo(name), mode, bufferSize)
		{
		}

		// Token: 0x060067AF RID: 26543 RVA: 0x00542584 File Offset: 0x00541584
		protected internal BufferedRandomAccessFile(string name, string mode)
			: this(name, mode, 512)
		{
		}

		// Token: 0x060067B0 RID: 26544 RVA: 0x005425A0 File Offset: 0x005415A0
		protected internal void readNewBuffer(int off)
		{
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00ED;
				case 1:
					goto IL_0053;
				case 2:
					goto IL_007B;
				case 3:
					if (this.maxByte < this.byteBuffer.Length)
					{
						num = 8;
						continue;
					}
					this.isEOFInBuffer = false;
					num = 7;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						goto IL_019C;
					}
					break;
				case 5:
					if (this.maxByte == -1)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					num = 11;
					continue;
				case 7:
					goto IL_011F;
				case 8:
					this.isEOFInBuffer = true;
					num = 5;
					continue;
				case 9:
					if (this.ᜁ)
					{
						num = 6;
						continue;
					}
					goto IL_0080;
				case 11:
					if (true)
					{
					}
					if ((long)off >= this.ᜂ.Length)
					{
						num = 4;
						continue;
					}
					goto IL_0080;
				}
				if (this.byteBufferChanged)
				{
					num = 1;
					continue;
				}
				goto IL_00ED;
				IL_0053:
				this.flush();
				num = 0;
				continue;
				IL_0080:
				this.offset = off;
				this.ᜂ.Seek((long)this.offset, SeekOrigin.Begin);
				this.maxByte = this.ᜂ.Read(this.byteBuffer, 0, this.byteBuffer.Length);
				this.position = 0;
				num = 3;
				continue;
				IL_00ED:
				num = 9;
			}
			IL_007B:
			this.maxByte++;
			return;
			IL_011F:
			return;
			IL_019C:
			if (false)
			{
			}
			throw new EndOfStreamException();
		}

		// Token: 0x060067B1 RID: 26545 RVA: 0x00542754 File Offset: 0x00541754
		public virtual void close()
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
			this.flush();
			this.byteBuffer = null;
			this.ᜂ.Close();
		}

		// Token: 0x060067B2 RID: 26546 RVA: 0x005427A8 File Offset: 0x005417A8
		public virtual int length()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004F;
			}
			if (false)
			{
			}
			int num = (int)this.ᜂ.Length;
			if (this.offset + this.maxByte <= num)
			{
				if (true)
				{
				}
				return num;
			}
			IL_004F:
			return this.offset + this.maxByte;
		}

		// Token: 0x060067B3 RID: 26547 RVA: 0x00542814 File Offset: 0x00541814
		public virtual void seek(int off)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (this.isEOFInBuffer)
					{
						num = 6;
						continue;
					}
					goto IL_00A0;
				case 2:
					num = 0;
					continue;
				case 3:
					if (off <= this.offset + this.maxByte)
					{
						goto IL_00A0;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B9;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				case 4:
					if (this.ᜁ)
					{
						num = 2;
						continue;
					}
					goto IL_00A0;
				case 5:
					goto IL_00B9;
				case 6:
					num = 3;
					continue;
				case 7:
					if (off < this.offset + this.byteBuffer.Length)
					{
						num = 5;
						continue;
					}
					goto IL_0123;
				case 8:
					num = 7;
					continue;
				case 9:
					goto IL_011E;
				}
				if (off >= this.offset)
				{
					num = 8;
					continue;
				}
				goto IL_0123;
				IL_00B9:
				num = 4;
			}
			IL_00A0:
			this.position = off - this.offset;
			return;
			IL_011E:
			throw new EndOfStreamException();
			IL_0123:
			this.readNewBuffer(off);
		}

		// Token: 0x060067B4 RID: 26548 RVA: 0x0054294C File Offset: 0x0054194C
		public byte readByte()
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
			return this.read();
		}

		// Token: 0x060067B5 RID: 26549 RVA: 0x00542990 File Offset: 0x00541990
		public byte readUnsignedByte()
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
			return this.read();
		}

		// Token: 0x060067B6 RID: 26550 RVA: 0x005429D4 File Offset: 0x005419D4
		public byte read()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0092;
				case 3:
					if (this.isEOFInBuffer)
					{
						num = 2;
						continue;
					}
					goto IL_00AD;
				}
				if (this.position < this.maxByte)
				{
					num = 0;
				}
				else
				{
					num = 3;
				}
			}
			IL_005A:
			return this.byteBuffer[this.position++];
			IL_0066:
			this.position = this.maxByte + 1;
			throw new EndOfStreamException();
			IL_0092:
			goto IL_0066;
			IL_00AD:
			this.readNewBuffer(this.offset + this.position);
			return this.read();
		}

		// Token: 0x060067B7 RID: 26551 RVA: 0x00542AA8 File Offset: 0x00541AA8
		public void readFully(byte[] b, int off, int len)
		{
			int num = 0;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					goto IL_0071;
				case 2:
					num2 = this.maxByte - this.position;
					num = 7;
					continue;
				case 4:
					num2 = len;
					num = 10;
					continue;
				case 5:
					if (this.isEOFInBuffer)
					{
						num = 1;
						continue;
					}
					this.readNewBuffer(this.offset + this.position);
					num = 6;
					continue;
				case 7:
					if (num2 > len)
					{
						num = 4;
						continue;
					}
					goto IL_0137;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (this.position < this.maxByte)
						{
							num = 2;
							continue;
						}
						num = 5;
						continue;
					}
					break;
				case 9:
					if (len <= 0)
					{
						num = 11;
						continue;
					}
					num = 8;
					continue;
				case 10:
					goto IL_0137;
				case 11:
					return;
				}
				IL_00A0:
				num = 9;
				continue;
				goto IL_00A0;
				IL_0137:
				if (true)
				{
				}
				Array.Copy(this.byteBuffer, this.position, b, off, num2);
				this.position += num2;
				off += num2;
				len -= num2;
				num = 3;
			}
			IL_0071:
			this.position = this.maxByte + 1;
			throw new EndOfStreamException();
		}

		// Token: 0x060067B8 RID: 26552 RVA: 0x00542C40 File Offset: 0x00541C40
		public void write(int b)
		{
			int num = 14;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.maxByte = this.position + 1;
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0070;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if (this.ᜁ)
					{
						num2 = 5;
						continue;
					}
					this.byteBuffer[this.position] = (byte)b;
					num2 = 6;
					continue;
				case 5:
					goto IL_00DE;
				case 6:
					if (this.position >= this.maxByte)
					{
						num2 = 1;
						continue;
					}
					goto IL_00E0;
				}
				if (this.position >= this.byteBuffer.Length)
				{
					goto IL_0114;
				}
				num2 = 3;
			}
			IL_0070:
			goto IL_00E0;
			IL_00DE:
			throw new IOException(PdfNamedAction.b("쪋\ue78dﲏ\uf791뒓ﾕ\ueb97몙\uee9bﮝ솟욡蒣즥욧용햫", num));
			IL_00E0:
			this.position++;
			this.byteBufferChanged = true;
			return;
			IL_0114:
			this.readNewBuffer(this.offset + this.position);
			this.write(b);
		}

		// Token: 0x060067B9 RID: 26553 RVA: 0x00542D7C File Offset: 0x00541D7C
		public void write(byte b)
		{
			int num = 12;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜁ)
					{
						num2 = 5;
						continue;
					}
					this.byteBuffer[this.position] = b;
					num2 = 6;
					continue;
				case 1:
					goto IL_0070;
				case 2:
					num2 = 0;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						this.maxByte = this.position + 1;
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 5:
					goto IL_00DD;
				case 6:
					if (this.position >= this.maxByte)
					{
						num2 = 4;
						continue;
					}
					goto IL_00DF;
				}
				if (this.position >= this.byteBuffer.Length)
				{
					goto IL_0113;
				}
				num2 = 2;
			}
			IL_0070:
			goto IL_00DF;
			IL_00DD:
			throw new IOException(PdfNamedAction.b("첉\ue58b\ue28d\uf58f늑ﶓ\ue595뢗\ue899鍊ﾝ쒟芡쮣좥쒧펩", num));
			IL_00DF:
			this.position++;
			this.byteBufferChanged = true;
			return;
			IL_0113:
			this.readNewBuffer(this.offset + this.position);
			this.write(b);
		}

		// Token: 0x060067BA RID: 26554 RVA: 0x00542EB8 File Offset: 0x00541EB8
		public void write(byte[] b, int offset, int length)
		{
			int num = 13;
			for (;;)
			{
				int num2 = offset + length;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= num2)
						{
							num3 = 3;
							continue;
						}
						this.write(b[num4]);
						num4++;
						num3 = 2;
						continue;
					}
					case 1:
						goto IL_004B;
					case 2:
						goto IL_0091;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006E;
						default:
							goto IL_00CD;
						}
						break;
					case 4:
					{
						if (num2 > b.Length)
						{
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						int num4 = offset;
						num3 = 5;
						continue;
					}
					case 5:
						goto IL_006E;
					}
					break;
					IL_0091:
					num3 = 0;
					continue;
					IL_006E:
					goto IL_0091;
				}
			}
			IL_004B:
			throw new IndexOutOfRangeException(PdfNamedAction.b("슊\ue38c\ueb8e\uf490\ueb92떔\uf896ﾘ뮚ﾜ\uf09e풠춢솤螦", num) + b.Length);
			IL_00CD:
			if (false)
			{
			}
		}

		// Token: 0x060067BB RID: 26555 RVA: 0x00542F98 File Offset: 0x00541F98
		public void writeByte(int v)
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
			this.write(v);
		}

		// Token: 0x060067BC RID: 26556 RVA: 0x00542FDC File Offset: 0x00541FDC
		public void flush()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜂ.Seek((long)this.offset, SeekOrigin.Begin);
					this.ᜂ.Write(this.byteBuffer, 0, this.maxByte);
					this.byteBufferChanged = false;
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (!this.byteBufferChanged)
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}

		// Token: 0x060067BD RID: 26557 RVA: 0x00543088 File Offset: 0x00542088
		public virtual int skipBytes(int n)
		{
			int num = 13;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					if (n <= this.maxByte - this.position)
					{
						num2 = 3;
						continue;
					}
					goto IL_00AB;
				case 2:
					goto IL_0059;
				case 3:
					goto IL_0095;
				}
				if (n < 0)
				{
					num2 = 2;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0059:
			throw new ArgumentException(PdfNamedAction.b("좊\uec8c\ue18e놐ﶒ杖\ue396릘\ue89a\uf69c\uf69e토莢쮤슦캨쪪\ud9ac욮잰횲閴\ud9b6첸횺\udfbc\udabe돀\ue3c2\uaac4ꇆ\ue9c8꧊듌믎듐ꃒ", num));
			IL_0065:
			this.position += n;
			return n;
			IL_0095:
			goto IL_0065;
			IL_00AB:
			this.seek(this.offset + this.position + n);
			return n;
		}

		// Token: 0x060067BE RID: 26558 RVA: 0x00543158 File Offset: 0x00542158
		public override string ToString()
		{
			int num = 10;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return string.Concat(new string[]
			{
				PdfNamedAction.b("쪇ﾉ\uea8b\ue88d\uf58f\ue091\uf193\uf295쪗ﮙ\uf29b瞧쾟쾡\ue5a3얥쮧쾩\udfab\uddad\uf6af\udbb1\ud8b3펵芷骹", num),
				this.ᜀ,
				PdfNamedAction.b("ꢇꊉ", num),
				this.ᜁ ? PdfNamedAction.b("慎\uef89\ued8b\uea8d낏\ufd91望歹\ue197", num) : PdfNamedAction.b("慎\uef89\ued8b\uea8d뾏\ue591\ue693ﾕ\uec97ﾙ", num),
				PdfNamedAction.b("ꆇ", num)
			});
		}

		// Token: 0x060067BF RID: 26559
		public abstract int readUnsignedShort();

		// Token: 0x060067C0 RID: 26560
		public abstract void writeLong(long param1);

		// Token: 0x060067C1 RID: 26561
		public abstract void writeShort(int param1);

		// Token: 0x060067C2 RID: 26562
		public abstract float readFloat();

		// Token: 0x060067C3 RID: 26563
		public abstract short readShort();

		// Token: 0x060067C4 RID: 26564
		public abstract double readDouble();

		// Token: 0x060067C5 RID: 26565
		public abstract int readInt();

		// Token: 0x060067C6 RID: 26566
		public abstract long readLong();

		// Token: 0x060067C7 RID: 26567
		public abstract long readUnsignedInt();

		// Token: 0x060067C8 RID: 26568
		public abstract void writeDouble(double param1);

		// Token: 0x060067C9 RID: 26569
		public abstract void writeFloat(float param1);

		// Token: 0x060067CA RID: 26570
		public abstract void writeInt(int param1);

		// Token: 0x04004F37 RID: 20279
		private string ᜀ;

		// Token: 0x04004F38 RID: 20280
		private bool ᜁ;

		// Token: 0x04004F39 RID: 20281
		private int \u25D9\u0085\u008D\u0089;

		// Token: 0x04004F3A RID: 20282
		private FileStream ᜂ;

		// Token: 0x04004F3B RID: 20283
		protected internal byte[] byteBuffer;

		// Token: 0x04004F3C RID: 20284
		protected internal bool byteBufferChanged;

		// Token: 0x04004F3D RID: 20285
		protected internal int offset;

		// Token: 0x04004F3E RID: 20286
		protected internal int position;

		// Token: 0x04004F3F RID: 20287
		private bool \u25D9\u0093\u00A2\u00A0;

		// Token: 0x04004F40 RID: 20288
		protected internal int maxByte;

		// Token: 0x04004F41 RID: 20289
		protected internal bool isEOFInBuffer;

		// Token: 0x04004F42 RID: 20290
		private bool \u25D8\u00AD\u008B\u009E;

		// Token: 0x04004F43 RID: 20291
		private long[] \u2460\u0086\u00A4\u00AC;

		// Token: 0x04004F44 RID: 20292
		private bool \u2460\u00A8\u00AB\u0081;

		// Token: 0x04004F45 RID: 20293
		protected internal int byte_Ordering;
	}
}
