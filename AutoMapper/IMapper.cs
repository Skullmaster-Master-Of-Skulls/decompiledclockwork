using System;

namespace AutoMapper
{
	// Token: 0x02000014 RID: 20
	public interface IMapper
	{
		/// <summary>
		/// Execute a mapping from the source object to a new destination object.
		/// The source type is inferred from the source object.
		/// </summary>
		/// <typeparam name="TDestination">Destination type to create</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000071 RID: 113
		TDestination Map<TDestination>(object source);

		/// <summary>
		/// Execute a mapping from the source object to a new destination object with supplied mapping options.
		/// </summary>
		/// <typeparam name="TDestination">Destination type to create</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <param name="opts">Mapping options</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000072 RID: 114
		TDestination Map<TDestination>(object source, Action<IMappingOperationOptions> opts);

		/// <summary>
		/// Execute a mapping from the source object to a new destination object.
		/// </summary>
		/// <typeparam name="TSource">Source type to use, regardless of the runtime type</typeparam>
		/// <typeparam name="TDestination">Destination type to create</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000073 RID: 115
		TDestination Map<TSource, TDestination>(TSource source);

		/// <summary>
		/// Execute a mapping from the source object to a new destination object with supplied mapping options.
		/// </summary>
		/// <typeparam name="TSource">Source type to use</typeparam>
		/// <typeparam name="TDestination">Destination type to create</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <param name="opts">Mapping options</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000074 RID: 116
		TDestination Map<TSource, TDestination>(TSource source, Action<IMappingOperationOptions<TSource, TDestination>> opts);

		/// <summary>
		/// Execute a mapping from the source object to the existing destination object.
		/// </summary>
		/// <typeparam name="TSource">Source type to use</typeparam>
		/// <typeparam name="TDestination">Dsetination type</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination">Destination object to map into</param>
		/// <returns>The mapped destination object, same instance as the <paramref name="destination" /> object</returns>
		// Token: 0x06000075 RID: 117
		TDestination Map<TSource, TDestination>(TSource source, TDestination destination);

		/// <summary>
		/// Execute a mapping from the source object to the existing destination object with supplied mapping options.
		/// </summary>
		/// <typeparam name="TSource">Source type to use</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination">Destination object to map into</param>
		/// <param name="opts">Mapping options</param>
		/// <returns>The mapped destination object, same instance as the <paramref name="destination" /> object</returns>
		// Token: 0x06000076 RID: 118
		TDestination Map<TSource, TDestination>(TSource source, TDestination destination, Action<IMappingOperationOptions<TSource, TDestination>> opts);

		/// <summary>
		/// Execute a mapping from the source object to a new destination object with explicit <see cref="T:System.Type" /> objects
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to create</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000077 RID: 119
		object Map(object source, Type sourceType, Type destinationType);

		/// <summary>
		/// Execute a mapping from the source object to a new destination object with explicit <see cref="T:System.Type" /> objects and supplied mapping options.
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to create</param>
		/// <param name="opts">Mapping options</param>
		/// <returns>Mapped destination object</returns>
		// Token: 0x06000078 RID: 120
		object Map(object source, Type sourceType, Type destinationType, Action<IMappingOperationOptions> opts);

		/// <summary>
		/// Execute a mapping from the source object to existing destination object with explicit <see cref="T:System.Type" /> objects
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination">Destination object to map into</param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to use</param>
		/// <returns>Mapped destination object, same instance as the <paramref name="destination" /> object</returns>
		// Token: 0x06000079 RID: 121
		object Map(object source, object destination, Type sourceType, Type destinationType);

		/// <summary>
		/// Execute a mapping from the source object to existing destination object with supplied mapping options and explicit <see cref="T:System.Type" /> objects
		/// </summary>
		/// <param name="source">Source object to map from</param>
		/// <param name="destination">Destination object to map into</param>
		/// <param name="sourceType">Source type to use</param>
		/// <param name="destinationType">Destination type to use</param>
		/// <param name="opts">Mapping options</param>
		/// <returns>Mapped destination object, same instance as the <paramref name="destination" /> object</returns>
		// Token: 0x0600007A RID: 122
		object Map(object source, object destination, Type sourceType, Type destinationType, Action<IMappingOperationOptions> opts);

		/// <summary>
		/// Configuration provider for performaing maps
		/// </summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007B RID: 123
		IConfigurationProvider ConfigurationProvider { get; }
	}
}
