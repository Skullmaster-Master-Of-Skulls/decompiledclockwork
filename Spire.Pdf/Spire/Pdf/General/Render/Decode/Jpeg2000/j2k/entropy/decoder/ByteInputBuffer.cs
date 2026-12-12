using System;
using System.IO;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D1C RID: 3356
	public class ByteInputBuffer
	{
		// Token: 0x0600659B RID: 26011 RVA: 0x0050DBD8 File Offset: 0x0050CBD8
		public ByteInputBuffer(byte[] buf)
		{
			this.ᜀ = buf;
			this.ᜁ = buf.Length;
		}

		// Token: 0x0600659C RID: 26012 RVA: 0x0050DBFC File Offset: 0x0050CBFC
		public ByteInputBuffer(byte[] buf, int offset, int length)
		{
			this.ᜀ = buf;
			this.ᜂ = offset;
			this.ᜁ = offset + length;
		}

		// Token: 0x0600659D RID: 26013 RVA: 0x0050DC28 File Offset: 0x0050CC28
		public virtual void setByteArray(byte[] buf, int offset, int length)
		{
			int num = 12;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 13;
					continue;
				case 1:
					goto IL_0130;
				case 2:
					num = 11;
					continue;
				case 3:
					if (this.ᜁ + length > this.ᜀ.Length)
					{
						num = 9;
						continue;
					}
					num = 8;
					continue;
				case 4:
					if (offset + length > buf.Length)
					{
						num = 6;
						continue;
					}
					goto IL_018A;
				case 5:
					goto IL_0167;
				case 6:
					goto IL_00FA;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0130;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 8:
					if (offset < 0)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 9:
					goto IL_00D4;
				case 10:
					num = 4;
					continue;
				case 11:
					if (length >= 0)
					{
						num = 10;
						continue;
					}
					goto IL_0144;
				case 13:
					if (length >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_0169;
				}
				if (buf == null)
				{
					num = 0;
					continue;
				}
				num = 1;
				continue;
				IL_0130:
				if (offset < 0)
				{
					goto IL_0144;
				}
				num = 2;
			}
			IL_0074:
			if (true)
			{
			}
			this.ᜁ = offset + length;
			this.ᜂ = offset;
			return;
			IL_00D4:
			goto IL_0169;
			IL_00FA:
			IL_0144:
			throw new ArgumentException();
			IL_0167:
			this.ᜂ = this.ᜁ;
			this.ᜁ += length;
			return;
			IL_0169:
			throw new ArgumentException();
			IL_018A:
			this.ᜀ = buf;
			this.ᜁ = offset + length;
			this.ᜂ = offset;
		}

		// Token: 0x0600659E RID: 26014 RVA: 0x0050DDD8 File Offset: 0x0050CDD8
		public virtual void addByteArray(byte[] data, int off, int len)
		{
			lock (this)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0087;
					case 1:
						goto IL_023A;
					case 3:
						goto IL_012E;
					case 4:
						if (len + off > this.ᜀ.Length)
						{
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 5:
						goto IL_023A;
					case 6:
					{
						if (this.ᜁ - this.ᜂ + len <= this.ᜀ.Length)
						{
							num = 7;
							continue;
						}
						byte[] array = this.ᜀ;
						this.ᜀ = new byte[this.ᜁ - this.ᜂ + len];
						Array.Copy(array, this.ᜁ, this.ᜀ, 0, this.ᜁ - this.ᜂ);
						num = 3;
						continue;
					}
					case 7:
						Array.Copy(this.ᜀ, this.ᜂ, this.ᜀ, 0, this.ᜁ - this.ᜂ);
						num = 8;
						continue;
					case 8:
						goto IL_012E;
					case 9:
						if (this.ᜁ + len <= this.ᜀ.Length)
						{
							num = 12;
							continue;
						}
						num = 6;
						continue;
					case 10:
						goto IL_0245;
					case 11:
						if (off >= 0)
						{
							num = 13;
							continue;
						}
						goto IL_01AC;
					case 12:
						Array.Copy(data, off, this.ᜀ, this.ᜁ, len);
						this.ᜁ += len;
						num = 1;
						continue;
					case 13:
						num = 4;
						continue;
					case 14:
						num = 11;
						continue;
					}
					if (len >= 0)
					{
						num = 14;
						continue;
					}
					break;
					IL_012E:
					this.ᜁ -= this.ᜂ;
					this.ᜂ = 0;
					Array.Copy(data, off, this.ᜀ, this.ᜁ, len);
					this.ᜁ += len;
					num = 5;
					continue;
					IL_023A:
					num = 10;
				}
				IL_0087:
				IL_01AC:
				throw new ArgumentException();
				IL_0245:;
			}
		}

		// Token: 0x0600659F RID: 26015 RVA: 0x0050E05C File Offset: 0x0050D05C
		public virtual int readChecked()
		{
			if (this.ᜂ < this.ᜁ)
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
					return (int)(this.ᜀ[this.ᜂ++] & byte.MaxValue);
				}
			}
			throw new EndOfStreamException();
		}

		// Token: 0x060065A0 RID: 26016 RVA: 0x0050E0CC File Offset: 0x0050D0CC
		public virtual int read()
		{
			if (this.ᜂ >= this.ᜁ)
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
					return -1;
				}
			}
			return (int)(this.ᜀ[this.ᜂ++] & byte.MaxValue);
		}

		// Token: 0x04004BA7 RID: 19367
		private long \u2609\u00A0\u00AE\u00A8;

		// Token: 0x04004BA8 RID: 19368
		private byte[] ᜀ;

		// Token: 0x04004BA9 RID: 19369
		private int[] \u2460\u00B0\u0097\u008F;

		// Token: 0x04004BAA RID: 19370
		private int ᜁ;

		// Token: 0x04004BAB RID: 19371
		private int ᜂ;
	}
}
