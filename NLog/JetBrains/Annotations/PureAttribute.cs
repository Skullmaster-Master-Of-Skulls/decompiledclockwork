using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// Indicates that a method does not make any observable state changes.
	/// The same as <c>System.Diagnostics.Contracts.PureAttribute</c>
	/// </summary>
	/// <example><code>
	/// [Pure] private int Multiply(int x, int y) { return x * y; }
	/// public void Foo() {
	///   const int a = 2, b = 2;
	///   Multiply(a, b); // Waring: Return value of pure method is not used
	/// }
	/// </code></example>
	// Token: 0x02000011 RID: 17
	[AttributeUsage(AttributeTargets.Method, Inherited = true)]
	internal sealed class PureAttribute : Attribute
	{
	}
}
