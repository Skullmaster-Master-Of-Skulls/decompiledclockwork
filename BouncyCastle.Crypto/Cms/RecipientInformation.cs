using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000288 RID: 648
	public abstract class RecipientInformation
	{
		// Token: 0x06000FC8 RID: 4040 RVA: 0x0003F8C4 File Offset: 0x0003E8C4
		internal RecipientInformation(AlgorithmIdentifier keyEncAlg, CmsSecureReadable secureReadable)
		{
			this.keyEncAlg = keyEncAlg;
			this.secureReadable = secureReadable;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0003F8F0 File Offset: 0x0003E8F0
		internal string GetContentAlgorithmName()
		{
			AlgorithmIdentifier algorithm = this.secureReadable.Algorithm;
			return algorithm.Algorithm.Id;
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0003F914 File Offset: 0x0003E914
		public RecipientID RecipientID
		{
			get
			{
				return this.rid;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0003F928 File Offset: 0x0003E928
		public AlgorithmIdentifier KeyEncryptionAlgorithmID
		{
			get
			{
				return this.keyEncAlg;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0003F93C File Offset: 0x0003E93C
		public string KeyEncryptionAlgOid
		{
			get
			{
				return this.keyEncAlg.Algorithm.Id;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0003F95C File Offset: 0x0003E95C
		public Asn1Object KeyEncryptionAlgParams
		{
			get
			{
				Asn1Encodable parameters = this.keyEncAlg.Parameters;
				if (parameters != null)
				{
					return parameters.ToAsn1Object();
				}
				return null;
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0003F980 File Offset: 0x0003E980
		internal CmsTypedStream GetContentFromSessionKey(KeyParameter sKey)
		{
			CmsReadable readable = this.secureReadable.GetReadable(sKey);
			CmsTypedStream cmsTypedStream;
			try
			{
				cmsTypedStream = new CmsTypedStream(readable.GetInputStream());
			}
			catch (IOException ex)
			{
				throw new CmsException("error getting .", ex);
			}
			return cmsTypedStream;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0003F9D4 File Offset: 0x0003E9D4
		public byte[] GetContent(ICipherParameters key)
		{
			byte[] array;
			try
			{
				array = CmsUtilities.StreamToByteArray(this.GetContentStream(key).ContentStream);
			}
			catch (IOException ex)
			{
				throw new Exception("unable to parse internal stream: " + ex);
			}
			return array;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0003FA24 File Offset: 0x0003EA24
		public byte[] GetMac()
		{
			if (this.resultMac == null)
			{
				object cryptoObject = this.secureReadable.CryptoObject;
				if (cryptoObject is IMac)
				{
					this.resultMac = MacUtilities.DoFinal((IMac)cryptoObject);
				}
			}
			return Arrays.Clone(this.resultMac);
		}

		// Token: 0x06000FD1 RID: 4049
		public abstract CmsTypedStream GetContentStream(ICipherParameters key);

		// Token: 0x040009CC RID: 2508
		internal RecipientID rid = new RecipientID();

		// Token: 0x040009CD RID: 2509
		internal AlgorithmIdentifier keyEncAlg;

		// Token: 0x040009CE RID: 2510
		internal CmsSecureReadable secureReadable;

		// Token: 0x040009CF RID: 2511
		private byte[] resultMac;
	}
}
