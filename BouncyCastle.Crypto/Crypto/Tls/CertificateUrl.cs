using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000429 RID: 1065
	public class CertificateUrl
	{
		// Token: 0x06001CA0 RID: 7328 RVA: 0x000985D4 File Offset: 0x000975D4
		public CertificateUrl(byte type, IList urlAndHashList)
		{
			if (!CertChainType.IsValid(type))
			{
				throw new ArgumentException("not a valid CertChainType value", "type");
			}
			if (urlAndHashList == null || urlAndHashList.Count < 1)
			{
				throw new ArgumentException("must have length > 0", "urlAndHashList");
			}
			this.mType = type;
			this.mUrlAndHashList = urlAndHashList;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x0009862C File Offset: 0x0009762C
		public virtual byte Type
		{
			get
			{
				return this.mType;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x00098640 File Offset: 0x00097640
		public virtual IList UrlAndHashList
		{
			get
			{
				return this.mUrlAndHashList;
			}
		}

		// Token: 0x06001CA3 RID: 7331 RVA: 0x00098654 File Offset: 0x00097654
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.mType, output);
			CertificateUrl.ListBuffer16 listBuffer = new CertificateUrl.ListBuffer16();
			foreach (object obj in this.mUrlAndHashList)
			{
				UrlAndHash urlAndHash = (UrlAndHash)obj;
				urlAndHash.Encode(listBuffer);
			}
			listBuffer.EncodeTo(output);
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x000986D4 File Offset: 0x000976D4
		public static CertificateUrl parse(TlsContext context, Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			if (!CertChainType.IsValid(b))
			{
				throw new TlsFatalAlert(50);
			}
			int num = TlsUtilities.ReadUint16(input);
			if (num < 1)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = TlsUtilities.ReadFully(num, input);
			MemoryStream memoryStream = new MemoryStream(array, false);
			IList list = Platform.CreateArrayList();
			while (memoryStream.Position < memoryStream.Length)
			{
				UrlAndHash urlAndHash = UrlAndHash.Parse(context, memoryStream);
				list.Add(urlAndHash);
			}
			return new CertificateUrl(b, list);
		}

		// Token: 0x0400112D RID: 4397
		protected readonly byte mType;

		// Token: 0x0400112E RID: 4398
		protected readonly IList mUrlAndHashList;

		// Token: 0x0200042A RID: 1066
		internal class ListBuffer16 : MemoryStream
		{
			// Token: 0x06001CA5 RID: 7333 RVA: 0x00098750 File Offset: 0x00097750
			internal ListBuffer16()
			{
				TlsUtilities.WriteUint16(0, this);
			}

			// Token: 0x06001CA6 RID: 7334 RVA: 0x0009876C File Offset: 0x0009776C
			internal void EncodeTo(Stream output)
			{
				long num = this.Length - 2L;
				TlsUtilities.CheckUint16(num);
				this.Position = 0L;
				TlsUtilities.WriteUint16((int)num, this);
				this.WriteTo(output);
				Platform.Dispose(this);
			}
		}
	}
}
