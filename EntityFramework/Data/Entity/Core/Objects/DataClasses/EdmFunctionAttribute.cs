using System;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Indicates that the given method is a proxy for an EDM function.
	/// </summary>
	/// <remarks>
	/// Note that this attribute has been replaced by the <see cref="T:System.Data.Entity.DbFunctionAttribute" /> starting with EF6.
	/// </remarks>
	// Token: 0x020001FD RID: 509
	[Obsolete("This attribute has been replaced by System.Data.Entity.DbFunctionAttribute.")]
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	public sealed class EdmFunctionAttribute : DbFunctionAttribute
	{
		/// <summary>
		/// Creates a new DbFunctionAttribute instance.
		/// </summary>
		/// <param name="namespaceName"> The namespace name of the EDM function represented by the attributed method. </param>
		/// <param name="functionName"> The function name of the EDM function represented by the attributed method. </param>
		// Token: 0x060011DA RID: 4570 RVA: 0x0004C8D9 File Offset: 0x0004AAD9
		public EdmFunctionAttribute(string namespaceName, string functionName)
			: base(namespaceName, functionName)
		{
		}
	}
}
