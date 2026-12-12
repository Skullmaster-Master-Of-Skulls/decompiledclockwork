using System;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000BD RID: 189
	internal class InvalidContentTypeException : Exception
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x00035CF0 File Offset: 0x00033EF0
		internal InvalidContentTypeException(string message, string contentType)
			: base(message)
		{
			this.contentType = contentType;
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00035D00 File Offset: 0x00033F00
		internal string ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x0400049E RID: 1182
		private string contentType;
	}
}
