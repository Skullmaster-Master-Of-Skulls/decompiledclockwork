using System;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000177 RID: 375
	internal abstract class BaseResXResourceProvider : IResourceProvider
	{
		// Token: 0x0600107A RID: 4218 RVA: 0x000491BD File Offset: 0x000481BD
		public virtual object GetObject(string resourceKey, CultureInfo culture)
		{
			this.EnsureResourceManager();
			if (this._resourceManager == null)
			{
				return null;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentUICulture;
			}
			return this._resourceManager.GetObject(resourceKey, culture);
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x000491E6 File Offset: 0x000481E6
		public virtual IResourceReader ResourceReader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600107C RID: 4220
		protected abstract ResourceManager CreateResourceManager();

		// Token: 0x0600107D RID: 4221 RVA: 0x000491E9 File Offset: 0x000481E9
		private void EnsureResourceManager()
		{
			if (this._resourceManager != null)
			{
				return;
			}
			this._resourceManager = this.CreateResourceManager();
		}

		// Token: 0x04001658 RID: 5720
		private ResourceManager _resourceManager;
	}
}
