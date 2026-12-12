using System;
using System.Reflection;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000148 RID: 328
	internal class BuildResultResourceAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x06000F4E RID: 3918 RVA: 0x00044DA4 File Offset: 0x00043DA4
		internal BuildResultResourceAssembly()
		{
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00044DAC File Offset: 0x00043DAC
		internal BuildResultResourceAssembly(Assembly a)
			: base(a)
		{
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00044DB5 File Offset: 0x00043DB5
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultResourceAssembly;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00044DBC File Offset: 0x00043DBC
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

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00044DF2 File Offset: 0x00043DF2
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x00044E00 File Offset: 0x00043E00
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

		// Token: 0x06000F54 RID: 3924 RVA: 0x00044E09 File Offset: 0x00043E09
		private void EnsureResourcesDependenciesHashComputed()
		{
			if (this._resourcesDependenciesHash != null)
			{
				return;
			}
			this._resourcesDependenciesHash = HashCodeCombiner.GetDirectoryHash(base.VirtualPath);
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00044E25 File Offset: 0x00043E25
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this.ResourcesDependenciesHash = pfr.GetAttribute("resHash");
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00044E3F File Offset: 0x00043E3F
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("resHash", this.ResourcesDependenciesHash);
		}

		// Token: 0x040015E3 RID: 5603
		private string _resourcesDependenciesHash;
	}
}
