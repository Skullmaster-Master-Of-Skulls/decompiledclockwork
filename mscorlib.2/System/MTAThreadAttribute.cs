using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Indicates that the COM threading model for an application is multithreaded apartment (MTA).</summary>
	// Token: 0x02000141 RID: 321
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class MTAThreadAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.MTAThreadAttribute" /> class.</summary>
		// Token: 0x0600133F RID: 4927 RVA: 0x000387BE File Offset: 0x000369BE
		[__DynamicallyInvokable]
		public MTAThreadAttribute()
		{
		}
	}
}
