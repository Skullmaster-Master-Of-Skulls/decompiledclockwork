using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200000D RID: 13
	public class CertOrEncCert : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000029FC File Offset: 0x000019FC
		private CertOrEncCert(Asn1TaggedObject tagged)
		{
			if (tagged.TagNo == 0)
			{
				this.certificate = CmpCertificate.GetInstance(tagged.GetObject());
				return;
			}
			if (tagged.TagNo == 1)
			{
				this.encryptedCert = EncryptedValue.GetInstance(tagged.GetObject());
				return;
			}
			throw new ArgumentException("unknown tag: " + tagged.TagNo, "tagged");
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002A64 File Offset: 0x00001A64
		public static CertOrEncCert GetInstance(object obj)
		{
			if (obj is CertOrEncCert)
			{
				return (CertOrEncCert)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new CertOrEncCert((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002AB0 File Offset: 0x00001AB0
		public CertOrEncCert(CmpCertificate certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			this.certificate = certificate;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002AD8 File Offset: 0x00001AD8
		public CertOrEncCert(EncryptedValue encryptedCert)
		{
			if (encryptedCert == null)
			{
				throw new ArgumentNullException("encryptedCert");
			}
			this.encryptedCert = encryptedCert;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002B00 File Offset: 0x00001B00
		public virtual CmpCertificate Certificate
		{
			get
			{
				return this.certificate;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002B14 File Offset: 0x00001B14
		public virtual EncryptedValue EncryptedCert
		{
			get
			{
				return this.encryptedCert;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002B28 File Offset: 0x00001B28
		public override Asn1Object ToAsn1Object()
		{
			if (this.certificate != null)
			{
				return new DerTaggedObject(true, 0, this.certificate);
			}
			return new DerTaggedObject(true, 1, this.encryptedCert);
		}

		// Token: 0x04000021 RID: 33
		private readonly CmpCertificate certificate;

		// Token: 0x04000022 RID: 34
		private readonly EncryptedValue encryptedCert;
	}
}
