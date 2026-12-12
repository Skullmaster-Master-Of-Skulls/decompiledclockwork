using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base type for objects that are used to configure parameters for
	/// constructor or method injection, or for getting the value to
	/// be injected into a property.
	/// </summary>
	// Token: 0x02000015 RID: 21
	public abstract class InjectionParameterValue
	{
		/// <summary>
		/// Name for the type represented by this <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" />.
		/// This may be an actual type name or a generic argument name.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000044 RID: 68
		public abstract string ParameterTypeName { get; }

		/// <summary>
		/// Test to see if this parameter value has a matching type for the given type.
		/// </summary>
		/// <param name="t">Type to check.</param>
		/// <returns>True if this parameter value is compatible with type <paramref name="t" />,
		/// false if not.</returns>
		// Token: 0x06000045 RID: 69
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "Parameter is meaningful enough in context")]
		public abstract bool MatchesType(Type t);

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToBuild">Type that contains the member that needs this parameter. Used
		/// to resolve open generic parameters.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x06000046 RID: 70
		public abstract IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild);

		/// <summary>
		/// Convert the given set of arbitrary values to a sequence of InjectionParameterValue
		/// objects. The rules are: If it's already an InjectionParameterValue, return it. If
		/// it's a Type, return a ResolvedParameter object for that type. Otherwise return
		/// an InjectionParameter object for that value.
		/// </summary>
		/// <param name="values">The values to build the sequence from.</param>
		/// <returns>The resulting converted sequence.</returns>
		// Token: 0x06000047 RID: 71 RVA: 0x00002B98 File Offset: 0x00000D98
		public static IEnumerable<InjectionParameterValue> ToParameters(params object[] values)
		{
			foreach (object value in values)
			{
				yield return InjectionParameterValue.ToParameter(value);
			}
			yield break;
		}

		/// <summary>
		/// Convert an arbitrary value to an InjectionParameterValue object. The rules are: 
		/// If it's already an InjectionParameterValue, return it. If it's a Type, return a
		/// ResolvedParameter object for that type. Otherwise return an InjectionParameter
		/// object for that value.
		/// </summary>
		/// <param name="value">The value to convert.</param>
		/// <returns>The resulting <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" />.</returns>
		// Token: 0x06000048 RID: 72 RVA: 0x00002BB8 File Offset: 0x00000DB8
		public static InjectionParameterValue ToParameter(object value)
		{
			InjectionParameterValue injectionParameterValue = value as InjectionParameterValue;
			if (injectionParameterValue != null)
			{
				return injectionParameterValue;
			}
			Type type = value as Type;
			if (type != null)
			{
				return new ResolvedParameter(type);
			}
			return new InjectionParameter(value);
		}
	}
}
