using System;

namespace System.Data.Services.Common
{
	/// <summary>Marks a class as an entity type in WCF Data Services.</summary>
	// Token: 0x020000F8 RID: 248
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class DataServiceEntityAttribute : Attribute
	{
	}
}
