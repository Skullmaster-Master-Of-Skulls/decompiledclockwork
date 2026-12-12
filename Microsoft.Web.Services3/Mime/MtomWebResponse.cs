using System;
using System.IO;
using System.Net;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000EE RID: 238
	internal class MtomWebResponse : WebResponse
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x00020C74 File Offset: 0x0001FC74
		internal MtomWebResponse(WebResponse wrappedResponse)
		{
			this._base = wrappedResponse;
			ContentTypeParser contentTypeParser = new ContentTypeParser(this.RealContentType);
			if (contentTypeParser.Parameters.ContainsKey("start-info"))
			{
				this._shimContentType = contentTypeParser.Parameters["start-info"];
				return;
			}
			this._shimContentType = SoapHelper.Soap12.ContentType;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00020CD3 File Offset: 0x0001FCD3
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00020CDB File Offset: 0x0001FCDB
		public override string ContentType
		{
			get
			{
				return this._shimContentType;
			}
			set
			{
				this._base.ContentType = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00020CE9 File Offset: 0x0001FCE9
		public string RealContentType
		{
			get
			{
				return this._base.ContentType;
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00020CF6 File Offset: 0x0001FCF6
		public override void Close()
		{
			this._base.Close();
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00020D03 File Offset: 0x0001FD03
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00020D10 File Offset: 0x0001FD10
		public override long ContentLength
		{
			get
			{
				return this._base.ContentLength;
			}
			set
			{
				this._base.ContentLength = value;
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00020D1E File Offset: 0x0001FD1E
		public override Stream GetResponseStream()
		{
			return this._base.GetResponseStream();
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00020D2B File Offset: 0x0001FD2B
		public override WebHeaderCollection Headers
		{
			get
			{
				return this._base.Headers;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00020D38 File Offset: 0x0001FD38
		public override bool IsFromCache
		{
			get
			{
				return this._base.IsFromCache;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00020D45 File Offset: 0x0001FD45
		public override bool IsMutuallyAuthenticated
		{
			get
			{
				return this._base.IsMutuallyAuthenticated;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00020D52 File Offset: 0x0001FD52
		public override Uri ResponseUri
		{
			get
			{
				return this._base.ResponseUri;
			}
		}

		// Token: 0x040005E8 RID: 1512
		private WebResponse _base;

		// Token: 0x040005E9 RID: 1513
		private string _shimContentType;
	}
}
