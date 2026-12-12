using System;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x02000104 RID: 260
	internal class XopMimeContentType : ContentTypeParser
	{
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x000243F3 File Offset: 0x000233F3
		public string Boundary
		{
			get
			{
				return this._boundary;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x000243FB File Offset: 0x000233FB
		public string StartId
		{
			get
			{
				return this._startId;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x00024403 File Offset: 0x00023403
		public string StartInfo
		{
			get
			{
				return this._startInfo;
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002440C File Offset: 0x0002340C
		public XopMimeContentType(string contentType)
			: base(contentType)
		{
			if (base.Base != "multipart/related")
			{
				throw new XopDocumentException(SR.GetString("WSE1611", new object[] { contentType }));
			}
			if (!base.Parameters.ContainsKey("boundary"))
			{
				throw new XopDocumentException(SR.GetString("WSE1612", new object[] { contentType, "boundary" }));
			}
			if (!base.Parameters.ContainsKey("type"))
			{
				throw new XopDocumentException(SR.GetString("WSE1612", new object[] { contentType, "type" }));
			}
			if (!base.Parameters.ContainsKey("start-info"))
			{
				throw new XopDocumentException(SR.GetString("WSE1612", new object[] { contentType, "start-info" }));
			}
			this._boundary = base.Parameters["boundary"];
			if (base.Parameters.ContainsKey("start"))
			{
				this._startId = base.Parameters["start"];
			}
			this._startInfo = base.Parameters["start-info"];
		}

		// Token: 0x04000643 RID: 1603
		private string _boundary;

		// Token: 0x04000644 RID: 1604
		private string _startId;

		// Token: 0x04000645 RID: 1605
		private string _startInfo;
	}
}
