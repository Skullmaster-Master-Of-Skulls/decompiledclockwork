using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper class to track if an annotation has been written.
	/// </summary>
	// Token: 0x0200013C RID: 316
	internal sealed class InstanceAnnotationWriteTracker
	{
		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.InstanceAnnotationWriteTracker" /> to hold write status for instance annotations contained in <see cref="T:Microsoft.Data.OData.InstanceAnnotationCollection" />.
		/// </summary>
		// Token: 0x06000870 RID: 2160 RVA: 0x0001B754 File Offset: 0x00019954
		public InstanceAnnotationWriteTracker()
		{
			this.writeStatus = new HashSet<string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Check if an annotation is already written.
		/// </summary>
		/// <returns>true if the annotation is written; otherwise false.</returns>
		/// <param name="key">The key of the element to check if its written.</param>
		// Token: 0x06000871 RID: 2161 RVA: 0x0001B76C File Offset: 0x0001996C
		public bool IsAnnotationWritten(string key)
		{
			return this.writeStatus.Contains(key);
		}

		/// <summary>
		/// Mark an annotation as written.
		/// </summary>
		/// <returns>true if the annotation was unmarked before; otherwise false.</returns>
		/// <param name="key">The key of the element to mark as written.</param>
		// Token: 0x06000872 RID: 2162 RVA: 0x0001B77A File Offset: 0x0001997A
		public bool MarkAnnotationWritten(string key)
		{
			return this.writeStatus.Add(key);
		}

		/// <summary>
		/// Maintains the write status for each annotation using its key.
		/// If a key exists in the list then it is considered written.
		/// </summary>
		// Token: 0x04000333 RID: 819
		private readonly HashSet<string> writeStatus;
	}
}
