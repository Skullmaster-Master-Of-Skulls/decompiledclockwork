using System;

namespace System.Diagnostics.Tracing
{
	/// <summary>The <see cref="T:System.Diagnostics.Tracing.EventFieldAttribute" /> is placed on fields of user-defined types that are passed as <see cref="T:System.Diagnostics.Tracing.EventSource" /> payloads.</summary>
	// Token: 0x02000416 RID: 1046
	[AttributeUsage(AttributeTargets.Property)]
	[__DynamicallyInvokable]
	public class EventFieldAttribute : Attribute
	{
		/// <summary>Gets or sets the user-defined <see cref="T:System.Diagnostics.Tracing.EventFieldTags" /> value that is required for fields that contain data that isn't one of the supported types.</summary>
		/// <returns>Returns <see cref="T:System.Diagnostics.Tracing.EventFieldTags" />.</returns>
		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060034DD RID: 13533 RVA: 0x000CD98E File Offset: 0x000CBB8E
		// (set) Token: 0x060034DE RID: 13534 RVA: 0x000CD996 File Offset: 0x000CBB96
		[__DynamicallyInvokable]
		public EventFieldTags Tags
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060034DF RID: 13535 RVA: 0x000CD99F File Offset: 0x000CBB9F
		// (set) Token: 0x060034E0 RID: 13536 RVA: 0x000CD9A7 File Offset: 0x000CBBA7
		internal string Name { get; set; }

		/// <summary>Gets or sets the value that specifies how to format the value of a user-defined type.</summary>
		/// <returns>The value that specifies how to format the value of a user-defined type.</returns>
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060034E1 RID: 13537 RVA: 0x000CD9B0 File Offset: 0x000CBBB0
		// (set) Token: 0x060034E2 RID: 13538 RVA: 0x000CD9B8 File Offset: 0x000CBBB8
		[__DynamicallyInvokable]
		public EventFieldFormat Format
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventFieldAttribute" /> class.</summary>
		// Token: 0x060034E3 RID: 13539 RVA: 0x000CD9C1 File Offset: 0x000CBBC1
		[__DynamicallyInvokable]
		public EventFieldAttribute()
		{
		}
	}
}
