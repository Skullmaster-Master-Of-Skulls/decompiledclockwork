using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Identifies an assembly as a reference assembly, which contains metadata but no executable code.</summary>
	// Token: 0x020008B5 RID: 2229
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class ReferenceAssemblyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.ReferenceAssemblyAttribute" /> class.</summary>
		// Token: 0x06005CB5 RID: 23733 RVA: 0x00144F6A File Offset: 0x0014316A
		[__DynamicallyInvokable]
		public ReferenceAssemblyAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.ReferenceAssemblyAttribute" /> class by using the specified description.</summary>
		/// <param name="description">The description of the reference assembly.</param>
		// Token: 0x06005CB6 RID: 23734 RVA: 0x00144F72 File Offset: 0x00143172
		[__DynamicallyInvokable]
		public ReferenceAssemblyAttribute(string description)
		{
			this._description = description;
		}

		/// <summary>Gets the description of the reference assembly.</summary>
		/// <returns>The description of the reference assembly.</returns>
		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06005CB7 RID: 23735 RVA: 0x00144F81 File Offset: 0x00143181
		[__DynamicallyInvokable]
		public string Description
		{
			[__DynamicallyInvokable]
			get
			{
				return this._description;
			}
		}

		// Token: 0x04002980 RID: 10624
		private string _description;
	}
}
