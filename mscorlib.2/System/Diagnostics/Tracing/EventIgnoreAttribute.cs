using System;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies a property should be ignored when writing an event type with the <see cref="M:System.Diagnostics.Tracing.EventSource.Write``1(System.String,System.Diagnostics.Tracing.EventSourceOptions@,``0@)" /> method.</summary>
	// Token: 0x02000418 RID: 1048
	[AttributeUsage(AttributeTargets.Property)]
	[__DynamicallyInvokable]
	public class EventIgnoreAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventIgnoreAttribute" /> class.</summary>
		// Token: 0x060034E4 RID: 13540 RVA: 0x000CD9C9 File Offset: 0x000CBBC9
		[__DynamicallyInvokable]
		public EventIgnoreAttribute()
		{
		}
	}
}
