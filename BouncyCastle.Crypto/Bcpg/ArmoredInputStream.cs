using System;
using System.Collections;
using System.IO;
using System.Text;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000219 RID: 537
	public class ArmoredInputStream : BaseInputStream
	{
		// Token: 0x06000D44 RID: 3396 RVA: 0x00033C60 File Offset: 0x00032C60
		static ArmoredInputStream()
		{
			for (int i = 65; i <= 90; i++)
			{
				ArmoredInputStream.decodingTable[i] = (byte)(i - 65);
			}
			for (int j = 97; j <= 122; j++)
			{
				ArmoredInputStream.decodingTable[j] = (byte)(j - 97 + 26);
			}
			for (int k = 48; k <= 57; k++)
			{
				ArmoredInputStream.decodingTable[k] = (byte)(k - 48 + 52);
			}
			ArmoredInputStream.decodingTable[43] = 62;
			ArmoredInputStream.decodingTable[47] = 63;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00033CE4 File Offset: 0x00032CE4
		private int Decode(int in0, int in1, int in2, int in3, int[] result)
		{
			if (in3 < 0)
			{
				throw new EndOfStreamException("unexpected end of file in armored stream.");
			}
			int num;
			int num2;
			if (in2 == 61)
			{
				num = (int)(ArmoredInputStream.decodingTable[in0] & byte.MaxValue);
				num2 = (int)(ArmoredInputStream.decodingTable[in1] & byte.MaxValue);
				result[2] = ((num << 2) | (num2 >> 4)) & 255;
				return 2;
			}
			int num3;
			if (in3 == 61)
			{
				num = (int)ArmoredInputStream.decodingTable[in0];
				num2 = (int)ArmoredInputStream.decodingTable[in1];
				num3 = (int)ArmoredInputStream.decodingTable[in2];
				result[1] = ((num << 2) | (num2 >> 4)) & 255;
				result[2] = ((num2 << 4) | (num3 >> 2)) & 255;
				return 1;
			}
			num = (int)ArmoredInputStream.decodingTable[in0];
			num2 = (int)ArmoredInputStream.decodingTable[in1];
			num3 = (int)ArmoredInputStream.decodingTable[in2];
			int num4 = (int)ArmoredInputStream.decodingTable[in3];
			result[0] = ((num << 2) | (num2 >> 4)) & 255;
			result[1] = ((num2 << 4) | (num3 >> 2)) & 255;
			result[2] = ((num3 << 6) | num4) & 255;
			return 0;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00033DCC File Offset: 0x00032DCC
		public ArmoredInputStream(Stream input)
			: this(input, true)
		{
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00033DE4 File Offset: 0x00032DE4
		public ArmoredInputStream(Stream input, bool hasHeaders)
		{
			this.input = input;
			this.hasHeaders = hasHeaders;
			if (hasHeaders)
			{
				this.ParseHeaders();
			}
			this.start = false;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00033E78 File Offset: 0x00032E78
		private bool ParseHeaders()
		{
			this.header = null;
			int num = 0;
			bool flag = false;
			this.headerList = Platform.CreateArrayList();
			if (this.restart)
			{
				flag = true;
			}
			else
			{
				int num2;
				while ((num2 = this.input.ReadByte()) >= 0)
				{
					if (num2 == 45 && (num == 0 || num == 10 || num == 13))
					{
						flag = true;
						break;
					}
					num = num2;
				}
			}
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder("-");
				bool flag2 = false;
				bool flag3 = false;
				if (this.restart)
				{
					stringBuilder.Append('-');
				}
				int num2;
				while ((num2 = this.input.ReadByte()) >= 0)
				{
					if (num == 13 && num2 == 10)
					{
						flag3 = true;
					}
					if ((flag2 && num != 13 && num2 == 10) || (flag2 && num2 == 13))
					{
						break;
					}
					if (num2 == 13 || (num != 13 && num2 == 10))
					{
						string text = stringBuilder.ToString();
						if (text.Trim().Length < 1)
						{
							break;
						}
						this.headerList.Add(text);
						stringBuilder.Length = 0;
					}
					if (num2 != 10 && num2 != 13)
					{
						stringBuilder.Append((char)num2);
						flag2 = false;
					}
					else if (num2 == 13 || (num != 13 && num2 == 10))
					{
						flag2 = true;
					}
					num = num2;
				}
				if (flag3)
				{
					this.input.ReadByte();
				}
			}
			if (this.headerList.Count > 0)
			{
				this.header = (string)this.headerList[0];
			}
			this.clearText = "-----BEGIN PGP SIGNED MESSAGE-----".Equals(this.header);
			this.newLineFound = true;
			return flag;
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00033FF4 File Offset: 0x00032FF4
		public bool IsClearText()
		{
			return this.clearText;
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00034008 File Offset: 0x00033008
		public bool IsEndOfStream()
		{
			return this.isEndOfStream;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0003401C File Offset: 0x0003301C
		public string GetArmorHeaderLine()
		{
			return this.header;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00034030 File Offset: 0x00033030
		public string[] GetArmorHeaders()
		{
			if (this.headerList.Count <= 1)
			{
				return null;
			}
			string[] array = new string[this.headerList.Count - 1];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (string)this.headerList[num + 1];
			}
			return array;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00034088 File Offset: 0x00033088
		private int ReadIgnoreSpace()
		{
			int num;
			do
			{
				num = this.input.ReadByte();
			}
			while (num == 32 || num == 9);
			return num;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000340AC File Offset: 0x000330AC
		private int ReadIgnoreWhitespace()
		{
			int num;
			do
			{
				num = this.input.ReadByte();
			}
			while (num == 32 || num == 9 || num == 13 || num == 10);
			return num;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000340DC File Offset: 0x000330DC
		private int ReadByteClearText()
		{
			int num = this.input.ReadByte();
			if (num == 13 || (num == 10 && this.lastC != 13))
			{
				this.newLineFound = true;
			}
			else if (this.newLineFound && num == 45)
			{
				num = this.input.ReadByte();
				if (num == 45)
				{
					this.clearText = false;
					this.start = true;
					this.restart = true;
				}
				else
				{
					num = this.input.ReadByte();
				}
				this.newLineFound = false;
			}
			else if (num != 10 && this.lastC != 13)
			{
				this.newLineFound = false;
			}
			this.lastC = num;
			if (num < 0)
			{
				this.isEndOfStream = true;
			}
			return num;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00034188 File Offset: 0x00033188
		private int ReadClearText(byte[] buffer, int offset, int count)
		{
			int i = offset;
			try
			{
				int num = offset + count;
				while (i < num)
				{
					int num2 = this.ReadByteClearText();
					if (num2 == -1)
					{
						break;
					}
					buffer[i++] = (byte)num2;
				}
			}
			catch (IOException ex)
			{
				if (i == offset)
				{
					throw ex;
				}
			}
			return i - offset;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x000341E0 File Offset: 0x000331E0
		private int DoReadByte()
		{
			if (this.bufPtr > 2 || this.crcFound)
			{
				int num = this.ReadIgnoreSpace();
				if (num == 10 || num == 13)
				{
					num = this.ReadIgnoreWhitespace();
					if (num == 61)
					{
						this.bufPtr = this.Decode(this.ReadIgnoreSpace(), this.ReadIgnoreSpace(), this.ReadIgnoreSpace(), this.ReadIgnoreSpace(), this.outBuf);
						if (this.bufPtr != 0)
						{
							throw new IOException("no crc found in armored message.");
						}
						this.crcFound = true;
						int num2 = ((this.outBuf[0] & 255) << 16) | ((this.outBuf[1] & 255) << 8) | (this.outBuf[2] & 255);
						if (num2 != this.crc.Value)
						{
							throw new IOException("crc check failed in armored message.");
						}
						return this.ReadByte();
					}
					else if (num == 45)
					{
						while ((num = this.input.ReadByte()) >= 0 && num != 10 && num != 13)
						{
						}
						if (!this.crcFound)
						{
							throw new IOException("crc check not found.");
						}
						this.crcFound = false;
						this.start = true;
						this.bufPtr = 3;
						if (num < 0)
						{
							this.isEndOfStream = true;
						}
						return -1;
					}
				}
				if (num < 0)
				{
					this.isEndOfStream = true;
					return -1;
				}
				this.bufPtr = this.Decode(num, this.ReadIgnoreSpace(), this.ReadIgnoreSpace(), this.ReadIgnoreSpace(), this.outBuf);
			}
			return this.outBuf[this.bufPtr++];
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0003435C File Offset: 0x0003335C
		public override int ReadByte()
		{
			if (this.start)
			{
				if (this.hasHeaders)
				{
					this.ParseHeaders();
				}
				this.crc.Reset();
				this.start = false;
			}
			if (this.clearText)
			{
				return this.ReadByteClearText();
			}
			int num = this.DoReadByte();
			this.crc.Update(num);
			return num;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000343B8 File Offset: 0x000333B8
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.start && count > 0)
			{
				if (this.hasHeaders)
				{
					this.ParseHeaders();
				}
				this.start = false;
			}
			if (this.clearText)
			{
				return this.ReadClearText(buffer, offset, count);
			}
			int i = offset;
			try
			{
				int num = offset + count;
				while (i < num)
				{
					int num2 = this.DoReadByte();
					this.crc.Update(num2);
					if (num2 == -1)
					{
						break;
					}
					buffer[i++] = (byte)num2;
				}
			}
			catch (IOException ex)
			{
				if (i == offset)
				{
					throw ex;
				}
			}
			return i - offset;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00034450 File Offset: 0x00033450
		public override void Close()
		{
			Platform.Dispose(this.input);
			base.Close();
		}

		// Token: 0x04000801 RID: 2049
		private static readonly byte[] decodingTable = new byte[128];

		// Token: 0x04000802 RID: 2050
		private Stream input;

		// Token: 0x04000803 RID: 2051
		private bool start = true;

		// Token: 0x04000804 RID: 2052
		private int[] outBuf = new int[3];

		// Token: 0x04000805 RID: 2053
		private int bufPtr = 3;

		// Token: 0x04000806 RID: 2054
		private Crc24 crc = new Crc24();

		// Token: 0x04000807 RID: 2055
		private bool crcFound = false;

		// Token: 0x04000808 RID: 2056
		private bool hasHeaders = true;

		// Token: 0x04000809 RID: 2057
		private string header = null;

		// Token: 0x0400080A RID: 2058
		private bool newLineFound = false;

		// Token: 0x0400080B RID: 2059
		private bool clearText = false;

		// Token: 0x0400080C RID: 2060
		private bool restart = false;

		// Token: 0x0400080D RID: 2061
		private IList headerList = Platform.CreateArrayList();

		// Token: 0x0400080E RID: 2062
		private int lastC = 0;

		// Token: 0x0400080F RID: 2063
		private bool isEndOfStream;
	}
}
