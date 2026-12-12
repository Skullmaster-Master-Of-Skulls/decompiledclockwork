using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> that lets you specify that
	/// an array containing the registered instances of a generic type parameter 
	/// should be resolved.
	/// </summary>
	// Token: 0x02000081 RID: 129
	public class GenericResolvedArrayParameter : InjectionParameterValue
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.GenericResolvedArrayParameter" /> instance that specifies
		/// that the given named generic parameter should be resolved.
		/// </summary>
		/// <param name="genericParameterName">The generic parameter name to resolve.</param>
		/// <param name="elementValues">The values for the elements, that will
		/// be converted to <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> objects.</param>
		// Token: 0x0600024C RID: 588 RVA: 0x00007A9E File Offset: 0x00005C9E
		public GenericResolvedArrayParameter(string genericParameterName, params object[] elementValues)
		{
			Guard.ArgumentNotNull(genericParameterName, "genericParameterName");
			this.genericParameterName = genericParameterName;
			this.elementValues.AddRange(InjectionParameterValue.ToParameters(elementValues));
		}

		/// <summary>
		/// Name for the type represented by this <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" />.
		/// This may be an actual type name or a generic argument name.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00007AD4 File Offset: 0x00005CD4
		public override string ParameterTypeName
		{
			get
			{
				return this.genericParameterName + "[]";
			}
		}

		/// <summary>
		/// Test to see if this parameter value has a matching type for the given type.
		/// </summary>
		/// <param name="t">Type to check.</param>
		/// <returns>True if this parameter value is compatible with type <paramref name="t" />,
		/// false if not.</returns>
		/// <remarks>A type is considered compatible if it is an array type of rank one
		/// and its element type is a generic type parameter with a name matching this generic
		/// parameter name configured for the receiver.</remarks>
		// Token: 0x0600024E RID: 590 RVA: 0x00007AE8 File Offset: 0x00005CE8
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public override bool MatchesType(Type t)
		{
			Guard.ArgumentNotNull(t, "t");
			if (!t.IsArray || t.GetArrayRank() != 1)
			{
				return false;
			}
			Type elementType = t.GetElementType();
			return elementType.GetTypeInfo().IsGenericParameter && elementType.GetTypeInfo().Name == this.genericParameterName;
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToBuild">Type that contains the member that needs this parameter. Used
		/// to resolve open generic parameters.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x0600024F RID: 591 RVA: 0x00007B40 File Offset: 0x00005D40
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			this.GuardTypeToBuildIsGeneric(typeToBuild);
			this.GuardTypeToBuildHasMatchingGenericParameter(typeToBuild);
			Type namedGenericParameter = new ReflectionHelper(typeToBuild).GetNamedGenericParameter(this.genericParameterName);
			List<IDependencyResolverPolicy> list = new List<IDependencyResolverPolicy>();
			foreach (InjectionParameterValue injectionParameterValue in this.elementValues)
			{
				list.Add(injectionParameterValue.GetResolverPolicy(typeToBuild));
			}
			return new ResolvedArrayWithElementsResolverPolicy(namedGenericParameter, list.ToArray());
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00007BCC File Offset: 0x00005DCC
		private void GuardTypeToBuildIsGeneric(Type typeToBuild)
		{
			if (!typeToBuild.GetTypeInfo().IsGenericType)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NotAGenericType, new object[]
				{
					typeToBuild.GetTypeInfo().Name,
					this.genericParameterName
				}));
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00007C1C File Offset: 0x00005E1C
		private void GuardTypeToBuildHasMatchingGenericParameter(Type typeToBuild)
		{
			foreach (Type type in typeToBuild.GetGenericTypeDefinition().GetTypeInfo().GenericTypeParameters)
			{
				if (type.GetTypeInfo().Name == this.genericParameterName)
				{
					return;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoMatchingGenericArgument, new object[]
			{
				typeToBuild.GetTypeInfo().Name,
				this.genericParameterName
			}));
		}

		// Token: 0x0400007E RID: 126
		private readonly string genericParameterName;

		// Token: 0x0400007F RID: 127
		private readonly List<InjectionParameterValue> elementValues = new List<InjectionParameterValue>();
	}
}
