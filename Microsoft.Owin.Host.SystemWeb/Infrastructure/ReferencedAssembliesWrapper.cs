using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Compilation;

namespace Microsoft.Owin.Host.SystemWeb.Infrastructure
{
	// Token: 0x02000019 RID: 25
	internal class ReferencedAssembliesWrapper : IEnumerable<Assembly>, IEnumerable
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00004AFD File Offset: 0x00002CFD
		public IEnumerator<Assembly> GetEnumerator()
		{
			return BuildManager.GetReferencedAssemblies().Cast<Assembly>().GetEnumerator();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004B0E File Offset: 0x00002D0E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
