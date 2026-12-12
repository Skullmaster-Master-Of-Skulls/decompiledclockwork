using System;
using System.Collections;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.OpenSsl
{
	/// Class for reading OpenSSL PEM encoded streams containing 
	/// X509 certificates, PKCS8 encoded keys and PKCS7 objects.
	/// <p>
	/// In the case of PKCS7 objects the reader will return a CMS ContentInfo object. Keys and
	/// Certificates will be returned using the appropriate java.security type.</p>
	// Token: 0x020001E2 RID: 482
	public class PemReader
	{
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0006C917 File Offset: 0x0006B917
		public TextReader Reader
		{
			get
			{
				return this.reader;
			}
		}

		/// Create a new PemReader
		///
		/// @param reader the Reader
		// Token: 0x060012F3 RID: 4851 RVA: 0x0006C91F File Offset: 0x0006B91F
		public PemReader(TextReader reader)
			: this(reader, null)
		{
		}

		/// Create a new PemReader with a password finder
		///
		/// @param reader the Reader
		/// @param pFinder the password finder
		// Token: 0x060012F4 RID: 4852 RVA: 0x0006C929 File Offset: 0x0006B929
		public PemReader(TextReader reader, IPasswordFinder pFinder)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.reader = reader;
			this.pFinder = pFinder;
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0006C950 File Offset: 0x0006B950
		public object ReadObject()
		{
			string text;
			while ((text = this.reader.ReadLine()) != null)
			{
				int num = text.IndexOf("-----BEGIN ");
				if (num != -1)
				{
					num += "-----BEGIN ".Length;
					int num2 = text.IndexOf('-', num);
					if (num2 == -1)
					{
						num2 = text.Length;
					}
					string text2 = text.Substring(num, num2 - num).Trim();
					string text3 = "-----END " + text2;
					if (text2.EndsWith(" PRIVATE KEY"))
					{
						string text4 = text2.Substring(0, text2.Length - " PRIVATE KEY".Length);
						return this.ReadKeyPair(text4, text3);
					}
					string text5;
					switch (text5 = text2)
					{
					case "PUBLIC KEY":
						return this.ReadPublicKey(text3);
					case "RSA PUBLIC KEY":
						return this.ReadRsaPublicKey(text3);
					case "CERTIFICATE REQUEST":
					case "NEW CERTIFICATE REQUEST":
						return this.ReadCertificateRequest(text3);
					case "CERTIFICATE":
					case "X509 CERTIFICATE":
						return this.ReadCertificate(text3);
					case "PKCS7":
						return this.ReadPkcs7(text3);
					case "X509 CRL":
						return this.ReadCrl(text3);
					case "ATTRIBUTE CERTIFICATE":
						return this.ReadAttributeCertificate(text3);
					}
					this.ReadBytes(text3);
				}
			}
			return null;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0006CB0C File Offset: 0x0006BB0C
		private byte[] ReadBytes(string endMarker)
		{
			return this.ReadBytesAndFields(endMarker, null);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0006CB18 File Offset: 0x0006BB18
		private byte[] ReadBytesAndFields(string endMarker, IDictionary fields)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			while ((text = this.reader.ReadLine()) != null && text.IndexOf(endMarker) == -1)
			{
				int num = text.IndexOf(':');
				if (num == -1)
				{
					stringBuilder.Append(text.Trim());
				}
				else if (fields != null)
				{
					string text2 = text.Substring(0, num).Trim();
					if (text2.StartsWith("X-"))
					{
						text2 = text2.Substring(2);
					}
					string text3 = text.Substring(num + 1).Trim();
					fields[text2] = text3;
				}
			}
			if (text == null)
			{
				throw new IOException(endMarker + " not found");
			}
			if (stringBuilder.Length % 4 != 0)
			{
				throw new IOException("base64 data appears to be truncated");
			}
			return Base64.Decode(stringBuilder.ToString());
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0006CBD8 File Offset: 0x0006BBD8
		private AsymmetricKeyParameter ReadRsaPublicKey(string endMarker)
		{
			RsaPublicKeyStructure instance = RsaPublicKeyStructure.GetInstance(Asn1Object.FromByteArray(this.ReadBytes(endMarker)));
			return new RsaKeyParameters(false, instance.Modulus, instance.PublicExponent);
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0006CC09 File Offset: 0x0006BC09
		private AsymmetricKeyParameter ReadPublicKey(string endMarker)
		{
			return PublicKeyFactory.CreateKey(this.ReadBytes(endMarker));
		}

		/// Reads in a X509Certificate.
		///
		/// @return the X509Certificate
		/// @throws IOException if an I/O error occured
		// Token: 0x060012FA RID: 4858 RVA: 0x0006CC18 File Offset: 0x0006BC18
		private X509Certificate ReadCertificate(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			X509Certificate x509Certificate;
			try
			{
				x509Certificate = new X509CertificateParser().ReadCertificate(array);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return x509Certificate;
		}

		/// Reads in a X509CRL.
		///
		/// @return the X509Certificate
		/// @throws IOException if an I/O error occured
		// Token: 0x060012FB RID: 4859 RVA: 0x0006CC64 File Offset: 0x0006BC64
		private X509Crl ReadCrl(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			X509Crl x509Crl;
			try
			{
				x509Crl = new X509CrlParser().ReadCrl(array);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return x509Crl;
		}

		/// Reads in a PKCS10 certification request.
		///
		/// @return the certificate request.
		/// @throws IOException if an I/O error occured
		// Token: 0x060012FC RID: 4860 RVA: 0x0006CCB0 File Offset: 0x0006BCB0
		private Pkcs10CertificationRequest ReadCertificateRequest(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			Pkcs10CertificationRequest pkcs10CertificationRequest;
			try
			{
				pkcs10CertificationRequest = new Pkcs10CertificationRequest(array);
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing cert: " + ex.ToString());
			}
			return pkcs10CertificationRequest;
		}

		/// Reads in a X509 Attribute Certificate.
		///
		/// @return the X509 Attribute Certificate
		/// @throws IOException if an I/O error occured
		// Token: 0x060012FD RID: 4861 RVA: 0x0006CCF8 File Offset: 0x0006BCF8
		private IX509AttributeCertificate ReadAttributeCertificate(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			return new X509V2AttributeCertificate(array);
		}

		/// Reads in a PKCS7 object. This returns a ContentInfo object suitable for use with the CMS
		/// API.
		///
		/// @return the X509Certificate
		/// @throws IOException if an I/O error occured
		// Token: 0x060012FE RID: 4862 RVA: 0x0006CD14 File Offset: 0x0006BD14
		private Org.BouncyCastle.Asn1.Cms.ContentInfo ReadPkcs7(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			Org.BouncyCastle.Asn1.Cms.ContentInfo instance;
			try
			{
				instance = Org.BouncyCastle.Asn1.Cms.ContentInfo.GetInstance(Asn1Object.FromByteArray(array));
			}
			catch (Exception ex)
			{
				throw new PemException("problem parsing PKCS7 object: " + ex.ToString());
			}
			return instance;
		}

		/// Read a Key Pair
		// Token: 0x060012FF RID: 4863 RVA: 0x0006CD60 File Offset: 0x0006BD60
		private AsymmetricCipherKeyPair ReadKeyPair(string type, string endMarker)
		{
			IDictionary dictionary = new Hashtable();
			byte[] array = this.ReadBytesAndFields(endMarker, dictionary);
			string text = (string)dictionary["Proc-Type"];
			if (text == "4,ENCRYPTED")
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
				string text2 = (string)dictionary["DEK-Info"];
				string[] array2 = text2.Split(new char[] { ',' });
				string text3 = array2[0].Trim();
				byte[] array3 = Hex.Decode(array2[1].Trim());
				array = PemUtilities.Crypt(false, array, password, text3, array3);
			}
			try
			{
				Asn1Sequence asn1Sequence = (Asn1Sequence)Asn1Object.FromByteArray(array);
				if (type != null)
				{
					AsymmetricKeyParameter asymmetricKeyParameter;
					AsymmetricKeyParameter asymmetricKeyParameter2;
					if (!(type == "RSA"))
					{
						if (!(type == "DSA"))
						{
							if (!(type == "EC"))
							{
								goto IL_0254;
							}
							ECPrivateKeyStructure ecprivateKeyStructure = new ECPrivateKeyStructure(asn1Sequence);
							AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(X9ObjectIdentifiers.IdECPublicKey, ecprivateKeyStructure.GetParameters());
							PrivateKeyInfo privateKeyInfo = new PrivateKeyInfo(algorithmIdentifier, ecprivateKeyStructure.ToAsn1Object());
							asymmetricKeyParameter = PrivateKeyFactory.CreateKey(privateKeyInfo);
							DerBitString publicKey = ecprivateKeyStructure.GetPublicKey();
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
						else
						{
							DerInteger derInteger = (DerInteger)asn1Sequence[1];
							DerInteger derInteger2 = (DerInteger)asn1Sequence[2];
							DerInteger derInteger3 = (DerInteger)asn1Sequence[3];
							DerInteger derInteger4 = (DerInteger)asn1Sequence[4];
							DerInteger derInteger5 = (DerInteger)asn1Sequence[5];
							DsaParameters dsaParameters = new DsaParameters(derInteger.Value, derInteger2.Value, derInteger3.Value);
							asymmetricKeyParameter = new DsaPrivateKeyParameters(derInteger5.Value, dsaParameters);
							asymmetricKeyParameter2 = new DsaPublicKeyParameters(derInteger4.Value, dsaParameters);
						}
					}
					else
					{
						RsaPrivateKeyStructure rsaPrivateKeyStructure = new RsaPrivateKeyStructure(asn1Sequence);
						asymmetricKeyParameter2 = new RsaKeyParameters(false, rsaPrivateKeyStructure.Modulus, rsaPrivateKeyStructure.PublicExponent);
						asymmetricKeyParameter = new RsaPrivateCrtKeyParameters(rsaPrivateKeyStructure.Modulus, rsaPrivateKeyStructure.PublicExponent, rsaPrivateKeyStructure.PrivateExponent, rsaPrivateKeyStructure.Prime1, rsaPrivateKeyStructure.Prime2, rsaPrivateKeyStructure.Exponent1, rsaPrivateKeyStructure.Exponent2, rsaPrivateKeyStructure.Coefficient);
					}
					return new AsymmetricCipherKeyPair(asymmetricKeyParameter2, asymmetricKeyParameter);
				}
				IL_0254:
				throw new ArgumentException("Unknown key type: " + type, "type");
			}
			catch (IOException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PemException("problem creating " + type + " private key: " + ex2.ToString());
			}
			AsymmetricCipherKeyPair asymmetricCipherKeyPair;
			return asymmetricCipherKeyPair;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0006D040 File Offset: 0x0006C040
		private X9ECParameters ReadECParameters(string endMarker)
		{
			byte[] array = this.ReadBytes(endMarker);
			DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)Asn1Object.FromByteArray(array);
			return PemReader.GetCurveParameters(derObjectIdentifier.Id);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0006D06C File Offset: 0x0006C06C
		private static X9ECParameters GetCurveParameters(string name)
		{
			X9ECParameters x9ECParameters = X962NamedCurves.GetByName(name);
			if (x9ECParameters == null)
			{
				x9ECParameters = SecNamedCurves.GetByName(name);
				if (x9ECParameters == null)
				{
					x9ECParameters = NistNamedCurves.GetByName(name);
					if (x9ECParameters == null)
					{
						x9ECParameters = TeleTrusTNamedCurves.GetByName(name);
						if (x9ECParameters == null)
						{
							throw new Exception("unknown curve name: " + name);
						}
					}
				}
			}
			return x9ECParameters;
		}

		// Token: 0x04000D52 RID: 3410
		private const string BeginString = "-----BEGIN ";

		// Token: 0x04000D53 RID: 3411
		private readonly TextReader reader;

		// Token: 0x04000D54 RID: 3412
		private readonly IPasswordFinder pFinder;
	}
}
