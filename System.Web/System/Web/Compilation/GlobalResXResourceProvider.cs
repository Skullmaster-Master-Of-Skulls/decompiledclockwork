using System;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000847 RID: 2119
	internal class GlobalResXResourceProvider : BaseResXResourceProvider
	{
		// Token: 0x060064A6 RID: 25766 RVA: 0x00160725 File Offset: 0x0015E925
		internal GlobalResXResourceProvider(string classKey)
		{
			this._classKey = classKey;
		}

		// Token: 0x060064A7 RID: 25767 RVA: 0x00160734 File Offset: 0x0015E934
		protected override ResourceManager CreateResourceManager()
		{
			string text = "Resources." + this._classKey;
			if (BuildManager.AppResourcesAssembly == null)
			{
				return null;
			}
			return new ResourceManager(text, BuildManager.AppResourcesAssembly)
			{
				IgnoreCase = true
			};
		}

		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x060064A8 RID: 25768 RVA: 0x00010D64 File Offset: 0x0000EF64
		public override IResourceReader ResourceReader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x040033F1 RID: 13297
		private string _classKey;
	}
}
