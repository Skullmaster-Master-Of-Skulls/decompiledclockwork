using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Ess;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Cms;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000610 RID: 1552
	public class TimeStampTokenGenerator
	{
		// Token: 0x060030E8 RID: 12520 RVA: 0x0010A240 File Offset: 0x00109240
		public TimeStampTokenGenerator(AsymmetricKeyParameter key, X509Certificate cert, string digestOID, string tsaPolicyOID)
			: this(key, cert, digestOID, tsaPolicyOID, null, null)
		{
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x0010A25C File Offset: 0x0010925C
		public TimeStampTokenGenerator(AsymmetricKeyParameter key, X509Certificate cert, string digestOID, string tsaPolicyOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.key = key;
			this.cert = cert;
			this.digestOID = digestOID;
			this.tsaPolicyOID = tsaPolicyOID;
			this.unsignedAttr = unsignedAttr;
			TspUtil.ValidateCertificate(cert);
			IDictionary dictionary;
			if (signedAttr != null)
			{
				dictionary = signedAttr.ToDictionary();
			}
			else
			{
				dictionary = Platform.CreateHashtable();
			}
			try
			{
				byte[] array = DigestUtilities.CalculateDigest("SHA-1", cert.GetEncoded());
				EssCertID essCertID = new EssCertID(array);
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = new Org.BouncyCastle.Asn1.Cms.Attribute(PkcsObjectIdentifiers.IdAASigningCertificate, new DerSet(new SigningCertificate(essCertID)));
				dictionary[attribute.AttrType] = attribute;
			}
			catch (CertificateEncodingException ex)
			{
				throw new TspException("Exception processing certificate.", ex);
			}
			catch (SecurityUtilityException ex2)
			{
				throw new TspException("Can't find a SHA-1 implementation.", ex2);
			}
			this.signedAttr = new Org.BouncyCastle.Asn1.Cms.AttributeTable(dictionary);
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x0010A36C File Offset: 0x0010936C
		public void SetCertificates(IX509Store certificates)
		{
			this.x509Certs = certificates;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x0010A380 File Offset: 0x00109380
		public void SetCrls(IX509Store crls)
		{
			this.x509Crls = crls;
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x0010A394 File Offset: 0x00109394
		public void SetAccuracySeconds(int accuracySeconds)
		{
			this.accuracySeconds = accuracySeconds;
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x0010A3A8 File Offset: 0x001093A8
		public void SetAccuracyMillis(int accuracyMillis)
		{
			this.accuracyMillis = accuracyMillis;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x0010A3BC File Offset: 0x001093BC
		public void SetAccuracyMicros(int accuracyMicros)
		{
			this.accuracyMicros = accuracyMicros;
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x0010A3D0 File Offset: 0x001093D0
		public void SetOrdering(bool ordering)
		{
			this.ordering = ordering;
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x0010A3E4 File Offset: 0x001093E4
		public void SetTsa(GeneralName tsa)
		{
			this.tsa = tsa;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x0010A3F8 File Offset: 0x001093F8
		public TimeStampToken Generate(TimeStampRequest request, BigInteger serialNumber, DateTime genTime)
		{
			DerObjectIdentifier derObjectIdentifier = new DerObjectIdentifier(request.MessageImprintAlgOid);
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(derObjectIdentifier, DerNull.Instance);
			MessageImprint messageImprint = new MessageImprint(algorithmIdentifier, request.GetMessageImprintDigest());
			Accuracy accuracy = null;
			if (this.accuracySeconds > 0 || this.accuracyMillis > 0 || this.accuracyMicros > 0)
			{
				DerInteger derInteger = null;
				if (this.accuracySeconds > 0)
				{
					derInteger = new DerInteger(this.accuracySeconds);
				}
				DerInteger derInteger2 = null;
				if (this.accuracyMillis > 0)
				{
					derInteger2 = new DerInteger(this.accuracyMillis);
				}
				DerInteger derInteger3 = null;
				if (this.accuracyMicros > 0)
				{
					derInteger3 = new DerInteger(this.accuracyMicros);
				}
				accuracy = new Accuracy(derInteger, derInteger2, derInteger3);
			}
			DerBoolean derBoolean = null;
			if (this.ordering)
			{
				derBoolean = DerBoolean.GetInstance(this.ordering);
			}
			DerInteger derInteger4 = null;
			if (request.Nonce != null)
			{
				derInteger4 = new DerInteger(request.Nonce);
			}
			DerObjectIdentifier derObjectIdentifier2 = new DerObjectIdentifier(this.tsaPolicyOID);
			if (request.ReqPolicy != null)
			{
				derObjectIdentifier2 = new DerObjectIdentifier(request.ReqPolicy);
			}
			TstInfo tstInfo = new TstInfo(derObjectIdentifier2, messageImprint, new DerInteger(serialNumber), new DerGeneralizedTime(genTime), accuracy, derBoolean, derInteger4, this.tsa, request.Extensions);
			TimeStampToken timeStampToken;
			try
			{
				CmsSignedDataGenerator cmsSignedDataGenerator = new CmsSignedDataGenerator();
				byte[] derEncoded = tstInfo.GetDerEncoded();
				if (request.CertReq)
				{
					cmsSignedDataGenerator.AddCertificates(this.x509Certs);
				}
				cmsSignedDataGenerator.AddCrls(this.x509Crls);
				cmsSignedDataGenerator.AddSigner(this.key, this.cert, this.digestOID, this.signedAttr, this.unsignedAttr);
				CmsSignedData cmsSignedData = cmsSignedDataGenerator.Generate(PkcsObjectIdentifiers.IdCTTstInfo.Id, new CmsProcessableByteArray(derEncoded), true);
				timeStampToken = new TimeStampToken(cmsSignedData);
			}
			catch (CmsException ex)
			{
				throw new TspException("Error generating time-stamp token", ex);
			}
			catch (IOException ex2)
			{
				throw new TspException("Exception encoding info", ex2);
			}
			catch (X509StoreException ex3)
			{
				throw new TspException("Exception handling CertStore", ex3);
			}
			return timeStampToken;
		}

		// Token: 0x0400180D RID: 6157
		private int accuracySeconds = -1;

		// Token: 0x0400180E RID: 6158
		private int accuracyMillis = -1;

		// Token: 0x0400180F RID: 6159
		private int accuracyMicros = -1;

		// Token: 0x04001810 RID: 6160
		private bool ordering = false;

		// Token: 0x04001811 RID: 6161
		private GeneralName tsa = null;

		// Token: 0x04001812 RID: 6162
		private string tsaPolicyOID;

		// Token: 0x04001813 RID: 6163
		private AsymmetricKeyParameter key;

		// Token: 0x04001814 RID: 6164
		private X509Certificate cert;

		// Token: 0x04001815 RID: 6165
		private string digestOID;

		// Token: 0x04001816 RID: 6166
		private Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr;

		// Token: 0x04001817 RID: 6167
		private Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr;

		// Token: 0x04001818 RID: 6168
		private IX509Store x509Certs;

		// Token: 0x04001819 RID: 6169
		private IX509Store x509Crls;
	}
}
