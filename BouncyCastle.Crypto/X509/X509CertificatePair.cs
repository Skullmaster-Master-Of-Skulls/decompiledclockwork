using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000668 RID: 1640
	public class X509CertificatePair
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x0011AF88 File Offset: 0x00119F88
		public X509CertificatePair(X509Certificate forward, X509Certificate reverse)
		{
			this.forward = forward;
			this.reverse = reverse;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x0011AFAC File Offset: 0x00119FAC
		public X509CertificatePair(CertificatePair pair)
		{
			if (pair.Forward != null)
			{
				this.forward = new X509Certificate(pair.Forward);
			}
			if (pair.Reverse != null)
			{
				this.reverse = new X509Certificate(pair.Reverse);
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0011AFF4 File Offset: 0x00119FF4
		public byte[] GetEncoded()
		{
			byte[] derEncoded;
			try
			{
				X509CertificateStructure x509CertificateStructure = null;
				X509CertificateStructure x509CertificateStructure2 = null;
				if (this.forward != null)
				{
					x509CertificateStructure = X509CertificateStructure.GetInstance(Asn1Object.FromByteArray(this.forward.GetEncoded()));
					if (x509CertificateStructure == null)
					{
						throw new CertificateEncodingException("unable to get encoding for forward");
					}
				}
				if (this.reverse != null)
				{
					x509CertificateStructure2 = X509CertificateStructure.GetInstance(Asn1Object.FromByteArray(this.reverse.GetEncoded()));
					if (x509CertificateStructure2 == null)
					{
						throw new CertificateEncodingException("unable to get encoding for reverse");
					}
				}
				derEncoded = new CertificatePair(x509CertificateStructure, x509CertificateStructure2).GetDerEncoded();
			}
			catch (Exception ex)
			{
				throw new CertificateEncodingException(ex.Message, ex);
			}
			return derEncoded;
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x060033F0 RID: 13296 RVA: 0x0011B098 File Offset: 0x0011A098
		public X509Certificate Forward
		{
			get
			{
				return this.forward;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060033F1 RID: 13297 RVA: 0x0011B0AC File Offset: 0x0011A0AC
		public X509Certificate Reverse
		{
			get
			{
				return this.reverse;
			}
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x0011B0C0 File Offset: 0x0011A0C0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			X509CertificatePair x509CertificatePair = obj as X509CertificatePair;
			return x509CertificatePair != null && object.Equals(this.forward, x509CertificatePair.forward) && object.Equals(this.reverse, x509CertificatePair.reverse);
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x0011B108 File Offset: 0x0011A108
		public override int GetHashCode()
		{
			int num = -1;
			if (this.forward != null)
			{
				num ^= this.forward.GetHashCode();
			}
			if (this.reverse != null)
			{
				num *= 17;
				num ^= this.reverse.GetHashCode();
			}
			return num;
		}

		// Token: 0x040019F6 RID: 6646
		private readonly X509Certificate forward;

		// Token: 0x040019F7 RID: 6647
		private readonly X509Certificate reverse;
	}
}
