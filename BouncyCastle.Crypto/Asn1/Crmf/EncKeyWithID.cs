using System;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006E RID: 110
	public class EncKeyWithID : Asn1Encodable
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0000C180 File Offset: 0x0000B180
		public static EncKeyWithID GetInstance(object obj)
		{
			if (obj is EncKeyWithID)
			{
				return (EncKeyWithID)obj;
			}
			if (obj != null)
			{
				return new EncKeyWithID(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000C1AC File Offset: 0x0000B1AC
		private EncKeyWithID(Asn1Sequence seq)
		{
			this.privKeyInfo = PrivateKeyInfo.GetInstance(seq[0]);
			if (seq.Count <= 1)
			{
				this.identifier = null;
				return;
			}
			if (!(seq[1] is DerUtf8String))
			{
				this.identifier = GeneralName.GetInstance(seq[1]);
				return;
			}
			this.identifier = seq[1];
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000C210 File Offset: 0x0000B210
		public EncKeyWithID(PrivateKeyInfo privKeyInfo)
		{
			this.privKeyInfo = privKeyInfo;
			this.identifier = null;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C234 File Offset: 0x0000B234
		public EncKeyWithID(PrivateKeyInfo privKeyInfo, DerUtf8String str)
		{
			this.privKeyInfo = privKeyInfo;
			this.identifier = str;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C258 File Offset: 0x0000B258
		public EncKeyWithID(PrivateKeyInfo privKeyInfo, GeneralName generalName)
		{
			this.privKeyInfo = privKeyInfo;
			this.identifier = generalName;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000C27C File Offset: 0x0000B27C
		public virtual PrivateKeyInfo PrivateKey
		{
			get
			{
				return this.privKeyInfo;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000C290 File Offset: 0x0000B290
		public virtual bool HasIdentifier
		{
			get
			{
				return this.identifier != null;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000C2AC File Offset: 0x0000B2AC
		public virtual bool IsIdentifierUtf8String
		{
			get
			{
				return this.identifier is DerUtf8String;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000C2C8 File Offset: 0x0000B2C8
		public virtual Asn1Encodable Identifier
		{
			get
			{
				return this.identifier;
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000C2DC File Offset: 0x0000B2DC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.privKeyInfo });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.identifier });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001B1 RID: 433
		private readonly PrivateKeyInfo privKeyInfo;

		// Token: 0x040001B2 RID: 434
		private readonly Asn1Encodable identifier;
	}
}
