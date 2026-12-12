using System;

namespace Org.BouncyCastle.Asn1.Smime
{
	// Token: 0x02000121 RID: 289
	public class SmimeCapabilityVector
	{
		// Token: 0x06000718 RID: 1816 RVA: 0x0001C7E4 File Offset: 0x0001B7E4
		public void AddCapability(DerObjectIdentifier capability)
		{
			this.capabilities.Add(new Asn1Encodable[]
			{
				new DerSequence(capability)
			});
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001C810 File Offset: 0x0001B810
		public void AddCapability(DerObjectIdentifier capability, int value)
		{
			this.capabilities.Add(new Asn1Encodable[]
			{
				new DerSequence(new Asn1Encodable[]
				{
					capability,
					new DerInteger(value)
				})
			});
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0001C850 File Offset: 0x0001B850
		public void AddCapability(DerObjectIdentifier capability, Asn1Encodable parameters)
		{
			this.capabilities.Add(new Asn1Encodable[]
			{
				new DerSequence(new Asn1Encodable[] { capability, parameters })
			});
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0001C888 File Offset: 0x0001B888
		public Asn1EncodableVector ToAsn1EncodableVector()
		{
			return this.capabilities;
		}

		// Token: 0x04000518 RID: 1304
		private readonly Asn1EncodableVector capabilities = new Asn1EncodableVector(new Asn1Encodable[0]);
	}
}
