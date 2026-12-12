using System;

namespace System.Web.UI
{
	// Token: 0x02000242 RID: 578
	internal class TagNamespaceRegisterEntry : RegisterDirectiveEntry
	{
		// Token: 0x06001AE1 RID: 6881 RVA: 0x00054518 File Offset: 0x00052718
		internal TagNamespaceRegisterEntry(string tagPrefix, string namespaceName, string assemblyName)
			: base(tagPrefix)
		{
			this._ns = namespaceName;
			this._assemblyName = assemblyName;
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x0005452F File Offset: 0x0005272F
		internal string Namespace
		{
			get
			{
				return this._ns;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00054537 File Offset: 0x00052737
		internal string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x04001872 RID: 6258
		private string _ns;

		// Token: 0x04001873 RID: 6259
		private string _assemblyName;
	}
}
