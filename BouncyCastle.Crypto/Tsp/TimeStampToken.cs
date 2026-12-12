using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Ess;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x0200060E RID: 1550
	public class TimeStampToken
	{
		// Token: 0x060030D6 RID: 12502 RVA: 0x00109CC4 File Offset: 0x00108CC4
		public TimeStampToken(Org.BouncyCastle.Asn1.Cms.ContentInfo contentInfo)
			: this(new CmsSignedData(contentInfo))
		{
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x00109CE0 File Offset: 0x00108CE0
		public TimeStampToken(CmsSignedData signedData)
		{
			this.tsToken = signedData;
			if (!this.tsToken.SignedContentType.Equals(PkcsObjectIdentifiers.IdCTTstInfo))
			{
				throw new TspValidationException("ContentInfo object not for a time stamp.");
			}
			ICollection signers = this.tsToken.GetSignerInfos().GetSigners();
			if (signers.Count != 1)
			{
				throw new ArgumentException("Time-stamp token signed by " + signers.Count + " signers, but it must contain just the TSA signature.");
			}
			IEnumerator enumerator = signers.GetEnumerator();
			enumerator.MoveNext();
			this.tsaSignerInfo = (SignerInformation)enumerator.Current;
			try
			{
				CmsProcessable signedContent = this.tsToken.SignedContent;
				MemoryStream memoryStream = new MemoryStream();
				signedContent.Write(memoryStream);
				this.tstInfo = new TimeStampTokenInfo(TstInfo.GetInstance(Asn1Object.FromByteArray(memoryStream.ToArray())));
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = this.tsaSignerInfo.SignedAttributes[PkcsObjectIdentifiers.IdAASigningCertificate];
				if (attribute != null)
				{
					SigningCertificate instance = SigningCertificate.GetInstance(attribute.AttrValues[0]);
					this.certID = new TimeStampToken.CertID(EssCertID.GetInstance(instance.GetCerts()[0]));
				}
				else
				{
					attribute = this.tsaSignerInfo.SignedAttributes[PkcsObjectIdentifiers.IdAASigningCertificateV2];
					if (attribute == null)
					{
						throw new TspValidationException("no signing certificate attribute found, time stamp invalid.");
					}
					SigningCertificateV2 instance2 = SigningCertificateV2.GetInstance(attribute.AttrValues[0]);
					this.certID = new TimeStampToken.CertID(EssCertIDv2.GetInstance(instance2.GetCerts()[0]));
				}
			}
			catch (CmsException ex)
			{
				throw new TspException(ex.Message, ex.InnerException);
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x00109E7C File Offset: 0x00108E7C
		public TimeStampTokenInfo TimeStampInfo
		{
			get
			{
				return this.tstInfo;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x00109E90 File Offset: 0x00108E90
		public SignerID SignerID
		{
			get
			{
				return this.tsaSignerInfo.SignerID;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x00109EA8 File Offset: 0x00108EA8
		public Org.BouncyCastle.Asn1.Cms.AttributeTable SignedAttributes
		{
			get
			{
				return this.tsaSignerInfo.SignedAttributes;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060030DB RID: 12507 RVA: 0x00109EC0 File Offset: 0x00108EC0
		public Org.BouncyCastle.Asn1.Cms.AttributeTable UnsignedAttributes
		{
			get
			{
				return this.tsaSignerInfo.UnsignedAttributes;
			}
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x00109ED8 File Offset: 0x00108ED8
		public IX509Store GetCertificates(string type)
		{
			return this.tsToken.GetCertificates(type);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x00109EF4 File Offset: 0x00108EF4
		public IX509Store GetCrls(string type)
		{
			return this.tsToken.GetCrls(type);
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x00109F10 File Offset: 0x00108F10
		public IX509Store GetAttributeCertificates(string type)
		{
			return this.tsToken.GetAttributeCertificates(type);
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x00109F2C File Offset: 0x00108F2C
		public void Validate(X509Certificate cert)
		{
			try
			{
				byte[] array = DigestUtilities.CalculateDigest(this.certID.GetHashAlgorithmName(), cert.GetEncoded());
				if (!Arrays.ConstantTimeAreEqual(this.certID.GetCertHash(), array))
				{
					throw new TspValidationException("certificate hash does not match certID hash.");
				}
				if (this.certID.IssuerSerial != null)
				{
					if (!this.certID.IssuerSerial.Serial.Value.Equals(cert.SerialNumber))
					{
						throw new TspValidationException("certificate serial number does not match certID for signature.");
					}
					GeneralName[] names = this.certID.IssuerSerial.Issuer.GetNames();
					X509Name issuerX509Principal = PrincipalUtilities.GetIssuerX509Principal(cert);
					bool flag = false;
					for (int num = 0; num != names.Length; num++)
					{
						if (names[num].TagNo == 4 && X509Name.GetInstance(names[num].Name).Equivalent(issuerX509Principal))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						throw new TspValidationException("certificate name does not match certID for signature. ");
					}
				}
				TspUtil.ValidateCertificate(cert);
				cert.CheckValidity(this.tstInfo.GenTime);
				if (!this.tsaSignerInfo.Verify(cert))
				{
					throw new TspValidationException("signature not created by certificate.");
				}
			}
			catch (CmsException ex)
			{
				if (ex.InnerException != null)
				{
					throw new TspException(ex.Message, ex.InnerException);
				}
				throw new TspException("CMS exception: " + ex, ex);
			}
			catch (CertificateEncodingException ex2)
			{
				throw new TspException("problem processing certificate: " + ex2, ex2);
			}
			catch (SecurityUtilityException ex3)
			{
				throw new TspException("cannot find algorithm: " + ex3.Message, ex3);
			}
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0010A0F4 File Offset: 0x001090F4
		public CmsSignedData ToCmsSignedData()
		{
			return this.tsToken;
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x0010A108 File Offset: 0x00109108
		public byte[] GetEncoded()
		{
			return this.tsToken.GetEncoded();
		}

		// Token: 0x04001807 RID: 6151
		private readonly CmsSignedData tsToken;

		// Token: 0x04001808 RID: 6152
		private readonly SignerInformation tsaSignerInfo;

		// Token: 0x04001809 RID: 6153
		private readonly TimeStampTokenInfo tstInfo;

		// Token: 0x0400180A RID: 6154
		private readonly TimeStampToken.CertID certID;

		// Token: 0x0200060F RID: 1551
		private class CertID
		{
			// Token: 0x060030E2 RID: 12514 RVA: 0x0010A120 File Offset: 0x00109120
			internal CertID(EssCertID certID)
			{
				this.certID = certID;
				this.certIDv2 = null;
			}

			// Token: 0x060030E3 RID: 12515 RVA: 0x0010A144 File Offset: 0x00109144
			internal CertID(EssCertIDv2 certID)
			{
				this.certIDv2 = certID;
				this.certID = null;
			}

			// Token: 0x060030E4 RID: 12516 RVA: 0x0010A168 File Offset: 0x00109168
			public string GetHashAlgorithmName()
			{
				if (this.certID != null)
				{
					return "SHA-1";
				}
				if (NistObjectIdentifiers.IdSha256.Equals(this.certIDv2.HashAlgorithm.Algorithm))
				{
					return "SHA-256";
				}
				return this.certIDv2.HashAlgorithm.Algorithm.Id;
			}

			// Token: 0x060030E5 RID: 12517 RVA: 0x0010A1BC File Offset: 0x001091BC
			public AlgorithmIdentifier GetHashAlgorithm()
			{
				if (this.certID == null)
				{
					return this.certIDv2.HashAlgorithm;
				}
				return new AlgorithmIdentifier(OiwObjectIdentifiers.IdSha1);
			}

			// Token: 0x060030E6 RID: 12518 RVA: 0x0010A1E8 File Offset: 0x001091E8
			public byte[] GetCertHash()
			{
				if (this.certID == null)
				{
					return this.certIDv2.GetCertHash();
				}
				return this.certID.GetCertHash();
			}

			// Token: 0x170007F9 RID: 2041
			// (get) Token: 0x060030E7 RID: 12519 RVA: 0x0010A214 File Offset: 0x00109214
			public IssuerSerial IssuerSerial
			{
				get
				{
					if (this.certID == null)
					{
						return this.certIDv2.IssuerSerial;
					}
					return this.certID.IssuerSerial;
				}
			}

			// Token: 0x0400180B RID: 6155
			private EssCertID certID;

			// Token: 0x0400180C RID: 6156
			private EssCertIDv2 certIDv2;
		}
	}
}
