using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000576 RID: 1398
	public class OcspReq : X509ExtensionBase
	{
		// Token: 0x06002BD0 RID: 11216 RVA: 0x000E67F8 File Offset: 0x000E57F8
		public OcspReq(OcspRequest req)
		{
			this.req = req;
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000E6814 File Offset: 0x000E5814
		public OcspReq(byte[] req)
			: this(new Asn1InputStream(req))
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000E6830 File Offset: 0x000E5830
		public OcspReq(Stream inStr)
			: this(new Asn1InputStream(inStr))
		{
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000E684C File Offset: 0x000E584C
		private OcspReq(Asn1InputStream aIn)
		{
			try
			{
				this.req = OcspRequest.GetInstance(aIn.ReadObject());
			}
			catch (ArgumentException ex)
			{
				throw new IOException("malformed request: " + ex.Message);
			}
			catch (InvalidCastException ex2)
			{
				throw new IOException("malformed request: " + ex2.Message);
			}
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000E68D4 File Offset: 0x000E58D4
		public byte[] GetTbsRequest()
		{
			byte[] encoded;
			try
			{
				encoded = this.req.TbsRequest.GetEncoded();
			}
			catch (IOException ex)
			{
				throw new OcspException("problem encoding tbsRequest", ex);
			}
			return encoded;
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002BD5 RID: 11221 RVA: 0x000E6920 File Offset: 0x000E5920
		public int Version
		{
			get
			{
				return this.req.TbsRequest.Version.Value.IntValue + 1;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000E694C File Offset: 0x000E594C
		public GeneralName RequestorName
		{
			get
			{
				return GeneralName.GetInstance(this.req.TbsRequest.RequestorName);
			}
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000E6970 File Offset: 0x000E5970
		public Req[] GetRequestList()
		{
			Asn1Sequence requestList = this.req.TbsRequest.RequestList;
			Req[] array = new Req[requestList.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = new Req(Request.GetInstance(requestList[num]));
			}
			return array;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000E69C0 File Offset: 0x000E59C0
		public X509Extensions RequestExtensions
		{
			get
			{
				return X509Extensions.GetInstance(this.req.TbsRequest.RequestExtensions);
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000E69E4 File Offset: 0x000E59E4
		protected override X509Extensions GetX509Extensions()
		{
			return this.RequestExtensions;
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000E69F8 File Offset: 0x000E59F8
		public string SignatureAlgOid
		{
			get
			{
				if (!this.IsSigned)
				{
					return null;
				}
				return this.req.OptionalSignature.SignatureAlgorithm.Algorithm.Id;
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000E6A2C File Offset: 0x000E5A2C
		public byte[] GetSignature()
		{
			if (!this.IsSigned)
			{
				return null;
			}
			return this.req.OptionalSignature.GetSignatureOctets();
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000E6A54 File Offset: 0x000E5A54
		private IList GetCertList()
		{
			IList list = Platform.CreateArrayList();
			Asn1Sequence certs = this.req.OptionalSignature.Certs;
			if (certs != null)
			{
				foreach (object obj in certs)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					try
					{
						list.Add(new X509CertificateParser().ReadCertificate(asn1Encodable.GetEncoded()));
					}
					catch (Exception ex)
					{
						throw new OcspException("can't re-encode certificate!", ex);
					}
				}
			}
			return list;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000E6B10 File Offset: 0x000E5B10
		public X509Certificate[] GetCerts()
		{
			if (!this.IsSigned)
			{
				return null;
			}
			IList certList = this.GetCertList();
			X509Certificate[] array = new X509Certificate[certList.Count];
			for (int i = 0; i < certList.Count; i++)
			{
				array[i] = (X509Certificate)certList[i];
			}
			return array;
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000E6B5C File Offset: 0x000E5B5C
		public IX509Store GetCertificates(string type)
		{
			if (!this.IsSigned)
			{
				return null;
			}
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000E6BBC File Offset: 0x000E5BBC
		public bool IsSigned
		{
			get
			{
				return this.req.OptionalSignature != null;
			}
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000E6BDC File Offset: 0x000E5BDC
		public bool Verify(AsymmetricKeyParameter publicKey)
		{
			if (!this.IsSigned)
			{
				throw new OcspException("attempt to Verify signature on unsigned object");
			}
			bool flag;
			try
			{
				ISigner signer = SignerUtilities.GetSigner(this.SignatureAlgOid);
				signer.Init(false, publicKey);
				byte[] encoded = this.req.TbsRequest.GetEncoded();
				signer.BlockUpdate(encoded, 0, encoded.Length);
				flag = signer.VerifySignature(this.GetSignature());
			}
			catch (Exception ex)
			{
				throw new OcspException("exception processing sig: " + ex, ex);
			}
			return flag;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000E6C6C File Offset: 0x000E5C6C
		public byte[] GetEncoded()
		{
			return this.req.GetEncoded();
		}

		// Token: 0x04001607 RID: 5639
		private OcspRequest req;
	}
}
