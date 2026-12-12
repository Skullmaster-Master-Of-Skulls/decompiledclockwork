using System;

namespace System.Web.UI
{
	// Token: 0x02000315 RID: 789
	internal class NamespaceEntry : SourceLineInfo
	{
		// Token: 0x060024EE RID: 9454 RVA: 0x0007A1DF File Offset: 0x000783DF
		internal NamespaceEntry()
		{
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x0007A1E7 File Offset: 0x000783E7
		// (set) Token: 0x060024F0 RID: 9456 RVA: 0x0007A1EF File Offset: 0x000783EF
		internal string Namespace
		{
			get
			{
				return this._namespace;
			}
			set
			{
				this._namespace = value;
			}
		}

		// Token: 0x04001D58 RID: 7512
		private string _namespace;
	}
}
