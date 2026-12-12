using System;
using System.Globalization;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000846 RID: 2118
	internal abstract class BaseResXResourceProvider : IResourceProvider
	{
		// Token: 0x060064A1 RID: 25761 RVA: 0x001606E5 File Offset: 0x0015E8E5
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

		// Token: 0x17001C58 RID: 7256
		// (get) Token: 0x060064A2 RID: 25762 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual IResourceReader ResourceReader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060064A3 RID: 25763
		protected abstract ResourceManager CreateResourceManager();

		// Token: 0x060064A4 RID: 25764 RVA: 0x0016070E File Offset: 0x0015E90E
		private void EnsureResourceManager()
		{
			if (this._resourceManager != null)
			{
				return;
			}
			this._resourceManager = this.CreateResourceManager();
		}

		// Token: 0x040033F0 RID: 13296
		private ResourceManager _resourceManager;
	}
}
