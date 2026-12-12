using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200021A RID: 538
	public class ArmoredOutputStream : BaseOutputStream
	{
		// Token: 0x06000D55 RID: 3413 RVA: 0x00034470 File Offset: 0x00033470
		private static void Encode(Stream outStream, int[] data, int len)
		{
			byte[] array = new byte[4];
			int num = data[0];
			array[0] = ArmoredOutputStream.encodingTable[(num >> 2) & 63];
			switch (len)
			{
			case 1:
				array[1] = ArmoredOutputStream.encodingTable[(num << 4) & 63];
				array[2] = 61;
				array[3] = 61;
				break;
			case 2:
			{
				int num2 = data[1];
				array[1] = ArmoredOutputStream.encodingTable[((num << 4) | (num2 >> 4)) & 63];
				array[2] = ArmoredOutputStream.encodingTable[(num2 << 2) & 63];
				array[3] = 61;
				break;
			}
			case 3:
			{
				int num3 = data[1];
				int num4 = data[2];
				array[1] = ArmoredOutputStream.encodingTable[((num << 4) | (num3 >> 4)) & 63];
				array[2] = ArmoredOutputStream.encodingTable[((num3 << 2) | (num4 >> 6)) & 63];
				array[3] = ArmoredOutputStream.encodingTable[num4 & 63];
				break;
			}
			}
			outStream.Write(array, 0, array.Length);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00034548 File Offset: 0x00033548
		public ArmoredOutputStream(Stream outStream)
		{
			this.outStream = outStream;
			this.headers = Platform.CreateHashtable();
			this.headers["Version"] = ArmoredOutputStream.version;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000345BC File Offset: 0x000335BC
		public ArmoredOutputStream(Stream outStream, IDictionary headers)
		{
			this.outStream = outStream;
			this.headers = Platform.CreateHashtable(headers);
			this.headers["Version"] = ArmoredOutputStream.version;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00034634 File Offset: 0x00033634
		public void SetHeader(string name, string v)
		{
			this.headers[name] = v;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00034650 File Offset: 0x00033650
		public void ResetHeaders()
		{
			this.headers.Clear();
			this.headers["Version"] = ArmoredOutputStream.version;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00034680 File Offset: 0x00033680
		public void BeginClearText(HashAlgorithmTag hashAlgorithm)
		{
			string text;
			switch (hashAlgorithm)
			{
			case HashAlgorithmTag.MD5:
				text = "MD5";
				goto IL_0082;
			case HashAlgorithmTag.Sha1:
				text = "SHA1";
				goto IL_0082;
			case HashAlgorithmTag.RipeMD160:
				text = "RIPEMD160";
				goto IL_0082;
			case HashAlgorithmTag.MD2:
				text = "MD2";
				goto IL_0082;
			case HashAlgorithmTag.Sha256:
				text = "SHA256";
				goto IL_0082;
			case HashAlgorithmTag.Sha384:
				text = "SHA384";
				goto IL_0082;
			case HashAlgorithmTag.Sha512:
				text = "SHA512";
				goto IL_0082;
			}
			throw new IOException("unknown hash algorithm tag in beginClearText: " + hashAlgorithm);
			IL_0082:
			this.DoWrite("-----BEGIN PGP SIGNED MESSAGE-----" + ArmoredOutputStream.nl);
			this.DoWrite("Hash: " + text + ArmoredOutputStream.nl + ArmoredOutputStream.nl);
			this.clearText = true;
			this.newLine = true;
			this.lastb = 0;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00034754 File Offset: 0x00033754
		public void EndClearText()
		{
			this.clearText = false;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00034768 File Offset: 0x00033768
		public override void WriteByte(byte b)
		{
			if (this.clearText)
			{
				this.outStream.WriteByte(b);
				if (this.newLine)
				{
					if (b != 10 || this.lastb != 13)
					{
						this.newLine = false;
					}
					if (b == 45)
					{
						this.outStream.WriteByte(32);
						this.outStream.WriteByte(45);
					}
				}
				if (b == 13 || (b == 10 && this.lastb != 13))
				{
					this.newLine = true;
				}
				this.lastb = (int)b;
				return;
			}
			if (this.start)
			{
				bool flag = (b & 64) != 0;
				int num;
				if (flag)
				{
					num = (int)(b & 63);
				}
				else
				{
					num = (b & 63) >> 2;
				}
				switch (num)
				{
				case 2:
					this.type = "SIGNATURE";
					goto IL_00EF;
				case 5:
					this.type = "PRIVATE KEY BLOCK";
					goto IL_00EF;
				case 6:
					this.type = "PUBLIC KEY BLOCK";
					goto IL_00EF;
				}
				this.type = "MESSAGE";
				IL_00EF:
				this.DoWrite(ArmoredOutputStream.headerStart + this.type + ArmoredOutputStream.headerTail + ArmoredOutputStream.nl);
				this.WriteHeaderEntry("Version", (string)this.headers["Version"]);
				foreach (object obj in this.headers)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					if (text != "Version")
					{
						string text2 = (string)dictionaryEntry.Value;
						this.WriteHeaderEntry(text, text2);
					}
				}
				this.DoWrite(ArmoredOutputStream.nl);
				this.start = false;
			}
			if (this.bufPtr == 3)
			{
				ArmoredOutputStream.Encode(this.outStream, this.buf, this.bufPtr);
				this.bufPtr = 0;
				if ((++this.chunkCount & 15) == 0)
				{
					this.DoWrite(ArmoredOutputStream.nl);
				}
			}
			this.crc.Update((int)b);
			this.buf[this.bufPtr++] = (int)(b & byte.MaxValue);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000349BC File Offset: 0x000339BC
		public override void Close()
		{
			if (this.type == null)
			{
				return;
			}
			this.DoClose();
			this.type = null;
			this.start = true;
			base.Close();
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x000349EC File Offset: 0x000339EC
		private void DoClose()
		{
			if (this.bufPtr > 0)
			{
				ArmoredOutputStream.Encode(this.outStream, this.buf, this.bufPtr);
			}
			this.DoWrite(ArmoredOutputStream.nl + '=');
			int value = this.crc.Value;
			this.buf[0] = (value >> 16) & 255;
			this.buf[1] = (value >> 8) & 255;
			this.buf[2] = value & 255;
			ArmoredOutputStream.Encode(this.outStream, this.buf, 3);
			this.DoWrite(ArmoredOutputStream.nl);
			this.DoWrite(ArmoredOutputStream.footerStart);
			this.DoWrite(this.type);
			this.DoWrite(ArmoredOutputStream.footerTail);
			this.DoWrite(ArmoredOutputStream.nl);
			this.outStream.Flush();
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00034AC4 File Offset: 0x00033AC4
		private void WriteHeaderEntry(string name, string v)
		{
			this.DoWrite(name + ": " + v + ArmoredOutputStream.nl);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00034AE8 File Offset: 0x00033AE8
		private void DoWrite(string s)
		{
			byte[] array = Strings.ToAsciiByteArray(s);
			this.outStream.Write(array, 0, array.Length);
		}

		// Token: 0x04000810 RID: 2064
		private static readonly byte[] encodingTable = new byte[]
		{
			65, 66, 67, 68, 69, 70, 71, 72, 73, 74,
			75, 76, 77, 78, 79, 80, 81, 82, 83, 84,
			85, 86, 87, 88, 89, 90, 97, 98, 99, 100,
			101, 102, 103, 104, 105, 106, 107, 108, 109, 110,
			111, 112, 113, 114, 115, 116, 117, 118, 119, 120,
			121, 122, 48, 49, 50, 51, 52, 53, 54, 55,
			56, 57, 43, 47
		};

		// Token: 0x04000811 RID: 2065
		private readonly Stream outStream;

		// Token: 0x04000812 RID: 2066
		private int[] buf = new int[3];

		// Token: 0x04000813 RID: 2067
		private int bufPtr = 0;

		// Token: 0x04000814 RID: 2068
		private Crc24 crc = new Crc24();

		// Token: 0x04000815 RID: 2069
		private int chunkCount = 0;

		// Token: 0x04000816 RID: 2070
		private int lastb;

		// Token: 0x04000817 RID: 2071
		private bool start = true;

		// Token: 0x04000818 RID: 2072
		private bool clearText = false;

		// Token: 0x04000819 RID: 2073
		private bool newLine = false;

		// Token: 0x0400081A RID: 2074
		private string type;

		// Token: 0x0400081B RID: 2075
		private static readonly string nl = Platform.NewLine;

		// Token: 0x0400081C RID: 2076
		private static readonly string headerStart = "-----BEGIN PGP ";

		// Token: 0x0400081D RID: 2077
		private static readonly string headerTail = "-----";

		// Token: 0x0400081E RID: 2078
		private static readonly string footerStart = "-----END PGP ";

		// Token: 0x0400081F RID: 2079
		private static readonly string footerTail = "-----";

		// Token: 0x04000820 RID: 2080
		private static readonly string version = "BCPG C# v" + AssemblyInfo.Version;

		// Token: 0x04000821 RID: 2081
		private readonly IDictionary headers;
	}
}
