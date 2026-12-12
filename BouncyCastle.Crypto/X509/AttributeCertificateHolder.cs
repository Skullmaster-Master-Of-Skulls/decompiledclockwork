using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200065F RID: 1631
	public class AttributeCertificateHolder : IX509Selector, ICloneable
	{
		// Token: 0x06003381 RID: 13185 RVA: 0x001191C8 File Offset: 0x001181C8
		internal AttributeCertificateHolder(Asn1Sequence seq)
		{
			this.holder = Holder.GetInstance(seq);
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x001191E8 File Offset: 0x001181E8
		public AttributeCertificateHolder(X509Name issuerName, BigInteger serialNumber)
		{
			this.holder = new Holder(new IssuerSerial(this.GenerateGeneralNames(issuerName), new DerInteger(serialNumber)));
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x00119218 File Offset: 0x00118218
		public AttributeCertificateHolder(X509Certificate cert)
		{
			X509Name issuerX509Principal;
			try
			{
				issuerX509Principal = PrincipalUtilities.GetIssuerX509Principal(cert);
			}
			catch (Exception ex)
			{
				throw new CertificateParsingException(ex.Message);
			}
			this.holder = new Holder(new IssuerSerial(this.GenerateGeneralNames(issuerX509Principal), new DerInteger(cert.SerialNumber)));
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x00119280 File Offset: 0x00118280
		public AttributeCertificateHolder(X509Name principal)
		{
			this.holder = new Holder(this.GenerateGeneralNames(principal));
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x001192A8 File Offset: 0x001182A8
		public AttributeCertificateHolder(int digestedObjectType, string digestAlgorithm, string otherObjectTypeID, byte[] objectDigest)
		{
			this.holder = new Holder(new ObjectDigestInfo(digestedObjectType, otherObjectTypeID, new AlgorithmIdentifier(new DerObjectIdentifier(digestAlgorithm)), Arrays.Clone(objectDigest)));
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x001192E0 File Offset: 0x001182E0
		public int DigestedObjectType
		{
			get
			{
				ObjectDigestInfo objectDigestInfo = this.holder.ObjectDigestInfo;
				if (objectDigestInfo != null)
				{
					return objectDigestInfo.DigestedObjectType.Value.IntValue;
				}
				return -1;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06003387 RID: 13191 RVA: 0x00119310 File Offset: 0x00118310
		public string DigestAlgorithm
		{
			get
			{
				ObjectDigestInfo objectDigestInfo = this.holder.ObjectDigestInfo;
				if (objectDigestInfo != null)
				{
					return objectDigestInfo.DigestAlgorithm.Algorithm.Id;
				}
				return null;
			}
		}

		// Token: 0x06003388 RID: 13192 RVA: 0x00119340 File Offset: 0x00118340
		public byte[] GetObjectDigest()
		{
			ObjectDigestInfo objectDigestInfo = this.holder.ObjectDigestInfo;
			if (objectDigestInfo != null)
			{
				return objectDigestInfo.ObjectDigest.GetBytes();
			}
			return null;
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06003389 RID: 13193 RVA: 0x0011936C File Offset: 0x0011836C
		public string OtherObjectTypeID
		{
			get
			{
				ObjectDigestInfo objectDigestInfo = this.holder.ObjectDigestInfo;
				if (objectDigestInfo != null)
				{
					return objectDigestInfo.OtherObjectTypeID.Id;
				}
				return null;
			}
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x00119398 File Offset: 0x00118398
		private GeneralNames GenerateGeneralNames(X509Name principal)
		{
			return new GeneralNames(new GeneralName(principal));
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x001193B0 File Offset: 0x001183B0
		private bool MatchesDN(X509Name subject, GeneralNames targets)
		{
			GeneralName[] names = targets.GetNames();
			for (int num = 0; num != names.Length; num++)
			{
				GeneralName generalName = names[num];
				if (generalName.TagNo == 4)
				{
					try
					{
						if (X509Name.GetInstance(generalName.Name).Equivalent(subject))
						{
							return true;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			return false;
		}

		// Token: 0x0600338C RID: 13196 RVA: 0x0011941C File Offset: 0x0011841C
		private object[] GetNames(GeneralName[] names)
		{
			int num = 0;
			for (int num2 = 0; num2 != names.Length; num2++)
			{
				if (names[num2].TagNo == 4)
				{
					num++;
				}
			}
			object[] array = new object[num];
			int num3 = 0;
			for (int num4 = 0; num4 != names.Length; num4++)
			{
				if (names[num4].TagNo == 4)
				{
					array[num3++] = X509Name.GetInstance(names[num4].Name);
				}
			}
			return array;
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x00119488 File Offset: 0x00118488
		private X509Name[] GetPrincipals(GeneralNames names)
		{
			object[] names2 = this.GetNames(names.GetNames());
			int num = 0;
			for (int num2 = 0; num2 != names2.Length; num2++)
			{
				if (names2[num2] is X509Name)
				{
					num++;
				}
			}
			X509Name[] array = new X509Name[num];
			int num3 = 0;
			for (int num4 = 0; num4 != names2.Length; num4++)
			{
				if (names2[num4] is X509Name)
				{
					array[num3++] = (X509Name)names2[num4];
				}
			}
			return array;
		}

		// Token: 0x0600338E RID: 13198 RVA: 0x001194FC File Offset: 0x001184FC
		public X509Name[] GetEntityNames()
		{
			if (this.holder.EntityName != null)
			{
				return this.GetPrincipals(this.holder.EntityName);
			}
			return null;
		}

		// Token: 0x0600338F RID: 13199 RVA: 0x0011952C File Offset: 0x0011852C
		public X509Name[] GetIssuer()
		{
			if (this.holder.BaseCertificateID != null)
			{
				return this.GetPrincipals(this.holder.BaseCertificateID.Issuer);
			}
			return null;
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06003390 RID: 13200 RVA: 0x00119560 File Offset: 0x00118560
		public BigInteger SerialNumber
		{
			get
			{
				if (this.holder.BaseCertificateID != null)
				{
					return this.holder.BaseCertificateID.Serial.Value;
				}
				return null;
			}
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x00119594 File Offset: 0x00118594
		public object Clone()
		{
			return new AttributeCertificateHolder((Asn1Sequence)this.holder.ToAsn1Object());
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x001195B8 File Offset: 0x001185B8
		public bool Match(X509Certificate x509Cert)
		{
			try
			{
				if (this.holder.BaseCertificateID != null)
				{
					return this.holder.BaseCertificateID.Serial.Value.Equals(x509Cert.SerialNumber) && this.MatchesDN(PrincipalUtilities.GetIssuerX509Principal(x509Cert), this.holder.BaseCertificateID.Issuer);
				}
				if (this.holder.EntityName != null && this.MatchesDN(PrincipalUtilities.GetSubjectX509Principal(x509Cert), this.holder.EntityName))
				{
					return true;
				}
				if (this.holder.ObjectDigestInfo != null)
				{
					IDigest digest = null;
					try
					{
						digest = DigestUtilities.GetDigest(this.DigestAlgorithm);
					}
					catch (Exception)
					{
						return false;
					}
					switch (this.DigestedObjectType)
					{
					case 0:
					{
						byte[] encoded = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(x509Cert.GetPublicKey()).GetEncoded();
						digest.BlockUpdate(encoded, 0, encoded.Length);
						break;
					}
					case 1:
					{
						byte[] encoded2 = x509Cert.GetEncoded();
						digest.BlockUpdate(encoded2, 0, encoded2.Length);
						break;
					}
					}
					if (!Arrays.AreEqual(DigestUtilities.DoFinal(digest), this.GetObjectDigest()))
					{
						return false;
					}
				}
			}
			catch (CertificateEncodingException)
			{
				return false;
			}
			return false;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x00119708 File Offset: 0x00118708
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			if (!(obj is AttributeCertificateHolder))
			{
				return false;
			}
			AttributeCertificateHolder attributeCertificateHolder = (AttributeCertificateHolder)obj;
			return this.holder.Equals(attributeCertificateHolder.holder);
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x00119740 File Offset: 0x00118740
		public override int GetHashCode()
		{
			return this.holder.GetHashCode();
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x00119758 File Offset: 0x00118758
		public bool Match(object obj)
		{
			return obj is X509Certificate && this.Match((X509Certificate)obj);
		}

		// Token: 0x040019E6 RID: 6630
		internal readonly Holder holder;
	}
}
