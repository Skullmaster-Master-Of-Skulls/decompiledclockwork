using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200000B RID: 11
	public class CertifiedKeyPair : Asn1Encodable
	{
		// Token: 0x06000027 RID: 39 RVA: 0x0000280C File Offset: 0x0000180C
		private CertifiedKeyPair(Asn1Sequence seq)
		{
			this.certOrEncCert = CertOrEncCert.GetInstance(seq[0]);
			if (seq.Count >= 2)
			{
				if (seq.Count == 2)
				{
					Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[1]);
					if (instance.TagNo == 0)
					{
						this.privateKey = EncryptedValue.GetInstance(instance.GetObject());
						return;
					}
					this.publicationInfo = PkiPublicationInfo.GetInstance(instance.GetObject());
					return;
				}
				else
				{
					this.privateKey = EncryptedValue.GetInstance(Asn1TaggedObject.GetInstance(seq[1]));
					this.publicationInfo = PkiPublicationInfo.GetInstance(Asn1TaggedObject.GetInstance(seq[2]));
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000028AC File Offset: 0x000018AC
		public static CertifiedKeyPair GetInstance(object obj)
		{
			if (obj is CertifiedKeyPair)
			{
				return (CertifiedKeyPair)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertifiedKeyPair((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000028F8 File Offset: 0x000018F8
		public CertifiedKeyPair(CertOrEncCert certOrEncCert)
			: this(certOrEncCert, null, null)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002910 File Offset: 0x00001910
		public CertifiedKeyPair(CertOrEncCert certOrEncCert, EncryptedValue privateKey, PkiPublicationInfo publicationInfo)
		{
			if (certOrEncCert == null)
			{
				throw new ArgumentNullException("certOrEncCert");
			}
			this.certOrEncCert = certOrEncCert;
			this.privateKey = privateKey;
			this.publicationInfo = publicationInfo;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002948 File Offset: 0x00001948
		public virtual CertOrEncCert CertOrEncCert
		{
			get
			{
				return this.certOrEncCert;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000295C File Offset: 0x0000195C
		public virtual EncryptedValue PrivateKey
		{
			get
			{
				return this.privateKey;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002970 File Offset: 0x00001970
		public virtual PkiPublicationInfo PublicationInfo
		{
			get
			{
				return this.publicationInfo;
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002984 File Offset: 0x00001984
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certOrEncCert });
			if (this.privateKey != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.privateKey)
				});
			}
			if (this.publicationInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.publicationInfo)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400001E RID: 30
		private readonly CertOrEncCert certOrEncCert;

		// Token: 0x0400001F RID: 31
		private readonly EncryptedValue privateKey;

		// Token: 0x04000020 RID: 32
		private readonly PkiPublicationInfo publicationInfo;
	}
}
