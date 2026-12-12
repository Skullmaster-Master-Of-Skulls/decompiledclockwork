using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200029D RID: 669
	public class SignerInformation
	{
		// Token: 0x06001051 RID: 4177 RVA: 0x00041AA8 File Offset: 0x00040AA8
		internal SignerInformation(Org.BouncyCastle.Asn1.Cms.SignerInfo info, DerObjectIdentifier contentType, CmsProcessable content, IDigestCalculator digestCalculator)
		{
			this.info = info;
			this.sid = new SignerID();
			this.contentType = contentType;
			this.isCounterSignature = contentType == null;
			try
			{
				SignerIdentifier signerID = info.SignerID;
				if (signerID.IsTagged)
				{
					Asn1OctetString instance = Asn1OctetString.GetInstance(signerID.ID);
					this.sid.SubjectKeyIdentifier = instance.GetEncoded();
				}
				else
				{
					Org.BouncyCastle.Asn1.Cms.IssuerAndSerialNumber instance2 = Org.BouncyCastle.Asn1.Cms.IssuerAndSerialNumber.GetInstance(signerID.ID);
					this.sid.Issuer = instance2.Name;
					this.sid.SerialNumber = instance2.SerialNumber.Value;
				}
			}
			catch (IOException)
			{
				throw new ArgumentException("invalid sid in SignerInfo");
			}
			this.digestAlgorithm = info.DigestAlgorithm;
			this.signedAttributeSet = info.AuthenticatedAttributes;
			this.unsignedAttributeSet = info.UnauthenticatedAttributes;
			this.encryptionAlgorithm = info.DigestEncryptionAlgorithm;
			this.signature = info.EncryptedDigest.GetOctets();
			this.content = content;
			this.digestCalculator = digestCalculator;
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x00041BBC File Offset: 0x00040BBC
		public bool IsCounterSignature
		{
			get
			{
				return this.isCounterSignature;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00041BD0 File Offset: 0x00040BD0
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00041BE4 File Offset: 0x00040BE4
		public SignerID SignerID
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x00041BF8 File Offset: 0x00040BF8
		public int Version
		{
			get
			{
				return this.info.Version.Value.IntValue;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x00041C1C File Offset: 0x00040C1C
		public AlgorithmIdentifier DigestAlgorithmID
		{
			get
			{
				return this.digestAlgorithm;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00041C30 File Offset: 0x00040C30
		public string DigestAlgOid
		{
			get
			{
				return this.digestAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x00041C50 File Offset: 0x00040C50
		public Asn1Object DigestAlgParams
		{
			get
			{
				Asn1Encodable parameters = this.digestAlgorithm.Parameters;
				if (parameters != null)
				{
					return parameters.ToAsn1Object();
				}
				return null;
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00041C74 File Offset: 0x00040C74
		public byte[] GetContentDigest()
		{
			if (this.resultDigest == null)
			{
				throw new InvalidOperationException("method can only be called after verify.");
			}
			return (byte[])this.resultDigest.Clone();
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00041CA4 File Offset: 0x00040CA4
		public AlgorithmIdentifier EncryptionAlgorithmID
		{
			get
			{
				return this.encryptionAlgorithm;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00041CB8 File Offset: 0x00040CB8
		public string EncryptionAlgOid
		{
			get
			{
				return this.encryptionAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00041CD8 File Offset: 0x00040CD8
		public Asn1Object EncryptionAlgParams
		{
			get
			{
				Asn1Encodable parameters = this.encryptionAlgorithm.Parameters;
				if (parameters != null)
				{
					return parameters.ToAsn1Object();
				}
				return null;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00041CFC File Offset: 0x00040CFC
		public Org.BouncyCastle.Asn1.Cms.AttributeTable SignedAttributes
		{
			get
			{
				if (this.signedAttributeSet != null && this.signedAttributeTable == null)
				{
					this.signedAttributeTable = new Org.BouncyCastle.Asn1.Cms.AttributeTable(this.signedAttributeSet);
				}
				return this.signedAttributeTable;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00041D30 File Offset: 0x00040D30
		public Org.BouncyCastle.Asn1.Cms.AttributeTable UnsignedAttributes
		{
			get
			{
				if (this.unsignedAttributeSet != null && this.unsignedAttributeTable == null)
				{
					this.unsignedAttributeTable = new Org.BouncyCastle.Asn1.Cms.AttributeTable(this.unsignedAttributeSet);
				}
				return this.unsignedAttributeTable;
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00041D64 File Offset: 0x00040D64
		public byte[] GetSignature()
		{
			return (byte[])this.signature.Clone();
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00041D84 File Offset: 0x00040D84
		public SignerInformationStore GetCounterSignatures()
		{
			Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributes = this.UnsignedAttributes;
			if (unsignedAttributes == null)
			{
				return new SignerInformationStore(Platform.CreateArrayList(0));
			}
			IList list = Platform.CreateArrayList();
			Asn1EncodableVector all = unsignedAttributes.GetAll(CmsAttributes.CounterSignature);
			foreach (object obj in all)
			{
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = (Org.BouncyCastle.Asn1.Cms.Attribute)obj;
				Asn1Set attrValues = attribute.AttrValues;
				int count = attrValues.Count;
				foreach (object obj2 in attrValues)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj2;
					Org.BouncyCastle.Asn1.Cms.SignerInfo instance = Org.BouncyCastle.Asn1.Cms.SignerInfo.GetInstance(asn1Encodable.ToAsn1Object());
					string digestAlgName = CmsSignedHelper.Instance.GetDigestAlgName(instance.DigestAlgorithm.Algorithm.Id);
					list.Add(new SignerInformation(instance, null, null, new CounterSignatureDigestCalculator(digestAlgName, this.GetSignature())));
				}
			}
			return new SignerInformationStore(list);
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00041EC4 File Offset: 0x00040EC4
		public byte[] GetEncodedSignedAttributes()
		{
			if (this.signedAttributeSet != null)
			{
				return this.signedAttributeSet.GetEncoded("DER");
			}
			return null;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00041EEC File Offset: 0x00040EEC
		private bool DoVerify(AsymmetricKeyParameter key)
		{
			string digestAlgName = SignerInformation.Helper.GetDigestAlgName(this.DigestAlgOid);
			IDigest digestInstance = SignerInformation.Helper.GetDigestInstance(digestAlgName);
			DerObjectIdentifier algorithm = this.encryptionAlgorithm.Algorithm;
			Asn1Encodable parameters = this.encryptionAlgorithm.Parameters;
			ISigner signer;
			if (algorithm.Equals(PkcsObjectIdentifiers.IdRsassaPss))
			{
				if (parameters == null)
				{
					throw new CmsException("RSASSA-PSS signature must specify algorithm parameters");
				}
				try
				{
					RsassaPssParameters instance = RsassaPssParameters.GetInstance(parameters.ToAsn1Object());
					if (!instance.HashAlgorithm.Algorithm.Equals(this.digestAlgorithm.Algorithm))
					{
						throw new CmsException("RSASSA-PSS signature parameters specified incorrect hash algorithm");
					}
					if (!instance.MaskGenAlgorithm.Algorithm.Equals(PkcsObjectIdentifiers.IdMgf1))
					{
						throw new CmsException("RSASSA-PSS signature parameters specified unknown MGF");
					}
					IDigest digest = DigestUtilities.GetDigest(instance.HashAlgorithm.Algorithm);
					int intValue = instance.SaltLength.Value.IntValue;
					byte b = (byte)instance.TrailerField.Value.IntValue;
					if (b != 1)
					{
						throw new CmsException("RSASSA-PSS signature parameters must have trailerField of 1");
					}
					signer = new PssSigner(new RsaBlindedEngine(), digest, intValue);
					goto IL_0142;
				}
				catch (Exception ex)
				{
					throw new CmsException("failed to set RSASSA-PSS signature parameters", ex);
				}
			}
			string text = digestAlgName + "with" + SignerInformation.Helper.GetEncryptionAlgName(this.EncryptionAlgOid);
			signer = SignerInformation.Helper.GetSignatureInstance(text);
			try
			{
				IL_0142:
				if (this.digestCalculator != null)
				{
					this.resultDigest = this.digestCalculator.GetDigest();
				}
				else
				{
					if (this.content != null)
					{
						this.content.Write(new DigOutputStream(digestInstance));
					}
					else if (this.signedAttributeSet == null)
					{
						throw new CmsException("data not encapsulated in signature - use detached constructor.");
					}
					this.resultDigest = DigestUtilities.DoFinal(digestInstance);
				}
			}
			catch (IOException ex2)
			{
				throw new CmsException("can't process mime object to create signature.", ex2);
			}
			Asn1Object singleValuedSignedAttribute = this.GetSingleValuedSignedAttribute(CmsAttributes.ContentType, "content-type");
			if (singleValuedSignedAttribute == null)
			{
				if (!this.isCounterSignature && this.signedAttributeSet != null)
				{
					throw new CmsException("The content-type attribute type MUST be present whenever signed attributes are present in signed-data");
				}
			}
			else
			{
				if (this.isCounterSignature)
				{
					throw new CmsException("[For counter signatures,] the signedAttributes field MUST NOT contain a content-type attribute");
				}
				if (!(singleValuedSignedAttribute is DerObjectIdentifier))
				{
					throw new CmsException("content-type attribute value not of ASN.1 type 'OBJECT IDENTIFIER'");
				}
				DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)singleValuedSignedAttribute;
				if (!derObjectIdentifier.Equals(this.contentType))
				{
					throw new CmsException("content-type attribute value does not match eContentType");
				}
			}
			Asn1Object singleValuedSignedAttribute2 = this.GetSingleValuedSignedAttribute(CmsAttributes.MessageDigest, "message-digest");
			if (singleValuedSignedAttribute2 == null)
			{
				if (this.signedAttributeSet != null)
				{
					throw new CmsException("the message-digest signed attribute type MUST be present when there are any signed attributes present");
				}
			}
			else
			{
				if (!(singleValuedSignedAttribute2 is Asn1OctetString))
				{
					throw new CmsException("message-digest attribute value not of ASN.1 type 'OCTET STRING'");
				}
				Asn1OctetString asn1OctetString = (Asn1OctetString)singleValuedSignedAttribute2;
				if (!Arrays.AreEqual(this.resultDigest, asn1OctetString.GetOctets()))
				{
					throw new CmsException("message-digest attribute value does not match calculated value");
				}
			}
			Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttributes = this.SignedAttributes;
			if (signedAttributes != null && signedAttributes.GetAll(CmsAttributes.CounterSignature).Count > 0)
			{
				throw new CmsException("A countersignature attribute MUST NOT be a signed attribute");
			}
			Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributes = this.UnsignedAttributes;
			if (unsignedAttributes != null)
			{
				foreach (object obj in unsignedAttributes.GetAll(CmsAttributes.CounterSignature))
				{
					Org.BouncyCastle.Asn1.Cms.Attribute attribute = (Org.BouncyCastle.Asn1.Cms.Attribute)obj;
					if (attribute.AttrValues.Count < 1)
					{
						throw new CmsException("A countersignature attribute MUST contain at least one AttributeValue");
					}
				}
			}
			bool flag;
			try
			{
				signer.Init(false, key);
				if (this.signedAttributeSet == null)
				{
					if (this.digestCalculator != null)
					{
						return this.VerifyDigest(this.resultDigest, key, this.GetSignature());
					}
					if (this.content != null)
					{
						this.content.Write(new SigOutputStream(signer));
					}
				}
				else
				{
					byte[] encodedSignedAttributes = this.GetEncodedSignedAttributes();
					signer.BlockUpdate(encodedSignedAttributes, 0, encodedSignedAttributes.Length);
				}
				flag = signer.VerifySignature(this.GetSignature());
			}
			catch (InvalidKeyException ex3)
			{
				throw new CmsException("key not appropriate to signature in message.", ex3);
			}
			catch (IOException ex4)
			{
				throw new CmsException("can't process mime object to create signature.", ex4);
			}
			catch (SignatureException ex5)
			{
				throw new CmsException("invalid signature format in message: " + ex5.Message, ex5);
			}
			return flag;
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00042358 File Offset: 0x00041358
		private bool IsNull(Asn1Encodable o)
		{
			return o is Asn1Null || o == null;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00042374 File Offset: 0x00041374
		private DigestInfo DerDecode(byte[] encoding)
		{
			if (encoding[0] != 48)
			{
				throw new IOException("not a digest info object");
			}
			DigestInfo instance = DigestInfo.GetInstance(Asn1Object.FromByteArray(encoding));
			if (instance.GetEncoded().Length != encoding.Length)
			{
				throw new CmsException("malformed RSA signature");
			}
			return instance;
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x000423B8 File Offset: 0x000413B8
		private bool VerifyDigest(byte[] digest, AsymmetricKeyParameter key, byte[] signature)
		{
			string encryptionAlgName = SignerInformation.Helper.GetEncryptionAlgName(this.EncryptionAlgOid);
			bool flag;
			try
			{
				if (encryptionAlgName.Equals("RSA"))
				{
					IBufferedCipher bufferedCipher = CmsEnvelopedHelper.Instance.CreateAsymmetricCipher("RSA/ECB/PKCS1Padding");
					bufferedCipher.Init(false, key);
					byte[] array = bufferedCipher.DoFinal(signature);
					DigestInfo digestInfo = this.DerDecode(array);
					if (!digestInfo.AlgorithmID.Algorithm.Equals(this.digestAlgorithm.Algorithm))
					{
						flag = false;
					}
					else if (!this.IsNull(digestInfo.AlgorithmID.Parameters))
					{
						flag = false;
					}
					else
					{
						byte[] digest2 = digestInfo.GetDigest();
						flag = Arrays.ConstantTimeAreEqual(digest, digest2);
					}
				}
				else
				{
					if (!encryptionAlgName.Equals("DSA"))
					{
						throw new CmsException("algorithm: " + encryptionAlgName + " not supported in base signatures.");
					}
					ISigner signer = SignerUtilities.GetSigner("NONEwithDSA");
					signer.Init(false, key);
					signer.BlockUpdate(digest, 0, digest.Length);
					flag = signer.VerifySignature(signature);
				}
			}
			catch (SecurityUtilityException ex)
			{
				throw ex;
			}
			catch (GeneralSecurityException ex2)
			{
				throw new CmsException("Exception processing signature: " + ex2, ex2);
			}
			catch (IOException ex3)
			{
				throw new CmsException("Exception decoding signature: " + ex3, ex3);
			}
			return flag;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00042534 File Offset: 0x00041534
		public bool Verify(AsymmetricKeyParameter pubKey)
		{
			if (pubKey.IsPrivate)
			{
				throw new ArgumentException("Expected public key", "pubKey");
			}
			this.GetSigningTime();
			return this.DoVerify(pubKey);
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00042568 File Offset: 0x00041568
		public bool Verify(X509Certificate cert)
		{
			Org.BouncyCastle.Asn1.Cms.Time signingTime = this.GetSigningTime();
			if (signingTime != null)
			{
				cert.CheckValidity(signingTime.Date);
			}
			return this.DoVerify(cert.GetPublicKey());
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00042598 File Offset: 0x00041598
		public Org.BouncyCastle.Asn1.Cms.SignerInfo ToSignerInfo()
		{
			return this.info;
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x000425AC File Offset: 0x000415AC
		private Asn1Object GetSingleValuedSignedAttribute(DerObjectIdentifier attrOID, string printableName)
		{
			Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributes = this.UnsignedAttributes;
			if (unsignedAttributes != null && unsignedAttributes.GetAll(attrOID).Count > 0)
			{
				throw new CmsException("The " + printableName + " attribute MUST NOT be an unsigned attribute");
			}
			Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttributes = this.SignedAttributes;
			if (signedAttributes == null)
			{
				return null;
			}
			Asn1EncodableVector all = signedAttributes.GetAll(attrOID);
			switch (all.Count)
			{
			case 0:
				return null;
			case 1:
			{
				Org.BouncyCastle.Asn1.Cms.Attribute attribute = (Org.BouncyCastle.Asn1.Cms.Attribute)all[0];
				Asn1Set attrValues = attribute.AttrValues;
				if (attrValues.Count != 1)
				{
					throw new CmsException("A " + printableName + " attribute MUST have a single attribute value");
				}
				return attrValues[0].ToAsn1Object();
			}
			default:
				throw new CmsException("The SignedAttributes in a signerInfo MUST NOT include multiple instances of the " + printableName + " attribute");
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00042670 File Offset: 0x00041670
		private Org.BouncyCastle.Asn1.Cms.Time GetSigningTime()
		{
			Asn1Object singleValuedSignedAttribute = this.GetSingleValuedSignedAttribute(CmsAttributes.SigningTime, "signing-time");
			if (singleValuedSignedAttribute == null)
			{
				return null;
			}
			Org.BouncyCastle.Asn1.Cms.Time instance;
			try
			{
				instance = Org.BouncyCastle.Asn1.Cms.Time.GetInstance(singleValuedSignedAttribute);
			}
			catch (ArgumentException)
			{
				throw new CmsException("signing-time attribute value not a valid 'Time' structure");
			}
			return instance;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000426C8 File Offset: 0x000416C8
		public static SignerInformation ReplaceUnsignedAttributes(SignerInformation signerInformation, Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributes)
		{
			Org.BouncyCastle.Asn1.Cms.SignerInfo signerInfo = signerInformation.info;
			Asn1Set asn1Set = null;
			if (unsignedAttributes != null)
			{
				asn1Set = new DerSet(unsignedAttributes.ToAsn1EncodableVector());
			}
			return new SignerInformation(new Org.BouncyCastle.Asn1.Cms.SignerInfo(signerInfo.SignerID, signerInfo.DigestAlgorithm, signerInfo.AuthenticatedAttributes, signerInfo.DigestEncryptionAlgorithm, signerInfo.EncryptedDigest, asn1Set), signerInformation.contentType, signerInformation.content, null);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00042724 File Offset: 0x00041724
		public static SignerInformation AddCounterSigners(SignerInformation signerInformation, SignerInformationStore counterSigners)
		{
			Org.BouncyCastle.Asn1.Cms.SignerInfo signerInfo = signerInformation.info;
			Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributes = signerInformation.UnsignedAttributes;
			Asn1EncodableVector asn1EncodableVector;
			if (unsignedAttributes != null)
			{
				asn1EncodableVector = unsignedAttributes.ToAsn1EncodableVector();
			}
			else
			{
				asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			}
			Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in counterSigners.GetSigners())
			{
				SignerInformation signerInformation2 = (SignerInformation)obj;
				asn1EncodableVector2.Add(new Asn1Encodable[] { signerInformation2.ToSignerInfo() });
			}
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new Org.BouncyCastle.Asn1.Cms.Attribute(CmsAttributes.CounterSignature, new DerSet(asn1EncodableVector2))
			});
			return new SignerInformation(new Org.BouncyCastle.Asn1.Cms.SignerInfo(signerInfo.SignerID, signerInfo.DigestAlgorithm, signerInfo.AuthenticatedAttributes, signerInfo.DigestEncryptionAlgorithm, signerInfo.EncryptedDigest, new DerSet(asn1EncodableVector)), signerInformation.contentType, signerInformation.content, null);
		}

		// Token: 0x04000A01 RID: 2561
		private static readonly CmsSignedHelper Helper = CmsSignedHelper.Instance;

		// Token: 0x04000A02 RID: 2562
		private SignerID sid;

		// Token: 0x04000A03 RID: 2563
		private Org.BouncyCastle.Asn1.Cms.SignerInfo info;

		// Token: 0x04000A04 RID: 2564
		private AlgorithmIdentifier digestAlgorithm;

		// Token: 0x04000A05 RID: 2565
		private AlgorithmIdentifier encryptionAlgorithm;

		// Token: 0x04000A06 RID: 2566
		private readonly Asn1Set signedAttributeSet;

		// Token: 0x04000A07 RID: 2567
		private readonly Asn1Set unsignedAttributeSet;

		// Token: 0x04000A08 RID: 2568
		private CmsProcessable content;

		// Token: 0x04000A09 RID: 2569
		private byte[] signature;

		// Token: 0x04000A0A RID: 2570
		private DerObjectIdentifier contentType;

		// Token: 0x04000A0B RID: 2571
		private IDigestCalculator digestCalculator;

		// Token: 0x04000A0C RID: 2572
		private byte[] resultDigest;

		// Token: 0x04000A0D RID: 2573
		private Org.BouncyCastle.Asn1.Cms.AttributeTable signedAttributeTable;

		// Token: 0x04000A0E RID: 2574
		private Org.BouncyCastle.Asn1.Cms.AttributeTable unsignedAttributeTable;

		// Token: 0x04000A0F RID: 2575
		private readonly bool isCounterSignature;
	}
}
