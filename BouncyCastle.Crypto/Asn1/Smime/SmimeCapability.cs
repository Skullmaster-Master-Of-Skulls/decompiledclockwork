using System;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Org.BouncyCastle.Asn1.Smime
{
	// Token: 0x02000120 RID: 288
	public class SmimeCapability : Asn1Encodable
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x0001C660 File Offset: 0x0001B660
		public SmimeCapability(Asn1Sequence seq)
		{
			this.capabilityID = (DerObjectIdentifier)seq[0].ToAsn1Object();
			if (seq.Count > 1)
			{
				this.parameters = seq[1].ToAsn1Object();
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001C6A8 File Offset: 0x0001B6A8
		public SmimeCapability(DerObjectIdentifier capabilityID, Asn1Encodable parameters)
		{
			if (capabilityID == null)
			{
				throw new ArgumentNullException("capabilityID");
			}
			this.capabilityID = capabilityID;
			if (parameters != null)
			{
				this.parameters = parameters.ToAsn1Object();
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001C6E0 File Offset: 0x0001B6E0
		public static SmimeCapability GetInstance(object obj)
		{
			if (obj == null || obj is SmimeCapability)
			{
				return (SmimeCapability)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SmimeCapability((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid SmimeCapability");
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0001C720 File Offset: 0x0001B720
		public DerObjectIdentifier CapabilityID
		{
			get
			{
				return this.capabilityID;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x0001C734 File Offset: 0x0001B734
		public Asn1Object Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0001C748 File Offset: 0x0001B748
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.capabilityID });
			if (this.parameters != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.parameters });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000510 RID: 1296
		public static readonly DerObjectIdentifier PreferSignedData = PkcsObjectIdentifiers.PreferSignedData;

		// Token: 0x04000511 RID: 1297
		public static readonly DerObjectIdentifier CannotDecryptAny = PkcsObjectIdentifiers.CannotDecryptAny;

		// Token: 0x04000512 RID: 1298
		public static readonly DerObjectIdentifier SmimeCapabilitiesVersions = PkcsObjectIdentifiers.SmimeCapabilitiesVersions;

		// Token: 0x04000513 RID: 1299
		public static readonly DerObjectIdentifier DesCbc = new DerObjectIdentifier("1.3.14.3.2.7");

		// Token: 0x04000514 RID: 1300
		public static readonly DerObjectIdentifier DesEde3Cbc = PkcsObjectIdentifiers.DesEde3Cbc;

		// Token: 0x04000515 RID: 1301
		public static readonly DerObjectIdentifier RC2Cbc = PkcsObjectIdentifiers.RC2Cbc;

		// Token: 0x04000516 RID: 1302
		private DerObjectIdentifier capabilityID;

		// Token: 0x04000517 RID: 1303
		private Asn1Object parameters;
	}
}
