using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates that any private members contained in an assembly's types are not available to reflection.</summary>
	// Token: 0x02000885 RID: 2181
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class DisablePrivateReflectionAttribute : Attribute
	{
		/// <summary>Initializes a new instances of the <see cref="T:System.Runtime.CompilerServices.DisablePrivateReflectionAttribute" /> class.</summary>
		// Token: 0x06005C7B RID: 23675 RVA: 0x00144CB0 File Offset: 0x00142EB0
		[__DynamicallyInvokable]
		public DisablePrivateReflectionAttribute()
		{
		}
	}
}
