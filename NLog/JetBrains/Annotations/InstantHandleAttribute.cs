using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// Tells code analysis engine if the parameter is completely handled
	/// when the invoked method is on stack. If the parameter is a delegate,
	/// indicates that delegate is executed while the method is executed.
	/// If the parameter is an enumerable, indicates that it is enumerated
	/// while the method is executed
	/// </summary>
	// Token: 0x02000010 RID: 16
	[AttributeUsage(AttributeTargets.Parameter, Inherited = true)]
	internal sealed class InstantHandleAttribute : Attribute
	{
	}
}
