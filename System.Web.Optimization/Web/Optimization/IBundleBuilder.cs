using System;
using System.Collections.Generic;

namespace System.Web.Optimization
{
	/// <summary>Specifies the building of the bundle from the individual file contents.</summary>
	// Token: 0x0200002E RID: 46
	public interface IBundleBuilder
	{
		// Token: 0x0600015B RID: 347
		string BuildBundleContent(Bundle bundle, BundleContext context, IEnumerable<BundleFile> files);
	}
}
