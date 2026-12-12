using System;
using System.Collections.Generic;
using AutoMapper.Mappers;
using AutoMapper.QueryableExtensions;

namespace AutoMapper
{
	// Token: 0x0200000E RID: 14
	public interface IConfigurationProvider
	{
		/// <summary>
		/// Get all configured type maps created
		/// </summary>
		/// <returns>All configured type maps</returns>
		// Token: 0x06000054 RID: 84
		TypeMap[] GetAllTypeMaps();

		/// <summary>
		/// Find the <see cref="T:AutoMapper.TypeMap" /> for the configured source and destination type
		/// </summary>
		/// <param name="sourceType">Configured source type</param>
		/// <param name="destinationType">Configured destination type</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x06000055 RID: 85
		TypeMap FindTypeMapFor(Type sourceType, Type destinationType);

		/// <summary>
		/// Find the <see cref="T:AutoMapper.TypeMap" /> for the configured type pair
		/// </summary>
		/// <param name="typePair">Type pair</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x06000056 RID: 86
		TypeMap FindTypeMapFor(TypePair typePair);

		/// <summary>
		/// Find the <see cref="T:AutoMapper.TypeMap" /> for the configured source and destination type
		/// </summary>
		/// <typeparam name="TSource">Source type</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <returns>Type map configuration</returns>
		// Token: 0x06000057 RID: 87
		TypeMap FindTypeMapFor<TSource, TDestination>();

		/// <summary>
		/// Find the <see cref="T:AutoMapper.TypeMap" /> for the configured source and destination type, checking the source/destination object types too
		/// </summary>
		/// <param name="source">Source object</param>
		/// <param name="destination">Destination object</param>
		/// <param name="sourceType">Configured source type</param>
		/// <param name="destinationType">Configured destination type</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x06000058 RID: 88
		TypeMap ResolveTypeMap(object source, object destination, Type sourceType, Type destinationType);

		/// <summary>
		/// Resolve the <see cref="T:AutoMapper.TypeMap" /> for the configured source and destination type, checking parent types
		/// </summary>
		/// <param name="sourceType">Configured source type</param>
		/// <param name="destinationType">Configured destination type</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x06000059 RID: 89
		TypeMap ResolveTypeMap(Type sourceType, Type destinationType);

		/// <summary>
		/// Resolve the <see cref="T:AutoMapper.TypeMap" /> for the configured type pair, checking parent types
		/// </summary>
		/// <param name="typePair">Type pair</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x0600005A RID: 90
		TypeMap ResolveTypeMap(TypePair typePair);

		/// <summary>
		/// Resolve the <see cref="T:AutoMapper.TypeMap" /> for the resolution result and destination type, checking parent types
		/// </summary>
		/// <param name="resolutionResult">Resolution result from the source object</param>
		/// <param name="destinationType">Configured destination type</param>
		/// <returns>Type map configuration</returns>
		// Token: 0x0600005B RID: 91
		TypeMap ResolveTypeMap(ResolutionResult resolutionResult, Type destinationType);

		/// <summary>
		/// Get named profile configuration
		/// </summary>
		/// <param name="profileName">Profile name</param>
		/// <returns></returns>
		// Token: 0x0600005C RID: 92
		IProfileConfiguration GetProfileConfiguration(string profileName);

		/// <summary>
		/// Dry run all configured type maps and throw <see cref="T:AutoMapper.AutoMapperConfigurationException" /> for each problem
		/// </summary>
		// Token: 0x0600005D RID: 93
		void AssertConfigurationIsValid();

		/// <summary>
		/// Dry run single type map
		/// </summary>
		/// <param name="typeMap">Type map to check</param>
		// Token: 0x0600005E RID: 94
		void AssertConfigurationIsValid(TypeMap typeMap);

		/// <summary>
		/// Dry run all type maps in given profile
		/// </summary>
		/// <param name="profileName">Profile name of type maps to test</param>
		// Token: 0x0600005F RID: 95
		void AssertConfigurationIsValid(string profileName);

		/// <summary>
		/// Dry run all type maps in given profile
		/// </summary>
		/// <typeparam name="TProfile">Profile type</typeparam>
		// Token: 0x06000060 RID: 96
		void AssertConfigurationIsValid<TProfile>() where TProfile : Profile, new();

		/// <summary>
		/// Get all configured mappers
		/// </summary>
		/// <returns>List of mappers</returns>
		// Token: 0x06000061 RID: 97
		IEnumerable<IObjectMapper> GetMappers();

		/// <summary>
		/// Get all configured mappers
		/// </summary>
		/// <returns>List of mappers</returns>
		// Token: 0x06000062 RID: 98
		IEnumerable<ITypeMapObjectMapper> GetTypeMapMappers();

		/// <summary>
		/// Factory method to create formatters, resolvers and type converters
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000063 RID: 99
		Func<Type, object> ServiceCtor { get; }

		/// <summary>
		/// Allow null destination values. If false, destination objects will be created for deep object graphs.
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000064 RID: 100
		bool AllowNullDestinationValues { get; }

		/// <summary>
		/// Allow null destination collections. If true, null source collections result in null destination collections.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000065 RID: 101
		bool AllowNullCollections { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000066 RID: 102
		IExpressionBuilder ExpressionBuilder { get; }
	}
}
