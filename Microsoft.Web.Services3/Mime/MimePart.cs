using System;
using System.IO;
using Microsoft.Web.Services3.Utilities;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E8 RID: 232
	internal abstract class MimePart
	{
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x0001FE84 File Offset: 0x0001EE84
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x0001FE8C File Offset: 0x0001EE8C
		public string ContentId
		{
			get
			{
				return this._contentId;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001FE94 File Offset: 0x0001EE94
		public string ContentTransferEncoding
		{
			get
			{
				return this._contentTransferEncoding;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x0001FE9C File Offset: 0x0001EE9C
		public Stream Contents
		{
			get
			{
				return this._contents;
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0001FEB8 File Offset: 0x0001EEB8
		public virtual void SerializeContentsToMemory()
		{
			if (this._contents is MemoryStream)
			{
				return;
			}
			MemoryStream memoryStream = null;
			try
			{
				memoryStream = IOHelper.ReadIntoMemoryStream(this._contents);
				if (memoryStream.Length == 0L)
				{
					memoryStream = MimePart.EmptyMemoryStream;
				}
				else
				{
					memoryStream = new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length, false);
				}
			}
			finally
			{
				this._contents.Close();
				this._contents = memoryStream;
			}
		}

		// Token: 0x040005C7 RID: 1479
		protected string _contentType;

		// Token: 0x040005C8 RID: 1480
		protected string _contentId;

		// Token: 0x040005C9 RID: 1481
		protected string _contentTransferEncoding = "binary";

		// Token: 0x040005CA RID: 1482
		protected Stream _contents;

		// Token: 0x040005CB RID: 1483
		private static MemoryStream EmptyMemoryStream = new MemoryStream(new byte[0], 0, 0, false, false);
	}
}
