using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Marks the class as containing condition methods.
	/// </summary>
	// Token: 0x02000035 RID: 53
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class ConditionMethodsAttribute : Attribute
	{
	}
}
