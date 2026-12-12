using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200066A RID: 1642
	public class X509CertPairParser
	{
		// Token: 0x060033FE RID: 13310 RVA: 0x0011B404 File Offset: 0x0011A404
		private X509CertificatePair ReadDerCrossCertificatePair(Stream inStream)
		{
			Asn1InputStream asn1InputStream = new Asn1InputStream(inStream);
			Asn1Sequence asn1Sequence = (Asn1Sequence)asn1InputStream.ReadObject();
			CertificatePair instance = CertificatePair.GetInstance(asn1Sequence);
			return new X509CertificatePair(instance);
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x0011B434 File Offset: 0x0011A434
		public X509CertificatePair ReadCertPair(byte[] input)
		{
			return this.ReadCertPair(new MemoryStream(input, false));
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x0011B450 File Offset: 0x0011A450
		public ICollection ReadCertPairs(byte[] input)
		{
			return this.ReadCertPairs(new MemoryStream(input, false));
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x0011B46C File Offset: 0x0011A46C
		public X509CertificatePair ReadCertPair(Stream inStream)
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
			}
			else if (this.currentStream != inStream)
			{
				this.currentStream = inStream;
			}
			X509CertificatePair x509CertificatePair;
			try
			{
				PushbackStream pushbackStream = new PushbackStream(inStream);
				int num = pushbackStream.ReadByte();
				if (num < 0)
				{
					x509CertificatePair = null;
				}
				else
				{
					pushbackStream.Unread(num);
					x509CertificatePair = this.ReadDerCrossCertificatePair(pushbackStream);
				}
			}
			catch (Exception ex)
			{
				throw new CertificateException(ex.ToString());
			}
			return x509CertificatePair;
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x0011B514 File Offset: 0x0011A514
		public ICollection ReadCertPairs(Stream inStream)
		{
			IList list = Platform.CreateArrayList();
			X509CertificatePair x509CertificatePair;
			while ((x509CertificatePair = this.ReadCertPair(inStream)) != null)
			{
				list.Add(x509CertificatePair);
			}
			return list;
		}

		// Token: 0x040019FC RID: 6652
		private Stream currentStream;
	}
}
