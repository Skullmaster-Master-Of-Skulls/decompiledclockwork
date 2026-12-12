using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000039 RID: 57
	public class ResponseProcessingException : ApplicationException
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x0000835A File Offset: 0x0000735A
		public ResponseProcessingException(string s, Exception innerException, SoapEnvelope response)
			: base(s, innerException)
		{
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			this._response = response;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00008379 File Offset: 0x00007379
		public SoapEnvelope Response
		{
			get
			{
				return this._response;
			}
		}

		// Token: 0x0400036E RID: 878
		private SoapEnvelope _response;
	}
}
