using System;
using System.IO;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x02000244 RID: 580
	internal class EncodedStreamFactory
	{
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x00071946 File Offset: 0x0006FB46
		internal static int DefaultMaxLineLength
		{
			get
			{
				return 70;
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0007194A File Offset: 0x0006FB4A
		internal IEncodableStream GetEncoder(TransferEncoding encoding, Stream stream)
		{
			if (encoding == TransferEncoding.Base64)
			{
				return new Base64Stream(stream, new Base64WriteStateInfo());
			}
			if (encoding == TransferEncoding.QuotedPrintable)
			{
				return new QuotedPrintableStream(stream, true);
			}
			if (encoding == TransferEncoding.SevenBit || encoding == TransferEncoding.EightBit)
			{
				return new EightBitStream(stream);
			}
			throw new NotSupportedException("Encoding Stream");
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00071980 File Offset: 0x0006FB80
		internal IEncodableStream GetEncoderForHeader(Encoding encoding, bool useBase64Encoding, int headerTextLength)
		{
			byte[] array = this.CreateHeader(encoding, useBase64Encoding);
			byte[] array2 = this.CreateFooter();
			WriteStateInfoBase writeStateInfoBase;
			if (useBase64Encoding)
			{
				writeStateInfoBase = new Base64WriteStateInfo(1024, array, array2, EncodedStreamFactory.DefaultMaxLineLength, headerTextLength);
				return new Base64Stream((Base64WriteStateInfo)writeStateInfoBase);
			}
			writeStateInfoBase = new WriteStateInfoBase(1024, array, array2, EncodedStreamFactory.DefaultMaxLineLength, headerTextLength);
			return new QEncodedStream(writeStateInfoBase);
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000719D8 File Offset: 0x0006FBD8
		protected byte[] CreateHeader(Encoding encoding, bool useBase64Encoding)
		{
			string text = string.Format("=?{0}?{1}?", encoding.HeaderName, useBase64Encoding ? "B" : "Q");
			return Encoding.ASCII.GetBytes(text);
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00071A10 File Offset: 0x0006FC10
		protected byte[] CreateFooter()
		{
			return new byte[] { 63, 61 };
		}

		// Token: 0x040016F3 RID: 5875
		private const int defaultMaxLineLength = 70;

		// Token: 0x040016F4 RID: 5876
		private const int initialBufferSize = 1024;
	}
}
