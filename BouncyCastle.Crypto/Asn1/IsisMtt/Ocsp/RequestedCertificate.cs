using System;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.Ocsp
{
	// Token: 0x020000AE RID: 174
	public class RequestedCertificate : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x00012928 File Offset: 0x00011928
		public static RequestedCertificate GetInstance(object obj)
		{
			if (obj == null || obj is RequestedCertificate)
			{
				return (RequestedCertificate)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RequestedCertificate(X509CertificateStructure.GetInstance(obj));
			}
			if (obj is Asn1TaggedObject)
			{
				return new RequestedCertificate((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001298C File Offset: 0x0001198C
		public static RequestedCertificate GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			if (!isExplicit)
			{
				throw new ArgumentException("choice item must be explicitly tagged");
			}
			return RequestedCertificate.GetInstance(obj.GetObject());
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000129B4 File Offset: 0x000119B4
		private RequestedCertificate(Asn1TaggedObject tagged)
		{
			switch (tagged.TagNo)
			{
			case 0:
				this.publicKeyCert = Asn1OctetString.GetInstance(tagged, true).GetOctets();
				return;
			case 1:
				this.attributeCert = Asn1OctetString.GetInstance(tagged, true).GetOctets();
				return;
			default:
				throw new ArgumentException("unknown tag number: " + tagged.TagNo);
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00012A20 File Offset: 0x00011A20
		public RequestedCertificate(X509CertificateStructure certificate)
		{
			this.cert = certificate;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00012A3C File Offset: 0x00011A3C
		public RequestedCertificate(RequestedCertificate.Choice type, byte[] certificateOctets)
			: this(new DerTaggedObject((int)type, new DerOctetString(certificateOctets)))
		{
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00012A5C File Offset: 0x00011A5C
		public RequestedCertificate.Choice Type
		{
			get
			{
				if (this.cert != null)
				{
					return RequestedCertificate.Choice.Certificate;
				}
				if (this.publicKeyCert != null)
				{
					return RequestedCertificate.Choice.PublicKeyCertificate;
				}
				return RequestedCertificate.Choice.AttributeCertificate;
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00012A80 File Offset: 0x00011A80
		public byte[] GetCertificateBytes()
		{
			if (this.cert != null)
			{
				try
				{
					return this.cert.GetEncoded();
				}
				catch (IOException ex)
				{
					throw new InvalidOperationException("can't decode certificate: " + ex);
				}
			}
			if (this.publicKeyCert != null)
			{
				return this.publicKeyCert;
			}
			return this.attributeCert;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00012AE8 File Offset: 0x00011AE8
		public override Asn1Object ToAsn1Object()
		{
			if (this.publicKeyCert != null)
			{
				return new DerTaggedObject(0, new DerOctetString(this.publicKeyCert));
			}
			if (this.attributeCert != null)
			{
				return new DerTaggedObject(1, new DerOctetString(this.attributeCert));
			}
			return this.cert.ToAsn1Object();
		}

		// Token: 0x040002A8 RID: 680
		private readonly X509CertificateStructure cert;

		// Token: 0x040002A9 RID: 681
		private readonly byte[] publicKeyCert;

		// Token: 0x040002AA RID: 682
		private readonly byte[] attributeCert;

		// Token: 0x020000AF RID: 175
		public enum Choice
		{
			// Token: 0x040002AC RID: 684
			Certificate = -1,
			// Token: 0x040002AD RID: 685
			PublicKeyCertificate,
			// Token: 0x040002AE RID: 686
			AttributeCertificate
		}
	}
}
