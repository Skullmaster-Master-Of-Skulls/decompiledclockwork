using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000672 RID: 1650
	public class X509V2AttributeCertificate : X509ExtensionBase, IX509AttributeCertificate, IX509Extension
	{
		// Token: 0x0600344C RID: 13388 RVA: 0x0011CFB4 File Offset: 0x0011BFB4
		private static AttributeCertificate GetObject(Stream input)
		{
			AttributeCertificate instance;
			try
			{
				instance = AttributeCertificate.GetInstance(Asn1Object.FromStream(input));
			}
			catch (IOException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new IOException("exception decoding certificate structure", ex2);
			}
			return instance;
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x0011D014 File Offset: 0x0011C014
		public X509V2AttributeCertificate(Stream encIn)
			: this(X509V2AttributeCertificate.GetObject(encIn))
		{
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x0011D030 File Offset: 0x0011C030
		public X509V2AttributeCertificate(byte[] encoded)
			: this(new MemoryStream(encoded, false))
		{
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x0011D04C File Offset: 0x0011C04C
		internal X509V2AttributeCertificate(AttributeCertificate cert)
		{
			this.cert = cert;
			try
			{
				this.notAfter = cert.ACInfo.AttrCertValidityPeriod.NotAfterTime.ToDateTime();
				this.notBefore = cert.ACInfo.AttrCertValidityPeriod.NotBeforeTime.ToDateTime();
			}
			catch (Exception ex)
			{
				throw new IOException("invalid data structure in certificate!", ex);
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06003450 RID: 13392 RVA: 0x0011D0C8 File Offset: 0x0011C0C8
		public virtual int Version
		{
			get
			{
				return this.cert.ACInfo.Version.Value.IntValue + 1;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x0011D0F4 File Offset: 0x0011C0F4
		public virtual BigInteger SerialNumber
		{
			get
			{
				return this.cert.ACInfo.SerialNumber.Value;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06003452 RID: 13394 RVA: 0x0011D118 File Offset: 0x0011C118
		public virtual AttributeCertificateHolder Holder
		{
			get
			{
				return new AttributeCertificateHolder((Asn1Sequence)this.cert.ACInfo.Holder.ToAsn1Object());
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x0011D144 File Offset: 0x0011C144
		public virtual AttributeCertificateIssuer Issuer
		{
			get
			{
				return new AttributeCertificateIssuer(this.cert.ACInfo.Issuer);
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06003454 RID: 13396 RVA: 0x0011D168 File Offset: 0x0011C168
		public virtual DateTime NotBefore
		{
			get
			{
				return this.notBefore;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x0011D17C File Offset: 0x0011C17C
		public virtual DateTime NotAfter
		{
			get
			{
				return this.notAfter;
			}
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x0011D190 File Offset: 0x0011C190
		public virtual bool[] GetIssuerUniqueID()
		{
			DerBitString issuerUniqueID = this.cert.ACInfo.IssuerUniqueID;
			if (issuerUniqueID != null)
			{
				byte[] bytes = issuerUniqueID.GetBytes();
				bool[] array = new bool[bytes.Length * 8 - issuerUniqueID.PadBits];
				for (int num = 0; num != array.Length; num++)
				{
					array[num] = ((int)bytes[num / 8] & (128 >> num % 8)) != 0;
				}
				return array;
			}
			return null;
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x0011D1F8 File Offset: 0x0011C1F8
		public virtual bool IsValidNow
		{
			get
			{
				return this.IsValid(DateTime.UtcNow);
			}
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x0011D210 File Offset: 0x0011C210
		public virtual bool IsValid(DateTime date)
		{
			return date.CompareTo(this.NotBefore) >= 0 && date.CompareTo(this.NotAfter) <= 0;
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x0011D24C File Offset: 0x0011C24C
		public virtual void CheckValidity()
		{
			this.CheckValidity(DateTime.UtcNow);
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x0011D264 File Offset: 0x0011C264
		public virtual void CheckValidity(DateTime date)
		{
			if (date.CompareTo(this.NotAfter) > 0)
			{
				throw new CertificateExpiredException("certificate expired on " + this.NotAfter);
			}
			if (date.CompareTo(this.NotBefore) < 0)
			{
				throw new CertificateNotYetValidException("certificate not valid until " + this.NotBefore);
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x0600345B RID: 13403 RVA: 0x0011D2D4 File Offset: 0x0011C2D4
		public virtual AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.cert.SignatureAlgorithm;
			}
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x0011D2EC File Offset: 0x0011C2EC
		public virtual byte[] GetSignature()
		{
			return this.cert.GetSignatureOctets();
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x0011D304 File Offset: 0x0011C304
		public virtual void Verify(AsymmetricKeyParameter key)
		{
			this.CheckSignature(new Asn1VerifierFactory(this.cert.SignatureAlgorithm, key));
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x0011D328 File Offset: 0x0011C328
		public virtual void Verify(IVerifierFactoryProvider verifierProvider)
		{
			this.CheckSignature(verifierProvider.CreateVerifierFactory(this.cert.SignatureAlgorithm));
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x0011D34C File Offset: 0x0011C34C
		protected virtual void CheckSignature(IVerifierFactory verifier)
		{
			if (!this.cert.SignatureAlgorithm.Equals(this.cert.ACInfo.Signature))
			{
				throw new CertificateException("Signature algorithm in certificate info not same as outer certificate");
			}
			IStreamCalculator streamCalculator = verifier.CreateCalculator();
			try
			{
				byte[] encoded = this.cert.ACInfo.GetEncoded();
				streamCalculator.Stream.Write(encoded, 0, encoded.Length);
				Platform.Dispose(streamCalculator.Stream);
			}
			catch (IOException ex)
			{
				throw new SignatureException("Exception encoding certificate info object", ex);
			}
			if (!((IVerifier)streamCalculator.GetResult()).IsVerified(this.GetSignature()))
			{
				throw new InvalidKeyException("Public key presented not for certificate signature");
			}
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x0011D408 File Offset: 0x0011C408
		public virtual byte[] GetEncoded()
		{
			return this.cert.GetEncoded();
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x0011D420 File Offset: 0x0011C420
		protected override X509Extensions GetX509Extensions()
		{
			return this.cert.ACInfo.Extensions;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x0011D440 File Offset: 0x0011C440
		public virtual X509Attribute[] GetAttributes()
		{
			Asn1Sequence attributes = this.cert.ACInfo.Attributes;
			X509Attribute[] array = new X509Attribute[attributes.Count];
			for (int num = 0; num != attributes.Count; num++)
			{
				array[num] = new X509Attribute(attributes[num]);
			}
			return array;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x0011D48C File Offset: 0x0011C48C
		public virtual X509Attribute[] GetAttributes(string oid)
		{
			Asn1Sequence attributes = this.cert.ACInfo.Attributes;
			IList list = Platform.CreateArrayList();
			for (int num = 0; num != attributes.Count; num++)
			{
				X509Attribute x509Attribute = new X509Attribute(attributes[num]);
				if (x509Attribute.Oid.Equals(oid))
				{
					list.Add(x509Attribute);
				}
			}
			if (list.Count < 1)
			{
				return null;
			}
			X509Attribute[] array = new X509Attribute[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = (X509Attribute)list[i];
			}
			return array;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x0011D528 File Offset: 0x0011C528
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			X509V2AttributeCertificate x509V2AttributeCertificate = obj as X509V2AttributeCertificate;
			return x509V2AttributeCertificate != null && this.cert.Equals(x509V2AttributeCertificate.cert);
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x0011D558 File Offset: 0x0011C558
		public override int GetHashCode()
		{
			return this.cert.GetHashCode();
		}

		// Token: 0x04001A1C RID: 6684
		private readonly AttributeCertificate cert;

		// Token: 0x04001A1D RID: 6685
		private readonly DateTime notBefore;

		// Token: 0x04001A1E RID: 6686
		private readonly DateTime notAfter;
	}
}
