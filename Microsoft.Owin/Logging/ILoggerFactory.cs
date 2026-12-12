using System;

namespace Microsoft.Owin.Logging
{
	/// <summary>
	/// Used to create logger instances of the given name.
	/// </summary>
	// Token: 0x02000039 RID: 57
	public interface ILoggerFactory
	{
		/// <summary>
		/// Creates a new ILogger instance of the given name.
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000198 RID: 408
		ILogger Create(string name);
	}
}
