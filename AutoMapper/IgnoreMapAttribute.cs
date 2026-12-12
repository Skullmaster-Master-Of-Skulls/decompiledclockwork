using System;

namespace AutoMapper
{
	/// <summary>
	/// Ignore this member for validation and skip during mapping
	/// </summary>
	// Token: 0x02000011 RID: 17
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class IgnoreMapAttribute : Attribute
	{
	}
}
