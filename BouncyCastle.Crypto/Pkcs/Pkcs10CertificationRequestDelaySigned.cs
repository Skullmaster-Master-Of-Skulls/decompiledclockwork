using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005CA RID: 1482
	public class Pkcs10CertificationRequestDelaySigned : Pkcs10CertificationRequest
	{
		// Token: 0x06002E88 RID: 11912 RVA: 0x000F5A44 File Offset: 0x000F4A44
		protected Pkcs10CertificationRequestDelaySigned()
		{
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x000F5A58 File Offset: 0x000F4A58
		public Pkcs10CertificationRequestDelaySigned(byte[] encoded)
			: base(encoded)
		{
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x000F5A6C File Offset: 0x000F4A6C
		public Pkcs10CertificationRequestDelaySigned(Asn1Sequence seq)
			: base(seq)
		{
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000F5A80 File Offset: 0x000F4A80
		public Pkcs10CertificationRequestDelaySigned(Stream input)
			: base(input)
		{
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x000F5A94 File Offset: 0x000F4A94
		public Pkcs10CertificationRequestDelaySigned(string signatureAlgorithm, X509Name subject, AsymmetricKeyParameter publicKey, Asn1Set attributes, AsymmetricKeyParameter signingKey)
			: base(signatureAlgorithm, subject, publicKey, attributes, signingKey)
		{
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000F5AB0 File Offset: 0x000F4AB0
		public Pkcs10CertificationRequestDelaySigned(string signatureAlgorithm, X509Name subject, AsymmetricKeyParameter publicKey, Asn1Set attributes)
		{
			if (signatureAlgorithm == null)
			{
				throw new ArgumentNullException("signatureAlgorithm");
			}
			if (subject == null)
			{
				throw new ArgumentNullException("subject");
			}
			if (publicKey == null)
			{
				throw new ArgumentNullException("publicKey");
			}
			if (publicKey.IsPrivate)
			{
				throw new ArgumentException("expected public key", "publicKey");
			}
			string text = Platform.ToUpperInvariant(signatureAlgorithm);
			DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)Pkcs10CertificationRequest.algorithms[text];
			if (derObjectIdentifier == null)
			{
				try
				{
					derObjectIdentifier = new DerObjectIdentifier(text);
				}
				catch (Exception ex)
				{
					throw new ArgumentException("Unknown signature type requested", ex);
				}
			}
			if (Pkcs10CertificationRequest.noParams.Contains(derObjectIdentifier))
			{
				this.sigAlgId = new AlgorithmIdentifier(derObjectIdentifier);
			}
			else if (Pkcs10CertificationRequest.exParams.Contains(text))
			{
				this.sigAlgId = new AlgorithmIdentifier(derObjectIdentifier, (Asn1Encodable)Pkcs10CertificationRequest.exParams[text]);
			}
			else
			{
				this.sigAlgId = new AlgorithmIdentifier(derObjectIdentifier, DerNull.Instance);
			}
			SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey);
			this.reqInfo = new CertificationRequestInfo(subject, subjectPublicKeyInfo, attributes);
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000F5BC0 File Offset: 0x000F4BC0
		public byte[] GetDataToSign()
		{
			return this.reqInfo.GetDerEncoded();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000F5BD8 File Offset: 0x000F4BD8
		public void SignRequest(byte[] signedData)
		{
			this.sigBits = new DerBitString(signedData);
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000F5BF4 File Offset: 0x000F4BF4
		public void SignRequest(DerBitString signedData)
		{
			this.sigBits = signedData;
		}
	}
}
