using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000579 RID: 1401
	public class OcspResp
	{
		// Token: 0x06002BEF RID: 11247 RVA: 0x000E70C4 File Offset: 0x000E60C4
		public OcspResp(OcspResponse resp)
		{
			this.resp = resp;
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000E70E0 File Offset: 0x000E60E0
		public OcspResp(byte[] resp)
			: this(new Asn1InputStream(resp))
		{
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000E70FC File Offset: 0x000E60FC
		public OcspResp(Stream inStr)
			: this(new Asn1InputStream(inStr))
		{
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000E7118 File Offset: 0x000E6118
		private OcspResp(Asn1InputStream aIn)
		{
			try
			{
				this.resp = OcspResponse.GetInstance(aIn.ReadObject());
			}
			catch (Exception ex)
			{
				throw new IOException("malformed response: " + ex.Message, ex);
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000E7174 File Offset: 0x000E6174
		public int Status
		{
			get
			{
				return this.resp.ResponseStatus.Value.IntValue;
			}
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000E7198 File Offset: 0x000E6198
		public object GetResponseObject()
		{
			ResponseBytes responseBytes = this.resp.ResponseBytes;
			if (responseBytes == null)
			{
				return null;
			}
			if (responseBytes.ResponseType.Equals(OcspObjectIdentifiers.PkixOcspBasic))
			{
				try
				{
					return new BasicOcspResp(BasicOcspResponse.GetInstance(Asn1Object.FromByteArray(responseBytes.Response.GetOctets())));
				}
				catch (Exception ex)
				{
					throw new OcspException("problem decoding object: " + ex, ex);
				}
			}
			return responseBytes.Response;
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000E721C File Offset: 0x000E621C
		public byte[] GetEncoded()
		{
			return this.resp.GetEncoded();
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000E7234 File Offset: 0x000E6234
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			OcspResp ocspResp = obj as OcspResp;
			return ocspResp != null && this.resp.Equals(ocspResp.resp);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000E7264 File Offset: 0x000E6264
		public override int GetHashCode()
		{
			return this.resp.GetHashCode();
		}

		// Token: 0x0400160D RID: 5645
		private OcspResponse resp;
	}
}
