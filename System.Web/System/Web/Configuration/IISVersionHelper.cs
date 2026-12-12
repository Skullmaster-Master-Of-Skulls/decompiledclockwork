using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x0200070B RID: 1803
	internal class IISVersionHelper : IDisposable
	{
		// Token: 0x060056FA RID: 22266 RVA: 0x0012FE70 File Offset: 0x0012E070
		internal IISVersionHelper(string version)
		{
			if (version == null)
			{
				return;
			}
			try
			{
				this._versionManager = IISVersionHelper.CreateVersionManager();
				this._version = this._versionManager.GetVersionObject(version, 2);
				this._version.ApplyManifestContext();
			}
			catch
			{
				this.Release();
				throw;
			}
		}

		// Token: 0x060056FB RID: 22267 RVA: 0x0012FECC File Offset: 0x0012E0CC
		private static IISVersionHelper.IIISVersionManager CreateVersionManager()
		{
			Type typeFromProgID = Type.GetTypeFromProgID("Microsoft.IIS.VersionManager", true);
			return (IISVersionHelper.IIISVersionManager)Activator.CreateInstance(typeFromProgID);
		}

		// Token: 0x060056FC RID: 22268 RVA: 0x0012FEF0 File Offset: 0x0012E0F0
		public void Dispose()
		{
			if (this._version != null)
			{
				this._version.ClearManifestContext();
				this.Release();
			}
		}

		// Token: 0x060056FD RID: 22269 RVA: 0x0012FF0B File Offset: 0x0012E10B
		private void Release()
		{
			if (this._version != null)
			{
				Marshal.ReleaseComObject(this._version);
				this._version = null;
			}
			if (this._versionManager != null)
			{
				Marshal.ReleaseComObject(this._versionManager);
				this._versionManager = null;
			}
		}

		// Token: 0x04002E30 RID: 11824
		private const int IIS_PRODUCT_EXPRESS = 2;

		// Token: 0x04002E31 RID: 11825
		private IISVersionHelper.IIISVersionManager _versionManager;

		// Token: 0x04002E32 RID: 11826
		private IISVersionHelper.IIISVersion _version;

		// Token: 0x02000A43 RID: 2627
		[Guid("1B036F99-B240-4116-A6A0-B54EC5B2438E")]
		[InterfaceType(1)]
		[ComImport]
		private interface IIISVersion
		{
			// Token: 0x06006E8B RID: 28299
			[return: MarshalAs(UnmanagedType.Struct)]
			object GetPropertyValue([MarshalAs(UnmanagedType.BStr)] [In] string bstrName);

			// Token: 0x06006E8C RID: 28300
			[return: MarshalAs(UnmanagedType.Struct)]
			object CreateObjectFromProgId([MarshalAs(UnmanagedType.BStr)] [In] string bstrObjectName);

			// Token: 0x06006E8D RID: 28301
			[return: MarshalAs(UnmanagedType.Struct)]
			object CreateObjectFromClsId([In] Guid clsidObject);

			// Token: 0x06006E8E RID: 28302
			void ApplyIISEnvironmentVariables();

			// Token: 0x06006E8F RID: 28303
			void ClearIISEnvironmentVariables();

			// Token: 0x06006E90 RID: 28304
			void ApplyManifestContext();

			// Token: 0x06006E91 RID: 28305
			void ClearManifestContext();
		}

		// Token: 0x02000A44 RID: 2628
		[InterfaceType(1)]
		[Guid("9CDA0717-2EB5-42b3-B5B0-16F4941B2029")]
		[ComImport]
		private interface IIISVersionManager
		{
			// Token: 0x06006E92 RID: 28306
			[return: MarshalAs(UnmanagedType.Interface)]
			IISVersionHelper.IIISVersion GetVersionObject([MarshalAs(UnmanagedType.BStr)] [In] string bstrVersion, [MarshalAs(UnmanagedType.I4)] [In] int productType);

			// Token: 0x06006E93 RID: 28307
			[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)]
			IISVersionHelper.IIISVersion[] GetAllVersionObjects();
		}
	}
}
