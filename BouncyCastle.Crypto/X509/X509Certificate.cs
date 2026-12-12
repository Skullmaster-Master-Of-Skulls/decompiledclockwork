using System;
using System.Collections;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Misc;
using Org.BouncyCastle.Asn1.Utilities;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.X509.Extension;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000667 RID: 1639
	public class X509Certificate : X509ExtensionBase
	{
		// Token: 0x060033C9 RID: 13257 RVA: 0x0011A444 File Offset: 0x00119444
		protected X509Certificate()
		{
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x0011A458 File Offset: 0x00119458
		public X509Certificate(X509CertificateStructure c)
		{
			this.c = c;
			try
			{
				Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.19"));
				if (extensionValue != null)
				{
					this.basicConstraints = BasicConstraints.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue));
				}
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException("cannot construct BasicConstraints: " + ex);
			}
			try
			{
				Asn1OctetString extensionValue2 = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.15"));
				if (extensionValue2 != null)
				{
					DerBitString instance = DerBitString.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue2));
					byte[] bytes = instance.GetBytes();
					int num = bytes.Length * 8 - instance.PadBits;
					this.keyUsage = new bool[(num < 9) ? 9 : num];
					for (int num2 = 0; num2 != num; num2++)
					{
						this.keyUsage[num2] = ((int)bytes[num2 / 8] & (128 >> num2 % 8)) != 0;
					}
				}
				else
				{
					this.keyUsage = null;
				}
			}
			catch (Exception ex2)
			{
				throw new CertificateParsingException("cannot construct KeyUsage: " + ex2);
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x060033CB RID: 13259 RVA: 0x0011A584 File Offset: 0x00119584
		public virtual X509CertificateStructure CertificateStructure
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x0011A598 File Offset: 0x00119598
		public virtual bool IsValidNow
		{
			get
			{
				return this.IsValid(DateTime.UtcNow);
			}
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x0011A5B0 File Offset: 0x001195B0
		public virtual bool IsValid(DateTime time)
		{
			return time.CompareTo(this.NotBefore) >= 0 && time.CompareTo(this.NotAfter) <= 0;
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x0011A5EC File Offset: 0x001195EC
		public virtual void CheckValidity()
		{
			this.CheckValidity(DateTime.UtcNow);
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x0011A604 File Offset: 0x00119604
		public virtual void CheckValidity(DateTime time)
		{
			if (time.CompareTo(this.NotAfter) > 0)
			{
				throw new CertificateExpiredException("certificate expired on " + this.c.EndDate.GetTime());
			}
			if (time.CompareTo(this.NotBefore) < 0)
			{
				throw new CertificateNotYetValidException("certificate not valid until " + this.c.StartDate.GetTime());
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x0011A67C File Offset: 0x0011967C
		public virtual int Version
		{
			get
			{
				return this.c.Version;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x0011A694 File Offset: 0x00119694
		public virtual BigInteger SerialNumber
		{
			get
			{
				return this.c.SerialNumber.Value;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x0011A6B4 File Offset: 0x001196B4
		public virtual X509Name IssuerDN
		{
			get
			{
				return this.c.Issuer;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x0011A6CC File Offset: 0x001196CC
		public virtual X509Name SubjectDN
		{
			get
			{
				return this.c.Subject;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x0011A6E4 File Offset: 0x001196E4
		public virtual DateTime NotBefore
		{
			get
			{
				return this.c.StartDate.ToDateTime();
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x0011A704 File Offset: 0x00119704
		public virtual DateTime NotAfter
		{
			get
			{
				return this.c.EndDate.ToDateTime();
			}
		}

		// Token: 0x060033D6 RID: 13270 RVA: 0x0011A724 File Offset: 0x00119724
		public virtual byte[] GetTbsCertificate()
		{
			return this.c.TbsCertificate.GetDerEncoded();
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x0011A744 File Offset: 0x00119744
		public virtual byte[] GetSignature()
		{
			return this.c.GetSignatureOctets();
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x0011A75C File Offset: 0x0011975C
		public virtual string SigAlgName
		{
			get
			{
				return SignerUtilities.GetEncodingName(this.c.SignatureAlgorithm.Algorithm);
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x0011A780 File Offset: 0x00119780
		public virtual string SigAlgOid
		{
			get
			{
				return this.c.SignatureAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x0011A7A4 File Offset: 0x001197A4
		public virtual byte[] GetSigAlgParams()
		{
			if (this.c.SignatureAlgorithm.Parameters != null)
			{
				return this.c.SignatureAlgorithm.Parameters.GetDerEncoded();
			}
			return null;
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060033DB RID: 13275 RVA: 0x0011A7DC File Offset: 0x001197DC
		public virtual DerBitString IssuerUniqueID
		{
			get
			{
				return this.c.TbsCertificate.IssuerUniqueID;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060033DC RID: 13276 RVA: 0x0011A7FC File Offset: 0x001197FC
		public virtual DerBitString SubjectUniqueID
		{
			get
			{
				return this.c.TbsCertificate.SubjectUniqueID;
			}
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x0011A81C File Offset: 0x0011981C
		public virtual bool[] GetKeyUsage()
		{
			if (this.keyUsage != null)
			{
				return (bool[])this.keyUsage.Clone();
			}
			return null;
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0011A844 File Offset: 0x00119844
		public virtual IList GetExtendedKeyUsage()
		{
			Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier("2.5.29.37"));
			if (extensionValue == null)
			{
				return null;
			}
			IList list2;
			try
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue));
				IList list = Platform.CreateArrayList();
				foreach (object obj in instance)
				{
					DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)obj;
					list.Add(derObjectIdentifier.Id);
				}
				list2 = list;
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException("error processing extended key usage extension", ex);
			}
			return list2;
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x0011A908 File Offset: 0x00119908
		public virtual int GetBasicConstraints()
		{
			if (this.basicConstraints == null || !this.basicConstraints.IsCA())
			{
				return -1;
			}
			if (this.basicConstraints.PathLenConstraint == null)
			{
				return int.MaxValue;
			}
			return this.basicConstraints.PathLenConstraint.IntValue;
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x0011A950 File Offset: 0x00119950
		public virtual ICollection GetSubjectAlternativeNames()
		{
			return this.GetAlternativeNames("2.5.29.17");
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x0011A968 File Offset: 0x00119968
		public virtual ICollection GetIssuerAlternativeNames()
		{
			return this.GetAlternativeNames("2.5.29.18");
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x0011A980 File Offset: 0x00119980
		protected virtual ICollection GetAlternativeNames(string oid)
		{
			Asn1OctetString extensionValue = this.GetExtensionValue(new DerObjectIdentifier(oid));
			if (extensionValue == null)
			{
				return null;
			}
			Asn1Object asn1Object = X509ExtensionUtilities.FromExtensionValue(extensionValue);
			GeneralNames instance = GeneralNames.GetInstance(asn1Object);
			IList list = Platform.CreateArrayList();
			foreach (GeneralName generalName in instance.GetNames())
			{
				IList list2 = Platform.CreateArrayList();
				list2.Add(generalName.TagNo);
				list2.Add(generalName.Name.ToString());
				list.Add(list2);
			}
			return list;
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x0011AA10 File Offset: 0x00119A10
		protected override X509Extensions GetX509Extensions()
		{
			if (this.c.Version < 3)
			{
				return null;
			}
			return this.c.TbsCertificate.Extensions;
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x0011AA40 File Offset: 0x00119A40
		public virtual AsymmetricKeyParameter GetPublicKey()
		{
			return PublicKeyFactory.CreateKey(this.c.SubjectPublicKeyInfo);
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x0011AA60 File Offset: 0x00119A60
		public virtual byte[] GetEncoded()
		{
			return this.c.GetDerEncoded();
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x0011AA78 File Offset: 0x00119A78
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			X509Certificate x509Certificate = obj as X509Certificate;
			return x509Certificate != null && this.c.Equals(x509Certificate.c);
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0011AAA8 File Offset: 0x00119AA8
		public override int GetHashCode()
		{
			lock (this)
			{
				if (!this.hashValueSet)
				{
					this.hashValue = this.c.GetHashCode();
					this.hashValueSet = true;
				}
			}
			return this.hashValue;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x0011AB08 File Offset: 0x00119B08
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Platform.NewLine;
			stringBuilder.Append("  [0]         Version: ").Append(this.Version).Append(newLine);
			stringBuilder.Append("         SerialNumber: ").Append(this.SerialNumber).Append(newLine);
			stringBuilder.Append("             IssuerDN: ").Append(this.IssuerDN).Append(newLine);
			stringBuilder.Append("           Start Date: ").Append(this.NotBefore).Append(newLine);
			stringBuilder.Append("           Final Date: ").Append(this.NotAfter).Append(newLine);
			stringBuilder.Append("            SubjectDN: ").Append(this.SubjectDN).Append(newLine);
			stringBuilder.Append("           Public Key: ").Append(this.GetPublicKey()).Append(newLine);
			stringBuilder.Append("  Signature Algorithm: ").Append(this.SigAlgName).Append(newLine);
			byte[] signature = this.GetSignature();
			stringBuilder.Append("            Signature: ").Append(Hex.ToHexString(signature, 0, 20)).Append(newLine);
			for (int i = 20; i < signature.Length; i += 20)
			{
				int num = Math.Min(20, signature.Length - i);
				stringBuilder.Append("                       ").Append(Hex.ToHexString(signature, i, num)).Append(newLine);
			}
			X509Extensions extensions = this.c.TbsCertificate.Extensions;
			if (extensions != null)
			{
				IEnumerator enumerator = extensions.ExtensionOids.GetEnumerator();
				if (enumerator.MoveNext())
				{
					stringBuilder.Append("       Extensions: \n");
				}
				do
				{
					DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)enumerator.Current;
					X509Extension extension = extensions.GetExtension(derObjectIdentifier);
					if (extension.Value != null)
					{
						byte[] octets = extension.Value.GetOctets();
						Asn1Object asn1Object = Asn1Object.FromByteArray(octets);
						stringBuilder.Append("                       critical(").Append(extension.IsCritical).Append(") ");
						try
						{
							if (derObjectIdentifier.Equals(X509Extensions.BasicConstraints))
							{
								stringBuilder.Append(BasicConstraints.GetInstance(asn1Object));
							}
							else if (derObjectIdentifier.Equals(X509Extensions.KeyUsage))
							{
								stringBuilder.Append(KeyUsage.GetInstance(asn1Object));
							}
							else if (derObjectIdentifier.Equals(MiscObjectIdentifiers.NetscapeCertType))
							{
								stringBuilder.Append(new NetscapeCertType((DerBitString)asn1Object));
							}
							else if (derObjectIdentifier.Equals(MiscObjectIdentifiers.NetscapeRevocationUrl))
							{
								stringBuilder.Append(new NetscapeRevocationUrl((DerIA5String)asn1Object));
							}
							else if (derObjectIdentifier.Equals(MiscObjectIdentifiers.VerisignCzagExtension))
							{
								stringBuilder.Append(new VerisignCzagExtension((DerIA5String)asn1Object));
							}
							else
							{
								stringBuilder.Append(derObjectIdentifier.Id);
								stringBuilder.Append(" value = ").Append(Asn1Dump.DumpAsString(asn1Object));
							}
						}
						catch (Exception)
						{
							stringBuilder.Append(derObjectIdentifier.Id);
							stringBuilder.Append(" value = ").Append("*****");
						}
					}
					stringBuilder.Append(newLine);
				}
				while (enumerator.MoveNext());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x0011AE44 File Offset: 0x00119E44
		public virtual void Verify(AsymmetricKeyParameter key)
		{
			this.CheckSignature(new Asn1VerifierFactory(this.c.SignatureAlgorithm, key));
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x0011AE68 File Offset: 0x00119E68
		public virtual void Verify(IVerifierFactoryProvider verifierProvider)
		{
			this.CheckSignature(verifierProvider.CreateVerifierFactory(this.c.SignatureAlgorithm));
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x0011AE8C File Offset: 0x00119E8C
		protected virtual void CheckSignature(IVerifierFactory verifier)
		{
			if (!X509Certificate.IsAlgIDEqual(this.c.SignatureAlgorithm, this.c.TbsCertificate.Signature))
			{
				throw new CertificateException("signature algorithm in TBS cert not same as outer cert");
			}
			Asn1Encodable parameters = this.c.SignatureAlgorithm.Parameters;
			IStreamCalculator streamCalculator = verifier.CreateCalculator();
			byte[] tbsCertificate = this.GetTbsCertificate();
			streamCalculator.Stream.Write(tbsCertificate, 0, tbsCertificate.Length);
			Platform.Dispose(streamCalculator.Stream);
			if (!((IVerifier)streamCalculator.GetResult()).IsVerified(this.GetSignature()))
			{
				throw new InvalidKeyException("Public key presented not for certificate signature");
			}
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x0011AF24 File Offset: 0x00119F24
		private static bool IsAlgIDEqual(AlgorithmIdentifier id1, AlgorithmIdentifier id2)
		{
			if (!id1.Algorithm.Equals(id2.Algorithm))
			{
				return false;
			}
			Asn1Encodable parameters = id1.Parameters;
			Asn1Encodable parameters2 = id2.Parameters;
			if (parameters == null == (parameters2 == null))
			{
				return object.Equals(parameters, parameters2);
			}
			if (parameters != null)
			{
				return parameters.ToAsn1Object() is Asn1Null;
			}
			return parameters2.ToAsn1Object() is Asn1Null;
		}

		// Token: 0x040019F1 RID: 6641
		private readonly X509CertificateStructure c;

		// Token: 0x040019F2 RID: 6642
		private readonly BasicConstraints basicConstraints;

		// Token: 0x040019F3 RID: 6643
		private readonly bool[] keyUsage;

		// Token: 0x040019F4 RID: 6644
		private bool hashValueSet;

		// Token: 0x040019F5 RID: 6645
		private int hashValue;
	}
}
