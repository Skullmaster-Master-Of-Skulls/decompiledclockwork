using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000076 RID: 118
	public class PopoSigningKey : Asn1Encodable
	{
		// Token: 0x0600033B RID: 827 RVA: 0x0000CCE4 File Offset: 0x0000BCE4
		private PopoSigningKey(Asn1Sequence seq)
		{
			int num = 0;
			if (seq[num] is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[num++];
				if (asn1TaggedObject.TagNo != 0)
				{
					throw new ArgumentException("Unknown PopoSigningKeyInput tag: " + asn1TaggedObject.TagNo, "seq");
				}
				this.poposkInput = PopoSigningKeyInput.GetInstance(asn1TaggedObject.GetObject());
			}
			this.algorithmIdentifier = AlgorithmIdentifier.GetInstance(seq[num++]);
			this.signature = DerBitString.GetInstance(seq[num]);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000CD7C File Offset: 0x0000BD7C
		public static PopoSigningKey GetInstance(object obj)
		{
			if (obj is PopoSigningKey)
			{
				return (PopoSigningKey)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PopoSigningKey((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000CDC8 File Offset: 0x0000BDC8
		public static PopoSigningKey GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return PopoSigningKey.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000CDE4 File Offset: 0x0000BDE4
		public PopoSigningKey(PopoSigningKeyInput poposkIn, AlgorithmIdentifier aid, DerBitString signature)
		{
			this.poposkInput = poposkIn;
			this.algorithmIdentifier = aid;
			this.signature = signature;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000CE0C File Offset: 0x0000BE0C
		public virtual PopoSigningKeyInput PoposkInput
		{
			get
			{
				return this.poposkInput;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000CE20 File Offset: 0x0000BE20
		public virtual AlgorithmIdentifier AlgorithmIdentifier
		{
			get
			{
				return this.algorithmIdentifier;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000CE34 File Offset: 0x0000BE34
		public virtual DerBitString Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000CE48 File Offset: 0x0000BE48
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.poposkInput != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.poposkInput)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.algorithmIdentifier });
			asn1EncodableVector.Add(new Asn1Encodable[] { this.signature });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001CC RID: 460
		private readonly PopoSigningKeyInput poposkInput;

		// Token: 0x040001CD RID: 461
		private readonly AlgorithmIdentifier algorithmIdentifier;

		// Token: 0x040001CE RID: 462
		private readonly DerBitString signature;
	}
}
