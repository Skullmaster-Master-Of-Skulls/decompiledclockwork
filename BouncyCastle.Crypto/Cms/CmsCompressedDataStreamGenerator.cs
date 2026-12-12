using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000261 RID: 609
	public class CmsCompressedDataStreamGenerator
	{
		// Token: 0x06000EB3 RID: 3763 RVA: 0x00039EB4 File Offset: 0x00038EB4
		public void SetBufferSize(int bufferSize)
		{
			this._bufferSize = bufferSize;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00039EC8 File Offset: 0x00038EC8
		public Stream Open(Stream outStream, string compressionOID)
		{
			return this.Open(outStream, CmsObjectIdentifiers.Data.Id, compressionOID);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00039EE8 File Offset: 0x00038EE8
		public Stream Open(Stream outStream, string contentOID, string compressionOID)
		{
			BerSequenceGenerator berSequenceGenerator = new BerSequenceGenerator(outStream);
			berSequenceGenerator.AddObject(CmsObjectIdentifiers.CompressedData);
			BerSequenceGenerator berSequenceGenerator2 = new BerSequenceGenerator(berSequenceGenerator.GetRawOutputStream(), 0, true);
			berSequenceGenerator2.AddObject(new DerInteger(0));
			berSequenceGenerator2.AddObject(new AlgorithmIdentifier(new DerObjectIdentifier("1.2.840.113549.1.9.16.3.8")));
			BerSequenceGenerator berSequenceGenerator3 = new BerSequenceGenerator(berSequenceGenerator2.GetRawOutputStream());
			berSequenceGenerator3.AddObject(new DerObjectIdentifier(contentOID));
			Stream stream = CmsUtilities.CreateBerOctetOutputStream(berSequenceGenerator3.GetRawOutputStream(), 0, true, this._bufferSize);
			return new CmsCompressedDataStreamGenerator.CmsCompressedOutputStream(new ZOutputStream(stream, -1), berSequenceGenerator, berSequenceGenerator2, berSequenceGenerator3);
		}

		// Token: 0x0400093B RID: 2363
		public const string ZLib = "1.2.840.113549.1.9.16.3.8";

		// Token: 0x0400093C RID: 2364
		private int _bufferSize;

		// Token: 0x02000262 RID: 610
		private class CmsCompressedOutputStream : BaseOutputStream
		{
			// Token: 0x06000EB6 RID: 3766 RVA: 0x00039F74 File Offset: 0x00038F74
			internal CmsCompressedOutputStream(ZOutputStream outStream, BerSequenceGenerator sGen, BerSequenceGenerator cGen, BerSequenceGenerator eiGen)
			{
				this._out = outStream;
				this._sGen = sGen;
				this._cGen = cGen;
				this._eiGen = eiGen;
			}

			// Token: 0x06000EB7 RID: 3767 RVA: 0x00039FA4 File Offset: 0x00038FA4
			public override void WriteByte(byte b)
			{
				this._out.WriteByte(b);
			}

			// Token: 0x06000EB8 RID: 3768 RVA: 0x00039FC0 File Offset: 0x00038FC0
			public override void Write(byte[] bytes, int off, int len)
			{
				this._out.Write(bytes, off, len);
			}

			// Token: 0x06000EB9 RID: 3769 RVA: 0x00039FDC File Offset: 0x00038FDC
			public override void Close()
			{
				Platform.Dispose(this._out);
				this._eiGen.Close();
				this._cGen.Close();
				this._sGen.Close();
				base.Close();
			}

			// Token: 0x0400093D RID: 2365
			private ZOutputStream _out;

			// Token: 0x0400093E RID: 2366
			private BerSequenceGenerator _sGen;

			// Token: 0x0400093F RID: 2367
			private BerSequenceGenerator _cGen;

			// Token: 0x04000940 RID: 2368
			private BerSequenceGenerator _eiGen;
		}
	}
}
