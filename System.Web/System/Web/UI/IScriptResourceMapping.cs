using System;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000267 RID: 615
	internal interface IScriptResourceMapping
	{
		// Token: 0x06001D3F RID: 7487
		IScriptResourceDefinition GetDefinition(string resourceName);

		// Token: 0x06001D40 RID: 7488
		IScriptResourceDefinition GetDefinition(string resourceName, Assembly resourceAssembly);
	}
}
