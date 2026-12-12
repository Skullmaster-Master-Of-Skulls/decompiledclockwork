using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000424 RID: 1060
	public class Certificate
	{
		// Token: 0x06001C82 RID: 7298 RVA: 0x00097EC0 File Offset: 0x00096EC0
		public Certificate(X509CertificateStructure[] certificateList)
		{
			if (certificateList == null)
			{
				throw new ArgumentNullException("certificateList");
			}
			this.mCertificateList = certificateList;
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00097EE8 File Offset: 0x00096EE8
		public virtual X509CertificateStructure[] GetCertificateList()
		{
			return this.CloneCertificateList();
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00097EFC File Offset: 0x00096EFC
		public virtual X509CertificateStructure GetCertificateAt(int index)
		{
			return this.mCertificateList[index];
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x00097F14 File Offset: 0x00096F14
		public virtual int Length
		{
			get
			{
				return this.mCertificateList.Length;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x00097F2C File Offset: 0x00096F2C
		public virtual bool IsEmpty
		{
			get
			{
				return this.mCertificateList.Length == 0;
			}
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00097F44 File Offset: 0x00096F44
		public virtual void Encode(Stream output)
		{
			IList list = Platform.CreateArrayList(this.mCertificateList.Length);
			int num = 0;
			foreach (X509CertificateStructure asn1Encodable in this.mCertificateList)
			{
				byte[] encoded = asn1Encodable.GetEncoded("DER");
				list.Add(encoded);
				num += encoded.Length + 3;
			}
			TlsUtilities.CheckUint24(num);
			TlsUtilities.WriteUint24(num, output);
			foreach (object obj in list)
			{
				byte[] array2 = (byte[])obj;
				TlsUtilities.WriteOpaque24(array2, output);
			}
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00098008 File Offset: 0x00097008
		public static Certificate Parse(Stream input)
		{
			int num = TlsUtilities.ReadUint24(input);
			if (num == 0)
			{
				return Certificate.EmptyChain;
			}
			byte[] array = TlsUtilities.ReadFully(num, input);
			MemoryStream memoryStream = new MemoryStream(array, false);
			IList list = Platform.CreateArrayList();
			while (memoryStream.Position < memoryStream.Length)
			{
				byte[] array2 = TlsUtilities.ReadOpaque24(memoryStream);
				Asn1Object asn1Object = TlsUtilities.ReadDerObject(array2);
				list.Add(X509CertificateStructure.GetInstance(asn1Object));
			}
			X509CertificateStructure[] array3 = new X509CertificateStructure[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array3[i] = (X509CertificateStructure)list[i];
			}
			return new Certificate(array3);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000980A8 File Offset: 0x000970A8
		protected virtual X509CertificateStructure[] CloneCertificateList()
		{
			return (X509CertificateStructure[])this.mCertificateList.Clone();
		}

		// Token: 0x04001123 RID: 4387
		public static readonly Certificate EmptyChain = new Certificate(new X509CertificateStructure[0]);

		// Token: 0x04001124 RID: 4388
		protected readonly X509CertificateStructure[] mCertificateList;
	}
}
