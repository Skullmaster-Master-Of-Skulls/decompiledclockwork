using System;
using System.Resources;

namespace System.Web.Compilation
{
	// Token: 0x02000178 RID: 376
	internal class GlobalResXResourceProvider : BaseResXResourceProvider
	{
		// Token: 0x0600107F RID: 4223 RVA: 0x00049208 File Offset: 0x00048208
		internal GlobalResXResourceProvider(string classKey)
		{
			this._classKey = classKey;
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00049218 File Offset: 0x00048218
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

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00049253 File Offset: 0x00048253
		public override IResourceReader ResourceReader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001659 RID: 5721
		private string _classKey;
	}
}
