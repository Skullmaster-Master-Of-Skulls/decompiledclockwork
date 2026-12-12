using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509.Extension;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000675 RID: 1653
	public class X509V3CertificateGenerator
	{
		// Token: 0x0600348A RID: 13450 RVA: 0x0011DCA8 File Offset: 0x0011CCA8
		public X509V3CertificateGenerator()
		{
			this.tbsGen = new V3TbsCertificateGenerator();
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x0011DCD4 File Offset: 0x0011CCD4
		public void Reset()
		{
			this.tbsGen = new V3TbsCertificateGenerator();
			this.extGenerator.Reset();
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x0011DCF8 File Offset: 0x0011CCF8
		public void SetSerialNumber(BigInteger serialNumber)
		{
			if (serialNumber.SignValue <= 0)
			{
				throw new ArgumentException("serial number must be a positive integer", "serialNumber");
			}
			this.tbsGen.SetSerialNumber(new DerInteger(serialNumber));
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x0011DD30 File Offset: 0x0011CD30
		public void SetIssuerDN(X509Name issuer)
		{
			this.tbsGen.SetIssuer(issuer);
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x0011DD4C File Offset: 0x0011CD4C
		public void SetNotBefore(DateTime date)
		{
			this.tbsGen.SetStartDate(new Time(date));
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x0011DD6C File Offset: 0x0011CD6C
		public void SetNotAfter(DateTime date)
		{
			this.tbsGen.SetEndDate(new Time(date));
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x0011DD8C File Offset: 0x0011CD8C
		public void SetSubjectDN(X509Name subject)
		{
			this.tbsGen.SetSubject(subject);
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x0011DDA8 File Offset: 0x0011CDA8
		public void SetPublicKey(AsymmetricKeyParameter publicKey)
		{
			this.tbsGen.SetSubjectPublicKeyInfo(SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(publicKey));
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x0011DDC8 File Offset: 0x0011CDC8
		[Obsolete("Not needed if Generate used with an ISignatureFactory")]
		public void SetSignatureAlgorithm(string signatureAlgorithm)
		{
			this.signatureAlgorithm = signatureAlgorithm;
			try
			{
				this.sigOid = X509Utilities.GetAlgorithmOid(signatureAlgorithm);
			}
			catch (Exception)
			{
				throw new ArgumentException("Unknown signature type requested: " + signatureAlgorithm);
			}
			this.sigAlgId = X509Utilities.GetSigAlgID(this.sigOid, signatureAlgorithm);
			this.tbsGen.SetSignature(this.sigAlgId);
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x0011DE3C File Offset: 0x0011CE3C
		public void SetSubjectUniqueID(bool[] uniqueID)
		{
			this.tbsGen.SetSubjectUniqueID(this.booleanToBitString(uniqueID));
		}

		// Token: 0x06003494 RID: 13460 RVA: 0x0011DE5C File Offset: 0x0011CE5C
		public void SetIssuerUniqueID(bool[] uniqueID)
		{
			this.tbsGen.SetIssuerUniqueID(this.booleanToBitString(uniqueID));
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x0011DE7C File Offset: 0x0011CE7C
		private DerBitString booleanToBitString(bool[] id)
		{
			byte[] array = new byte[(id.Length + 7) / 8];
			for (int num = 0; num != id.Length; num++)
			{
				if (id[num])
				{
					byte[] array2;
					IntPtr intPtr;
					(array2 = array)[(int)(intPtr = (IntPtr)(num / 8))] = array2[(int)intPtr] | (byte)(1 << 7 - num % 8);
				}
			}
			int num2 = id.Length % 8;
			if (num2 == 0)
			{
				return new DerBitString(array);
			}
			return new DerBitString(array, 8 - num2);
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x0011DEE0 File Offset: 0x0011CEE0
		public void AddExtension(string oid, bool critical, Asn1Encodable extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, extensionValue);
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x0011DF00 File Offset: 0x0011CF00
		public void AddExtension(DerObjectIdentifier oid, bool critical, Asn1Encodable extensionValue)
		{
			this.extGenerator.AddExtension(oid, critical, extensionValue);
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x0011DF1C File Offset: 0x0011CF1C
		public void AddExtension(string oid, bool critical, byte[] extensionValue)
		{
			this.extGenerator.AddExtension(new DerObjectIdentifier(oid), critical, new DerOctetString(extensionValue));
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x0011DF44 File Offset: 0x0011CF44
		public void AddExtension(DerObjectIdentifier oid, bool critical, byte[] extensionValue)
		{
			this.extGenerator.AddExtension(oid, critical, new DerOctetString(extensionValue));
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x0011DF64 File Offset: 0x0011CF64
		public void CopyAndAddExtension(string oid, bool critical, X509Certificate cert)
		{
			this.CopyAndAddExtension(new DerObjectIdentifier(oid), critical, cert);
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x0011DF80 File Offset: 0x0011CF80
		public void CopyAndAddExtension(DerObjectIdentifier oid, bool critical, X509Certificate cert)
		{
			Asn1OctetString extensionValue = cert.GetExtensionValue(oid);
			if (extensionValue == null)
			{
				throw new CertificateParsingException("extension " + oid + " not present");
			}
			try
			{
				Asn1Encodable asn1Encodable = X509ExtensionUtilities.FromExtensionValue(extensionValue);
				this.AddExtension(oid, critical, asn1Encodable);
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException(ex.Message, ex);
			}
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x0011DFEC File Offset: 0x0011CFEC
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Certificate Generate(AsymmetricKeyParameter privateKey)
		{
			return this.Generate(privateKey, null);
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x0011E004 File Offset: 0x0011D004
		[Obsolete("Use Generate with an ISignatureFactory")]
		public X509Certificate Generate(AsymmetricKeyParameter privateKey, SecureRandom random)
		{
			return this.Generate(new Asn1SignatureFactory(this.signatureAlgorithm, privateKey, random));
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x0011E024 File Offset: 0x0011D024
		public X509Certificate Generate(ISignatureFactory signatureCalculatorFactory)
		{
			this.tbsGen.SetSignature((AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails);
			if (!this.extGenerator.IsEmpty)
			{
				this.tbsGen.SetExtensions(this.extGenerator.Generate());
			}
			TbsCertificateStructure tbsCertificateStructure = this.tbsGen.GenerateTbsCertificate();
			IStreamCalculator streamCalculator = signatureCalculatorFactory.CreateCalculator();
			byte[] derEncoded = tbsCertificateStructure.GetDerEncoded();
			streamCalculator.Stream.Write(derEncoded, 0, derEncoded.Length);
			Platform.Dispose(streamCalculator.Stream);
			return this.GenerateJcaObject(tbsCertificateStructure, (AlgorithmIdentifier)signatureCalculatorFactory.AlgorithmDetails, ((IBlockResult)streamCalculator.GetResult()).Collect());
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x0011E0C4 File Offset: 0x0011D0C4
		private X509Certificate GenerateJcaObject(TbsCertificateStructure tbsCert, AlgorithmIdentifier sigAlg, byte[] signature)
		{
			return new X509Certificate(new X509CertificateStructure(tbsCert, sigAlg, new DerBitString(signature)));
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060034A0 RID: 13472 RVA: 0x0011E0E4 File Offset: 0x0011D0E4
		public IEnumerable SignatureAlgNames
		{
			get
			{
				return X509Utilities.GetAlgNames();
			}
		}

		// Token: 0x04001A29 RID: 6697
		private readonly X509ExtensionsGenerator extGenerator = new X509ExtensionsGenerator();

		// Token: 0x04001A2A RID: 6698
		private V3TbsCertificateGenerator tbsGen;

		// Token: 0x04001A2B RID: 6699
		private DerObjectIdentifier sigOid;

		// Token: 0x04001A2C RID: 6700
		private AlgorithmIdentifier sigAlgId;

		// Token: 0x04001A2D RID: 6701
		private string signatureAlgorithm;
	}
}
