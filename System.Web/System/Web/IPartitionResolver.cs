using System;

namespace System.Web
{
	/// <summary>Defines methods that must be implemented for custom session-state partition resolution.</summary>
	// Token: 0x020000DF RID: 223
	public interface IPartitionResolver
	{
		/// <summary>Initializes the custom partition resolver. </summary>
		// Token: 0x06000E2D RID: 3629
		void Initialize();

		/// <summary>Resolves the partition based on a key parameter.</summary>
		/// <param name="key">An identifier used to determine which partition to use for the current session state.</param>
		/// <returns>A string with connection information.</returns>
		// Token: 0x06000E2E RID: 3630
		string ResolvePartition(object key);
	}
}
