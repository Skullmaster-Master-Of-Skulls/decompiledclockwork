using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000274 RID: 628
	public class CmsSignedDataGenerator : CmsSignedGenerator
	{
		// Token: 0x06000F2E RID: 3886 RVA: 0x0003BE9C File Offset: 0x0003AE9C
		public CmsSignedDataGenerator()
		{
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0003BEBC File Offset: 0x0003AEBC
		public CmsSignedDataGenerator(SecureRandom rand)
			: base(rand)
		{
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0003BEDC File Offset: 0x0003AEDC
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID)
		{
			this.AddSigner(privateKey, cert, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0003BF00 File Offset: 0x0003AF00
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), encryptionOID, digestOID, new DefaultSignedAttributeTableGenerator(), null, null);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0003BF24 File Offset: 0x0003AF24
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID)
		{
			this.AddSigner(privateKey, subjectKeyID, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0003BF48 File Offset: 0x0003AF48
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), encryptionOID, digestOID, new DefaultSignedAttributeTableGenerator(), null, null);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x0003BF6C File Offset: 0x0003AF6C
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.AddSigner(privateKey, cert, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID, signedAttr, unsignedAttr);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0003BF94 File Offset: 0x0003AF94
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), encryptionOID, digestOID, new DefaultSignedAttributeTableGenerator(signedAttr), new SimpleAttributeTableGenerator(unsignedAttr), signedAttr);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0003BFC4 File Offset: 0x0003AFC4
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.AddSigner(privateKey, subjectKeyID, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID, signedAttr, unsignedAttr);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0003BFEC File Offset: 0x0003AFEC
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID, Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttr)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), encryptionOID, digestOID, new DefaultSignedAttributeTableGenerator(signedAttr), new SimpleAttributeTableGenerator(unsignedAttr), signedAttr);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0003C01C File Offset: 0x0003B01C
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.AddSigner(privateKey, cert, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID, signedAttrGen, unsignedAttrGen);
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0003C044 File Offset: 0x0003B044
		public void AddSigner(AsymmetricKeyParameter privateKey, X509Certificate cert, string encryptionOID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(cert), encryptionOID, digestOID, signedAttrGen, unsignedAttrGen, null);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0003C068 File Offset: 0x0003B068
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.AddSigner(privateKey, subjectKeyID, CmsSignedDataGenerator.Helper.GetEncOid(privateKey, digestOID), digestOID, signedAttrGen, unsignedAttrGen);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0003C090 File Offset: 0x0003B090
		public void AddSigner(AsymmetricKeyParameter privateKey, byte[] subjectKeyID, string encryptionOID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen)
		{
			this.doAddSigner(privateKey, CmsSignedGenerator.GetSignerIdentifier(subjectKeyID), encryptionOID, digestOID, signedAttrGen, unsignedAttrGen, null);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0003C0B4 File Offset: 0x0003B0B4
		public void AddSignerInfoGenerator(SignerInfoGenerator signerInfoGenerator)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, signerInfoGenerator.contentSigner, signerInfoGenerator.sigId, signerInfoGenerator.signedGen, signerInfoGenerator.unsignedGen, null));
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0003C0EC File Offset: 0x0003B0EC
		private void doAddSigner(AsymmetricKeyParameter privateKey, SignerIdentifier signerIdentifier, string encryptionOID, string digestOID, CmsAttributeTableGenerator signedAttrGen, CmsAttributeTableGenerator unsignedAttrGen, Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable)
		{
			this.signerInfs.Add(new CmsSignedDataGenerator.SignerInf(this, privateKey, signerIdentifier, digestOID, encryptionOID, signedAttrGen, unsignedAttrGen, baseSignedTable));
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0003C118 File Offset: 0x0003B118
		public CmsSignedData Generate(CmsProcessable content)
		{
			return this.Generate(content, false);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0003C130 File Offset: 0x0003B130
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
			DerObjectIdentifier derObjectIdentifier = ((signedContentType == null) ? null : new DerObjectIdentifier(signedContentType));
			foreach (object obj2 in this.signerInfs)
			{
				CmsSignedDataGenerator.SignerInf signerInf = (CmsSignedDataGenerator.SignerInf)obj2;
				try
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { signerInf.DigestAlgorithmID });
					asn1EncodableVector2.Add(new Asn1Encodable[] { signerInf.ToSignerInfo(derObjectIdentifier, content, this.rand) });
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

		// Token: 0x06000F40 RID: 3904 RVA: 0x0003C404 File Offset: 0x0003B404
		public CmsSignedData Generate(CmsProcessable content, bool encapsulate)
		{
			return this.Generate(CmsSignedGenerator.Data, content, encapsulate);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0003C420 File Offset: 0x0003B420
		public SignerInformationStore GenerateCounterSigners(SignerInformation signer)
		{
			return this.Generate(null, new CmsProcessableByteArray(signer.GetSignature()), false).GetSignerInfos();
		}

		// Token: 0x04000984 RID: 2436
		private static readonly CmsSignedHelper Helper = CmsSignedHelper.Instance;

		// Token: 0x04000985 RID: 2437
		private readonly IList signerInfs = Platform.CreateArrayList();

		// Token: 0x02000275 RID: 629
		private class SignerInf
		{
			// Token: 0x06000F43 RID: 3907 RVA: 0x0003C460 File Offset: 0x0003B460
			internal SignerInf(CmsSignedGenerator outer, AsymmetricKeyParameter key, SignerIdentifier signerIdentifier, string digestOID, string encOID, CmsAttributeTableGenerator sAttr, CmsAttributeTableGenerator unsAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable)
			{
				string digestAlgName = CmsSignedDataGenerator.Helper.GetDigestAlgName(digestOID);
				string text = digestAlgName + "with" + CmsSignedDataGenerator.Helper.GetEncryptionAlgName(encOID);
				this.outer = outer;
				this.sigCalc = new Asn1SignatureFactory(text, key);
				this.signerIdentifier = signerIdentifier;
				this.digestOID = digestOID;
				this.encOID = encOID;
				this.sAttr = sAttr;
				this.unsAttr = unsAttr;
				this.baseSignedTable = baseSignedTable;
			}

			// Token: 0x06000F44 RID: 3908 RVA: 0x0003C4DC File Offset: 0x0003B4DC
			internal SignerInf(CmsSignedGenerator outer, ISignatureFactory sigCalc, SignerIdentifier signerIdentifier, CmsAttributeTableGenerator sAttr, CmsAttributeTableGenerator unsAttr, Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable)
			{
				this.outer = outer;
				this.sigCalc = sigCalc;
				this.signerIdentifier = signerIdentifier;
				this.digestOID = new DefaultDigestAlgorithmIdentifierFinder().find((AlgorithmIdentifier)sigCalc.AlgorithmDetails).Algorithm.Id;
				this.encOID = ((AlgorithmIdentifier)sigCalc.AlgorithmDetails).Algorithm.Id;
				this.sAttr = sAttr;
				this.unsAttr = unsAttr;
				this.baseSignedTable = baseSignedTable;
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0003C55C File Offset: 0x0003B55C
			internal AlgorithmIdentifier DigestAlgorithmID
			{
				get
				{
					return new AlgorithmIdentifier(new DerObjectIdentifier(this.digestOID), DerNull.Instance);
				}
			}

			// Token: 0x17000348 RID: 840
			// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0003C580 File Offset: 0x0003B580
			internal CmsAttributeTableGenerator SignedAttributes
			{
				get
				{
					return this.sAttr;
				}
			}

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0003C594 File Offset: 0x0003B594
			internal CmsAttributeTableGenerator UnsignedAttributes
			{
				get
				{
					return this.unsAttr;
				}
			}

			// Token: 0x06000F48 RID: 3912 RVA: 0x0003C5A8 File Offset: 0x0003B5A8
			internal SignerInfo ToSignerInfo(DerObjectIdentifier contentType, CmsProcessable content, SecureRandom random)
			{
				AlgorithmIdentifier digestAlgorithmID = this.DigestAlgorithmID;
				string digestAlgName = CmsSignedDataGenerator.Helper.GetDigestAlgName(this.digestOID);
				string text = digestAlgName + "with" + CmsSignedDataGenerator.Helper.GetEncryptionAlgName(this.encOID);
				byte[] array;
				if (this.outer._digests.Contains(this.digestOID))
				{
					array = (byte[])this.outer._digests[this.digestOID];
				}
				else
				{
					IDigest digestInstance = CmsSignedDataGenerator.Helper.GetDigestInstance(digestAlgName);
					if (content != null)
					{
						content.Write(new DigOutputStream(digestInstance));
					}
					array = DigestUtilities.DoFinal(digestInstance);
					this.outer._digests.Add(this.digestOID, array.Clone());
				}
				IStreamCalculator streamCalculator = this.sigCalc.CreateCalculator();
				Stream stream = new BufferedStream(streamCalculator.Stream);
				Asn1Set asn1Set = null;
				if (this.sAttr != null)
				{
					IDictionary baseParameters = this.outer.GetBaseParameters(contentType, digestAlgorithmID, array);
					Org.BouncyCastle.Asn1.Cms.AttributeTable attributeTable = this.sAttr.GetAttributes(baseParameters);
					if (contentType == null && attributeTable != null && attributeTable[CmsAttributes.ContentType] != null)
					{
						IDictionary dictionary = attributeTable.ToDictionary();
						dictionary.Remove(CmsAttributes.ContentType);
						attributeTable = new Org.BouncyCastle.Asn1.Cms.AttributeTable(dictionary);
					}
					asn1Set = this.outer.GetAttributeSet(attributeTable);
					new DerOutputStream(stream).WriteObject(asn1Set);
				}
				else if (content != null)
				{
					content.Write(stream);
				}
				Platform.Dispose(stream);
				byte[] array2 = ((IBlockResult)streamCalculator.GetResult()).Collect();
				Asn1Set asn1Set2 = null;
				if (this.unsAttr != null)
				{
					IDictionary baseParameters2 = this.outer.GetBaseParameters(contentType, digestAlgorithmID, array);
					baseParameters2[CmsAttributeTableParameter.Signature] = array2.Clone();
					Org.BouncyCastle.Asn1.Cms.AttributeTable attributes = this.unsAttr.GetAttributes(baseParameters2);
					asn1Set2 = this.outer.GetAttributeSet(attributes);
				}
				Asn1Encodable defaultX509Parameters = SignerUtilities.GetDefaultX509Parameters(text);
				AlgorithmIdentifier encAlgorithmIdentifier = CmsSignedDataGenerator.Helper.GetEncAlgorithmIdentifier(new DerObjectIdentifier(this.encOID), defaultX509Parameters);
				return new SignerInfo(this.signerIdentifier, digestAlgorithmID, asn1Set, encAlgorithmIdentifier, new DerOctetString(array2), asn1Set2);
			}

			// Token: 0x04000986 RID: 2438
			private readonly CmsSignedGenerator outer;

			// Token: 0x04000987 RID: 2439
			private readonly ISignatureFactory sigCalc;

			// Token: 0x04000988 RID: 2440
			private readonly SignerIdentifier signerIdentifier;

			// Token: 0x04000989 RID: 2441
			private readonly string digestOID;

			// Token: 0x0400098A RID: 2442
			private readonly string encOID;

			// Token: 0x0400098B RID: 2443
			private readonly CmsAttributeTableGenerator sAttr;

			// Token: 0x0400098C RID: 2444
			private readonly CmsAttributeTableGenerator unsAttr;

			// Token: 0x0400098D RID: 2445
			private readonly Org.BouncyCastle.Asn1.Cms.AttributeTable baseSignedTable;
		}
	}
}
