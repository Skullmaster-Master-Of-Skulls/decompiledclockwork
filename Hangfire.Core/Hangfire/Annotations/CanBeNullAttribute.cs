using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the value of the marked element could be <c>null</c> sometimes,
	/// so the check for <c>null</c> is necessary before its usage
	/// </summary>
	/// <example><code>
	/// [CanBeNull] 
	/// public object Test() { return null; }
	///
	/// public void UseTest() 
	/// {
	///     var p = Test();
	///     var s = p.ToString(); // Warning: Possible 'System.NullReferenceException'
	/// }
	/// </code></example>
	// Token: 0x02000091 RID: 145
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.Delegate)]
	public sealed class CanBeNullAttribute : Attribute
	{
	}
}
