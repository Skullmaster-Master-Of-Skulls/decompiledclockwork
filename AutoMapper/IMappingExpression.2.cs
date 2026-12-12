using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace AutoMapper
{
	/// <summary>
	/// Mapping configuration options
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	/// <typeparam name="TDestination">Destination type</typeparam>
	// Token: 0x02000017 RID: 23
	public interface IMappingExpression<TSource, TDestination>
	{
		/// <summary>
		/// Customize configuration for individual member
		/// </summary>
		/// <param name="destinationMember">Expression to the top-level destination member. This must be a member on the <typeparamref name="TDestination" />TDestination</param> type
		/// <param name="memberOptions">Callback for member options</param>
		/// <returns>Itself</returns>
		// Token: 0x0600009B RID: 155
		IMappingExpression<TSource, TDestination> ForMember(Expression<Func<TDestination, object>> destinationMember, Action<IMemberConfigurationExpression<TSource>> memberOptions);

		/// <summary>
		/// Customize configuration for individual member. Used when the name isn't known at compile-time
		/// </summary>
		/// <param name="name">Destination member name</param>
		/// <param name="memberOptions">Callback for member options</param>
		/// <returns></returns>
		// Token: 0x0600009C RID: 156
		IMappingExpression<TSource, TDestination> ForMember(string name, Action<IMemberConfigurationExpression<TSource>> memberOptions);

		/// <summary>
		/// Customize configuration for all members
		/// </summary>
		/// <param name="memberOptions">Callback for member options</param>
		// Token: 0x0600009D RID: 157
		void ForAllMembers(Action<IMemberConfigurationExpression<TSource>> memberOptions);

		/// <summary>
		/// Ignores all <typeparamref name="TDestination" /> properties that have either a private or protected setter, forcing the mapper to respect encapsulation (note: order matters, so place this before explicit configuration of any properties with an inaccessible setter)
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x0600009E RID: 158
		IMappingExpression<TSource, TDestination> IgnoreAllPropertiesWithAnInaccessibleSetter();

		/// <summary>
		/// When using ReverseMap, ignores all <typeparamref name="TSource" /> properties that have either a private or protected setter, keeping the reverse mapping consistent with the forward mapping (note: <typeparamref name="TDestination" /> properties with an inaccessible setter may still be mapped unless IgnoreAllPropertiesWithAnInaccessibleSetter is also used)
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x0600009F RID: 159
		IMappingExpression<TSource, TDestination> IgnoreAllSourcePropertiesWithAnInaccessibleSetter();

		/// <summary>
		/// Include this configuration in derived types' maps
		/// </summary>
		/// <typeparam name="TOtherSource">Derived source type</typeparam>
		/// <typeparam name="TOtherDestination">Derived destination type</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x060000A0 RID: 160
		IMappingExpression<TSource, TDestination> Include<TOtherSource, TOtherDestination>() where TOtherSource : TSource where TOtherDestination : TDestination;

		/// <summary>
		/// Include the base type map's configuration in this map
		/// </summary>
		/// <typeparam name="TSourceBase">Base source type</typeparam>
		/// <typeparam name="TDestinationBase">Base destination type</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x060000A1 RID: 161
		IMappingExpression<TSource, TDestination> IncludeBase<TSourceBase, TDestinationBase>();

		/// <summary>
		/// Include this configuration in derived types' maps
		/// </summary>
		/// <param name="derivedSourceType">Derived source type</param>
		/// <param name="derivedDestinationType">Derived destination type</param>
		/// <returns>Itself</returns>
		// Token: 0x060000A2 RID: 162
		IMappingExpression<TSource, TDestination> Include(Type derivedSourceType, Type derivedDestinationType);

		/// <summary>
		/// Assign a profile to the current type map
		/// </summary>
		/// <param name="profileName">Name of the profile</param>
		/// <returns>Itself</returns>
		// Token: 0x060000A3 RID: 163
		IMappingExpression<TSource, TDestination> WithProfile(string profileName);

		/// <summary>
		/// Skip member mapping and use a custom expression during LINQ projection
		/// </summary>
		/// <param name="projectionExpression">Projection expression</param>
		// Token: 0x060000A4 RID: 164
		void ProjectUsing(Expression<Func<TSource, TDestination>> projectionExpression);

		/// <summary>
		/// Skip member mapping and use a custom function to convert to the destination type
		/// </summary>
		/// <param name="mappingFunction">Callback to convert from source type to destination type</param>
		// Token: 0x060000A5 RID: 165
		void ConvertUsing(Func<TSource, TDestination> mappingFunction);

		/// <summary>
		/// Skip member mapping and use a custom function to convert to the destination type
		/// </summary>
		/// <param name="mappingFunction">Callback to convert from source type to destination type</param>
		// Token: 0x060000A6 RID: 166
		void ConvertUsing(Func<ResolutionContext, TDestination> mappingFunction);

		/// <summary>
		/// Skip member mapping and use a custom function to convert to the destination type
		/// </summary>
		/// <param name="mappingFunction">Callback to convert from source type to destination type</param>
		// Token: 0x060000A7 RID: 167
		void ConvertUsing(Func<ResolutionContext, TSource, TDestination> mappingFunction);

		/// <summary>
		/// Skip member mapping and use a custom type converter instance to convert to the destination type
		/// </summary>
		/// <param name="converter">Type converter instance</param>
		// Token: 0x060000A8 RID: 168
		void ConvertUsing(ITypeConverter<TSource, TDestination> converter);

		/// <summary>
		/// Skip member mapping and use a custom type converter instance to convert to the destination type
		/// </summary>
		/// <typeparam name="TTypeConverter">Type converter type</typeparam>
		// Token: 0x060000A9 RID: 169
		void ConvertUsing<TTypeConverter>() where TTypeConverter : ITypeConverter<TSource, TDestination>;

		/// <summary>
		/// Execute a custom function to the source and/or destination types before member mapping
		/// </summary>
		/// <param name="beforeFunction">Callback for the source/destination types</param>
		/// <returns>Itself</returns>
		// Token: 0x060000AA RID: 170
		IMappingExpression<TSource, TDestination> BeforeMap(Action<TSource, TDestination> beforeFunction);

		/// <summary>
		/// Execute a custom mapping action before member mapping
		/// </summary>
		/// <typeparam name="TMappingAction">Mapping action type instantiated during mapping</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x060000AB RID: 171
		IMappingExpression<TSource, TDestination> BeforeMap<TMappingAction>() where TMappingAction : IMappingAction<TSource, TDestination>;

		/// <summary>
		/// Execute a custom function to the source and/or destination types after member mapping
		/// </summary>
		/// <param name="afterFunction">Callback for the source/destination types</param>
		/// <returns>Itself</returns>
		// Token: 0x060000AC RID: 172
		IMappingExpression<TSource, TDestination> AfterMap(Action<TSource, TDestination> afterFunction);

		/// <summary>
		/// Execute a custom mapping action after member mapping
		/// </summary>
		/// <typeparam name="TMappingAction">Mapping action type instantiated during mapping</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x060000AD RID: 173
		IMappingExpression<TSource, TDestination> AfterMap<TMappingAction>() where TMappingAction : IMappingAction<TSource, TDestination>;

		/// <summary>
		/// Supply a custom instantiation function for the destination type
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the source object</param>
		/// <returns>Itself</returns>
		// Token: 0x060000AE RID: 174
		IMappingExpression<TSource, TDestination> ConstructUsing(Func<TSource, TDestination> ctor);

		/// <summary>
		/// Supply a custom instantiation expression for the destination type for LINQ projection
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the source object</param>
		/// <returns>Itself</returns>
		// Token: 0x060000AF RID: 175
		IMappingExpression<TSource, TDestination> ConstructProjectionUsing(Expression<Func<TSource, TDestination>> ctor);

		/// <summary>
		/// Supply a custom instantiation function for the destination type, based on the entire resolution context
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the current resolution context</param>
		/// <returns>Itself</returns>
		// Token: 0x060000B0 RID: 176
		IMappingExpression<TSource, TDestination> ConstructUsing(Func<ResolutionContext, TDestination> ctor);

		/// <summary>
		/// Override the destination type mapping for looking up configuration and instantiation
		/// </summary>
		/// <typeparam name="T">Destination type to use</typeparam>
		// Token: 0x060000B1 RID: 177
		void As<T>();

		/// <summary>
		/// For self-referential types, limit recurse depth
		/// </summary>
		/// <param name="depth">Number of levels to limit to</param>
		/// <returns>Itself</returns>
		// Token: 0x060000B2 RID: 178
		IMappingExpression<TSource, TDestination> MaxDepth(int depth);

		/// <summary>
		/// Construct the destination object using the service locator
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x060000B3 RID: 179
		IMappingExpression<TSource, TDestination> ConstructUsingServiceLocator();

		/// <summary>
		/// Create a type mapping from the destination to the source type, using the <typeparamref name="TDestination" /> members as validation
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x060000B4 RID: 180
		IMappingExpression<TDestination, TSource> ReverseMap();

		/// <summary>
		/// Customize configuration for an individual source member
		/// </summary>
		/// <param name="sourceMember">Expression to source member. Must be a member of the <typeparamref name="TSource" /> type</param>
		/// <param name="memberOptions">Callback for member configuration options</param>
		/// <returns>Itself</returns>
		// Token: 0x060000B5 RID: 181
		IMappingExpression<TSource, TDestination> ForSourceMember(Expression<Func<TSource, object>> sourceMember, Action<ISourceMemberConfigurationExpression> memberOptions);

		/// <summary>
		/// Customize configuration for an individual source member. Member name not known until runtime
		/// </summary>
		/// <param name="sourceMemberName">Expression to source member. Must be a member of the <typeparamref name="TSource" /> type</param>
		/// <param name="memberOptions">Callback for member configuration options</param>
		/// <returns>Itself</returns>
		// Token: 0x060000B6 RID: 182
		IMappingExpression<TSource, TDestination> ForSourceMember(string sourceMemberName, Action<ISourceMemberConfigurationExpression> memberOptions);

		/// <summary>
		/// Replace the original runtime instance with a new source instance. Useful when ORMs return proxy types with no relationships to runtime types.
		/// The returned source object will be mapped instead of what was supplied in the original source object.
		/// </summary>
		/// <param name="substituteFunc">Substitution function</param>
		/// <returns>New source object to map.</returns>
		// Token: 0x060000B7 RID: 183
		IMappingExpression<TSource, TDestination> Substitute(Func<TSource, object> substituteFunc);

		/// <summary>
		/// Customize configuration for individual constructor parameter
		/// </summary>
		/// <param name="ctorParamName">Constructor parameter name</param>
		/// <param name="paramOptions">Options</param>
		/// <returns>Itself</returns>
		// Token: 0x060000B8 RID: 184
		IMappingExpression<TSource, TDestination> ForCtorParam(string ctorParamName, Action<ICtorParamConfigurationExpression<TSource>> paramOptions);

		/// <summary>
		/// The current TypeMap being configured
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B9 RID: 185
		[EditorBrowsable(EditorBrowsableState.Never)]
		TypeMap TypeMap { get; }
	}
}
