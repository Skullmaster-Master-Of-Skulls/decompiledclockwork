using System;

namespace System.Web.Compilation
{
	// Token: 0x02000811 RID: 2065
	internal class BuildResultCompileError : BuildResult
	{
		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x06006304 RID: 25348 RVA: 0x0015B4B7 File Offset: 0x001596B7
		internal HttpCompileException CompileException
		{
			get
			{
				return this._compileException;
			}
		}

		// Token: 0x06006305 RID: 25349 RVA: 0x0015B4BF File Offset: 0x001596BF
		internal BuildResultCompileError(VirtualPath virtualPath, HttpCompileException compileException)
		{
			base.VirtualPath = virtualPath;
			this._compileException = compileException;
		}

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x06006306 RID: 25350 RVA: 0x00007722 File Offset: 0x00005922
		internal override bool CacheToDisk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x06006307 RID: 25351 RVA: 0x0015B4D8 File Offset: 0x001596D8
		internal override DateTime MemoryCacheExpiration
		{
			get
			{
				return DateTime.UtcNow.AddSeconds(10.0);
			}
		}

		// Token: 0x0400336B RID: 13163
		private HttpCompileException _compileException;
	}
}
