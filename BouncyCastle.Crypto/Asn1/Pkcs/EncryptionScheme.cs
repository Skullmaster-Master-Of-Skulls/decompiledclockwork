using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E6 RID: 230
	public class EncryptionScheme : AlgorithmIdentifier
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x00017BC4 File Offset: 0x00016BC4
		public EncryptionScheme(DerObjectIdentifier objectID, Asn1Encodable parameters)
			: base(objectID, parameters)
		{
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00017BDC File Offset: 0x00016BDC
		internal EncryptionScheme(Asn1Sequence seq)
			: this((DerObjectIdentifier)seq[0], seq[1])
		{
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00017C04 File Offset: 0x00016C04
		public new static EncryptionScheme GetInstance(object obj)
		{
			if (obj is EncryptionScheme)
			{
				return (EncryptionScheme)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new EncryptionScheme((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00017C50 File Offset: 0x00016C50
		public Asn1Object Asn1Object
		{
			get
			{
				return this.Parameters.ToAsn1Object();
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00017C68 File Offset: 0x00016C68
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.Algorithm, this.Parameters });
		}
	}
}
