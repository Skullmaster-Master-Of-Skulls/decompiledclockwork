using System;
using System.Collections;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000599 RID: 1433
	public class PgpKeyRingGenerator
	{
		// Token: 0x06002C9C RID: 11420 RVA: 0x000EB638 File Offset: 0x000EA638
		[Obsolete("Use version taking an explicit 'useSha1' parameter instead")]
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, masterKey, id, encAlgorithm, passPhrase, false, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x000EB65C File Offset: 0x000EA65C
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, masterKey, id, encAlgorithm, false, passPhrase, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x000EB680 File Offset: 0x000EA680
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, bool utf8PassPhrase, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, masterKey, id, encAlgorithm, PgpUtilities.EncodePassPhrase(passPhrase, utf8PassPhrase), useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x000EB6AC File Offset: 0x000EA6AC
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, byte[] rawPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
		{
			this.keys = Platform.CreateArrayList();
			base..ctor();
			this.certificationLevel = certificationLevel;
			this.masterKey = masterKey;
			this.id = id;
			this.encAlgorithm = encAlgorithm;
			this.rawPassPhrase = rawPassPhrase;
			this.useSha1 = useSha1;
			this.hashedPacketVector = hashedPackets;
			this.unhashedPacketVector = unhashedPackets;
			this.rand = rand;
			this.keys.Add(new PgpSecretKey(certificationLevel, masterKey, id, encAlgorithm, rawPassPhrase, false, useSha1, hashedPackets, unhashedPackets, rand));
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x000EB730 File Offset: 0x000EA730
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, masterKey, id, encAlgorithm, hashAlgorithm, false, passPhrase, useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000EB758 File Offset: 0x000EA758
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, bool utf8PassPhrase, char[] passPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
			: this(certificationLevel, masterKey, id, encAlgorithm, hashAlgorithm, PgpUtilities.EncodePassPhrase(passPhrase, utf8PassPhrase), useSha1, hashedPackets, unhashedPackets, rand)
		{
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000EB784 File Offset: 0x000EA784
		public PgpKeyRingGenerator(int certificationLevel, PgpKeyPair masterKey, string id, SymmetricKeyAlgorithmTag encAlgorithm, HashAlgorithmTag hashAlgorithm, byte[] rawPassPhrase, bool useSha1, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, SecureRandom rand)
		{
			this.keys = Platform.CreateArrayList();
			base..ctor();
			this.certificationLevel = certificationLevel;
			this.masterKey = masterKey;
			this.id = id;
			this.encAlgorithm = encAlgorithm;
			this.rawPassPhrase = rawPassPhrase;
			this.useSha1 = useSha1;
			this.hashedPacketVector = hashedPackets;
			this.unhashedPacketVector = unhashedPackets;
			this.rand = rand;
			this.hashAlgorithm = hashAlgorithm;
			this.keys.Add(new PgpSecretKey(certificationLevel, masterKey, id, encAlgorithm, hashAlgorithm, rawPassPhrase, false, useSha1, hashedPackets, unhashedPackets, rand));
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x000EB814 File Offset: 0x000EA814
		public void AddSubKey(PgpKeyPair keyPair)
		{
			this.AddSubKey(keyPair, this.hashedPacketVector, this.unhashedPacketVector);
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x000EB834 File Offset: 0x000EA834
		public void AddSubKey(PgpKeyPair keyPair, HashAlgorithmTag hashAlgorithm)
		{
			this.AddSubKey(keyPair, this.hashedPacketVector, this.unhashedPacketVector, hashAlgorithm);
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x000EB858 File Offset: 0x000EA858
		public void AddSubKey(PgpKeyPair keyPair, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets)
		{
			try
			{
				PgpSignatureGenerator pgpSignatureGenerator = new PgpSignatureGenerator(this.masterKey.PublicKey.Algorithm, HashAlgorithmTag.Sha1);
				pgpSignatureGenerator.InitSign(24, this.masterKey.PrivateKey);
				pgpSignatureGenerator.SetHashedSubpackets(hashedPackets);
				pgpSignatureGenerator.SetUnhashedSubpackets(unhashedPackets);
				IList list = Platform.CreateArrayList();
				list.Add(pgpSignatureGenerator.GenerateCertification(this.masterKey.PublicKey, keyPair.PublicKey));
				this.keys.Add(new PgpSecretKey(keyPair.PrivateKey, new PgpPublicKey(keyPair.PublicKey, null, list), this.encAlgorithm, this.rawPassPhrase, false, this.useSha1, this.rand, false));
			}
			catch (PgpException ex)
			{
				throw ex;
			}
			catch (Exception ex2)
			{
				throw new PgpException("exception adding subkey: ", ex2);
			}
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000EB948 File Offset: 0x000EA948
		public void AddSubKey(PgpKeyPair keyPair, PgpSignatureSubpacketVector hashedPackets, PgpSignatureSubpacketVector unhashedPackets, HashAlgorithmTag hashAlgorithm)
		{
			try
			{
				PgpSignatureGenerator pgpSignatureGenerator = new PgpSignatureGenerator(this.masterKey.PublicKey.Algorithm, hashAlgorithm);
				pgpSignatureGenerator.InitSign(24, this.masterKey.PrivateKey);
				pgpSignatureGenerator.SetHashedSubpackets(hashedPackets);
				pgpSignatureGenerator.SetUnhashedSubpackets(unhashedPackets);
				IList list = Platform.CreateArrayList();
				list.Add(pgpSignatureGenerator.GenerateCertification(this.masterKey.PublicKey, keyPair.PublicKey));
				this.keys.Add(new PgpSecretKey(keyPair.PrivateKey, new PgpPublicKey(keyPair.PublicKey, null, list), this.encAlgorithm, this.rawPassPhrase, false, this.useSha1, this.rand, false));
			}
			catch (PgpException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new PgpException("exception adding subkey: ", ex);
			}
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x000EBA38 File Offset: 0x000EAA38
		public PgpSecretKeyRing GenerateSecretKeyRing()
		{
			return new PgpSecretKeyRing(this.keys);
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000EBA50 File Offset: 0x000EAA50
		public PgpPublicKeyRing GeneratePublicKeyRing()
		{
			IList list = Platform.CreateArrayList();
			IEnumerator enumerator = this.keys.GetEnumerator();
			enumerator.MoveNext();
			PgpSecretKey pgpSecretKey = (PgpSecretKey)enumerator.Current;
			list.Add(pgpSecretKey.PublicKey);
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				pgpSecretKey = (PgpSecretKey)obj;
				PgpPublicKey pgpPublicKey = new PgpPublicKey(pgpSecretKey.PublicKey);
				pgpPublicKey.publicPk = new PublicSubkeyPacket(pgpPublicKey.Algorithm, pgpPublicKey.CreationTime, pgpPublicKey.publicPk.Key);
				list.Add(pgpPublicKey);
			}
			return new PgpPublicKeyRing(list);
		}

		// Token: 0x04001678 RID: 5752
		private IList keys;

		// Token: 0x04001679 RID: 5753
		private string id;

		// Token: 0x0400167A RID: 5754
		private SymmetricKeyAlgorithmTag encAlgorithm;

		// Token: 0x0400167B RID: 5755
		private HashAlgorithmTag hashAlgorithm;

		// Token: 0x0400167C RID: 5756
		private int certificationLevel;

		// Token: 0x0400167D RID: 5757
		private byte[] rawPassPhrase;

		// Token: 0x0400167E RID: 5758
		private bool useSha1;

		// Token: 0x0400167F RID: 5759
		private PgpKeyPair masterKey;

		// Token: 0x04001680 RID: 5760
		private PgpSignatureSubpacketVector hashedPacketVector;

		// Token: 0x04001681 RID: 5761
		private PgpSignatureSubpacketVector unhashedPacketVector;

		// Token: 0x04001682 RID: 5762
		private SecureRandom rand;
	}
}
