using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Represents a set of types to register and their registration settings.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public abstract class RegistrationConvention
	{
		/// <summary>
		/// Gets types to register.
		/// </summary>
		// Token: 0x06000021 RID: 33
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Could require computations")]
		public abstract IEnumerable<Type> GetTypes();

		/// <summary>
		/// Gets a function to get the types that will be requested for each type to configure.
		/// </summary>
		// Token: 0x06000022 RID: 34
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "API is easier to use with nested generics")]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Could require computations")]
		public abstract Func<Type, IEnumerable<Type>> GetFromTypes();

		/// <summary>
		/// Gets a function to get the name to use for the registration of each type.
		/// </summary>
		// Token: 0x06000023 RID: 35
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Could require computations")]
		public abstract Func<Type, string> GetName();

		/// <summary>
		/// Gets a function to get the <see cref="T:Microsoft.Practices.Unity.LifetimeManager" /> for the registration of each type. Defaults to no lifetime management.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000024 RID: 36
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Could require computations")]
		public abstract Func<Type, LifetimeManager> GetLifetimeManager();

		/// <summary>
		/// Gets a function to get the additional <see cref="T:Microsoft.Practices.Unity.InjectionMember" /> objects for the registration of each type. Defaults to no injection members.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000025 RID: 37
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "API is easier to use with nested generics")]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Could require computations")]
		public abstract Func<Type, IEnumerable<InjectionMember>> GetInjectionMembers();
	}
}
