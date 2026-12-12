using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x02000082 RID: 130
	public class Gost3410PublicKeyAlgParameters : Asn1Encodable
	{
		// Token: 0x06000389 RID: 905 RVA: 0x0000E0A0 File Offset: 0x0000D0A0
		public static Gost3410PublicKeyAlgParameters GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Gost3410PublicKeyAlgParameters.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000E0BC File Offset: 0x0000D0BC
		public static Gost3410PublicKeyAlgParameters GetInstance(object obj)
		{
			if (obj == null || obj is Gost3410PublicKeyAlgParameters)
			{
				return (Gost3410PublicKeyAlgParameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Gost3410PublicKeyAlgParameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid GOST3410Parameter: " + Platform.GetTypeName(obj));
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E104 File Offset: 0x0000D104
		public Gost3410PublicKeyAlgParameters(DerObjectIdentifier publicKeyParamSet, DerObjectIdentifier digestParamSet)
			: this(publicKeyParamSet, digestParamSet, null)
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000E11C File Offset: 0x0000D11C
		public Gost3410PublicKeyAlgParameters(DerObjectIdentifier publicKeyParamSet, DerObjectIdentifier digestParamSet, DerObjectIdentifier encryptionParamSet)
		{
			if (publicKeyParamSet == null)
			{
				throw new ArgumentNullException("publicKeyParamSet");
			}
			if (digestParamSet == null)
			{
				throw new ArgumentNullException("digestParamSet");
			}
			this.publicKeyParamSet = publicKeyParamSet;
			this.digestParamSet = digestParamSet;
			this.encryptionParamSet = encryptionParamSet;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000E160 File Offset: 0x0000D160
		public Gost3410PublicKeyAlgParameters(Asn1Sequence seq)
		{
			this.publicKeyParamSet = (DerObjectIdentifier)seq[0];
			this.digestParamSet = (DerObjectIdentifier)seq[1];
			if (seq.Count > 2)
			{
				this.encryptionParamSet = (DerObjectIdentifier)seq[2];
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000E1B4 File Offset: 0x0000D1B4
		public DerObjectIdentifier PublicKeyParamSet
		{
			get
			{
				return this.publicKeyParamSet;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000E1C8 File Offset: 0x0000D1C8
		public DerObjectIdentifier DigestParamSet
		{
			get
			{
				return this.digestParamSet;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000E1DC File Offset: 0x0000D1DC
		public DerObjectIdentifier EncryptionParamSet
		{
			get
			{
				return this.encryptionParamSet;
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000E1F0 File Offset: 0x0000D1F0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.publicKeyParamSet, this.digestParamSet });
			if (this.encryptionParamSet != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.encryptionParamSet });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000209 RID: 521
		private DerObjectIdentifier publicKeyParamSet;

		// Token: 0x0400020A RID: 522
		private DerObjectIdentifier digestParamSet;

		// Token: 0x0400020B RID: 523
		private DerObjectIdentifier encryptionParamSet;
	}
}
