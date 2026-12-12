using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms.Ecc
{
	// Token: 0x02000035 RID: 53
	public class MQVuserKeyingMaterial : Asn1Encodable
	{
		// Token: 0x06000143 RID: 323 RVA: 0x000062B0 File Offset: 0x000052B0
		public MQVuserKeyingMaterial(OriginatorPublicKey ephemeralPublicKey, Asn1OctetString addedukm)
		{
			this.ephemeralPublicKey = ephemeralPublicKey;
			this.addedukm = addedukm;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000062D4 File Offset: 0x000052D4
		private MQVuserKeyingMaterial(Asn1Sequence seq)
		{
			this.ephemeralPublicKey = OriginatorPublicKey.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.addedukm = Asn1OctetString.GetInstance((Asn1TaggedObject)seq[1], true);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000631C File Offset: 0x0000531C
		public static MQVuserKeyingMaterial GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return MQVuserKeyingMaterial.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006338 File Offset: 0x00005338
		public static MQVuserKeyingMaterial GetInstance(object obj)
		{
			if (obj == null || obj is MQVuserKeyingMaterial)
			{
				return (MQVuserKeyingMaterial)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new MQVuserKeyingMaterial((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid MQVuserKeyingMaterial: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00006380 File Offset: 0x00005380
		public OriginatorPublicKey EphemeralPublicKey
		{
			get
			{
				return this.ephemeralPublicKey;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00006394 File Offset: 0x00005394
		public Asn1OctetString AddedUkm
		{
			get
			{
				return this.addedukm;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000063A8 File Offset: 0x000053A8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.ephemeralPublicKey });
			if (this.addedukm != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.addedukm)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040000E3 RID: 227
		private OriginatorPublicKey ephemeralPublicKey;

		// Token: 0x040000E4 RID: 228
		private Asn1OctetString addedukm;
	}
}
