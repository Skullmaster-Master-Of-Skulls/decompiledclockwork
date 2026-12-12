using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F7 RID: 247
	public class SignerInfo : Asn1Encodable
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x00019DD8 File Offset: 0x00018DD8
		public static SignerInfo GetInstance(object obj)
		{
			if (obj is SignerInfo)
			{
				return (SignerInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SignerInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00019E24 File Offset: 0x00018E24
		public SignerInfo(DerInteger version, IssuerAndSerialNumber issuerAndSerialNumber, AlgorithmIdentifier digAlgorithm, Asn1Set authenticatedAttributes, AlgorithmIdentifier digEncryptionAlgorithm, Asn1OctetString encryptedDigest, Asn1Set unauthenticatedAttributes)
		{
			this.version = version;
			this.issuerAndSerialNumber = issuerAndSerialNumber;
			this.digAlgorithm = digAlgorithm;
			this.authenticatedAttributes = authenticatedAttributes;
			this.digEncryptionAlgorithm = digEncryptionAlgorithm;
			this.encryptedDigest = encryptedDigest;
			this.unauthenticatedAttributes = unauthenticatedAttributes;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00019E6C File Offset: 0x00018E6C
		public SignerInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = (DerInteger)enumerator.Current;
			enumerator.MoveNext();
			this.issuerAndSerialNumber = IssuerAndSerialNumber.GetInstance(enumerator.Current);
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

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00019F64 File Offset: 0x00018F64
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00019F78 File Offset: 0x00018F78
		public IssuerAndSerialNumber IssuerAndSerialNumber
		{
			get
			{
				return this.issuerAndSerialNumber;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00019F8C File Offset: 0x00018F8C
		public Asn1Set AuthenticatedAttributes
		{
			get
			{
				return this.authenticatedAttributes;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00019FA0 File Offset: 0x00018FA0
		public AlgorithmIdentifier DigestAlgorithm
		{
			get
			{
				return this.digAlgorithm;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00019FB4 File Offset: 0x00018FB4
		public Asn1OctetString EncryptedDigest
		{
			get
			{
				return this.encryptedDigest;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00019FC8 File Offset: 0x00018FC8
		public AlgorithmIdentifier DigestEncryptionAlgorithm
		{
			get
			{
				return this.digEncryptionAlgorithm;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00019FDC File Offset: 0x00018FDC
		public Asn1Set UnauthenticatedAttributes
		{
			get
			{
				return this.unauthenticatedAttributes;
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00019FF0 File Offset: 0x00018FF0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.issuerAndSerialNumber, this.digAlgorithm });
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

		// Token: 0x0400047C RID: 1148
		private DerInteger version;

		// Token: 0x0400047D RID: 1149
		private IssuerAndSerialNumber issuerAndSerialNumber;

		// Token: 0x0400047E RID: 1150
		private AlgorithmIdentifier digAlgorithm;

		// Token: 0x0400047F RID: 1151
		private Asn1Set authenticatedAttributes;

		// Token: 0x04000480 RID: 1152
		private AlgorithmIdentifier digEncryptionAlgorithm;

		// Token: 0x04000481 RID: 1153
		private Asn1OctetString encryptedDigest;

		// Token: 0x04000482 RID: 1154
		private Asn1Set unauthenticatedAttributes;
	}
}
