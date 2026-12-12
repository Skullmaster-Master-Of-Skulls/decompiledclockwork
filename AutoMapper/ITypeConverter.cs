using System;

namespace AutoMapper
{
	/// <summary>
	/// Converts source type to destination type instead of normal member mapping
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	/// <typeparam name="TDestination">Destination type</typeparam>
	// Token: 0x0200002A RID: 42
	public interface ITypeConverter<in TSource, out TDestination>
	{
		/// <summary>
		/// Performs conversion from source to destination type
		/// </summary>
		/// <param name="context">Resolution context</param>
		/// <returns>Destination object</returns>
		// Token: 0x06000123 RID: 291
		TDestination Convert(ResolutionContext context);
	}
}
