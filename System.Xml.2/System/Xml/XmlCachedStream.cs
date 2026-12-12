using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000081 RID: 129
	internal class XmlCachedStream : MemoryStream
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x0001245C File Offset: 0x0001065C
		internal XmlCachedStream(Uri uri, Stream stream)
		{
			this.uri = uri;
			try
			{
				byte[] array = new byte[4096];
				int num;
				while ((num = stream.Read(array, 0, 4096)) > 0)
				{
					this.Write(array, 0, num);
				}
				base.Position = 0L;
			}
			finally
			{
				stream.Close();
			}
		}

		// Token: 0x040001F2 RID: 498
		private const int MoveBufferSize = 4096;

		// Token: 0x040001F3 RID: 499
		private Uri uri;
	}
}
