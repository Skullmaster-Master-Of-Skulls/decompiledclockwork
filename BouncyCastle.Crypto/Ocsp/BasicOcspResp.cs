using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000570 RID: 1392
	public class BasicOcspResp : X509ExtensionBase
	{
		// Token: 0x06002B9C RID: 11164 RVA: 0x000E5C50 File Offset: 0x000E4C50
		public BasicOcspResp(BasicOcspResponse resp)
		{
			this.resp = resp;
			this.data = resp.TbsResponseData;
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000E5C78 File Offset: 0x000E4C78
		public byte[] GetTbsResponseData()
		{
			byte[] derEncoded;
			try
			{
				derEncoded = this.data.GetDerEncoded();
			}
			catch (IOException ex)
			{
				throw new OcspException("problem encoding tbsResponseData", ex);
			}
			return derEncoded;
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x000E5CC0 File Offset: 0x000E4CC0
		public int Version
		{
			get
			{
				return this.data.Version.Value.IntValue + 1;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x000E5CE4 File Offset: 0x000E4CE4
		public RespID ResponderId
		{
			get
			{
				return new RespID(this.data.ResponderID);
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x000E5D04 File Offset: 0x000E4D04
		public DateTime ProducedAt
		{
			get
			{
				return this.data.ProducedAt.ToDateTime();
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002BA1 RID: 11169 RVA: 0x000E5D24 File Offset: 0x000E4D24
		public SingleResp[] Responses
		{
			get
			{
				Asn1Sequence responses = this.data.Responses;
				SingleResp[] array = new SingleResp[responses.Count];
				for (int num = 0; num != array.Length; num++)
				{
					array[num] = new SingleResp(SingleResponse.GetInstance(responses[num]));
				}
				return array;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x000E5D6C File Offset: 0x000E4D6C
		public X509Extensions ResponseExtensions
		{
			get
			{
				return this.data.ResponseExtensions;
			}
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000E5D84 File Offset: 0x000E4D84
		protected override X509Extensions GetX509Extensions()
		{
			return this.ResponseExtensions;
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x000E5D98 File Offset: 0x000E4D98
		public string SignatureAlgName
		{
			get
			{
				return OcspUtilities.GetAlgorithmName(this.resp.SignatureAlgorithm.Algorithm);
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x000E5DBC File Offset: 0x000E4DBC
		public string SignatureAlgOid
		{
			get
			{
				return this.resp.SignatureAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000E5DE0 File Offset: 0x000E4DE0
		[Obsolete("RespData class is no longer required as all functionality is available on this class")]
		public RespData GetResponseData()
		{
			return new RespData(this.data);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000E5DF8 File Offset: 0x000E4DF8
		public byte[] GetSignature()
		{
			return this.resp.GetSignatureOctets();
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000E5E10 File Offset: 0x000E4E10
		private IList GetCertList()
		{
			IList list = Platform.CreateArrayList();
			Asn1Sequence certs = this.resp.Certs;
			if (certs != null)
			{
				foreach (object obj in certs)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					try
					{
						list.Add(new X509CertificateParser().ReadCertificate(asn1Encodable.GetEncoded()));
					}
					catch (IOException ex)
					{
						throw new OcspException("can't re-encode certificate!", ex);
					}
					catch (CertificateException ex2)
					{
						throw new OcspException("can't re-encode certificate!", ex2);
					}
				}
			}
			return list;
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000E5EEC File Offset: 0x000E4EEC
		public X509Certificate[] GetCerts()
		{
			IList certList = this.GetCertList();
			X509Certificate[] array = new X509Certificate[certList.Count];
			for (int i = 0; i < certList.Count; i++)
			{
				array[i] = (X509Certificate)certList[i];
			}
			return array;
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000E5F30 File Offset: 0x000E4F30
		public IX509Store GetCertificates(string type)
		{
			IX509Store ix509Store;
			try
			{
				ix509Store = X509StoreFactory.Create("Certificate/" + type, new X509CollectionStoreParameters(this.GetCertList()));
			}
			catch (Exception ex)
			{
				throw new OcspException("can't setup the CertStore", ex);
			}
			return ix509Store;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000E5F88 File Offset: 0x000E4F88
		public bool Verify(AsymmetricKeyParameter publicKey)
		{
			bool flag;
			try
			{
				ISigner signer = SignerUtilities.GetSigner(this.SignatureAlgName);
				signer.Init(false, publicKey);
				byte[] derEncoded = this.data.GetDerEncoded();
				signer.BlockUpdate(derEncoded, 0, derEncoded.Length);
				flag = signer.VerifySignature(this.GetSignature());
			}
			catch (Exception ex)
			{
				throw new OcspException("exception processing sig: " + ex, ex);
			}
			return flag;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000E6000 File Offset: 0x000E5000
		public byte[] GetEncoded()
		{
			return this.resp.GetEncoded();
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000E6018 File Offset: 0x000E5018
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			BasicOcspResp basicOcspResp = obj as BasicOcspResp;
			return basicOcspResp != null && this.resp.Equals(basicOcspResp.resp);
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000E6048 File Offset: 0x000E5048
		public override int GetHashCode()
		{
			return this.resp.GetHashCode();
		}

		// Token: 0x040015FA RID: 5626
		private readonly BasicOcspResponse resp;

		// Token: 0x040015FB RID: 5627
		private readonly ResponseData data;
	}
}
