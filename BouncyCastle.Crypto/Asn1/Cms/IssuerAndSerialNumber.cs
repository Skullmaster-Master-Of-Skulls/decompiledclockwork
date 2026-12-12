using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000049 RID: 73
	public class IssuerAndSerialNumber : Asn1Encodable
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x0000859C File Offset: 0x0000759C
		public static IssuerAndSerialNumber GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			IssuerAndSerialNumber issuerAndSerialNumber = obj as IssuerAndSerialNumber;
			if (issuerAndSerialNumber != null)
			{
				return issuerAndSerialNumber;
			}
			return new IssuerAndSerialNumber(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000085C8 File Offset: 0x000075C8
		[Obsolete("Use GetInstance() instead")]
		public IssuerAndSerialNumber(Asn1Sequence seq)
		{
			this.name = X509Name.GetInstance(seq[0]);
			this.serialNumber = (DerInteger)seq[1];
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00008600 File Offset: 0x00007600
		public IssuerAndSerialNumber(X509Name name, BigInteger serialNumber)
		{
			this.name = name;
			this.serialNumber = new DerInteger(serialNumber);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008628 File Offset: 0x00007628
		public IssuerAndSerialNumber(X509Name name, DerInteger serialNumber)
		{
			this.name = name;
			this.serialNumber = serialNumber;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000864C File Offset: 0x0000764C
		public X509Name Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00008660 File Offset: 0x00007660
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00008674 File Offset: 0x00007674
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.name, this.serialNumber });
		}

		// Token: 0x04000130 RID: 304
		private X509Name name;

		// Token: 0x04000131 RID: 305
		private DerInteger serialNumber;
	}
}
