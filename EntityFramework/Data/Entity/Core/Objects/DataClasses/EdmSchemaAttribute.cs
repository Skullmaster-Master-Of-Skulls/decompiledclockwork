using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Attribute for static types
	/// </summary>
	// Token: 0x02000539 RID: 1337
	[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, AllowMultiple = true)]
	public sealed class EdmSchemaAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EdmSchemaAttribute" /> class.
		/// </summary>
		// Token: 0x060032F4 RID: 13044 RVA: 0x000F0829 File Offset: 0x000EEA29
		public EdmSchemaAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.Objects.DataClasses.EdmSchemaAttribute" /> class with a unique value for each model referenced by the assembly.
		/// </summary>
		/// <remarks>
		/// Setting this parameter to a unique value for each model file in a Visual Basic
		/// assembly will prevent the following error:
		/// "'System.Data.Entity.Core.Objects.DataClasses.EdmSchemaAttribute' cannot be specified more than once in this project, even with identical parameter values."
		/// </remarks>
		/// <param name="assemblyGuid">A string that is a unique GUID value for the model in the assembly.</param>
		// Token: 0x060032F5 RID: 13045 RVA: 0x000F0831 File Offset: 0x000EEA31
		public EdmSchemaAttribute(string assemblyGuid)
		{
			Check.NotNull<string>(assemblyGuid, "assemblyGuid");
		}
	}
}
