using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000271 RID: 625
	public class CmsProcessableInputStream : CmsProcessable, CmsReadable
	{
		// Token: 0x06000F06 RID: 3846 RVA: 0x0003B3AC File Offset: 0x0003A3AC
		public CmsProcessableInputStream(Stream input)
		{
			this.input = input;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0003B3D0 File Offset: 0x0003A3D0
		public virtual Stream GetInputStream()
		{
			this.CheckSingleUsage();
			return this.input;
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0003B3EC File Offset: 0x0003A3EC
		public virtual void Write(Stream output)
		{
			this.CheckSingleUsage();
			Streams.PipeAll(this.input, output);
			Platform.Dispose(this.input);
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0003B418 File Offset: 0x0003A418
		[Obsolete]
		public virtual object GetContent()
		{
			return this.GetInputStream();
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0003B42C File Offset: 0x0003A42C
		protected virtual void CheckSingleUsage()
		{
			lock (this)
			{
				if (this.used)
				{
					throw new InvalidOperationException("CmsProcessableInputStream can only be used once");
				}
				this.used = true;
			}
		}

		// Token: 0x04000963 RID: 2403
		private readonly Stream input;

		// Token: 0x04000964 RID: 2404
		private bool used = false;
	}
}
