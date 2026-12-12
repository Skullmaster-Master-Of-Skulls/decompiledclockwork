using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000573 RID: 1395
	public class CertificateID
	{
		// Token: 0x06002BBF RID: 11199 RVA: 0x000E652C File Offset: 0x000E552C
		public CertificateID(CertID id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.id = id;
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000E6554 File Offset: 0x000E5554
		public CertificateID(string hashAlgorithm, X509Certificate issuerCert, BigInteger serialNumber)
		{
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(new DerObjectIdentifier(hashAlgorithm), DerNull.Instance);
			this.id = CertificateID.CreateCertID(algorithmIdentifier, issuerCert, new DerInteger(serialNumber));
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x000E658C File Offset: 0x000E558C
		public string HashAlgOid
		{
			get
			{
				return this.id.HashAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000E65B0 File Offset: 0x000E55B0
		public byte[] GetIssuerNameHash()
		{
			return this.id.IssuerNameHash.GetOctets();
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000E65D0 File Offset: 0x000E55D0
		public byte[] GetIssuerKeyHash()
		{
			return this.id.IssuerKeyHash.GetOctets();
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000E65F0 File Offset: 0x000E55F0
		public BigInteger SerialNumber
		{
			get
			{
				return this.id.SerialNumber.Value;
			}
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000E6610 File Offset: 0x000E5610
		public bool MatchesIssuer(X509Certificate issuerCert)
		{
			return CertificateID.CreateCertID(this.id.HashAlgorithm, issuerCert, this.id.SerialNumber).Equals(this.id);
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000E6644 File Offset: 0x000E5644
		public CertID ToAsn1Object()
		{
			return this.id;
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000E6658 File Offset: 0x000E5658
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			CertificateID certificateID = obj as CertificateID;
			return certificateID != null && this.id.ToAsn1Object().Equals(certificateID.id.ToAsn1Object());
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000E6694 File Offset: 0x000E5694
		public override int GetHashCode()
		{
			return this.id.ToAsn1Object().GetHashCode();
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x000E66B4 File Offset: 0x000E56B4
		public static CertificateID DeriveCertificateID(CertificateID original, BigInteger newSerialNumber)
		{
			return new CertificateID(new CertID(original.id.HashAlgorithm, original.id.IssuerNameHash, original.id.IssuerKeyHash, new DerInteger(newSerialNumber)));
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000E66F4 File Offset: 0x000E56F4
		private static CertID CreateCertID(AlgorithmIdentifier hashAlg, X509Certificate issuerCert, DerInteger serialNumber)
		{
			CertID certID;
			try
			{
				string text = hashAlg.Algorithm.Id;
				X509Name subjectX509Principal = PrincipalUtilities.GetSubjectX509Principal(issuerCert);
				byte[] array = DigestUtilities.CalculateDigest(text, subjectX509Principal.GetEncoded());
				AsymmetricKeyParameter publicKey = issuerCert.GetPublicKey();
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey);
				byte[] array2 = DigestUtilities.CalculateDigest(text, subjectPublicKeyInfo.PublicKeyData.GetBytes());
				certID = new CertID(hashAlg, new DerOctetString(array), new DerOctetString(array2), serialNumber);
			}
			catch (Exception ex)
			{
				throw new OcspException("problem creating ID: " + ex, ex);
			}
			return certID;
		}

		// Token: 0x04001604 RID: 5636
		public const string HashSha1 = "1.3.14.3.2.26";

		// Token: 0x04001605 RID: 5637
		private readonly CertID id;
	}
}
