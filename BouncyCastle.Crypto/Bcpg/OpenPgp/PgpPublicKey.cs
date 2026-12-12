using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A4 RID: 1444
	public class PgpPublicKey
	{
		// Token: 0x06002CE4 RID: 11492 RVA: 0x000EC818 File Offset: 0x000EB818
		public static byte[] CalculateFingerprint(PublicKeyPacket publicPk)
		{
			IBcpgKey key = publicPk.Key;
			IDigest digest;
			if (publicPk.Version <= 3)
			{
				RsaPublicBcpgKey rsaPublicBcpgKey = (RsaPublicBcpgKey)key;
				try
				{
					digest = DigestUtilities.GetDigest("MD5");
					PgpPublicKey.UpdateDigest(digest, rsaPublicBcpgKey.Modulus);
					PgpPublicKey.UpdateDigest(digest, rsaPublicBcpgKey.PublicExponent);
					goto IL_00B4;
				}
				catch (Exception ex)
				{
					throw new PgpException("can't encode key components: " + ex.Message, ex);
				}
			}
			try
			{
				byte[] encodedContents = publicPk.GetEncodedContents();
				digest = DigestUtilities.GetDigest("SHA1");
				digest.Update(153);
				digest.Update((byte)(encodedContents.Length >> 8));
				digest.Update((byte)encodedContents.Length);
				digest.BlockUpdate(encodedContents, 0, encodedContents.Length);
			}
			catch (Exception ex2)
			{
				throw new PgpException("can't encode key components: " + ex2.Message, ex2);
			}
			IL_00B4:
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000EC914 File Offset: 0x000EB914
		private static void UpdateDigest(IDigest d, BigInteger b)
		{
			byte[] array = b.ToByteArrayUnsigned();
			d.BlockUpdate(array, 0, array.Length);
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000EC934 File Offset: 0x000EB934
		private void Init()
		{
			IBcpgKey key = this.publicPk.Key;
			this.fingerprint = PgpPublicKey.CalculateFingerprint(this.publicPk);
			if (this.publicPk.Version <= 3)
			{
				RsaPublicBcpgKey rsaPublicBcpgKey = (RsaPublicBcpgKey)key;
				this.keyId = rsaPublicBcpgKey.Modulus.LongValue;
				this.keyStrength = rsaPublicBcpgKey.Modulus.BitLength;
				return;
			}
			this.keyId = (long)(((ulong)this.fingerprint[this.fingerprint.Length - 8] << 56) | ((ulong)this.fingerprint[this.fingerprint.Length - 7] << 48) | ((ulong)this.fingerprint[this.fingerprint.Length - 6] << 40) | ((ulong)this.fingerprint[this.fingerprint.Length - 5] << 32) | ((ulong)this.fingerprint[this.fingerprint.Length - 4] << 24) | ((ulong)this.fingerprint[this.fingerprint.Length - 3] << 16) | ((ulong)this.fingerprint[this.fingerprint.Length - 2] << 8) | (ulong)this.fingerprint[this.fingerprint.Length - 1]);
			if (key is RsaPublicBcpgKey)
			{
				this.keyStrength = ((RsaPublicBcpgKey)key).Modulus.BitLength;
				return;
			}
			if (key is DsaPublicBcpgKey)
			{
				this.keyStrength = ((DsaPublicBcpgKey)key).P.BitLength;
				return;
			}
			if (key is ElGamalPublicBcpgKey)
			{
				this.keyStrength = ((ElGamalPublicBcpgKey)key).P.BitLength;
				return;
			}
			if (key is ECPublicBcpgKey)
			{
				this.keyStrength = ECKeyPairGenerator.FindECCurveByOid(((ECPublicBcpgKey)key).CurveOid).Curve.FieldSize;
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000ECACC File Offset: 0x000EBACC
		public PgpPublicKey(PublicKeyAlgorithmTag algorithm, AsymmetricKeyParameter pubKey, DateTime time)
		{
			if (pubKey.IsPrivate)
			{
				throw new ArgumentException("Expected a public key", "pubKey");
			}
			IBcpgKey bcpgKey;
			if (pubKey is RsaKeyParameters)
			{
				RsaKeyParameters rsaKeyParameters = (RsaKeyParameters)pubKey;
				bcpgKey = new RsaPublicBcpgKey(rsaKeyParameters.Modulus, rsaKeyParameters.Exponent);
			}
			else if (pubKey is DsaPublicKeyParameters)
			{
				DsaPublicKeyParameters dsaPublicKeyParameters = (DsaPublicKeyParameters)pubKey;
				DsaParameters parameters = dsaPublicKeyParameters.Parameters;
				bcpgKey = new DsaPublicBcpgKey(parameters.P, parameters.Q, parameters.G, dsaPublicKeyParameters.Y);
			}
			else if (pubKey is ECPublicKeyParameters)
			{
				ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)pubKey;
				if (algorithm == PublicKeyAlgorithmTag.EC)
				{
					bcpgKey = new ECDHPublicBcpgKey(ecpublicKeyParameters.PublicKeyParamSet, ecpublicKeyParameters.Q, HashAlgorithmTag.Sha256, SymmetricKeyAlgorithmTag.Aes128);
				}
				else
				{
					if (algorithm != PublicKeyAlgorithmTag.ECDsa)
					{
						throw new PgpException("unknown EC algorithm");
					}
					bcpgKey = new ECDsaPublicBcpgKey(ecpublicKeyParameters.PublicKeyParamSet, ecpublicKeyParameters.Q);
				}
			}
			else
			{
				if (!(pubKey is ElGamalPublicKeyParameters))
				{
					throw new PgpException("unknown key class");
				}
				ElGamalPublicKeyParameters elGamalPublicKeyParameters = (ElGamalPublicKeyParameters)pubKey;
				ElGamalParameters parameters2 = elGamalPublicKeyParameters.Parameters;
				bcpgKey = new ElGamalPublicBcpgKey(parameters2.P, parameters2.G, elGamalPublicKeyParameters.Y);
			}
			this.publicPk = new PublicKeyPacket(algorithm, time, bcpgKey);
			this.ids = Platform.CreateArrayList();
			this.idSigs = Platform.CreateArrayList();
			try
			{
				this.Init();
			}
			catch (IOException ex)
			{
				throw new PgpException("exception calculating keyId", ex);
			}
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000ECC70 File Offset: 0x000EBC70
		public PgpPublicKey(PublicKeyPacket publicPk)
			: this(publicPk, Platform.CreateArrayList(), Platform.CreateArrayList())
		{
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000ECC90 File Offset: 0x000EBC90
		internal PgpPublicKey(PublicKeyPacket publicPk, TrustPacket trustPk, IList sigs)
		{
			this.publicPk = publicPk;
			this.trustPk = trustPk;
			this.subSigs = sigs;
			this.Init();
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000ECCEC File Offset: 0x000EBCEC
		internal PgpPublicKey(PgpPublicKey key, TrustPacket trust, IList subSigs)
		{
			this.publicPk = key.publicPk;
			this.trustPk = trust;
			this.subSigs = subSigs;
			this.fingerprint = key.fingerprint;
			this.keyId = key.keyId;
			this.keyStrength = key.keyStrength;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000ECD6C File Offset: 0x000EBD6C
		internal PgpPublicKey(PgpPublicKey pubKey)
		{
			this.publicPk = pubKey.publicPk;
			this.keySigs = Platform.CreateArrayList(pubKey.keySigs);
			this.ids = Platform.CreateArrayList(pubKey.ids);
			this.idTrusts = Platform.CreateArrayList(pubKey.idTrusts);
			this.idSigs = Platform.CreateArrayList(pubKey.idSigs.Count);
			for (int num = 0; num != pubKey.idSigs.Count; num++)
			{
				this.idSigs.Add(Platform.CreateArrayList((IList)pubKey.idSigs[num]));
			}
			if (pubKey.subSigs != null)
			{
				this.subSigs = Platform.CreateArrayList(pubKey.subSigs.Count);
				for (int num2 = 0; num2 != pubKey.subSigs.Count; num2++)
				{
					this.subSigs.Add(pubKey.subSigs[num2]);
				}
			}
			this.fingerprint = pubKey.fingerprint;
			this.keyId = pubKey.keyId;
			this.keyStrength = pubKey.keyStrength;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000ECEA8 File Offset: 0x000EBEA8
		internal PgpPublicKey(PublicKeyPacket publicPk, TrustPacket trustPk, IList keySigs, IList ids, IList idTrusts, IList idSigs)
		{
			this.publicPk = publicPk;
			this.trustPk = trustPk;
			this.keySigs = keySigs;
			this.ids = ids;
			this.idTrusts = idTrusts;
			this.idSigs = idSigs;
			this.Init();
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000ECF1C File Offset: 0x000EBF1C
		internal PgpPublicKey(PublicKeyPacket publicPk, IList ids, IList idSigs)
		{
			this.publicPk = publicPk;
			this.ids = ids;
			this.idSigs = idSigs;
			this.Init();
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x000ECF78 File Offset: 0x000EBF78
		public int Version
		{
			get
			{
				return this.publicPk.Version;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x000ECF90 File Offset: 0x000EBF90
		public DateTime CreationTime
		{
			get
			{
				return this.publicPk.GetTime();
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x000ECFA8 File Offset: 0x000EBFA8
		[Obsolete("Use 'GetValidSeconds' instead")]
		public int ValidDays
		{
			get
			{
				if (this.publicPk.Version <= 3)
				{
					return this.publicPk.ValidDays;
				}
				long validSeconds = this.GetValidSeconds();
				if (validSeconds <= 0L)
				{
					return 0;
				}
				int num = (int)(validSeconds / 86400L);
				return Math.Max(1, num);
			}
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000ECFF0 File Offset: 0x000EBFF0
		public byte[] GetTrustData()
		{
			if (this.trustPk == null)
			{
				return null;
			}
			return Arrays.Clone(this.trustPk.GetLevelAndTrustAmount());
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000ED018 File Offset: 0x000EC018
		public long GetValidSeconds()
		{
			if (this.publicPk.Version <= 3)
			{
				return (long)this.publicPk.ValidDays * 86400L;
			}
			if (this.IsMasterKey)
			{
				for (int num = 0; num != PgpPublicKey.MasterKeyCertificationTypes.Length; num++)
				{
					long expirationTimeFromSig = this.GetExpirationTimeFromSig(true, PgpPublicKey.MasterKeyCertificationTypes[num]);
					if (expirationTimeFromSig >= 0L)
					{
						return expirationTimeFromSig;
					}
				}
			}
			else
			{
				long expirationTimeFromSig2 = this.GetExpirationTimeFromSig(false, 24);
				if (expirationTimeFromSig2 >= 0L)
				{
					return expirationTimeFromSig2;
				}
			}
			return 0L;
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000ED08C File Offset: 0x000EC08C
		private long GetExpirationTimeFromSig(bool selfSigned, int signatureType)
		{
			foreach (object obj in this.GetSignaturesOfType(signatureType))
			{
				PgpSignature pgpSignature = (PgpSignature)obj;
				if (!selfSigned || pgpSignature.KeyId == this.KeyId)
				{
					PgpSignatureSubpacketVector hashedSubPackets = pgpSignature.GetHashedSubPackets();
					if (hashedSubPackets != null)
					{
						return hashedSubPackets.GetKeyExpirationTime();
					}
					return 0L;
				}
			}
			return -1L;
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002CF4 RID: 11508 RVA: 0x000ED11C File Offset: 0x000EC11C
		public long KeyId
		{
			get
			{
				return this.keyId;
			}
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000ED130 File Offset: 0x000EC130
		public byte[] GetFingerprint()
		{
			return (byte[])this.fingerprint.Clone();
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x000ED150 File Offset: 0x000EC150
		public bool IsEncryptionKey
		{
			get
			{
				PublicKeyAlgorithmTag algorithm = this.publicPk.Algorithm;
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaEncrypt:
					break;
				default:
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.ElGamalEncrypt:
					case PublicKeyAlgorithmTag.EC:
					case PublicKeyAlgorithmTag.ElGamalGeneral:
						return true;
					}
					return false;
				}
				return true;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x000ED19C File Offset: 0x000EC19C
		public bool IsMasterKey
		{
			get
			{
				return this.subSigs == null;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x000ED1B4 File Offset: 0x000EC1B4
		public PublicKeyAlgorithmTag Algorithm
		{
			get
			{
				return this.publicPk.Algorithm;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x000ED1CC File Offset: 0x000EC1CC
		public int BitStrength
		{
			get
			{
				return this.keyStrength;
			}
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000ED1E0 File Offset: 0x000EC1E0
		public AsymmetricKeyParameter GetKey()
		{
			AsymmetricKeyParameter asymmetricKeyParameter;
			try
			{
				PublicKeyAlgorithmTag algorithm = this.publicPk.Algorithm;
				switch (algorithm)
				{
				case PublicKeyAlgorithmTag.RsaGeneral:
				case PublicKeyAlgorithmTag.RsaEncrypt:
				case PublicKeyAlgorithmTag.RsaSign:
				{
					RsaPublicBcpgKey rsaPublicBcpgKey = (RsaPublicBcpgKey)this.publicPk.Key;
					asymmetricKeyParameter = new RsaKeyParameters(false, rsaPublicBcpgKey.Modulus, rsaPublicBcpgKey.PublicExponent);
					break;
				}
				default:
					switch (algorithm)
					{
					case PublicKeyAlgorithmTag.ElGamalEncrypt:
					case PublicKeyAlgorithmTag.ElGamalGeneral:
					{
						ElGamalPublicBcpgKey elGamalPublicBcpgKey = (ElGamalPublicBcpgKey)this.publicPk.Key;
						asymmetricKeyParameter = new ElGamalPublicKeyParameters(elGamalPublicBcpgKey.Y, new ElGamalParameters(elGamalPublicBcpgKey.P, elGamalPublicBcpgKey.G));
						break;
					}
					case PublicKeyAlgorithmTag.Dsa:
					{
						DsaPublicBcpgKey dsaPublicBcpgKey = (DsaPublicBcpgKey)this.publicPk.Key;
						asymmetricKeyParameter = new DsaPublicKeyParameters(dsaPublicBcpgKey.Y, new DsaParameters(dsaPublicBcpgKey.P, dsaPublicBcpgKey.Q, dsaPublicBcpgKey.G));
						break;
					}
					case PublicKeyAlgorithmTag.EC:
						asymmetricKeyParameter = this.GetECKey("ECDH");
						break;
					case PublicKeyAlgorithmTag.ECDsa:
						asymmetricKeyParameter = this.GetECKey("ECDSA");
						break;
					default:
						throw new PgpException("unknown public key algorithm encountered");
					}
					break;
				}
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("exception constructing public key", ex2);
			}
			return asymmetricKeyParameter;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000ED338 File Offset: 0x000EC338
		private ECPublicKeyParameters GetECKey(string algorithm)
		{
			ECPublicBcpgKey ecpublicBcpgKey = (ECPublicBcpgKey)this.publicPk.Key;
			X9ECParameters x9ECParameters = ECKeyPairGenerator.FindECCurveByOid(ecpublicBcpgKey.CurveOid);
			ECPoint ecpoint = x9ECParameters.Curve.DecodePoint(BigIntegers.AsUnsignedByteArray(ecpublicBcpgKey.EncodedPoint));
			return new ECPublicKeyParameters(algorithm, ecpoint, ecpublicBcpgKey.CurveOid);
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000ED388 File Offset: 0x000EC388
		public IEnumerable GetUserIds()
		{
			IList list = Platform.CreateArrayList();
			foreach (object obj in this.ids)
			{
				if (obj is string)
				{
					list.Add(obj);
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000ED400 File Offset: 0x000EC400
		public IEnumerable GetUserAttributes()
		{
			IList list = Platform.CreateArrayList();
			foreach (object obj in this.ids)
			{
				if (obj is PgpUserAttributeSubpacketVector)
				{
					list.Add(obj);
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000ED478 File Offset: 0x000EC478
		public IEnumerable GetSignaturesForId(string id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			for (int num = 0; num != this.ids.Count; num++)
			{
				if (id.Equals(this.ids[num]))
				{
					return new EnumerableProxy((IList)this.idSigs[num]);
				}
			}
			return null;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000ED4D8 File Offset: 0x000EC4D8
		public IEnumerable GetSignaturesForUserAttribute(PgpUserAttributeSubpacketVector userAttributes)
		{
			for (int num = 0; num != this.ids.Count; num++)
			{
				if (userAttributes.Equals(this.ids[num]))
				{
					return new EnumerableProxy((IList)this.idSigs[num]);
				}
			}
			return null;
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000ED528 File Offset: 0x000EC528
		public IEnumerable GetSignaturesOfType(int signatureType)
		{
			IList list = Platform.CreateArrayList();
			foreach (object obj in this.GetSignatures())
			{
				PgpSignature pgpSignature = (PgpSignature)obj;
				if (pgpSignature.SignatureType == signatureType)
				{
					list.Add(pgpSignature);
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000ED5A4 File Offset: 0x000EC5A4
		public IEnumerable GetSignatures()
		{
			IList list = this.subSigs;
			if (list == null)
			{
				list = Platform.CreateArrayList(this.keySigs);
				foreach (object obj in this.idSigs)
				{
					ICollection collection = (ICollection)obj;
					CollectionUtilities.AddRange(list, collection);
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000ED628 File Offset: 0x000EC628
		public IEnumerable GetKeySignatures()
		{
			IList list = this.subSigs;
			if (list == null)
			{
				list = Platform.CreateArrayList(this.keySigs);
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06002D03 RID: 11523 RVA: 0x000ED654 File Offset: 0x000EC654
		public PublicKeyPacket PublicKeyPacket
		{
			get
			{
				return this.publicPk;
			}
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000ED668 File Offset: 0x000EC668
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000ED688 File Offset: 0x000EC688
		public void Encode(Stream outStr)
		{
			BcpgOutputStream bcpgOutputStream = BcpgOutputStream.Wrap(outStr);
			bcpgOutputStream.WritePacket(this.publicPk);
			if (this.trustPk != null)
			{
				bcpgOutputStream.WritePacket(this.trustPk);
			}
			if (this.subSigs == null)
			{
				foreach (object obj in this.keySigs)
				{
					PgpSignature pgpSignature = (PgpSignature)obj;
					pgpSignature.Encode(bcpgOutputStream);
				}
				for (int num = 0; num != this.ids.Count; num++)
				{
					if (this.ids[num] is string)
					{
						string text = (string)this.ids[num];
						bcpgOutputStream.WritePacket(new UserIdPacket(text));
					}
					else
					{
						PgpUserAttributeSubpacketVector pgpUserAttributeSubpacketVector = (PgpUserAttributeSubpacketVector)this.ids[num];
						bcpgOutputStream.WritePacket(new UserAttributePacket(pgpUserAttributeSubpacketVector.ToSubpacketArray()));
					}
					if (this.idTrusts[num] != null)
					{
						bcpgOutputStream.WritePacket((ContainedPacket)this.idTrusts[num]);
					}
					foreach (object obj2 in ((IList)this.idSigs[num]))
					{
						PgpSignature pgpSignature2 = (PgpSignature)obj2;
						pgpSignature2.Encode(bcpgOutputStream);
					}
				}
				return;
			}
			foreach (object obj3 in this.subSigs)
			{
				PgpSignature pgpSignature3 = (PgpSignature)obj3;
				pgpSignature3.Encode(bcpgOutputStream);
			}
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000ED888 File Offset: 0x000EC888
		public bool IsRevoked()
		{
			int num = 0;
			bool flag = false;
			if (this.IsMasterKey)
			{
				while (!flag)
				{
					if (num >= this.keySigs.Count)
					{
						break;
					}
					if (((PgpSignature)this.keySigs[num++]).SignatureType == 32)
					{
						flag = true;
					}
				}
			}
			else
			{
				while (!flag && num < this.subSigs.Count)
				{
					if (((PgpSignature)this.subSigs[num++]).SignatureType == 40)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000ED908 File Offset: 0x000EC908
		public static PgpPublicKey AddCertification(PgpPublicKey key, string id, PgpSignature certification)
		{
			return PgpPublicKey.AddCert(key, id, certification);
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000ED920 File Offset: 0x000EC920
		public static PgpPublicKey AddCertification(PgpPublicKey key, PgpUserAttributeSubpacketVector userAttributes, PgpSignature certification)
		{
			return PgpPublicKey.AddCert(key, userAttributes, certification);
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000ED938 File Offset: 0x000EC938
		private static PgpPublicKey AddCert(PgpPublicKey key, object id, PgpSignature certification)
		{
			PgpPublicKey pgpPublicKey = new PgpPublicKey(key);
			IList list = null;
			for (int num = 0; num != pgpPublicKey.ids.Count; num++)
			{
				if (id.Equals(pgpPublicKey.ids[num]))
				{
					list = (IList)pgpPublicKey.idSigs[num];
				}
			}
			if (list != null)
			{
				list.Add(certification);
			}
			else
			{
				list = Platform.CreateArrayList();
				list.Add(certification);
				pgpPublicKey.ids.Add(id);
				pgpPublicKey.idTrusts.Add(null);
				pgpPublicKey.idSigs.Add(list);
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x000ED9D0 File Offset: 0x000EC9D0
		public static PgpPublicKey RemoveCertification(PgpPublicKey key, PgpUserAttributeSubpacketVector userAttributes)
		{
			return PgpPublicKey.RemoveCert(key, userAttributes);
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x000ED9E4 File Offset: 0x000EC9E4
		public static PgpPublicKey RemoveCertification(PgpPublicKey key, string id)
		{
			return PgpPublicKey.RemoveCert(key, id);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000ED9F8 File Offset: 0x000EC9F8
		private static PgpPublicKey RemoveCert(PgpPublicKey key, object id)
		{
			PgpPublicKey pgpPublicKey = new PgpPublicKey(key);
			bool flag = false;
			for (int i = 0; i < pgpPublicKey.ids.Count; i++)
			{
				if (id.Equals(pgpPublicKey.ids[i]))
				{
					flag = true;
					pgpPublicKey.ids.RemoveAt(i);
					pgpPublicKey.idTrusts.RemoveAt(i);
					pgpPublicKey.idSigs.RemoveAt(i);
				}
			}
			if (!flag)
			{
				return null;
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000EDA64 File Offset: 0x000ECA64
		public static PgpPublicKey RemoveCertification(PgpPublicKey key, string id, PgpSignature certification)
		{
			return PgpPublicKey.RemoveCert(key, id, certification);
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x000EDA7C File Offset: 0x000ECA7C
		public static PgpPublicKey RemoveCertification(PgpPublicKey key, PgpUserAttributeSubpacketVector userAttributes, PgpSignature certification)
		{
			return PgpPublicKey.RemoveCert(key, userAttributes, certification);
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x000EDA94 File Offset: 0x000ECA94
		private static PgpPublicKey RemoveCert(PgpPublicKey key, object id, PgpSignature certification)
		{
			PgpPublicKey pgpPublicKey = new PgpPublicKey(key);
			bool flag = false;
			for (int i = 0; i < pgpPublicKey.ids.Count; i++)
			{
				if (id.Equals(pgpPublicKey.ids[i]))
				{
					IList list = (IList)pgpPublicKey.idSigs[i];
					flag = list.Contains(certification);
					if (flag)
					{
						list.Remove(certification);
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x000EDB00 File Offset: 0x000ECB00
		public static PgpPublicKey AddCertification(PgpPublicKey key, PgpSignature certification)
		{
			if (key.IsMasterKey)
			{
				if (certification.SignatureType == 40)
				{
					throw new ArgumentException("signature type incorrect for master key revocation.");
				}
			}
			else if (certification.SignatureType == 32)
			{
				throw new ArgumentException("signature type incorrect for sub-key revocation.");
			}
			PgpPublicKey pgpPublicKey = new PgpPublicKey(key);
			if (pgpPublicKey.subSigs != null)
			{
				pgpPublicKey.subSigs.Add(certification);
			}
			else
			{
				pgpPublicKey.keySigs.Add(certification);
			}
			return pgpPublicKey;
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x000EDB6C File Offset: 0x000ECB6C
		public static PgpPublicKey RemoveCertification(PgpPublicKey key, PgpSignature certification)
		{
			PgpPublicKey pgpPublicKey = new PgpPublicKey(key);
			IList list = ((pgpPublicKey.subSigs != null) ? pgpPublicKey.subSigs : pgpPublicKey.keySigs);
			int num = list.IndexOf(certification);
			bool flag = num >= 0;
			if (flag)
			{
				list.RemoveAt(num);
			}
			else
			{
				foreach (object obj in key.GetUserIds())
				{
					string text = (string)obj;
					foreach (object obj2 in key.GetSignaturesForId(text))
					{
						if (certification == obj2)
						{
							flag = true;
							pgpPublicKey = PgpPublicKey.RemoveCertification(pgpPublicKey, text, certification);
						}
					}
				}
				if (!flag)
				{
					foreach (object obj3 in key.GetUserAttributes())
					{
						PgpUserAttributeSubpacketVector pgpUserAttributeSubpacketVector = (PgpUserAttributeSubpacketVector)obj3;
						foreach (object obj4 in key.GetSignaturesForUserAttribute(pgpUserAttributeSubpacketVector))
						{
							if (certification == obj4)
							{
								flag = true;
								pgpPublicKey = PgpPublicKey.RemoveCertification(pgpPublicKey, pgpUserAttributeSubpacketVector, certification);
							}
						}
					}
				}
			}
			return pgpPublicKey;
		}

		// Token: 0x04001699 RID: 5785
		private static readonly int[] MasterKeyCertificationTypes = new int[] { 19, 18, 17, 16 };

		// Token: 0x0400169A RID: 5786
		private long keyId;

		// Token: 0x0400169B RID: 5787
		private byte[] fingerprint;

		// Token: 0x0400169C RID: 5788
		private int keyStrength;

		// Token: 0x0400169D RID: 5789
		internal PublicKeyPacket publicPk;

		// Token: 0x0400169E RID: 5790
		internal TrustPacket trustPk;

		// Token: 0x0400169F RID: 5791
		internal IList keySigs = Platform.CreateArrayList();

		// Token: 0x040016A0 RID: 5792
		internal IList ids = Platform.CreateArrayList();

		// Token: 0x040016A1 RID: 5793
		internal IList idTrusts = Platform.CreateArrayList();

		// Token: 0x040016A2 RID: 5794
		internal IList idSigs = Platform.CreateArrayList();

		// Token: 0x040016A3 RID: 5795
		internal IList subSigs;
	}
}
