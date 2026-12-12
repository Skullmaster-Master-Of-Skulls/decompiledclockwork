using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000079 RID: 121
	public class SinglePubInfo : Asn1Encodable
	{
		// Token: 0x06000353 RID: 851 RVA: 0x0000D214 File Offset: 0x0000C214
		private SinglePubInfo(Asn1Sequence seq)
		{
			this.pubMethod = DerInteger.GetInstance(seq[0]);
			if (seq.Count == 2)
			{
				this.pubLocation = GeneralName.GetInstance(seq[1]);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000D254 File Offset: 0x0000C254
		public static SinglePubInfo GetInstance(object obj)
		{
			if (obj is SinglePubInfo)
			{
				return (SinglePubInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SinglePubInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000D2A0 File Offset: 0x0000C2A0
		public virtual GeneralName PubLocation
		{
			get
			{
				return this.pubLocation;
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000D2B4 File Offset: 0x0000C2B4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.pubMethod });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.pubLocation });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001D8 RID: 472
		private readonly DerInteger pubMethod;

		// Token: 0x040001D9 RID: 473
		private readonly GeneralName pubLocation;
	}
}
