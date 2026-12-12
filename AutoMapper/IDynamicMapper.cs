using System;

namespace AutoMapper
{
	// Token: 0x02000013 RID: 19
	[Obsolete("Use CreateMissingTypeMaps instead.")]
	public interface IDynamicMapper
	{
		/// <summary>
		/// Create a map between the <typeparamref name="TSource" /> and <typeparamref name="TDestination" /> types and execute the map
		/// </summary>
		/// <typeparam name="TSource">Source type to use</typeparam>
		/// <typeparam name="TDestination">Destination type to use</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x0600006C RID: 108
		TDestination DynamicMap<TSource, TDestination>(TSource source);

		/// <summary>
		/// Create a map between the <paramref name="source" /> object and <typeparamref name="TDestination" /> types and execute the map.
		/// Source type is inferred from the source object .
		/// </summary>
		/// <typeparam name="TDestination">Destination type to use</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x0600006D RID: 109
		TDestination DynamicMap<TDestination>(object source);

		/// <summary>
		/// Create a map between the <paramref name="sourceType" /> and <paramref name="destinationType" /> types and execute the map.
		/// Use this method when the source and destination types are not known until runtime.
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to use</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x0600006E RID: 110
		object DynamicMap(object source, Type sourceType, Type destinationType);

		/// <summary>
		/// Create a map between the <typeparamref name="TSource" /> and <typeparamref name="TDestination" /> types and execute the map to the existing destination object
		/// </summary>
		/// <typeparam name="TSource">Source type to use</typeparam>
		/// <typeparam name="TDestination">Destination type to use</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination">Destination object to map into</param>
		// Token: 0x0600006F RID: 111
		void DynamicMap<TSource, TDestination>(TSource source, TDestination destination);

		/// <summary>
		/// Create a map between the <paramref name="sourceType" /> and <paramref name="destinationType" /> types and execute the map to the existing destination object.
		/// Use this method when the source and destination types are not known until runtime.
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination"></param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to use</param>
		// Token: 0x06000070 RID: 112
		void DynamicMap(object source, object destination, Type sourceType, Type destinationType);
	}
}
