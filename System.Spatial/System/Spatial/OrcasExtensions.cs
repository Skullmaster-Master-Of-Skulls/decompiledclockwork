using System;
using System.Text;

namespace System.Spatial
{
	/// <summary>
	/// This class holds extension methods for objects that have new capabilities
	/// in newer versions of .net, and this lets us make the calls look the same and reduces the #if noise
	/// </summary>
	// Token: 0x02000044 RID: 68
	internal static class OrcasExtensions
	{
		/// <summary>
		/// StringBuilder didn't have a clear method in Orcas, so we added and extension method to give it one.
		/// </summary>
		/// <param name="builder">The StringBuilder instance to clear.</param>
		// Token: 0x060001C2 RID: 450 RVA: 0x00005249 File Offset: 0x00003449
		internal static void Clear(this StringBuilder builder)
		{
			builder.Length = 0;
			builder.Capacity = 0;
		}
	}
}
