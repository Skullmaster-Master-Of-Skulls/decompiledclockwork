using System;
using System.Collections.Generic;

namespace System.Web.Compilation
{
	/// <summary>Contains values passed to the ASP.NET compiler during precompilation.</summary>
	// Token: 0x02000828 RID: 2088
	[Serializable]
	public class ClientBuildManagerParameter
	{
		/// <summary>Gets or sets excluded virtual paths.</summary>
		/// <returns>Excluded virtual paths.</returns>
		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x060063A7 RID: 25511 RVA: 0x0015D2FC File Offset: 0x0015B4FC
		public List<string> ExcludedVirtualPaths
		{
			get
			{
				if (this._excludedVirtualPaths == null)
				{
					this._excludedVirtualPaths = new List<string>();
				}
				return this._excludedVirtualPaths;
			}
		}

		/// <summary>Gets or sets the flags that determine precompilation behavior.</summary>
		/// <returns>The <see cref="T:System.Web.Compilation.PrecompilationFlags" /> for a client build.</returns>
		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x060063A8 RID: 25512 RVA: 0x0015D317 File Offset: 0x0015B517
		// (set) Token: 0x060063A9 RID: 25513 RVA: 0x0015D31F File Offset: 0x0015B51F
		public PrecompilationFlags PrecompilationFlags
		{
			get
			{
				return this._precompilationFlags;
			}
			set
			{
				this._precompilationFlags = value;
			}
		}

		/// <summary>Gets or sets the key file used during compilation.</summary>
		/// <returns>A <see cref="T:System.String" /> of the value for the key file.</returns>
		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x060063AA RID: 25514 RVA: 0x0015D328 File Offset: 0x0015B528
		// (set) Token: 0x060063AB RID: 25515 RVA: 0x0015D330 File Offset: 0x0015B530
		public string StrongNameKeyFile
		{
			get
			{
				return this._strongNameKeyFile;
			}
			set
			{
				this._strongNameKeyFile = value;
			}
		}

		/// <summary>Gets or sets the key container used during compilation.</summary>
		/// <returns>A <see cref="T:System.String" /> of the value for the key container.</returns>
		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x060063AC RID: 25516 RVA: 0x0015D339 File Offset: 0x0015B539
		// (set) Token: 0x060063AD RID: 25517 RVA: 0x0015D341 File Offset: 0x0015B541
		public string StrongNameKeyContainer
		{
			get
			{
				return this._strongNameKeyContainer;
			}
			set
			{
				this._strongNameKeyContainer = value;
			}
		}

		// Token: 0x0400339F RID: 13215
		private string _strongNameKeyFile;

		// Token: 0x040033A0 RID: 13216
		private string _strongNameKeyContainer;

		// Token: 0x040033A1 RID: 13217
		private PrecompilationFlags _precompilationFlags;

		// Token: 0x040033A2 RID: 13218
		private List<string> _excludedVirtualPaths;
	}
}
