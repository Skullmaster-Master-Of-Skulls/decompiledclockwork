using System;

namespace System.Runtime
{
	/// <summary>Indicates that the .NET Framework class library method to which this attribute is applied is unlikely to be affected by servicing releases, and therefore is eligible to be inlined across Native Image Generator (NGen) images.</summary>
	// Token: 0x020006EC RID: 1772
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public sealed class TargetedPatchingOptOutAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.TargetedPatchingOptOutAttribute" /> class.</summary>
		/// <param name="reason">The reason why the method to which the <see cref="T:System.Runtime.TargetedPatchingOptOutAttribute" /> attribute is applied is considered to be eligible for inlining across Native Image Generator (NGen) images.</param>
		// Token: 0x06005009 RID: 20489 RVA: 0x00119BC2 File Offset: 0x00117DC2
		public TargetedPatchingOptOutAttribute(string reason)
		{
			this.m_reason = reason;
		}

		/// <summary>Gets the reason why the method to which this attribute is applied is considered to be eligible for inlining across Native Image Generator (NGen) images.</summary>
		/// <returns>The reason why the method is considered to be eligible for inlining across NGen images.</returns>
		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600500A RID: 20490 RVA: 0x00119BD1 File Offset: 0x00117DD1
		public string Reason
		{
			get
			{
				return this.m_reason;
			}
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x00119BD9 File Offset: 0x00117DD9
		private TargetedPatchingOptOutAttribute()
		{
		}

		// Token: 0x04002341 RID: 9025
		private string m_reason;
	}
}
