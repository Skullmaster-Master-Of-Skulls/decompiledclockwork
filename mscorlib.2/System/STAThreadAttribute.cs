using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Indicates that the COM threading model for an application is single-threaded apartment (STA).</summary>
	// Token: 0x02000140 RID: 320
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class STAThreadAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.STAThreadAttribute" /> class.</summary>
		// Token: 0x0600133E RID: 4926 RVA: 0x000387B6 File Offset: 0x000369B6
		[__DynamicallyInvokable]
		public STAThreadAttribute()
		{
		}
	}
}
