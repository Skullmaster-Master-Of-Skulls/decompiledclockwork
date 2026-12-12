using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	/// * general class for generating a pkcs7-signature message.
	/// * <p>
	/// * A simple example of usage.
	/// *
	/// * <pre>
	/// *      IX509Store certs...
	/// *      IX509Store crls...
	/// *      CmsSignedDataGenerator gen = new CmsSignedDataGenerator();
	/// *
	/// *      gen.AddSigner(privKey, cert, CmsSignedGenerator.DigestSha1);
	/// *      gen.AddCertificates(certs);
	/// *      gen.AddCrls(crls);
	/// *
	/// *      CmsSignedData data = gen.Generate(content);
	/// * </pre>
	///             	 * </p>
	// Token: 0x02000557 RID: 1367
	public class CmsSignedDataGenerator : CmsSignedGenerator
	{
		// Token: 0x06002F1F RID: 12063 RVA: 0x0012514C File Offset: 0x0012414C
		public CmsSignedDataGenerator()
		{
		}

		/// <summary>Constructor allowing specific source of randomness</summary>
		/// <param name="rand">Instance of <c>SecureRandom</c> to use.</param>
		// Token: 0x06002F20 RID: 12064 RVA: 0x0012515F File Offset: 0x0012415F
		public CmsSignedDataGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		/// add a signer - no attributes other than the default ones will be
		/// provided here.
		// Token: 0x06002F21 RID: 12065 RVA: 0x00125173 File Offset: 0x00124173
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID)
		{
			this.AddSigner(privateKey, cert, base.GetEncOid(privateKey, digestOID), digestOID);
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x00125188 File Offset: 0x00124188
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), digestOID, encryptionOID, new DefaultSignedAttributeTableGenerator(), null, null));
		}

		/// add a signer - no attributes other than the default ones will be
		/// provided here.
		// Token: 0x06002F23 RID: 12067 RVA: 0x001251B8 File Offset: 0x001241B8
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID)
		{
			this.AddSigner(privateKey, subjectKeyID, base.GetEncOid(privateKey, digestOID), digestOID);
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x001251CC File Offset: 0x001241CC
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), digestOID, encryptionOID, new DefaultSignedAttributeTableGenerator(), null, null));
		}

		/// add a signer with extra signed/unsigned attributes.
		// Token: 0x06002F25 RID: 12069 RVA: 0x001251FC File Offset: 0x001241FC
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.AddSigner(privateKey, cert, base.GetEncOid(privateKey, digestOID), digestOID, signedAttr, unsignedAttr);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x00125214 File Offset: 0x00124214
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), digestOID, encryptionOID, new DefaultSignedAttributeTableGenerator(signedAttr), new SimpleAttributeTableGenerator(unsignedAttr), signedAttr));
		}

		/// add a signer with extra signed/unsigned attributes.
		// Token: 0x06002F27 RID: 12071 RVA: 0x0012524D File Offset: 0x0012424D
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.AddSigner(privateKey, subjectKeyID, digestOID, base.GetEncOid(privateKey, digestOID), new DefaultSignedAttributeTableGenerator(signedAttr), new SimpleAttributeTableGenerator(unsignedAttr));
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x00125270 File Offset: 0x00124270
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), digestOID, encryptionOID, new DefaultSignedAttributeTableGenerator(signedAttr), new SimpleAttributeTableGenerator(unsignedAttr), signedAttr));
		}

		/// add a signer with extra signed/unsigned attributes based on generators.
		// Token: 0x06002F29 RID: 12073 RVA: 0x001252A9 File Offset: 0x001242A9
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.AddSigner(privateKey, cert, base.GetEncOid(privateKey, digestOID), digestOID, signedAttrGen, unsignedAttrGen);
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x001252C0 File Offset: 0x001242C0
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), digestOID, encryptionOID, signedAttrGen, unsignedAttrGen, null));
		}

		/// add a signer with extra signed/unsigned attributes based on generators.
		// Token: 0x06002F2B RID: 12075 RVA: 0x001252EE File Offset: 0x001242EE
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.AddSigner(privateKey, subjectKeyID, digestOID, base.GetEncOid(privateKey, digestOID), signedAttrGen, unsignedAttrGen);
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00125308 File Offset: 0x00124308
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), digestOID, encryptionOID, signedAttrGen, unsignedAttrGen, null));
		}

		/// generate a signed object that for a CMS Signed Data object
		// Token: 0x06002F2D RID: 12077 RVA: 0x00125336 File Offset: 0x00124336
		public CmsSignedData Generate(CmsProcessable content)
		{
			return this.Generate(content, false);
		}

		/// generate a signed object that for a CMS Signed Data
		/// object  - if encapsulate is true a copy
		/// of the message will be included in the signature. The content type
		/// is set according to the OID represented by the string signedContentType.
		// Token: 0x06002F2E RID: 12078 RVA: 0x00125340 File Offset: 0x00124340
		public CmsSignedData Generate(string signedContentType, CmsProcessable content, bool encapsulate)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
			this._digests.Clear();
			foreach (object obj in this._signers)
			{
				SignerInformation signerInformation = (SignerInformation)obj;
				asn1EncodableVector.Add(new Asn1Encodable[] { CmsSignedDataGenerator.Helper.FixAlgID(signerInformation.DigestAlgorithmID) });
				asn1EncodableVector2.Add(new Asn1Encodable[] { signerInformation.ToSignerInfo() });
			}
			bool flag = signedContentType == null;
			DerObjectIdentifier derObjectIdentifier = (flag ? CmsObjectIdentifiers.Data : new DerObjectIdentifier(signedContentType));
			foreach (object obj2 in this.signerInfs)
			{
				CmsSignedDataGenerator.SignerInf signerInf = (CmsSignedDataGenerator.SignerInf)obj2;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { signerInf.DigestAlgorithmID });
					asn1EncodableVector2.Add(new Asn1Encodable[] { signerInf.ToSignerInfo(derObjectIdentifier, content, this.rand, flag) });
				}
				catch (IOException ex)
				{
					throw new CmsException("encoding error.", ex);
				}
				catch (InvalidKeyException ex2)
				{
					throw new CmsException("key inappropriate for signature.", ex2);
				}
				catch (SignatureException ex3)
				{
					throw new CmsException("error creating signature.", ex3);
				}
				catch (CertificateEncodingException ex4)
				{
					throw new CmsException("error creating sid.", ex4);
				}
			}
			Asn1Set asn1Set = null;
			if (this._certs.Count != 0)
			{
				asn1Set = CmsUtilities.CreateBerSetFromList(this._certs);
			}
			Asn1Set asn1Set2 = null;
			if (this._crls.Count != 0)
			{
				asn1Set2 = CmsUtilities.CreateBerSetFromList(this._crls);
			}
			Asn1OctetString asn1OctetString = null;
			if (encapsulate)
			{
				MemoryStream memoryStream = new MemoryStream();
				if (content != null)
				{
					try
					{
						content.Write(memoryStream);
					}
					catch (IOException ex5)
					{
						throw new CmsException("encapsulation error.", ex5);
					}
				}
				asn1OctetString = new BerOctetString(memoryStream.ToArray());
			}
			ContentInfo contentInfo = new ContentInfo(derObjectIdentifier, asn1OctetString);
			SignedData signedData = new SignedData(new DerSet(asn1EncodableVector), contentInfo, asn1Set, asn1Set2, new DerSet(asn1EncodableVector2));
			ContentInfo contentInfo2 = new ContentInfo(CmsObjectIdentifiers.SignedData, signedData);
			return new CmsSignedData(content, contentInfo2);
		}

		/// generate a signed object that for a CMS Signed Data
		/// object - if encapsulate is true a copy
		/// of the message will be included in the signature with the
		/// default content type "data".
		// Token: 0x06002F2F RID: 12079 RVA: 0x001255C8 File Offset: 0x001245C8
		public CmsSignedData Generate(CmsProcessable content, bool encapsulate)
		{
			return this.Generate(CmsSignedGenerator.Data, content, encapsulate);
		}

		/// generate a set of one or more SignerInformation objects representing counter signatures on
		/// the passed in SignerInformation object.
		///
		/// @param signer the signer to be countersigned
		/// @param sigProvider the provider to be used for counter signing.
		/// @return a store containing the signers.
		// Token: 0x06002F30 RID: 12080 RVA: 0x001255D7 File Offset: 0x001245D7
		public SignerInformationStore GenerateCounterSigners(SignerInformation signer)
		{
			return this.Generate(null, new CmsProcessableByteArray(signer.GetSignature()), false).GetSignerInfos();
		}

		// Token: 0x04002061 RID: 8289
		private static readonly CmsSignedHelper Helper = CmsSignedHelper.Instance;

		// Token: 0x04002062 RID: 8290
		private readonly ArrayList signerInfs = new ArrayList();

		// Token: 0x02000558 RID: 1368
		private class SignerInf
		{
			// Token: 0x06002F32 RID: 12082 RVA: 0x00125600 File Offset: 0x00124600
			internal SignerInf(CmsSignedGenerator outer, AsymmetricKeyParameter key, SignerIdentifier signerIdentifier, string digestOID, string encOID, CmsAttributeTableGenerator sAttr, CmsAttributeTableGenerator unsAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable)
			{
				this.outer = outer;
				this.key = key;
				this.signerIdentifier = signerIdentifier;
				this.digestOID = digestOID;
				this.encOID = encOID;
				this.sAttr = sAttr;
				this.unsAttr = unsAttr;
				this.baseSignedTable = baseSignedTable;
			}

			// Token: 0x17000810 RID: 2064
			// (get) Token: 0x06002F33 RID: 12083 RVA: 0x00125650 File Offset: 0x00124650
			internal AlgorithmIdentifier DigestAlgorithmID
			{
				get
				{
					return new AlgorithmIdentifier(new DerObjectIdentifier(this.digestOID), DerNull.Instance);
				}
			}

			// Token: 0x17000811 RID: 2065
			// (get) Token: 0x06002F34 RID: 12084 RVA: 0x00125667 File Offset: 0x00124667
			internal CmsAttributeTableGenerator SignedAttributes
			{
				get
				{
					return this.sAttr;
				}
			}

			// Token: 0x17000812 RID: 2066
			// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0012566F File Offset: 0x0012466F
			internal CmsAttributeTableGenerator UnsignedAttributes
			{
				get
				{
					return this.unsAttr;
				}
			}

			// Token: 0x06002F36 RID: 12086 RVA: 0x00125678 File Offset: 0x00124678
			internal SignerInfo ToSignerInfo(DerObjectIdentifier contentType, CmsProcessable content, SecureRandom random, bool isCounterSignature)
			{
				AlgorithmIdentifier digestAlgorithmID = this.DigestAlgorithmID;
				string digestAlgName = CmsSignedDataGenerator.Helper.GetDigestAlgName(this.digestOID);
				IDigest digestInstance = CmsSignedDataGenerator.Helper.GetDigestInstance(digestAlgName);
				string text = digestAlgName + "with" + CmsSignedDataGenerator.Helper.GetEncryptionAlgName(this.encOID);
				ISigner signatureInstance = CmsSignedDataGenerator.Helper.GetSignatureInstance(text);
				if (content != null)
				{
					content.Write(new CmsSignedGenerator.DigOutputStream(digestInstance));
				}
				byte[] array = DigestUtilities.DoFinal(digestInstance);
				this.outer._digests.Add(this.digestOID, array.Clone());
				Asn1Set asn1Set = null;
				byte[] array2;
				if (this.sAttr != null)
				{
					IDictionary baseParameters = this.outer.GetBaseParameters(contentType, digestAlgorithmID, array);
					Org.BouncyCastle.Asn1.Cms.AttributeTable attributeTable = this.sAttr.GetAttributes(baseParameters);
					if (isCounterSignature)
					{
						Hashtable hashtable = attributeTable.ToHashtable();
						hashtable.Remove(CmsAttributes.ContentType);
						attributeTable = new Org.BouncyCastle.Asn1.Cms.AttributeTable(hashtable);
					}
					asn1Set = this.outer.GetAttributeSet(attributeTable);
					array2 = asn1Set.GetEncoded("DER");
				}
				else
				{
					MemoryStream memoryStream = new MemoryStream();
					if (content != null)
					{
						content.Write(memoryStream);
					}
					array2 = memoryStream.ToArray();
				}
				signatureInstance.Init(true, new ParametersWithRandom(this.key, random));
				signatureInstance.BlockUpdate(array2, 0, array2.Length);
				byte[] array3 = signatureInstance.GenerateSignature();
				Asn1Set asn1Set2 = null;
				if (this.unsAttr != null)
				{
					IDictionary baseParameters2 = this.outer.GetBaseParameters(contentType, digestAlgorithmID, array);
					baseParameters2[CmsAttributeTableParameter.Signature] = array3.Clone();
					Org.BouncyCastle.Asn1.Cms.AttributeTable attributes = this.unsAttr.GetAttributes(baseParameters2);
					asn1Set2 = this.outer.GetAttributeSet(attributes);
				}
				Asn1Encodable defaultX509Parameters = SignerUtilities.GetDefaultX509Parameters(text);
				AlgorithmIdentifier encAlgorithmIdentifier = CmsSignedGenerator.GetEncAlgorithmIdentifier(new DerObjectIdentifier(this.encOID), defaultX509Parameters);
				return new SignerInfo(this.signerIdentifier, digestAlgorithmID, asn1Set, encAlgorithmIdentifier, new DerOctetString(array3), asn1Set2);
			}

			// Token: 0x04002063 RID: 8291
			private readonly CmsSignedGenerator outer;

			// Token: 0x04002064 RID: 8292
			private readonly AsymmetricKeyParameter key;

			// Token: 0x04002065 RID: 8293
			private readonly SignerIdentifier signerIdentifier;

			// Token: 0x04002066 RID: 8294
			private readonly string digestOID;

			// Token: 0x04002067 RID: 8295
			private readonly string encOID;

			// Token: 0x04002068 RID: 8296
			private readonly CmsAttributeTableGenerator sAttr;

			// Token: 0x04002069 RID: 8297
			private readonly CmsAttributeTableGenerator unsAttr;

			// Token: 0x0400206A RID: 8298
			private readonly Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable;
		}
	}
}
