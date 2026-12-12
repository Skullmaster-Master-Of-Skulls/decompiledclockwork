using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001EF RID: 495
	public abstract class DerGenerator : Asn1Generator
	{
		// Token: 0x06000C62 RID: 3170 RVA: 0x000313D4 File Offset: 0x000303D4
		protected DerGenerator(Stream outStream)
			: base(outStream)
		{
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000313F0 File Offset: 0x000303F0
		protected DerGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream)
		{
			this._tagged = true;
			this._isExplicit = isExplicit;
			this._tagNo = tagNo;
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00031420 File Offset: 0x00030420
		private static void WriteLength(Stream outStr, int length)
		{
			if (length > 127)
			{
				int num = 1;
				int num2 = length;
				while ((num2 >>= 8) != 0)
				{
					num++;
				}
				outStr.WriteByte((byte)(num | 128));
				for (int i = (num - 1) * 8; i >= 0; i -= 8)
				{
					outStr.WriteByte((byte)(length >> i));
				}
				return;
			}
			outStr.WriteByte((byte)length);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00031478 File Offset: 0x00030478
		internal static void WriteDerEncoded(Stream outStream, int tag, byte[] bytes)
		{
			outStream.WriteByte((byte)tag);
			DerGenerator.WriteLength(outStream, bytes.Length);
			outStream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000314A4 File Offset: 0x000304A4
		internal void WriteDerEncoded(int tag, byte[] bytes)
		{
			if (!this._tagged)
			{
				DerGenerator.WriteDerEncoded(base.Out, tag, bytes);
				return;
			}
			int num = this._tagNo | 128;
			if (this._isExplicit)
			{
				int num2 = this._tagNo | 32 | 128;
				MemoryStream memoryStream = new MemoryStream();
				DerGenerator.WriteDerEncoded(memoryStream, tag, bytes);
				DerGenerator.WriteDerEncoded(base.Out, num2, memoryStream.ToArray());
				return;
			}
			if ((tag & 32) != 0)
			{
				num |= 32;
			}
			DerGenerator.WriteDerEncoded(base.Out, num, bytes);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00031528 File Offset: 0x00030528
		internal static void WriteDerEncoded(Stream outStr, int tag, Stream inStr)
		{
			DerGenerator.WriteDerEncoded(outStr, tag, Streams.ReadAll(inStr));
		}

		// Token: 0x040007C7 RID: 1991
		private bool _tagged = false;

		// Token: 0x040007C8 RID: 1992
		private bool _isExplicit;

		// Token: 0x040007C9 RID: 1993
		private int _tagNo;
	}
}
