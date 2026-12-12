using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E7 RID: 231
	public class IssuerAndSerialNumber : Asn1Encodable
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x00017C94 File Offset: 0x00016C94
		public static IssuerAndSerialNumber GetInstance(object obj)
		{
			if (obj is IssuerAndSerialNumber)
			{
				return (IssuerAndSerialNumber)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new IssuerAndSerialNumber((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00017CE0 File Offset: 0x00016CE0
		private IssuerAndSerialNumber(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.name = X509Name.GetInstance(seq[0]);
			this.certSerialNumber = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00017D30 File Offset: 0x00016D30
		public IssuerAndSerialNumber(X509Name name, BigInteger certSerialNumber)
		{
			this.name = name;
			this.certSerialNumber = new DerInteger(certSerialNumber);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00017D58 File Offset: 0x00016D58
		public IssuerAndSerialNumber(X509Name name, DerInteger certSerialNumber)
		{
			this.name = name;
			this.certSerialNumber = certSerialNumber;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00017D7C File Offset: 0x00016D7C
		public X509Name Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00017D90 File Offset: 0x00016D90
		public DerInteger CertificateSerialNumber
		{
			get
			{
				return this.certSerialNumber;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00017DA4 File Offset: 0x00016DA4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.name, this.certSerialNumber });
		}

		// Token: 0x040003BF RID: 959
		private readonly X509Name name;

		// Token: 0x040003C0 RID: 960
		private readonly DerInteger certSerialNumber;
	}
}
