using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the value of the marked element could never be <c>null</c>
	/// </summary>
	/// <example><code>
	/// [NotNull] 
	/// public object Foo() 
	/// {
	///     return null; // Warning: Possible 'null' assignment
	/// }
	/// </code></example>
	// Token: 0x02000092 RID: 146
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.Delegate)]
	public sealed class NotNullAttribute : Attribute
	{
	}
}
