using System;

namespace AutoMapper
{
	/// <summary>
	/// Custom mapping action
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	/// <typeparam name="TDestination">Destination type</typeparam>
	// Token: 0x02000012 RID: 18
	public interface IMappingAction<TSource, TDestination>
	{
		/// <summary>
		/// Implementors can modify both the source and destination objects
		/// </summary>
		/// <param name="source">Source object</param>
		/// <param name="destination">Destination object</param>
		// Token: 0x0600006B RID: 107
		void Process(TSource source, TDestination destination);
	}
}
