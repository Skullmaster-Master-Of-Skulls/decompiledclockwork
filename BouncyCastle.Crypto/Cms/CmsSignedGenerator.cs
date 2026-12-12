using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000273 RID: 627
	public class CmsSignedGenerator
	{
		// Token: 0x06000F21 RID: 3873 RVA: 0x0003BB14 File Offset: 0x0003AB14
		protected CmsSignedGenerator()
			: this(new SecureRandom())
		{
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0003BB2C File Offset: 0x0003AB2C
		protected CmsSignedGenerator(SecureRandom rand)
		{
			this.rand = rand;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0003BB74 File Offset: 0x0003AB74
		protected internal virtual IDictionary GetBaseParameters(DerObjectIdentifier contentType, AlgorithmIdentifier digAlgId, byte[] hash)
		{
			IDictionary dictionary = Platform.CreateHashtable();
			if (contentType != null)
			{
				dictionary[CmsAttributeTableParameter.ContentType] = contentType;
			}
			dictionary[CmsAttributeTableParameter.DigestAlgorithmIdentifier] = digAlgId;
			dictionary[CmsAttributeTableParameter.Digest] = hash.Clone();
			return dictionary;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0003BBB8 File Offset: 0x0003ABB8
		protected internal virtual Asn1Set GetAttributeSet(Org.BouncyCastle.Asn1.Cms.AttributeTable attr)
		{
			if (attr != null)
			{
				return new DerSet(attr.ToAsn1EncodableVector());
			}
			return null;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0003BBD8 File Offset: 0x0003ABD8
		public void AddCertificates(IX509Store certStore)
		{
			CollectionUtilities.AddRange(this._certs, CmsUtilities.GetCertificatesFromStore(certStore));
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0003BBF8 File Offset: 0x0003ABF8
		public void AddCrls(IX509Store crlStore)
		{
			CollectionUtilities.AddRange(this._crls, CmsUtilities.GetCrlsFromStore(crlStore));
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0003BC18 File Offset: 0x0003AC18
		public void AddAttributeCertificates(IX509Store store)
		{
			try
			{
				foreach (object obj in store.GetMatches(null))
				{
					IX509AttributeCertificate ix509AttributeCertificate = (IX509AttributeCertificate)obj;
					this._certs.Add(new DerTaggedObject(false, 2, AttributeCertificate.GetInstance(Asn1Object.FromByteArray(ix509AttributeCertificate.GetEncoded()))));
				}
			}
			catch (Exception ex)
			{
				throw new CmsException("error processing attribute certs", ex);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0003BCC4 File Offset: 0x0003ACC4
		public void AddSigners(SignerInformationStore signerStore)
		{
			foreach (object obj in signerStore.GetSigners())
			{
				SignerInformation signerInformation = (SignerInformation)obj;
				this._signers.Add(signerInformation);
				this.AddSignerCallback(signerInformation);
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0003BD38 File Offset: 0x0003AD38
		public IDictionary GetGeneratedDigests()
		{
			return Platform.CreateHashtable(this._digests);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0003BD50 File Offset: 0x0003AD50
		internal virtual void AddSignerCallback(SignerInformation si)
		{
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0003BD60 File Offset: 0x0003AD60
		internal static SignerIdentifier GetSignerIdentifier(X509Certificate cert)
		{
			return new SignerIdentifier(CmsUtilities.GetIssuerAndSerialNumber(cert));
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0003BD78 File Offset: 0x0003AD78
		internal static SignerIdentifier GetSignerIdentifier(byte[] subjectKeyIdentifier)
		{
			return new SignerIdentifier(new DerOctetString(subjectKeyIdentifier));
		}

		// Token: 0x0400096E RID: 2414
		public static readonly string Data = CmsObjectIdentifiers.Data.Id;

		// Token: 0x0400096F RID: 2415
		public static readonly string DigestSha1 = OiwObjectIdentifiers.IdSha1.Id;

		// Token: 0x04000970 RID: 2416
		public static readonly string DigestSha224 = NistObjectIdentifiers.IdSha224.Id;

		// Token: 0x04000971 RID: 2417
		public static readonly string DigestSha256 = NistObjectIdentifiers.IdSha256.Id;

		// Token: 0x04000972 RID: 2418
		public static readonly string DigestSha384 = NistObjectIdentifiers.IdSha384.Id;

		// Token: 0x04000973 RID: 2419
		public static readonly string DigestSha512 = NistObjectIdentifiers.IdSha512.Id;

		// Token: 0x04000974 RID: 2420
		public static readonly string DigestMD5 = PkcsObjectIdentifiers.MD5.Id;

		// Token: 0x04000975 RID: 2421
		public static readonly string DigestGost3411 = CryptoProObjectIdentifiers.GostR3411.Id;

		// Token: 0x04000976 RID: 2422
		public static readonly string DigestRipeMD128 = TeleTrusTObjectIdentifiers.RipeMD128.Id;

		// Token: 0x04000977 RID: 2423
		public static readonly string DigestRipeMD160 = TeleTrusTObjectIdentifiers.RipeMD160.Id;

		// Token: 0x04000978 RID: 2424
		public static readonly string DigestRipeMD256 = TeleTrusTObjectIdentifiers.RipeMD256.Id;

		// Token: 0x04000979 RID: 2425
		public static readonly string EncryptionRsa = PkcsObjectIdentifiers.RsaEncryption.Id;

		// Token: 0x0400097A RID: 2426
		public static readonly string EncryptionDsa = X9ObjectIdentifiers.IdDsaWithSha1.Id;

		// Token: 0x0400097B RID: 2427
		public static readonly string EncryptionECDsa = X9ObjectIdentifiers.ECDsaWithSha1.Id;

		// Token: 0x0400097C RID: 2428
		public static readonly string EncryptionRsaPss = PkcsObjectIdentifiers.IdRsassaPss.Id;

		// Token: 0x0400097D RID: 2429
		public static readonly string EncryptionGost3410 = CryptoProObjectIdentifiers.GostR3410x94.Id;

		// Token: 0x0400097E RID: 2430
		public static readonly string EncryptionECGost3410 = CryptoProObjectIdentifiers.GostR3410x2001.Id;

		// Token: 0x0400097F RID: 2431
		internal IList _certs = Platform.CreateArrayList();

		// Token: 0x04000980 RID: 2432
		internal IList _crls = Platform.CreateArrayList();

		// Token: 0x04000981 RID: 2433
		internal IList _signers = Platform.CreateArrayList();

		// Token: 0x04000982 RID: 2434
		internal IDictionary _digests = Platform.CreateHashtable();

		// Token: 0x04000983 RID: 2435
		protected readonly SecureRandom rand;
	}
}
