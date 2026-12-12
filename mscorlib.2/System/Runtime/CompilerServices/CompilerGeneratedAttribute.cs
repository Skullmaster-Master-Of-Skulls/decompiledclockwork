using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Distinguishes a compiler-generated element from a user-generated element. This class cannot be inherited.</summary>
	// Token: 0x02000880 RID: 2176
	[AttributeUsage(AttributeTargets.All, Inherited = true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class CompilerGeneratedAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.CompilerGeneratedAttribute" /> class.</summary>
		// Token: 0x06005C6F RID: 23663 RVA: 0x00144961 File Offset: 0x00142B61
		[__DynamicallyInvokable]
		public CompilerGeneratedAttribute()
		{
		}
	}
}
