using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies that a type contains an unmanaged array that might potentially overflow. This class cannot be inherited.</summary>
	// Token: 0x02000894 RID: 2196
	[AttributeUsage(AttributeTargets.Struct)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class UnsafeValueTypeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.UnsafeValueTypeAttribute" /> class.</summary>
		// Token: 0x06005C91 RID: 23697 RVA: 0x00144DB4 File Offset: 0x00142FB4
		[__DynamicallyInvokable]
		public UnsafeValueTypeAttribute()
		{
		}
	}
}
