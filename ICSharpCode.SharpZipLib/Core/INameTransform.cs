using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// INameTransform defines how file system names are transformed for use with archives, or vice versa.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public interface INameTransform
	{
		/// <summary>
		/// Given a file name determine the transformed value.
		/// </summary>
		/// <param name="name">The name to transform.</param>
		/// <returns>The transformed file name.</returns>
		// Token: 0x06000024 RID: 36
		string TransformFile(string name);

		/// <summary>
		/// Given a directory name determine the transformed value.
		/// </summary>
		/// <param name="name">The name to transform.</param>
		/// <returns>The transformed directory name</returns>
		// Token: 0x06000025 RID: 37
		string TransformDirectory(string name);
	}
}
