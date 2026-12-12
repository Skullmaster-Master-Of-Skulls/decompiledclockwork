using System;

namespace AutoMapper
{
	/// <summary>
	/// Extension point to provide custom resolution for a destination value
	/// </summary>
	// Token: 0x0200002C RID: 44
	public interface IValueResolver
	{
		/// <summary>
		/// Implementors use source resolution result to provide a destination resolution result.
		/// Use the <see cref="T:AutoMapper.ValueResolver`2" /> class for a type-safe version.
		/// </summary>
		/// <param name="source">Source resolution result</param>
		/// <returns>Result, typically build from the source resolution result</returns>
		// Token: 0x06000125 RID: 293
		ResolutionResult Resolve(ResolutionResult source);
	}
}
