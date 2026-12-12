using System;
using System.Reflection;
using AutoMapper.Mappers;

namespace AutoMapper
{
	/// <summary>
	/// Configuration for profile-specific maps
	/// </summary>
	// Token: 0x02000023 RID: 35
	public interface IProfileExpression
	{
		/// <summary>
		/// Disable constructor mapping. Use this if you don't intend to have AutoMapper try to map to constructors
		/// </summary>
		// Token: 0x060000FB RID: 251
		void DisableConstructorMapping();

		/// <summary>
		/// Creates a mapping configuration from the <typeparamref name="TSource" /> type to the <typeparamref name="TDestination" /> type
		/// </summary>
		/// <typeparam name="TSource">Source type</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x060000FC RID: 252
		IMappingExpression<TSource, TDestination> CreateMap<TSource, TDestination>();

		/// <summary>
		/// Creates a mapping configuration from the <typeparamref name="TSource" /> type to the <typeparamref name="TDestination" /> type.
		/// Specify the member list to validate against during configuration validation.
		/// </summary>
		/// <typeparam name="TSource">Source type</typeparam>
		/// <typeparam name="TDestination">Destination type</typeparam>
		/// <param name="memberList">Member list to validate</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x060000FD RID: 253
		IMappingExpression<TSource, TDestination> CreateMap<TSource, TDestination>(MemberList memberList);

		/// <summary>
		/// Create a mapping configuration from the source type to the destination type.
		/// Use this method when the source and destination type are known at runtime and not compile time.
		/// </summary>
		/// <param name="sourceType">Source type</param>
		/// <param name="destinationType">Destination type</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x060000FE RID: 254
		IMappingExpression CreateMap(Type sourceType, Type destinationType);

		/// <summary>
		/// Creates a mapping configuration from the source type to the destination type.
		/// Specify the member list to validate against during configuration validation.
		/// </summary>
		/// <param name="sourceType">Source type</param>
		/// <param name="destinationType">Destination type</param>
		/// <param name="memberList">Member list to validate</param>
		/// <returns>Mapping expression for more configuration options</returns>
		// Token: 0x060000FF RID: 255
		IMappingExpression CreateMap(Type sourceType, Type destinationType, MemberList memberList);

		/// <summary>
		/// Clear the list of recognized prefixes.
		/// </summary>
		// Token: 0x06000100 RID: 256
		void ClearPrefixes();

		/// <summary>
		/// Recognize a list of prefixes to be removed from source member names when matching
		/// </summary>
		/// <param name="prefixes">List of prefixes</param>
		// Token: 0x06000101 RID: 257
		void RecognizePrefixes(params string[] prefixes);

		/// <summary>
		/// Recognize a list of postfixes to be removed from source member names when matching
		/// </summary>
		/// <param name="postfixes">List of postfixes</param>
		// Token: 0x06000102 RID: 258
		void RecognizePostfixes(params string[] postfixes);

		/// <summary>
		/// Provide an alias for a member name when matching source member names
		/// </summary>
		/// <param name="original">Original member name</param>
		/// <param name="alias">Alias to match against</param>
		// Token: 0x06000103 RID: 259
		void RecognizeAlias(string original, string alias);

		/// <summary>
		/// Provide a new value for a part of a members name
		/// </summary>
		/// <param name="original">Original member value</param>
		/// <param name="newValue">New member value</param>
		// Token: 0x06000104 RID: 260
		void ReplaceMemberName(string original, string newValue);

		/// <summary>
		/// Recognize a list of prefixes to be removed from destination member names when matching
		/// </summary>
		/// <param name="prefixes">List of prefixes</param>
		// Token: 0x06000105 RID: 261
		void RecognizeDestinationPrefixes(params string[] prefixes);

		/// <summary>
		/// Recognize a list of postfixes to be removed from destination member names when matching
		/// </summary>
		/// <param name="postfixes">List of postfixes</param>
		// Token: 0x06000106 RID: 262
		void RecognizeDestinationPostfixes(params string[] postfixes);

		/// <summary>
		/// Add a property name to globally ignore. Matches against the beginning of the property names.
		/// </summary>
		/// <param name="propertyNameStartingWith">Property name to match against</param>
		// Token: 0x06000107 RID: 263
		void AddGlobalIgnore(string propertyNameStartingWith);

		/// <summary>
		/// Allow null destination values. If false, destination objects will be created for deep object graphs. Default true.
		/// </summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000108 RID: 264
		// (set) Token: 0x06000109 RID: 265
		bool AllowNullDestinationValues { get; set; }

		/// <summary>
		/// Allow null destination collections. If true, null source collections result in null destination collections. Default false.
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600010A RID: 266
		// (set) Token: 0x0600010B RID: 267
		bool AllowNullCollections { get; set; }

		/// <summary>
		/// Naming convention for source members
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600010C RID: 268
		// (set) Token: 0x0600010D RID: 269
		INamingConvention SourceMemberNamingConvention { get; set; }

		/// <summary>
		/// Naming convention for destination members
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600010E RID: 270
		// (set) Token: 0x0600010F RID: 271
		INamingConvention DestinationMemberNamingConvention { get; set; }

		/// <summary>
		/// Create missing type maps during mapping, if necessary
		/// </summary>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000110 RID: 272
		// (set) Token: 0x06000111 RID: 273
		bool CreateMissingTypeMaps { get; set; }

		/// <summary>
		/// Specify common configuration for all type maps.
		/// </summary>
		/// <param name="configuration">configuration callback</param>
		// Token: 0x06000112 RID: 274
		void ForAllMaps(Action<TypeMap, IMappingExpression> configuration);

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000113 RID: 275
		// (set) Token: 0x06000114 RID: 276
		Func<PropertyInfo, bool> ShouldMapProperty { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000115 RID: 277
		// (set) Token: 0x06000116 RID: 278
		Func<FieldInfo, bool> ShouldMapField { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000117 RID: 279
		string ProfileName { get; }

		// Token: 0x06000118 RID: 280
		IMemberConfiguration AddMemberConfiguration();

		// Token: 0x06000119 RID: 281
		IConditionalObjectMapper AddConditionalObjectMapper();

		// Token: 0x0600011A RID: 282
		void IncludeSourceExtensionMethods(Assembly assembly);
	}
}
