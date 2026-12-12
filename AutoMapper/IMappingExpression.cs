using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace AutoMapper
{
	/// <summary>
	/// Mapping configuration options for non-generic maps
	/// </summary>
	// Token: 0x02000016 RID: 22
	public interface IMappingExpression
	{
		/// <summary>
		/// Customize configuration for individual constructor parameter
		/// </summary>
		/// <param name="ctorParamName">Constructor parameter name</param>
		/// <param name="paramOptions">Options</param>
		/// <returns>Itself</returns>
		// Token: 0x06000082 RID: 130
		IMappingExpression ForCtorParam(string ctorParamName, Action<ICtorParamConfigurationExpression<object>> paramOptions);

		/// <summary>
		/// Create a type mapping from the destination to the source type, using the destination members as validation.
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x06000083 RID: 131
		IMappingExpression ReverseMap();

		/// <summary>
		/// Replace the original runtime instance with a new source instance. Useful when ORMs return proxy types with no relationships to runtime types.
		/// The returned source object will be mapped instead of what was supplied in the original source object.
		/// </summary>
		/// <param name="substituteFunc">Substitution function</param>
		/// <returns>New source object to map.</returns>
		// Token: 0x06000084 RID: 132
		IMappingExpression Substitute(Func<object, object> substituteFunc);

		/// <summary>
		/// Construct the destination object using the service locator
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x06000085 RID: 133
		IMappingExpression ConstructUsingServiceLocator();

		/// <summary>
		/// For self-referential types, limit recurse depth
		/// </summary>
		/// <param name="depth">Number of levels to limit to</param>
		/// <returns>Itself</returns>
		// Token: 0x06000086 RID: 134
		IMappingExpression MaxDepth(int depth);

		/// <summary>
		/// Supply a custom instantiation expression for the destination type for LINQ projection
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the source object</param>
		/// <returns>Itself</returns>
		// Token: 0x06000087 RID: 135
		IMappingExpression ConstructProjectionUsing(LambdaExpression ctor);

		/// <summary>
		/// Supply a custom instantiation function for the destination type, based on the entire resolution context
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the current resolution context</param>
		/// <returns>Itself</returns>
		// Token: 0x06000088 RID: 136
		IMappingExpression ConstructUsing(Func<ResolutionContext, object> ctor);

		/// <summary>
		/// Supply a custom instantiation function for the destination type
		/// </summary>
		/// <param name="ctor">Callback to create the destination type given the source object</param>
		/// <returns>Itself</returns>
		// Token: 0x06000089 RID: 137
		IMappingExpression ConstructUsing(Func<object, object> ctor);

		/// <summary>
		/// Skip member mapping and use a custom expression during LINQ projection
		/// </summary>
		/// <param name="projectionExpression">Projection expression</param>
		// Token: 0x0600008A RID: 138
		void ProjectUsing(Expression<Func<object, object>> projectionExpression);

		/// <summary>
		/// Customize configuration for all members
		/// </summary>
		/// <param name="memberOptions">Callback for member options</param>
		// Token: 0x0600008B RID: 139
		void ForAllMembers(Action<IMemberConfigurationExpression> memberOptions);

		/// <summary>
		/// Customize configuration for an individual source member
		/// </summary>
		/// <param name="sourceMemberName">Source member name</param>
		/// <param name="memberOptions">Callback for member configuration options</param>
		/// <returns>Itself</returns>
		// Token: 0x0600008C RID: 140
		IMappingExpression ForSourceMember(string sourceMemberName, Action<ISourceMemberConfigurationExpression> memberOptions);

		/// <summary>
		/// Assign a profile to the current type map
		/// </summary>
		/// <param name="profileName">Profile name</param>
		/// <returns>Itself</returns>
		// Token: 0x0600008D RID: 141
		IMappingExpression WithProfile(string profileName);

		/// <summary>
		/// Skip normal member mapping and convert using a <see cref="T:AutoMapper.ITypeConverter`2" /> instantiated during mapping
		/// </summary>
		/// <typeparam name="TTypeConverter">Type converter type</typeparam>
		// Token: 0x0600008E RID: 142
		void ConvertUsing<TTypeConverter>();

		/// <summary>
		/// Skip normal member mapping and convert using a <see cref="T:AutoMapper.ITypeConverter`2" /> instantiated during mapping
		/// Use this method if you need to specify the converter type at runtime
		/// </summary>
		/// <param name="typeConverterType">Type converter type</param>
		// Token: 0x0600008F RID: 143
		void ConvertUsing(Type typeConverterType);

		/// <summary>
		/// Override the destination type mapping for looking up configuration and instantiation
		/// </summary>
		/// <param name="typeOverride"></param>
		// Token: 0x06000090 RID: 144
		void As(Type typeOverride);

		/// <summary>
		/// Customize individual members
		/// </summary>
		/// <param name="name">Name of the member</param>
		/// <param name="memberOptions">Callback for configuring member</param>
		/// <returns>Itself</returns>
		// Token: 0x06000091 RID: 145
		IMappingExpression ForMember(string name, Action<IMemberConfigurationExpression> memberOptions);

		/// <summary>
		/// Include this configuration in derived types' maps
		/// </summary>
		/// <param name="derivedSourceType">Derived source type</param>
		/// <param name="derivedDestinationType">Derived destination type</param>
		/// <returns>Itself</returns>
		// Token: 0x06000092 RID: 146
		IMappingExpression Include(Type derivedSourceType, Type derivedDestinationType);

		/// <summary>
		/// Ignores all destination properties that have either a private or protected setter, forcing the mapper to respect encapsulation (note: order matters, so place this before explicit configuration of any properties with an inaccessible setter)
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x06000093 RID: 147
		IMappingExpression IgnoreAllPropertiesWithAnInaccessibleSetter();

		/// <summary>
		/// When using ReverseMap, ignores all source properties that have either a private or protected setter, keeping the reverse mapping consistent with the forward mapping (note: destination properties with an inaccessible setter may still be mapped unless IgnoreAllPropertiesWithAnInaccessibleSetter is also used)
		/// </summary>
		/// <returns>Itself</returns>
		// Token: 0x06000094 RID: 148
		IMappingExpression IgnoreAllSourcePropertiesWithAnInaccessibleSetter();

		/// <summary>
		/// Include the base type map's configuration in this map
		/// </summary>
		/// <param name="sourceBase">Base source type</param>
		/// <param name="destinationBase">Base destination type</param>
		/// <returns></returns>
		// Token: 0x06000095 RID: 149
		IMappingExpression IncludeBase(Type sourceBase, Type destinationBase);

		/// <summary>
		/// Execute a custom function to the source and/or destination types before member mapping
		/// </summary>
		/// <param name="beforeFunction">Callback for the source/destination types</param>
		/// <returns>Itself</returns>
		// Token: 0x06000096 RID: 150
		IMappingExpression BeforeMap(Action<object, object> beforeFunction);

		/// <summary>
		/// Execute a custom mapping action before member mapping
		/// </summary>
		/// <typeparam name="TMappingAction">Mapping action type instantiated during mapping</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x06000097 RID: 151
		IMappingExpression BeforeMap<TMappingAction>() where TMappingAction : IMappingAction<object, object>;

		/// <summary>
		/// Execute a custom function to the source and/or destination types after member mapping
		/// </summary>
		/// <param name="afterFunction">Callback for the source/destination types</param>
		/// <returns>Itself</returns>
		// Token: 0x06000098 RID: 152
		IMappingExpression AfterMap(Action<object, object> afterFunction);

		/// <summary>
		/// Execute a custom mapping action after member mapping
		/// </summary>
		/// <typeparam name="TMappingAction">Mapping action type instantiated during mapping</typeparam>
		/// <returns>Itself</returns>
		// Token: 0x06000099 RID: 153
		IMappingExpression AfterMap<TMappingAction>() where TMappingAction : IMappingAction<object, object>;

		/// <summary>
		/// The current TypeMap being configured
		/// </summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600009A RID: 154
		[EditorBrowsable(EditorBrowsableState.Never)]
		TypeMap TypeMap { get; }
	}
}
