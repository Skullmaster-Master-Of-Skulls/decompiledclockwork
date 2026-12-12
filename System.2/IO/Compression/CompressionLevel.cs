using System;

namespace System.IO.Compression
{
	/// <summary>Specifies values that indicate whether a compression operation emphasizes speed or compression size.</summary>
	// Token: 0x0200041A RID: 1050
	[global::__DynamicallyInvokable]
	public enum CompressionLevel
	{
		/// <summary>The compression operation should be optimally compressed, even if the operation takes a longer time to complete.</summary>
		// Token: 0x04002150 RID: 8528
		[global::__DynamicallyInvokable]
		Optimal,
		/// <summary>The compression operation should complete as quickly as possible, even if the resulting file is not optimally compressed.</summary>
		// Token: 0x04002151 RID: 8529
		[global::__DynamicallyInvokable]
		Fastest,
		/// <summary>No compression should be performed on the file.</summary>
		// Token: 0x04002152 RID: 8530
		[global::__DynamicallyInvokable]
		NoCompression
	}
}
