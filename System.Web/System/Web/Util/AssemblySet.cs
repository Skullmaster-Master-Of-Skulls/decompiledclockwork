using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x0200020F RID: 527
	internal class AssemblySet : ObjectSet
	{
		// Token: 0x060019A8 RID: 6568 RVA: 0x0004FF63 File Offset: 0x0004E163
		internal AssemblySet()
		{
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0004FF74 File Offset: 0x0004E174
		internal static AssemblySet Create(ICollection c)
		{
			AssemblySet assemblySet = new AssemblySet();
			assemblySet.AddCollection(c);
			return assemblySet;
		}
	}
}
