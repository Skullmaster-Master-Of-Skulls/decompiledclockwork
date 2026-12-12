using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000078 RID: 120
	public class ProofOfPossession : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600034B RID: 843 RVA: 0x0000D088 File Offset: 0x0000C088
		private ProofOfPossession(Asn1TaggedObject tagged)
		{
			this.tagNo = tagged.TagNo;
			switch (this.tagNo)
			{
			case 0:
				this.obj = DerNull.Instance;
				return;
			case 1:
				this.obj = PopoSigningKey.GetInstance(tagged, false);
				return;
			case 2:
			case 3:
				this.obj = PopoPrivKey.GetInstance(tagged, false);
				return;
			default:
				throw new ArgumentException("unknown tag: " + this.tagNo, "tagged");
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000D110 File Offset: 0x0000C110
		public static ProofOfPossession GetInstance(object obj)
		{
			if (obj is ProofOfPossession)
			{
				return (ProofOfPossession)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new ProofOfPossession((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000D15C File Offset: 0x0000C15C
		public ProofOfPossession()
		{
			this.tagNo = 0;
			this.obj = DerNull.Instance;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000D184 File Offset: 0x0000C184
		public ProofOfPossession(PopoSigningKey Poposk)
		{
			this.tagNo = 1;
			this.obj = Poposk;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000D1A8 File Offset: 0x0000C1A8
		public ProofOfPossession(int type, PopoPrivKey privkey)
		{
			this.tagNo = type;
			this.obj = privkey;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000D1CC File Offset: 0x0000C1CC
		public virtual int Type
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000D1E0 File Offset: 0x0000C1E0
		public virtual Asn1Encodable Object
		{
			get
			{
				return this.obj;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000D1F4 File Offset: 0x0000C1F4
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(false, this.tagNo, this.obj);
		}

		// Token: 0x040001D2 RID: 466
		public const int TYPE_RA_VERIFIED = 0;

		// Token: 0x040001D3 RID: 467
		public const int TYPE_SIGNING_KEY = 1;

		// Token: 0x040001D4 RID: 468
		public const int TYPE_KEY_ENCIPHERMENT = 2;

		// Token: 0x040001D5 RID: 469
		public const int TYPE_KEY_AGREEMENT = 3;

		// Token: 0x040001D6 RID: 470
		private readonly int tagNo;

		// Token: 0x040001D7 RID: 471
		private readonly Asn1Encodable obj;
	}
}
