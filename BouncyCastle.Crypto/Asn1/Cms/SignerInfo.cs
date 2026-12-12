using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005F RID: 95
	public class SignerInfo : Asn1Encodable
	{
		// Token: 0x06000290 RID: 656 RVA: 0x0000AB2C File Offset: 0x00009B2C
		public static SignerInfo GetInstance(object obj)
		{
			if (obj == null || obj is SignerInfo)
			{
				return (SignerInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SignerInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000AB7C File Offset: 0x00009B7C
		public SignerInfo(SignerIdentifier sid, AlgorithmIdentifier digAlgorithm, Asn1Set authenticatedAttributes, AlgorithmIdentifier digEncryptionAlgorithm, Asn1OctetString encryptedDigest, Asn1Set unauthenticatedAttributes)
		{
			this.version = new DerInteger(sid.IsTagged ? 3 : 1);
			this.sid = sid;
			this.digAlgorithm = digAlgorithm;
			this.authenticatedAttributes = authenticatedAttributes;
			this.digEncryptionAlgorithm = digEncryptionAlgorithm;
			this.encryptedDigest = encryptedDigest;
			this.unauthenticatedAttributes = unauthenticatedAttributes;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000ABD4 File Offset: 0x00009BD4
		public SignerInfo(SignerIdentifier sid, AlgorithmIdentifier digAlgorithm, Attributes authenticatedAttributes, AlgorithmIdentifier digEncryptionAlgorithm, Asn1OctetString encryptedDigest, Attributes unauthenticatedAttributes)
		{
			this.version = new DerInteger(sid.IsTagged ? 3 : 1);
			this.sid = sid;
			this.digAlgorithm = digAlgorithm;
			this.authenticatedAttributes = Asn1Set.GetInstance(authenticatedAttributes);
			this.digEncryptionAlgorithm = digEncryptionAlgorithm;
			this.encryptedDigest = encryptedDigest;
			this.unauthenticatedAttributes = Asn1Set.GetInstance(unauthenticatedAttributes);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000AC38 File Offset: 0x00009C38
		[Obsolete("Use 'GetInstance' instead")]
		public SignerInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.sid = SignerIdentifier.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.digAlgorithm = AlgorithmIdentifier.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			object obj = enumerator.Current;
			if (obj is Asn1TaggedObject)
			{
				this.authenticatedAttributes = Asn1Set.GetInstance((Asn1TaggedObject)obj, false);
				enumerator.MoveNext();
				this.digEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(enumerator.Current);
			}
			else
			{
				this.authenticatedAttributes = null;
				this.digEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(obj);
			}
			enumerator.MoveNext();
			this.encryptedDigest = Asn1OctetString.GetInstance(enumerator.Current);
			if (enumerator.MoveNext())
			{
				this.unauthenticatedAttributes = Asn1Set.GetInstance((Asn1TaggedObject)enumerator.Current, false);
				return;
			}
			this.unauthenticatedAttributes = null;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000AD30 File Offset: 0x00009D30
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000AD44 File Offset: 0x00009D44
		public SignerIdentifier SignerID
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000AD58 File Offset: 0x00009D58
		public Asn1Set AuthenticatedAttributes
		{
			get
			{
				return this.authenticatedAttributes;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000AD6C File Offset: 0x00009D6C
		public AlgorithmIdentifier DigestAlgorithm
		{
			get
			{
				return this.digAlgorithm;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000AD80 File Offset: 0x00009D80
		public Asn1OctetString EncryptedDigest
		{
			get
			{
				return this.encryptedDigest;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000AD94 File Offset: 0x00009D94
		public AlgorithmIdentifier DigestEncryptionAlgorithm
		{
			get
			{
				return this.digEncryptionAlgorithm;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000ADA8 File Offset: 0x00009DA8
		public Asn1Set UnauthenticatedAttributes
		{
			get
			{
				return this.unauthenticatedAttributes;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000ADBC File Offset: 0x00009DBC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.sid, this.digAlgorithm });
			if (this.authenticatedAttributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.authenticatedAttributes)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.digEncryptionAlgorithm, this.encryptedDigest });
			if (this.unauthenticatedAttributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.unauthenticatedAttributes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000172 RID: 370
		private DerInteger version;

		// Token: 0x04000173 RID: 371
		private SignerIdentifier sid;

		// Token: 0x04000174 RID: 372
		private AlgorithmIdentifier digAlgorithm;

		// Token: 0x04000175 RID: 373
		private Asn1Set authenticatedAttributes;

		// Token: 0x04000176 RID: 374
		private AlgorithmIdentifier digEncryptionAlgorithm;

		// Token: 0x04000177 RID: 375
		private Asn1OctetString encryptedDigest;

		// Token: 0x04000178 RID: 376
		private Asn1Set unauthenticatedAttributes;
	}
}
