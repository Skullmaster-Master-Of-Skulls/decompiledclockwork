using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000775 RID: 1909
	internal class AssemblySet : ObjectSet
	{
		// Token: 0x06005C67 RID: 23655 RVA: 0x00172596 File Offset: 0x00171596
		internal AssemblySet()
		{
		}

		// Token: 0x06005C68 RID: 23656 RVA: 0x001725A0 File Offset: 0x001715A0
		internal static AssemblySet Create(ICollection c)
		{
			AssemblySet assemblySet = new AssemblySet();
			assemblySet.AddCollection(c);
			return assemblySet;
		}
	}
}
