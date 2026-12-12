using System;

namespace System.Data.Services.Client
{
	/// <summary>Enum for resource expression types</summary>
	// Token: 0x020000D5 RID: 213
	internal enum ResourceExpressionType
	{
		/// <summary>ResourceSet Expression</summary>
		// Token: 0x0400042A RID: 1066
		RootResourceSet = 10000,
		/// <summary>Resource Navigation Expression</summary>
		// Token: 0x0400042B RID: 1067
		ResourceNavigationProperty,
		/// <summary>Resource Navigation Expression to Singleton</summary>
		// Token: 0x0400042C RID: 1068
		ResourceNavigationPropertySingleton,
		/// <summary>Take Query Option Expression</summary>
		// Token: 0x0400042D RID: 1069
		TakeQueryOption,
		/// <summary>Skip Query Option Expression</summary>
		// Token: 0x0400042E RID: 1070
		SkipQueryOption,
		/// <summary>OrderBy Query Option Expression</summary>
		// Token: 0x0400042F RID: 1071
		OrderByQueryOption,
		/// <summary>Filter Query Option Expression</summary>
		// Token: 0x04000430 RID: 1072
		FilterQueryOption,
		/// <summary>Reference to a bound component of the resource set path</summary>
		// Token: 0x04000431 RID: 1073
		InputReference,
		/// <summary>Projection Query Option Expression</summary>
		// Token: 0x04000432 RID: 1074
		ProjectionQueryOption,
		/// <summary>Expand Query Option Expression</summary>
		// Token: 0x04000433 RID: 1075
		ExpandQueryOption
	}
}
