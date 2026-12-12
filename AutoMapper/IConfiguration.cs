using System;

namespace AutoMapper
{
	// Token: 0x0200000D RID: 13
	public interface IConfiguration
	{
		/// <summary>
		/// Create a named profile for grouped mapping configuration
		/// </summary>
		/// <param name="profileName">Profile name</param>
		/// <returns>Profile configuration options</returns>
		// Token: 0x0600004B RID: 75
		IProfileExpression CreateProfile(string profileName);

		/// <summary>
		/// Create a named profile for grouped mapping configuration, and configure the profile
		/// </summary>
		/// <param name="profileName">Profile name</param>
		/// <param name="profileConfiguration">Profile configuration callback</param>
		// Token: 0x0600004C RID: 76
		void CreateProfile(string profileName, Action<IProfileExpression> profileConfiguration);

		/// <summary>
		/// Add an existing profile
		/// </summary>
		/// <param name="profile">Profile to add</param>
		// Token: 0x0600004D RID: 77
		void AddProfile(Profile profile);

		/// <summary>
		/// Add an existing profile type. Profile will be instantiated and added to the configuration.
		/// </summary>
		/// <typeparam name="TProfile">Profile type</typeparam>
		// Token: 0x0600004E RID: 78
		void AddProfile<TProfile>() where TProfile : Profile, new();

		/// <summary>
		/// Supply a factory method callback for creating resolvers and type converters
		/// </summary>
		/// <param name="constructor">Factory method</param>
		// Token: 0x0600004F RID: 79
		void ConstructServicesUsing(Func<Type, object> constructor);

		/// <summary>
		/// Creates a mapping configuration from the <typeparamref name="TSource" /> type to the <typeparamref name="TDestination" /> type.
		/// Specify the member list to validate against during configuration validation.
		/// </summary>
		/// <typeparam name="TSource">Source type</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <param name="profileName">Profile name</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x06000050 RID: 80
		IMappingExpression<TSource, TDestination> CreateMap<TSource, TDestination>(string profileName);

		/// <summary>
		/// Creates a mapping configuration from the <typeparamref name="TSource" /> type to the <typeparamref name="TDestination" /> type.
		/// Specify the member list to validate against during configuration validation.
		/// </summary>
		/// <typeparam name="TSource">Source type</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <param name="profileName">Profile name</param>
		/// <param name="memberList">Member list to validate</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x06000051 RID: 81
		IMappingExpression<TSource, TDestination> CreateMap<TSource, TDestination>(string profileName, MemberList memberList);

		/// <summary>
		/// Apply a mapping configuration for all maps in a profile
		/// </summary>
		/// <param name="profileName">Profile name</param>
		/// <param name="configuration">Configuration to apply</param>
		// Token: 0x06000052 RID: 82
		void ForAllMaps(string profileName, Action<TypeMap, IMappingExpression> configuration);

		/// <summary>
		/// Creates a mapping configuration from the source type to the destination type.
		/// Specify the member list to validate against during configuration validation.
		/// </summary>
		/// <param name="sourceType">Source type</param>
		/// <param name="destinationType">Destination type</param>
		/// <param name="memberList">Member list to validate</param>
		/// <param name="profileName">Profile name</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x06000053 RID: 83
		IMappingExpression CreateMap(Type sourceType, Type destinationType, MemberList memberList, string profileName);
	}
}
