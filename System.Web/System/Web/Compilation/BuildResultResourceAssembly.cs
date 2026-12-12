using System;
using System.Reflection;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000816 RID: 2070
	internal class BuildResultResourceAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x0600632C RID: 25388 RVA: 0x0015B4FB File Offset: 0x001596FB
		internal BuildResultResourceAssembly()
		{
		}

		// Token: 0x0600632D RID: 25389 RVA: 0x0015B96C File Offset: 0x00159B6C
		internal BuildResultResourceAssembly(Assembly a)
			: base(a)
		{
		}

		// Token: 0x0600632E RID: 25390 RVA: 0x0015B975 File Offset: 0x00159B75
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultResourceAssembly;
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x0015B97C File Offset: 0x00159B7C
		internal override string ComputeSourceDependenciesHashCode(VirtualPath virtualPath)
		{
			if (virtualPath == null)
			{
				virtualPath = base.VirtualPath;
			}
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			hashCodeCombiner.AddResourcesDirectory(virtualPath.MapPathInternal());
			return hashCodeCombiner.CombinedHashString;
		}

		// Token: 0x17001C15 RID: 7189
		// (get) Token: 0x06006330 RID: 25392 RVA: 0x0015B9B2 File Offset: 0x00159BB2
		// (set) Token: 0x06006331 RID: 25393 RVA: 0x0015B9C0 File Offset: 0x00159BC0
		internal string ResourcesDependenciesHash
		{
			get
			{
				this.EnsureResourcesDependenciesHashComputed();
				return this._resourcesDependenciesHash;
			}
			set
			{
				this._resourcesDependenciesHash = value;
			}
		}

		// Token: 0x06006332 RID: 25394 RVA: 0x0015B9C9 File Offset: 0x00159BC9
		private void EnsureResourcesDependenciesHashComputed()
		{
			if (this._resourcesDependenciesHash != null)
			{
				return;
			}
			this._resourcesDependenciesHash = HashCodeCombiner.GetDirectoryHash(base.VirtualPath);
		}

		// Token: 0x06006333 RID: 25395 RVA: 0x0015B9E5 File Offset: 0x00159BE5
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResourcesDependenciesHash = pfr.GetAttribute("resHash");
		}

		// Token: 0x06006334 RID: 25396 RVA: 0x0015B9FF File Offset: 0x00159BFF
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("resHash", this.ResourcesDependenciesHash);
		}

		// Token: 0x04003371 RID: 13169
		private string _resourcesDependenciesHash;
	}
}
