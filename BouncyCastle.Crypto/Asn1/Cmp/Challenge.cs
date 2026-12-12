using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000011 RID: 17
	public class Challenge : Asn1Encodable
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00003078 File Offset: 0x00002078
		private Challenge(Asn1Sequence seq)
		{
			int num = 0;
			if (seq.Count == 3)
			{
				this.owf = AlgorithmIdentifier.GetInstance(seq[num++]);
			}
			this.witness = Asn1OctetString.GetInstance(seq[num++]);
			this.challenge = Asn1OctetString.GetInstance(seq[num]);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000030D4 File Offset: 0x000020D4
		public static Challenge GetInstance(object obj)
		{
			if (obj is Challenge)
			{
				return (Challenge)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Challenge((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003120 File Offset: 0x00002120
		public virtual AlgorithmIdentifier Owf
		{
			get
			{
				return this.owf;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003134 File Offset: 0x00002134
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.owf });
			asn1EncodableVector.Add(new Asn1Encodable[] { this.witness });
			asn1EncodableVector.Add(new Asn1Encodable[] { this.challenge });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400002C RID: 44
		private readonly AlgorithmIdentifier owf;

		// Token: 0x0400002D RID: 45
		private readonly Asn1OctetString witness;

		// Token: 0x0400002E RID: 46
		private readonly Asn1OctetString challenge;
	}
}
