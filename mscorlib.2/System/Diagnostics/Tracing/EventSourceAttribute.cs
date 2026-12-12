using System;

namespace System.Diagnostics.Tracing
{
	/// <summary>Allows the event tracing for Windows (ETW) name to be defined independently of the name of the event source class.</summary>
	// Token: 0x020003F9 RID: 1017
	[AttributeUsage(AttributeTargets.Class)]
	[__DynamicallyInvokable]
	public sealed class EventSourceAttribute : Attribute
	{
		/// <summary>Gets or sets the name of the event source.</summary>
		/// <returns>The name of the event source.</returns>
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x000C9C05 File Offset: 0x000C7E05
		// (set) Token: 0x06003401 RID: 13313 RVA: 0x000C9C0D File Offset: 0x000C7E0D
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		/// <summary>Gets or sets the event source identifier.</summary>
		/// <returns>The event source identifier.</returns>
		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06003402 RID: 13314 RVA: 0x000C9C16 File Offset: 0x000C7E16
		// (set) Token: 0x06003403 RID: 13315 RVA: 0x000C9C1E File Offset: 0x000C7E1E
		[__DynamicallyInvokable]
		public string Guid
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		/// <summary>Gets or sets the name of the localization resource file.</summary>
		/// <returns>The name of the localization resource file, or <see langword="null" /> if the localization resource file does not exist.</returns>
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06003404 RID: 13316 RVA: 0x000C9C27 File Offset: 0x000C7E27
		// (set) Token: 0x06003405 RID: 13317 RVA: 0x000C9C2F File Offset: 0x000C7E2F
		[__DynamicallyInvokable]
		public string LocalizationResources
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceAttribute" /> class.</summary>
		// Token: 0x06003406 RID: 13318 RVA: 0x000C9C38 File Offset: 0x000C7E38
		[__DynamicallyInvokable]
		public EventSourceAttribute()
		{
		}
	}
}
