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
	// Token: 0x02000665 RID: 1637
	public class X509AttrCertParser
	{
		// Token: 0x060033BA RID: 13242 RVA: 0x0011A094 File Offset: 0x00119094
		private IX509AttributeCertificate ReadDerCertificate(Asn1InputStream dIn)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)dIn.ReadObject();
			if (asn1Sequence.Count > 1 && asn1Sequence[0] is DerObjectIdentifier && asn1Sequence[0].Equals(PkcsObjectIdentifiers.SignedData))
			{
				this.sData = SignedData.GetInstance(Asn1Sequence.GetInstance((Asn1TaggedObject)asn1Sequence[1], true)).Certificates;
				return this.GetCertificate();
			}
			return new X509V2AttributeCertificate(AttributeCertificate.GetInstance(asn1Sequence));
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x0011A10C File Offset: 0x0011910C
		private IX509AttributeCertificate GetCertificate()
		{
			if (this.sData != null)
			{
				while (this.sDataObjectCount < this.sData.Count)
				{
					object obj = this.sData[this.sDataObjectCount++];
					if (obj is Asn1TaggedObject && ((Asn1TaggedObject)obj).TagNo == 2)
					{
						return new X509V2AttributeCertificate(AttributeCertificate.GetInstance(Asn1Sequence.GetInstance((Asn1TaggedObject)obj, false)));
					}
				}
			}
			return null;
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x0011A184 File Offset: 0x00119184
		private IX509AttributeCertificate ReadPemCertificate(Stream inStream)
		{
			Asn1Sequence asn1Sequence = X509AttrCertParser.PemAttrCertParser.ReadPemObject(inStream);
			if (asn1Sequence != null)
			{
				return new X509V2AttributeCertificate(AttributeCertificate.GetInstance(asn1Sequence));
			}
			return null;
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x0011A1B0 File Offset: 0x001191B0
		public IX509AttributeCertificate ReadAttrCert(byte[] input)
		{
			return this.ReadAttrCert(new MemoryStream(input, false));
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x0011A1CC File Offset: 0x001191CC
		public ICollection ReadAttrCerts(byte[] input)
		{
			return this.ReadAttrCerts(new MemoryStream(input, false));
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x0011A1E8 File Offset: 0x001191E8
		public IX509AttributeCertificate ReadAttrCert(Stream inStream)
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
			IX509AttributeCertificate ix509AttributeCertificate;
			try
			{
				if (this.sData != null)
				{
					if (this.sDataObjectCount != this.sData.Count)
					{
						ix509AttributeCertificate = this.GetCertificate();
					}
					else
					{
						this.sData = null;
						this.sDataObjectCount = 0;
						ix509AttributeCertificate = null;
					}
				}
				else
				{
					PushbackStream pushbackStream = new PushbackStream(inStream);
					int num = pushbackStream.ReadByte();
					if (num < 0)
					{
						ix509AttributeCertificate = null;
					}
					else
					{
						pushbackStream.Unread(num);
						if (num != 48)
						{
							ix509AttributeCertificate = this.ReadPemCertificate(pushbackStream);
						}
						else
						{
							ix509AttributeCertificate = this.ReadDerCertificate(new Asn1InputStream(pushbackStream));
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new CertificateException(ex.ToString());
			}
			return ix509AttributeCertificate;
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x0011A2F4 File Offset: 0x001192F4
		public ICollection ReadAttrCerts(Stream inStream)
		{
			IList list = Platform.CreateArrayList();
			IX509AttributeCertificate ix509AttributeCertificate;
			while ((ix509AttributeCertificate = this.ReadAttrCert(inStream)) != null)
			{
				list.Add(ix509AttributeCertificate);
			}
			return list;
		}

		// Token: 0x040019EC RID: 6636
		private static readonly PemParser PemAttrCertParser = new PemParser("ATTRIBUTE CERTIFICATE");

		// Token: 0x040019ED RID: 6637
		private Asn1Set sData;

		// Token: 0x040019EE RID: 6638
		private int sDataObjectCount;

		// Token: 0x040019EF RID: 6639
		private Stream currentStream;
	}
}
