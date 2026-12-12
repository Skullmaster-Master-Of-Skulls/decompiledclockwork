using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000805 RID: 2053
	internal class AssemblyReferenceInfo
	{
		// Token: 0x06006275 RID: 25205 RVA: 0x001592A3 File Offset: 0x001574A3
		internal AssemblyReferenceInfo(int referenceIndex)
		{
			this.ReferenceIndex = referenceIndex;
		}

		// Token: 0x04003322 RID: 13090
		internal Assembly Assembly;

		// Token: 0x04003323 RID: 13091
		internal int ReferenceIndex;
	}
}
