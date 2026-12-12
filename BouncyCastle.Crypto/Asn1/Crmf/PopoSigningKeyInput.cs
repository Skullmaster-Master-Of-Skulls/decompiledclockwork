using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000077 RID: 119
	public class PopoSigningKeyInput : Asn1Encodable
	{
		// Token: 0x06000343 RID: 835 RVA: 0x0000CEBC File Offset: 0x0000BEBC
		private PopoSigningKeyInput(Asn1Sequence seq)
		{
			Asn1Encodable asn1Encodable = seq[0];
			if (asn1Encodable is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Encodable;
				if (asn1TaggedObject.TagNo != 0)
				{
					throw new ArgumentException("Unknown authInfo tag: " + asn1TaggedObject.TagNo, "seq");
				}
				this.sender = GeneralName.GetInstance(asn1TaggedObject.GetObject());
			}
			else
			{
				this.publicKeyMac = PKMacValue.GetInstance(asn1Encodable);
			}
			this.publicKey = SubjectPublicKeyInfo.GetInstance(seq[1]);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000CF40 File Offset: 0x0000BF40
		public static PopoSigningKeyInput GetInstance(object obj)
		{
			if (obj is PopoSigningKeyInput)
			{
				return (PopoSigningKeyInput)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PopoSigningKeyInput((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000CF8C File Offset: 0x0000BF8C
		public PopoSigningKeyInput(GeneralName sender, SubjectPublicKeyInfo spki)
		{
			this.sender = sender;
			this.publicKey = spki;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000CFB0 File Offset: 0x0000BFB0
		public PopoSigningKeyInput(PKMacValue pkmac, SubjectPublicKeyInfo spki)
		{
			this.publicKeyMac = pkmac;
			this.publicKey = spki;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000CFD4 File Offset: 0x0000BFD4
		public virtual GeneralName Sender
		{
			get
			{
				return this.sender;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000CFE8 File Offset: 0x0000BFE8
		public virtual PKMacValue PublicKeyMac
		{
			get
			{
				return this.publicKeyMac;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000CFFC File Offset: 0x0000BFFC
		public virtual SubjectPublicKeyInfo PublicKey
		{
			get
			{
				return this.publicKey;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000D010 File Offset: 0x0000C010
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.sender != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.sender)
				});
			}
			else
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.publicKeyMac });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.publicKey });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040001CF RID: 463
		private readonly GeneralName sender;

		// Token: 0x040001D0 RID: 464
		private readonly PKMacValue publicKeyMac;

		// Token: 0x040001D1 RID: 465
		private readonly SubjectPublicKeyInfo publicKey;
	}
}
