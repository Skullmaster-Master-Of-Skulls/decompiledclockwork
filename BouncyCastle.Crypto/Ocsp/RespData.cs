using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x0200057F RID: 1407
	public class RespData : X509ExtensionBase
	{
		// Token: 0x06002C06 RID: 11270 RVA: 0x000E791C File Offset: 0x000E691C
		public RespData(ResponseData data)
		{
			this.data = data;
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x000E7938 File Offset: 0x000E6938
		public int Version
		{
			get
			{
				return this.data.Version.Value.IntValue + 1;
			}
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000E795C File Offset: 0x000E695C
		public RespID GetResponderId()
		{
			return new RespID(this.data.ResponderID);
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x000E797C File Offset: 0x000E697C
		public DateTime ProducedAt
		{
			get
			{
				return this.data.ProducedAt.ToDateTime();
			}
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x000E799C File Offset: 0x000E699C
		public SingleResp[] GetResponses()
		{
			Asn1Sequence responses = this.data.Responses;
			SingleResp[] array = new SingleResp[responses.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = new SingleResp(SingleResponse.GetInstance(responses[num]));
			}
			return array;
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x000E79E4 File Offset: 0x000E69E4
		public X509Extensions ResponseExtensions
		{
			get
			{
				return this.data.ResponseExtensions;
			}
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000E79FC File Offset: 0x000E69FC
		protected override X509Extensions GetX509Extensions()
		{
			return this.ResponseExtensions;
		}

		// Token: 0x0400161E RID: 5662
		internal readonly ResponseData data;
	}
}
