using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.Utilities.IO.Pem;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005BF RID: 1471
	public class PemReader : PemReader
	{
		// Token: 0x06002E44 RID: 11844 RVA: 0x000F3BB4 File Offset: 0x000F2BB4
		public PemReader(TextReader reader)
			: this(reader, null)
		{
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000F3BCC File Offset: 0x000F2BCC
		public PemReader(TextReader reader, IPasswordFinder pFinder)
			: base(reader)
		{
			this.pFinder = pFinder;
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000F3BE8 File Offset: 0x000F2BE8
		public object ReadObject()
		{
			if (<PrivateImplementationDetails>.$$method0x6002e46-1 == null)
			{
				<PrivateImplementationDetails>.$$method0x6002e46-1 = new Hashtable(22, 0.5f)
				{
					{ "PUBLIC KEY", 0 },
					{ "RSA PUBLIC KEY", 1 },
					{ "CERTIFICATE REQUEST", 2 },
					{ "NEW CERTIFICATE REQUEST", 3 },
					{ "CERTIFICATE", 4 },
					{ "X509 CERTIFICATE", 5 },
					{ "PKCS7", 6 },
					{ "CMS", 7 },
					{ "X509 CRL", 8 },
					{ "ATTRIBUTE CERTIFICATE", 9 }
				};
			}
			PemObject pemObject = base.ReadPemObject();
			if (pemObject == null)
			{
				return null;
			}
			if (Platform.EndsWith(pemObject.Type, "PRIVATE KEY"))
			{
				return this.ReadPrivateKey(pemObject);
			}
			object obj;
			if ((obj = pemObject.Type) != null && (obj = <PrivateImplementationDetails>.$$method0x6002e46-1[obj]) != null)
			{
				switch ((int)obj)
				{
				case 0:
					return this.ReadPublicKey(pemObject);
				case 1:
					return this.ReadRsaPublicKey(pemObject);
				case 2:
				case 3:
					return this.ReadCertificateRequest(pemObject);
				case 4:
				case 5:
					return this.ReadCertificate(pemObject);
				case 6:
				case 7:
					return this.ReadPkcs7(pemObject);
				case 8:
					return this.ReadCrl(pemObject);
				case 9:
					return this.ReadAttributeCertificate(pemObject);
				}
			}
			throw new IOException("unrecognised object: " + pemObject.Type);
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x000F3D84 File Offset: 0x000F2D84
		private AsymmetricKeyParameter ReadRsaPublicKey(PemObject pemObject)
		{
			RsaPublicKeyStructure instance = RsaPublicKeyStructure.GetInstance(Asn1Object.FromByteArray(pemObject.Content));
			return new RsaKeyParameters(false, instance.Modulus, instance.PublicExponent);
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000F3DB4 File Offset: 0x000F2DB4
		private AsymmetricKeyParameter ReadPublicKey(PemObject pemObject)
		{
			return PublicKeyFactory.CreateKey(pemObject.Content);
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000F3DCC File Offset: 0x000F2DCC
		private X509Certificate ReadCertificate(PemObject pemObject)
		{
			X509Certificate x509Certificate;
			try
			{
				x509Certificate = new X509CertificateParser().ReadCertificate(pemObject.Content);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return x509Certificate;
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x000F3E20 File Offset: 0x000F2E20
		private X509Crl ReadCrl(PemObject pemObject)
		{
			X509Crl x509Crl;
			try
			{
				x509Crl = new X509CrlParser().ReadCrl(pemObject.Content);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return x509Crl;
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000F3E74 File Offset: 0x000F2E74
		private Pkcs10CertificationRequest ReadCertificateRequest(PemObject pemObject)
		{
			Pkcs10CertificationRequest pkcs10CertificationRequest;
			try
			{
				pkcs10CertificationRequest = new Pkcs10CertificationRequest(pemObject.Content);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return pkcs10CertificationRequest;
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000F3EC4 File Offset: 0x000F2EC4
		private IX509AttributeCertificate ReadAttributeCertificate(PemObject pemObject)
		{
			return new X509V2AttributeCertificate(pemObject.Content);
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x000F3EDC File Offset: 0x000F2EDC
		private Org.BouncyCastle.Asn1.Cms.ContentInfo ReadPkcs7(PemObject pemObject)
		{
			Org.BouncyCastle.Asn1.Cms.ContentInfo instance;
			try
			{
				instance = Org.BouncyCastle.Asn1.Cms.ContentInfo.GetInstance(Asn1Object.FromByteArray(pemObject.Content));
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing PKCS7 object: " + ex.ToString());
			}
			return instance;
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000F3F30 File Offset: 0x000F2F30
		private object ReadPrivateKey(PemObject pemObject)
		{
			string text = pemObject.Type.Substring(0, pemObject.Type.Length - "PRIVATE KEY".Length).Trim();
			byte[] array = pemObject.Content;
			IDictionary dictionary = Platform.CreateHashtable();
			foreach (object obj in pemObject.Headers)
			{
				PemHeader pemHeader = (PemHeader)obj;
				dictionary[pemHeader.Name] = pemHeader.Value;
			}
			string text2 = (string)dictionary["Proc-Type"];
			if (text2 == "4,ENCRYPTED")
			{
				if (this.pFinder == null)
				{
					throw new PasswordException("No password finder specified, but a password is required");
				}
				char[] password = this.pFinder.GetPassword();
				if (password == null)
				{
					throw new PasswordException("Password is null, but a password is required");
				}
				string text3 = (string)dictionary["DEK-Info"];
				string[] array2 = text3.Split(new char[] { ',' });
				string text4 = array2[0].Trim();
				byte[] array3 = Hex.Decode(array2[1].Trim());
				array = PemUtilities.Crypt(false, array, password, text4, array3);
			}
			try
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(array);
				string text5;
				if ((text5 = text) != null)
				{
					text5 = string.IsInterned(text5);
					AsymmetricKeyParameter asymmetricKeyParameter;
					AsymmetricKeyParameter asymmetricKeyParameter2;
					if (text5 != "RSA")
					{
						if (text5 != "DSA")
						{
							if (text5 != "EC")
							{
								if (text5 != "ENCRYPTED")
								{
									if (text5 != "")
									{
										goto IL_0361;
									}
									return PrivateKeyFactory.CreateKey(PrivateKeyInfo.GetInstance(instance));
								}
								else
								{
									char[] password2 = this.pFinder.GetPassword();
									if (password2 == null)
									{
										throw new PasswordException("Password is null, but a password is required");
									}
									return PrivateKeyFactory.DecryptKey(password2, EncryptedPrivateKeyInfo.GetInstance(instance));
								}
							}
							else
							{
								ECPrivateKeyStructure instance2 = ECPrivateKeyStructure.GetInstance(instance);
								AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(X9ObjectIdentifiers.IdECPublicKey, instance2.GetParameters());
								PrivateKeyInfo privateKeyInfo = new PrivateKeyInfo(algorithmIdentifier, instance2.ToAsn1Object());
								asymmetricKeyParameter = PrivateKeyFactory.CreateKey(privateKeyInfo);
								DerBitString publicKey = instance2.GetPublicKey();
								if (publicKey != null)
								{
									SubjectPublicKeyInfo subjectPublicKeyInfo = new SubjectPublicKeyInfo(algorithmIdentifier, publicKey.GetBytes());
									asymmetricKeyParameter2 = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
								}
								else
								{
									asymmetricKeyParameter2 = ECKeyPairGenerator.GetCorrespondingPublicKey((ECPrivateKeyParameters)asymmetricKeyParameter);
								}
							}
						}
						else
						{
							if (instance.Count != 6)
							{
								throw new PemException("malformed sequence in DSA private key");
							}
							DerInteger derInteger = (DerInteger)instance[1];
							DerInteger derInteger2 = (DerInteger)instance[2];
							DerInteger derInteger3 = (DerInteger)instance[3];
							DerInteger derInteger4 = (DerInteger)instance[4];
							DerInteger derInteger5 = (DerInteger)instance[5];
							DsaParameters dsaParameters = new DsaParameters(derInteger.Value, derInteger2.Value, derInteger3.Value);
							asymmetricKeyParameter = new DsaPrivateKeyParameters(derInteger5.Value, dsaParameters);
							asymmetricKeyParameter2 = new DsaPublicKeyParameters(derInteger4.Value, dsaParameters);
						}
					}
					else
					{
						if (instance.Count != 9)
						{
							throw new PemException("malformed sequence in RSA private key");
						}
						RsaPrivateKeyStructure instance3 = RsaPrivateKeyStructure.GetInstance(instance);
						asymmetricKeyParameter2 = new RsaKeyParameters(false, instance3.Modulus, instance3.PublicExponent);
						asymmetricKeyParameter = new RsaPrivateCrtKeyParameters(instance3.Modulus, instance3.PublicExponent, instance3.PrivateExponent, instance3.Prime1, instance3.Prime2, instance3.Exponent1, instance3.Exponent2, instance3.Coefficient);
					}
					return new AsymmetricCipherKeyPair(asymmetricKeyParameter2, asymmetricKeyParameter);
				}
				IL_0361:
				throw new ArgumentException("Unknown key type: " + text, "type");
			}
			catch (IOException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PemException("problem creating " + text + " private key: " + ex2.ToString());
			}
			object obj2;
			return obj2;
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000F4334 File Offset: 0x000F3334
		private static X9ECParameters GetCurveParameters(string name)
		{
			X9ECParameters x9ECParameters = CustomNamedCurves.GetByName(name);
			if (x9ECParameters == null)
			{
				x9ECParameters = ECNamedCurveTable.GetByName(name);
			}
			if (x9ECParameters == null)
			{
				throw new Exception("unknown curve name: " + name);
			}
			return x9ECParameters;
		}

		// Token: 0x040016E2 RID: 5858
		private readonly IPasswordFinder pFinder;
	}
}
