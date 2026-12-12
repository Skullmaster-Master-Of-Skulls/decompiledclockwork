using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000669 RID: 1641
	public class X509CertificateParser
	{
		// Token: 0x060033F4 RID: 13300 RVA: 0x0011B14C File Offset: 0x0011A14C
		private X509Certificate ReadDerCertificate(Asn1InputStream dIn)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)dIn.ReadObject();
			if (asn1Sequence.Count > 1 && asn1Sequence[0] is DerObjectIdentifier && asn1Sequence[0].Equals(PkcsObjectIdentifiers.SignedData))
			{
				this.sData = SignedData.GetInstance(Asn1Sequence.GetInstance((Asn1TaggedObject)asn1Sequence[1], true)).Certificates;
				return this.GetCertificate();
			}
			return this.CreateX509Certificate(X509CertificateStructure.GetInstance(asn1Sequence));
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x0011B1C4 File Offset: 0x0011A1C4
		private X509Certificate GetCertificate()
		{
			if (this.sData != null)
			{
				while (this.sDataObjectCount < this.sData.Count)
				{
					object obj = this.sData[this.sDataObjectCount++];
					if (obj is Asn1Sequence)
					{
						return this.CreateX509Certificate(X509CertificateStructure.GetInstance(obj));
					}
				}
			}
			return null;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x0011B224 File Offset: 0x0011A224
		private X509Certificate ReadPemCertificate(Stream inStream)
		{
			Asn1Sequence asn1Sequence = X509CertificateParser.PemCertParser.ReadPemObject(inStream);
			if (asn1Sequence != null)
			{
				return this.CreateX509Certificate(X509CertificateStructure.GetInstance(asn1Sequence));
			}
			return null;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x0011B250 File Offset: 0x0011A250
		protected virtual X509Certificate CreateX509Certificate(X509CertificateStructure c)
		{
			return new X509Certificate(c);
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x0011B264 File Offset: 0x0011A264
		public X509Certificate ReadCertificate(byte[] input)
		{
			return this.ReadCertificate(new MemoryStream(input, false));
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x0011B280 File Offset: 0x0011A280
		public ICollection ReadCertificates(byte[] input)
		{
			return this.ReadCertificates(new MemoryStream(input, false));
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x0011B29C File Offset: 0x0011A29C
		public X509Certificate ReadCertificate(Stream inStream)
		{
			if (inStream == null)
			{
				throw new ArgumentNullException("inStream");
			}
			if (!inStream.CanRead)
			{
				throw new ArgumentException("inStream must be read-able", "inStream");
			}
			if (this.currentStream == null)
			{
				this.currentStream = inStream;
				this.sData = null;
				this.sDataObjectCount = 0;
			}
			else if (this.currentStream != inStream)
			{
				this.currentStream = inStream;
				this.sData = null;
				this.sDataObjectCount = 0;
			}
			X509Certificate x509Certificate;
			try
			{
				if (this.sData != null)
				{
					if (this.sDataObjectCount != this.sData.Count)
					{
						x509Certificate = this.GetCertificate();
					}
					else
					{
						this.sData = null;
						this.sDataObjectCount = 0;
						x509Certificate = null;
					}
				}
				else
				{
					PushbackStream pushbackStream = new PushbackStream(inStream);
					int num = pushbackStream.ReadByte();
					if (num < 0)
					{
						x509Certificate = null;
					}
					else
					{
						pushbackStream.Unread(num);
						if (num != 48)
						{
							x509Certificate = this.ReadPemCertificate(pushbackStream);
						}
						else
						{
							x509Certificate = this.ReadDerCertificate(new Asn1InputStream(pushbackStream));
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new CertificateException("Failed to read certificate", ex);
			}
			return x509Certificate;
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x0011B3A8 File Offset: 0x0011A3A8
		public ICollection ReadCertificates(Stream inStream)
		{
			IList list = Platform.CreateArrayList();
			X509Certificate x509Certificate;
			while ((x509Certificate = this.ReadCertificate(inStream)) != null)
			{
				list.Add(x509Certificate);
			}
			return list;
		}

		// Token: 0x040019F8 RID: 6648
		private static readonly PemParser PemCertParser = new PemParser("CERTIFICATE");

		// Token: 0x040019F9 RID: 6649
		private Asn1Set sData;

		// Token: 0x040019FA RID: 6650
		private int sDataObjectCount;

		// Token: 0x040019FB RID: 6651
		private Stream currentStream;
	}
}
