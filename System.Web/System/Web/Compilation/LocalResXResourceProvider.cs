using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x02000848 RID: 2120
	internal class LocalResXResourceProvider : BaseResXResourceProvider
	{
		// Token: 0x060064A9 RID: 25769 RVA: 0x00160775 File Offset: 0x0015E975
		internal LocalResXResourceProvider(VirtualPath virtualPath)
		{
			this._virtualPath = virtualPath;
		}

		// Token: 0x060064AA RID: 25770 RVA: 0x00160784 File Offset: 0x0015E984
		protected override ResourceManager CreateResourceManager()
		{
			Assembly localResourceAssembly = this.GetLocalResourceAssembly();
			if (localResourceAssembly != null)
			{
				string fileName = this._virtualPath.FileName;
				return new ResourceManager(fileName, localResourceAssembly)
				{
					IgnoreCase = true
				};
			}
			throw new InvalidOperationException(SR.GetString("ResourceExpresionBuilder_PageResourceNotFound"));
		}

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x060064AB RID: 25771 RVA: 0x001607D4 File Offset: 0x0015E9D4
		public override IResourceReader ResourceReader
		{
			get
			{
				Assembly localResourceAssembly = this.GetLocalResourceAssembly();
				if (localResourceAssembly == null)
				{
					return null;
				}
				string text = this._virtualPath.FileName + ".resources";
				text = text.ToLower(CultureInfo.InvariantCulture);
				Stream manifestResourceStream = localResourceAssembly.GetManifestResourceStream(text);
				if (manifestResourceStream == null)
				{
					return null;
				}
				return new ResourceReader(manifestResourceStream);
			}
		}

		// Token: 0x060064AC RID: 25772 RVA: 0x00160828 File Offset: 0x0015EA28
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Assembly GetLocalResourceAssembly()
		{
			VirtualPath parent = this._virtualPath.Parent;
			string localResourcesAssemblyName = BuildManager.GetLocalResourcesAssemblyName(parent);
			BuildResult buildResultFromCache = BuildManager.GetBuildResultFromCache(localResourcesAssemblyName);
			if (buildResultFromCache != null)
			{
				return ((BuildResultCompiledAssembly)buildResultFromCache).ResultAssembly;
			}
			return null;
		}

		// Token: 0x040033F2 RID: 13298
		private VirtualPath _virtualPath;
	}
}
