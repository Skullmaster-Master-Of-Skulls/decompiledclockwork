using System;

namespace System.Data.Services.Common
{
	/// <summary>Indicates that a class that is an entity type has a default binary data stream. </summary>
	// Token: 0x020000FB RID: 251
	[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
	public sealed class HasStreamAttribute : Attribute
	{
	}
}
