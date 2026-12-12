using System;

namespace Microsoft.Data.Edm.Internal
{
	/// <summary>
	/// Interface describing anything that can be depended upon in tracking semantic changes in an EDM model.
	/// </summary>
	// Token: 0x020001C5 RID: 453
	internal interface IDependencyTrigger
	{
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000AC0 RID: 2752
		HashSetInternal<IDependent> Dependents { get; }
	}
}
