using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046E RID: 1134
	public class SecurityParameters
	{
		// Token: 0x06001E10 RID: 7696 RVA: 0x0009E9F8 File Offset: 0x0009D9F8
		internal virtual void Clear()
		{
			if (this.masterSecret != null)
			{
				Arrays.Fill(this.masterSecret, 0);
				this.masterSecret = null;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x0009EA20 File Offset: 0x0009DA20
		public virtual int Entity
		{
			get
			{
				return this.entity;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x0009EA34 File Offset: 0x0009DA34
		public virtual int CipherSuite
		{
			get
			{
				return this.cipherSuite;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x0009EA48 File Offset: 0x0009DA48
		public byte CompressionAlgorithm
		{
			get
			{
				return this.compressionAlgorithm;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x0009EA5C File Offset: 0x0009DA5C
		public virtual int PrfAlgorithm
		{
			get
			{
				return this.prfAlgorithm;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x0009EA70 File Offset: 0x0009DA70
		public virtual int VerifyDataLength
		{
			get
			{
				return this.verifyDataLength;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x0009EA84 File Offset: 0x0009DA84
		public virtual byte[] MasterSecret
		{
			get
			{
				return this.masterSecret;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x0009EA98 File Offset: 0x0009DA98
		public virtual byte[] ClientRandom
		{
			get
			{
				return this.clientRandom;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x0009EAAC File Offset: 0x0009DAAC
		public virtual byte[] ServerRandom
		{
			get
			{
				return this.serverRandom;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x0009EAC0 File Offset: 0x0009DAC0
		public virtual byte[] SessionHash
		{
			get
			{
				return this.sessionHash;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x0009EAD4 File Offset: 0x0009DAD4
		public virtual byte[] PskIdentity
		{
			get
			{
				return this.pskIdentity;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x0009EAE8 File Offset: 0x0009DAE8
		public virtual byte[] SrpIdentity
		{
			get
			{
				return this.srpIdentity;
			}
		}

		// Token: 0x04001392 RID: 5010
		internal int entity = -1;

		// Token: 0x04001393 RID: 5011
		internal int cipherSuite = -1;

		// Token: 0x04001394 RID: 5012
		internal byte compressionAlgorithm = 0;

		// Token: 0x04001395 RID: 5013
		internal int prfAlgorithm = -1;

		// Token: 0x04001396 RID: 5014
		internal int verifyDataLength = -1;

		// Token: 0x04001397 RID: 5015
		internal byte[] masterSecret = null;

		// Token: 0x04001398 RID: 5016
		internal byte[] clientRandom = null;

		// Token: 0x04001399 RID: 5017
		internal byte[] serverRandom = null;

		// Token: 0x0400139A RID: 5018
		internal byte[] sessionHash = null;

		// Token: 0x0400139B RID: 5019
		internal byte[] pskIdentity = null;

		// Token: 0x0400139C RID: 5020
		internal byte[] srpIdentity = null;

		// Token: 0x0400139D RID: 5021
		internal short maxFragmentLength = -1;

		// Token: 0x0400139E RID: 5022
		internal bool truncatedHMac = false;

		// Token: 0x0400139F RID: 5023
		internal bool encryptThenMac = false;

		// Token: 0x040013A0 RID: 5024
		internal bool extendedMasterSecret = false;
	}
}
