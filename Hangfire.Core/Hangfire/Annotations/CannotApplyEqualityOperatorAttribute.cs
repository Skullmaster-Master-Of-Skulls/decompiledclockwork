using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the value of the marked type (or its derivatives)
	/// cannot be compared using '==' or '!=' operators and <c>Equals()</c>
	/// should be used instead. However, using '==' or '!=' for comparison
	/// with <c>null</c> is always permitted.
	/// </summary>
	/// <example><code>
	/// [CannotApplyEqualityOperator]
	/// class NoEquality { }
	/// class UsesNoEquality 
	/// {
	///     public void Test() 
	///     {
	///         var ca1 = new NoEquality();
	///         var ca2 = new NoEquality();
	///         if (ca1 != null) // OK
	///         { 
	///             bool condition = ca1 == ca2; // Warning
	///         }
	///     }
	/// }
	/// </code></example>
	// Token: 0x02000098 RID: 152
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class CannotApplyEqualityOperatorAttribute : Attribute
	{
	}
}
