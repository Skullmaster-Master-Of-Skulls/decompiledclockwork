using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF2 RID: 3314
	public class ISRandomAccessIO : RandomAccessIO
	{
		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x0600647E RID: 25726 RVA: 0x005017DC File Offset: 0x005007DC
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
				return this.ᜅ;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x0600647F RID: 25727 RVA: 0x00501820 File Offset: 0x00500820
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
				return 0;
			}
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x0050185C File Offset: 0x0050085C
		public ISRandomAccessIO(Stream is_Renamed, int size, int inc, int maxsize)
		{
			if (size >= 0 && inc > 0 && maxsize > 0)
			{
				if (is_Renamed != null)
				{
					this.ᜀ = is_Renamed;
					if (size < 2147483647)
					{
						size++;
					}
					this.ᜃ = new byte[size];
					this.ᜂ = inc;
					if (maxsize < 2147483647)
					{
						maxsize++;
					}
					this.ᜁ = maxsize;
					this.ᜅ = 0;
					this.ᜄ = 0;
					this.ᜆ = false;
					return;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x06006481 RID: 25729 RVA: 0x005018E8 File Offset: 0x005008E8
		public ISRandomAccessIO(Stream is_Renamed)
			: this(is_Renamed, 262144, 262144, int.MaxValue)
		{
		}

		// Token: 0x06006482 RID: 25730 RVA: 0x0050190C File Offset: 0x0050090C
		private void ᜁ()
		{
			int num = 12;
			for (;;)
			{
				for (;;)
				{
					int num2 = this.ᜂ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								num2 = this.ᜁ - this.ᜃ.Length;
								num3 = 4;
								continue;
							case 1:
								if (true)
								{
								}
								if (num2 <= 0)
								{
									num3 = 3;
									continue;
								}
								goto IL_006F;
							case 2:
								if (this.ᜃ.Length + num2 > this.ᜁ)
								{
									num3 = 0;
									continue;
								}
								goto IL_00ED;
							case 3:
								goto IL_011C;
							case 4:
								goto IL_00ED;
							}
							break;
							IL_00ED:
							num3 = 1;
						}
						break;
					}
					}
				}
			}
			byte[] array;
			try
			{
				IL_006F:
				array = new byte[this.ᜃ.Length + this.ᜂ];
				goto IL_011E;
			}
			catch (OutOfMemoryException)
			{
				throw new IOException(PdfNamedAction.b("얉曆揄낏\ufd91\uf293뚕\uf597ﾙ\uf19b\uf19d튟\udba1蒣튥잧誩쾫쾭펯\udab1톳隵톷풹첻쮽뒿\ue2c1ꃃꟅ볇ꯉ", num));
			}
			goto IL_009E;
			IL_011E:
			Array.Copy(this.ᜃ, 0, array, 0, this.ᜄ);
			this.ᜃ = array;
			return;
			IL_009E:
			throw new IOException(PdfNamedAction.b("\ud889\ue98b\uef8d\uf38f晴\uf193\uf295뢗\uf799ﶛ\ue69d즟쾡톣쮥袧즩춫춭\ud8afힱ钳억톷삹\ud9bb麽\ue8bf", num) + this.ᜁ + PdfNamedAction.b("ꎉ", num));
			IL_011C:
			goto IL_009E;
		}

		// Token: 0x06006483 RID: 25731 RVA: 0x00501A64 File Offset: 0x00500A64
		private void ᜀ()
		{
			int num = 0;
			int num2 = 15;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					num3 = 1;
					num2 = 11;
					continue;
				case 1:
					if (num3 == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_019D;
				case 2:
					num2 = 8;
					continue;
				case 3:
					goto IL_0122;
				case 4:
					goto IL_0071;
				case 5:
					if (this.ᜄ + num3 <= this.ᜃ.Length)
					{
						goto IL_01BA;
					}
					this.ᜁ();
					num2 = 7;
					continue;
				case 6:
					goto IL_0092;
				case 7:
					goto IL_019D;
				case 8:
					if (num4 <= 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0092;
				case 9:
					if (num4 > 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_0076;
				case 10:
					goto IL_0076;
				case 11:
					if (true)
					{
					}
					goto IL_019D;
				case 12:
					return;
				case 13:
					if (num4 <= 0)
					{
						num2 = 14;
						continue;
					}
					return;
				case 14:
					this.ᜆ = true;
					this.ᜀ.Close();
					this.ᜀ = null;
					num2 = 12;
					continue;
				case 16:
					if (num3 > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0122;
				case 17:
					this.ᜄ += num4;
					num3 -= num4;
					num2 = 10;
					continue;
				}
				if (this.ᜆ)
				{
					num2 = 4;
					continue;
				}
				long num5 = this.ᜀ.Length - this.ᜀ.Position;
				num3 = (int)num5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01BA;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				IL_0076:
				num2 = 16;
				continue;
				IL_0092:
				num4 = this.ᜀ.Read(this.ᜃ, this.ᜄ, num3);
				num2 = 9;
				continue;
				IL_0122:
				num2 = 13;
				continue;
				IL_019D:
				num2 = 5;
				continue;
				IL_01BA:
				num2 = 6;
			}
			IL_0071:
			throw new ArgumentException(PdfNamedAction.b("㽽\uec7f\uf081\ue183\ue785\uec87\uf389겋ﲍ\uf58f\uf391\uf793ﺕﶗﺙ벛\udb9d\uef9f\ue4a1", num));
		}

		// Token: 0x06006484 RID: 25732 RVA: 0x00501C94 File Offset: 0x00500C94
		public virtual void close()
		{
			for (;;)
			{
				this.ᜃ = null;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						goto IL_0059;
					case 2:
						if (this.ᜆ)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0059;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
					IL_0059:
					this.ᜀ.Close();
					this.ᜀ = null;
					num = 0;
				}
			}
		}

		// Token: 0x06006485 RID: 25733 RVA: 0x00501D20 File Offset: 0x00500D20
		public virtual void seek(int off)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0077;
					default:
						goto IL_005A;
					}
					break;
				case 3:
					if (off > this.ᜄ)
					{
						goto IL_0077;
					}
					goto IL_0081;
				}
				if (this.ᜆ)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				goto IL_0081;
				IL_0077:
				num = 2;
			}
			IL_005A:
			if (false)
			{
			}
			throw new EndOfStreamException();
			IL_0081:
			this.ᜅ = off;
		}

		// Token: 0x06006486 RID: 25734 RVA: 0x00501DB8 File Offset: 0x00500DB8
		public virtual int length()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.ᜆ)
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
							num = 3;
							continue;
						}
					}
					else
					{
						this.ᜀ();
					}
					num = 2;
					continue;
				case 2:
					goto IL_0034;
				case 3:
					goto IL_0068;
				}
				goto IL_0020;
				IL_0034:
				num = 1;
				continue;
				IL_0020:
				if (true)
				{
				}
				goto IL_0034;
			}
			IL_0068:
			return this.ᜄ;
		}

		// Token: 0x06006487 RID: 25735 RVA: 0x00501E48 File Offset: 0x00500E48
		public virtual byte readByte()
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

		// Token: 0x06006488 RID: 25736 RVA: 0x00501E8C File Offset: 0x00500E8C
		public virtual byte read()
		{
			int num = 16;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜅ > this.ᜄ)
					{
						num2 = 5;
						continue;
					}
					goto IL_0169;
				case 1:
					goto IL_005E;
				case 2:
					goto IL_012A;
				case 3:
					if (this.ᜅ == this.ᜄ)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					num2 = 6;
					continue;
				case 5:
					goto IL_00FF;
				case 6:
					if (this.ᜅ < this.ᜄ)
					{
						num2 = 9;
						continue;
					}
					this.ᜀ();
					num2 = 2;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						if (!this.ᜆ)
						{
							num2 = 4;
							continue;
						}
						goto IL_0066;
					}
					break;
				case 9:
					goto IL_0066;
				case 10:
					goto IL_0099;
				}
				if (this.ᜅ < this.ᜄ)
				{
					num2 = 1;
					continue;
				}
				goto IL_012A;
				IL_0066:
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_012A:
				num2 = 8;
			}
			IL_005E:
			return this.ᜃ[this.ᜅ++];
			IL_0099:
			throw new EndOfStreamException();
			IL_00FF:
			throw new IOException(PdfNamedAction.b("\ude8dﾏ\ue191ﶓ\ue295\uf197\uf599\uf29b뺝슟잡\udda3즥욧캩貫\uebadﾯ\uf4b1", num));
			IL_0169:
			return this.ᜃ[this.ᜅ++];
		}

		// Token: 0x06006489 RID: 25737 RVA: 0x0050201C File Offset: 0x0050101C
		public virtual void readFully(byte[] b, int off, int n)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!this.ᜆ)
					{
						num = 1;
						continue;
					}
					goto IL_006A;
				case 1:
					num = 3;
					continue;
				case 2:
					if (this.ᜅ + n > this.ᜄ)
					{
						num = 6;
						continue;
					}
					goto IL_012B;
				case 3:
					if (this.ᜅ + n <= this.ᜄ)
					{
						goto IL_011B;
					}
					this.ᜀ();
					num = 5;
					continue;
				case 5:
					if (true)
					{
					}
					goto IL_0092;
				case 6:
					goto IL_0090;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						goto IL_0062;
					}
					break;
				case 8:
					goto IL_006A;
				}
				if (this.ᜅ + n <= this.ᜄ)
				{
					num = 7;
					continue;
				}
				goto IL_0092;
				IL_006A:
				num = 2;
				continue;
				IL_0092:
				num = 0;
				continue;
				IL_011B:
				num = 8;
			}
			IL_0062:
			if (false)
			{
			}
			Array.Copy(this.ᜃ, this.ᜅ, b, off, n);
			this.ᜅ += n;
			return;
			IL_0090:
			throw new EndOfStreamException();
			IL_012B:
			Array.Copy(this.ᜃ, this.ᜅ, b, off, n);
			this.ᜅ += n;
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x00502178 File Offset: 0x00501178
		public virtual byte readUnsignedByte()
		{
			if (true)
			{
			}
			if (this.ᜅ >= this.ᜄ)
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
					return this.read();
				}
			}
			return this.ᜃ[this.ᜅ++];
		}

		// Token: 0x0600648B RID: 25739 RVA: 0x005021E4 File Offset: 0x005011E4
		public virtual short readShort()
		{
			if (this.ᜅ + 1 >= this.ᜄ)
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
					return (short)(((int)this.read() << 8) | (int)this.read());
				}
			}
			if (true)
			{
			}
			return (short)(((int)this.ᜃ[this.ᜅ++] << 8) | (int)(byte.MaxValue & this.ᜃ[this.ᜅ++]));
		}

		// Token: 0x0600648C RID: 25740 RVA: 0x0050227C File Offset: 0x0050127C
		public virtual int readUnsignedShort()
		{
			if (this.ᜅ + 1 < this.ᜄ)
			{
				if (true)
				{
				}
			}
			else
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
					return ((int)this.read() << 8) | (int)this.read();
				}
			}
			return ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 8) | (int)(byte.MaxValue & this.ᜃ[this.ᜅ++]);
		}

		// Token: 0x0600648D RID: 25741 RVA: 0x00502318 File Offset: 0x00501318
		public virtual int readInt()
		{
			if (this.ᜅ + 3 >= this.ᜄ)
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
					return ((int)this.read() << 24) | ((int)this.read() << 16) | ((int)this.read() << 8) | (int)this.read();
				}
			}
			if (true)
			{
			}
			return ((int)this.ᜃ[this.ᜅ++] << 24) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 16) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 8) | (int)(byte.MaxValue & this.ᜃ[this.ᜅ++]);
		}

		// Token: 0x0600648E RID: 25742 RVA: 0x0050240C File Offset: 0x0050140C
		public virtual long readUnsignedInt()
		{
			if (this.ᜅ + 3 >= this.ᜄ)
			{
				if (true)
				{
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
					return -1L & (long)(((int)this.read() << 24) | ((int)this.read() << 16) | ((int)this.read() << 8) | (int)this.read());
				}
			}
			return -1L & (long)(((int)this.ᜃ[this.ᜅ++] << 24) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 16) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 8) | (int)(byte.MaxValue & this.ᜃ[this.ᜅ++]));
		}

		// Token: 0x0600648F RID: 25743 RVA: 0x00502508 File Offset: 0x00501508
		public virtual long readLong()
		{
			if (true)
			{
			}
			if (this.ᜅ + 7 >= this.ᜄ)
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
					return (long)(((ulong)this.read() << 56) | ((ulong)this.read() << 48) | ((ulong)this.read() << 40) | ((ulong)this.read() << 32) | ((ulong)this.read() << 24) | ((ulong)this.read() << 16) | ((ulong)this.read() << 8) | (ulong)this.read());
				}
			}
			return (long)(((ulong)this.ᜃ[this.ᜅ++] << 56) | ((ulong)this.ᜃ[this.ᜅ++] << 48) | ((ulong)this.ᜃ[this.ᜅ++] << 40) | ((ulong)this.ᜃ[this.ᜅ++] << 32) | ((ulong)this.ᜃ[this.ᜅ++] << 24) | ((ulong)this.ᜃ[this.ᜅ++] << 16) | ((ulong)this.ᜃ[this.ᜅ++] << 8) | (ulong)this.ᜃ[this.ᜅ++]);
		}

		// Token: 0x06006490 RID: 25744 RVA: 0x00502698 File Offset: 0x00501698
		public virtual float readFloat()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				int num2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0098;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						goto IL_013A;
					case 2:
						if (true)
						{
						}
						num2 = ((int)this.ᜃ[this.ᜅ++] << 24) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 16) | ((int)(byte.MaxValue & this.ᜃ[this.ᜅ++]) << 8) | (int)(byte.MaxValue & this.ᜃ[this.ᜅ++]);
						num = 1;
						continue;
					case 3:
						goto IL_00A1;
					}
					if (this.ᜅ + 3 < this.ᜄ)
					{
						num = 2;
						continue;
					}
					num2 = ((int)this.read() << 24) | ((int)this.read() << 16) | ((int)this.read() << 8) | (int)this.read();
					IL_0098:
					num = 3;
				}
				IL_00A1:
				IL_013A:
				return BitConverter.ToSingle(BitConverter.GetBytes(num2), 0);
			}
			}
		}

		// Token: 0x06006491 RID: 25745 RVA: 0x005027F0 File Offset: 0x005017F0
		public virtual double readDouble()
		{
			long num2;
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_00B6;
						case 2:
							num2 = (long)(((ulong)this.ᜃ[this.ᜅ++] << 56) | ((ulong)this.ᜃ[this.ᜅ++] << 48) | ((ulong)this.ᜃ[this.ᜅ++] << 40) | ((ulong)this.ᜃ[this.ᜅ++] << 32) | ((ulong)this.ᜃ[this.ᜅ++] << 24) | ((ulong)this.ᜃ[this.ᜅ++] << 16) | ((ulong)this.ᜃ[this.ᜅ++] << 8) | (ulong)this.ᜃ[this.ᜅ++]);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num = 3;
								continue;
							}
							break;
						case 3:
							goto IL_01DB;
						}
						if (this.ᜅ + 7 < this.ᜄ)
						{
							if (true)
							{
							}
							num = 2;
						}
						else
						{
							num2 = (long)(((ulong)this.read() << 56) | ((ulong)this.read() << 48) | ((ulong)this.read() << 40) | ((ulong)this.read() << 32) | ((ulong)this.read() << 24) | ((ulong)this.read() << 16) | ((ulong)this.read() << 8) | (ulong)this.read());
							num = 1;
						}
					}
					break;
				}
				}
			}
			IL_00B6:
			IL_01DB:
			return BitConverter.ToDouble(BitConverter.GetBytes(num2), 0);
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x005029E8 File Offset: 0x005019E8
		public virtual int skipBytes(int n)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006C:
				num = 3;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 2:
					num = 0;
					continue;
				case 3:
					goto IL_0074;
				}
				if (!this.ᜆ)
				{
					goto IL_0080;
				}
				num = 2;
			}
			IL_005C:
			if (this.ᜅ + n > this.ᜄ)
			{
				goto IL_006C;
			}
			goto IL_0080;
			IL_0074:
			throw new EndOfStreamException();
			IL_0080:
			if (true)
			{
			}
			this.ᜅ += n;
			return n;
		}

		// Token: 0x06006493 RID: 25747 RVA: 0x00502A8C File Offset: 0x00501A8C
		public virtual void flush()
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
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x00502AC8 File Offset: 0x00501AC8
		public virtual void write(byte b)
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
			throw new IOException(PdfNamedAction.b("\uf182\ue084\ue686\ued88Ꚋ\ue28c\ue18e\ufd90\uea92", num));
		}

		// Token: 0x06006495 RID: 25749 RVA: 0x00502B20 File Offset: 0x00501B20
		public virtual void writeByte(int v)
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new IOException(PdfNamedAction.b("ﾌ\uea8e\uf090\uf792뢔\uf896\uf798\uf79a\ue49c", num));
		}

		// Token: 0x06006496 RID: 25750 RVA: 0x00502B78 File Offset: 0x00501B78
		public virtual void writeShort(int v)
		{
			int num = 15;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			throw new IOException(PdfNamedAction.b("ﾌ\uea8e\uf090\uf792뢔\uf896\uf798\uf79a\ue49c", num));
		}

		// Token: 0x06006497 RID: 25751 RVA: 0x00502BD0 File Offset: 0x00501BD0
		public virtual void writeInt(int v)
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new IOException(PdfNamedAction.b("\uf586\uec88\uea8a\ue98cꊎﺐﶒ璉\uee96", num));
		}

		// Token: 0x06006498 RID: 25752 RVA: 0x00502C28 File Offset: 0x00501C28
		public virtual void writeLong(long v)
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new IOException(PdfNamedAction.b("\uf380\ue682\ue484\ue386ꒈ\ue48a\ue38c\ue38e\ue890", num));
		}

		// Token: 0x06006499 RID: 25753 RVA: 0x00502C80 File Offset: 0x00501C80
		public virtual void writeFloat(float v)
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new IOException(PdfNamedAction.b("慎\uef89\ued8b\uea8d붏\ufd91望歹\ue197", num));
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x00502CD8 File Offset: 0x00501CD8
		public virtual void writeDouble(double v)
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new IOException(PdfNamedAction.b("\uf889\ue98b\uef8d\uf48f뾑ﮓ\uf895\uf497\ue399", num));
		}

		// Token: 0x04004AC2 RID: 19138
		private byte \u2609\u00A6\u0090\u0085;

		// Token: 0x04004AC3 RID: 19139
		private float \u2609\u0092\u0088\u00A8;

		// Token: 0x04004AC4 RID: 19140
		private Stream ᜀ;

		// Token: 0x04004AC5 RID: 19141
		private int ᜁ;

		// Token: 0x04004AC6 RID: 19142
		private int ᜂ;

		// Token: 0x04004AC7 RID: 19143
		private byte[] ᜃ;

		// Token: 0x04004AC8 RID: 19144
		private int ᜄ;

		// Token: 0x04004AC9 RID: 19145
		private int ᜅ;

		// Token: 0x04004ACA RID: 19146
		private bool ᜆ;
	}
}
