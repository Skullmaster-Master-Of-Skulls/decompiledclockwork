using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000425 RID: 1061
	public class CertificateRequest
	{
		// Token: 0x06001C8B RID: 7307 RVA: 0x000980E8 File Offset: 0x000970E8
		public CertificateRequest(byte[] certificateTypes, IList supportedSignatureAlgorithms, IList certificateAuthorities)
		{
			this.mCertificateTypes = certificateTypes;
			this.mSupportedSignatureAlgorithms = supportedSignatureAlgorithms;
			this.mCertificateAuthorities = certificateAuthorities;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00098110 File Offset: 0x00097110
		public virtual byte[] CertificateTypes
		{
			get
			{
				return this.mCertificateTypes;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001C8D RID: 7309 RVA: 0x00098124 File Offset: 0x00097124
		public virtual IList SupportedSignatureAlgorithms
		{
			get
			{
				return this.mSupportedSignatureAlgorithms;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00098138 File Offset: 0x00097138
		public virtual IList CertificateAuthorities
		{
			get
			{
				return this.mCertificateAuthorities;
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0009814C File Offset: 0x0009714C
		public virtual void Encode(Stream output)
		{
			if (this.mCertificateTypes == null || this.mCertificateTypes.Length == 0)
			{
				TlsUtilities.WriteUint8(0, output);
			}
			else
			{
				TlsUtilities.WriteUint8ArrayWithUint8Length(this.mCertificateTypes, output);
			}
			if (this.mSupportedSignatureAlgorithms != null)
			{
				TlsUtilities.EncodeSupportedSignatureAlgorithms(this.mSupportedSignatureAlgorithms, false, output);
			}
			if (this.mCertificateAuthorities == null || this.mCertificateAuthorities.Count < 1)
			{
				TlsUtilities.WriteUint16(0, output);
				return;
			}
			IList list = Platform.CreateArrayList(this.mCertificateAuthorities.Count);
			int num = 0;
			foreach (object obj in this.mCertificateAuthorities)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				byte[] encoded = asn1Encodable.GetEncoded("DER");
				list.Add(encoded);
				num += encoded.Length + 2;
			}
			TlsUtilities.CheckUint16(num);
			TlsUtilities.WriteUint16(num, output);
			foreach (object obj2 in list)
			{
				byte[] array = (byte[])obj2;
				TlsUtilities.WriteOpaque16(array, output);
			}
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000982A0 File Offset: 0x000972A0
		public static CertificateRequest Parse(TlsContext context, Stream input)
		{
			int num = (int)TlsUtilities.ReadUint8(input);
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = TlsUtilities.ReadUint8(input);
			}
			IList list = null;
			if (TlsUtilities.IsTlsV12(context))
			{
				list = TlsUtilities.ParseSupportedSignatureAlgorithms(false, input);
			}
			IList list2 = Platform.CreateArrayList();
			byte[] array2 = TlsUtilities.ReadOpaque16(input);
			MemoryStream memoryStream = new MemoryStream(array2, false);
			while (memoryStream.Position < memoryStream.Length)
			{
				byte[] array3 = TlsUtilities.ReadOpaque16(memoryStream);
				Asn1Object asn1Object = TlsUtilities.ReadDerObject(array3);
				list2.Add(X509Name.GetInstance(asn1Object));
			}
			return new CertificateRequest(array, list, list2);
		}

		// Token: 0x04001125 RID: 4389
		protected readonly byte[] mCertificateTypes;

		// Token: 0x04001126 RID: 4390
		protected readonly IList mSupportedSignatureAlgorithms;

		// Token: 0x04001127 RID: 4391
		protected readonly IList mCertificateAuthorities;
	}
}
