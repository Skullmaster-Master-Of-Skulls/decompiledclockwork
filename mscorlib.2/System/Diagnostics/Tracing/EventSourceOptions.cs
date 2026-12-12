using System;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies overrides of default event settings such as the log level, keywords and operation code when the <see cref="M:System.Diagnostics.Tracing.EventSource.Write``1(System.String,System.Diagnostics.Tracing.EventSourceOptions,``0)" /> method is called.</summary>
	// Token: 0x0200041B RID: 1051
	[__DynamicallyInvokable]
	public struct EventSourceOptions
	{
		/// <summary>Gets or sets the event level applied to the event.</summary>
		/// <returns>The event level for the event. If not set, the default is Verbose (5).</returns>
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600350C RID: 13580 RVA: 0x000CDEF6 File Offset: 0x000CC0F6
		// (set) Token: 0x0600350D RID: 13581 RVA: 0x000CDEFE File Offset: 0x000CC0FE
		[__DynamicallyInvokable]
		public EventLevel Level
		{
			[__DynamicallyInvokable]
			get
			{
				return (EventLevel)this.level;
			}
			[__DynamicallyInvokable]
			set
			{
				this.level = checked((byte)value);
				this.valuesSet |= 4;
			}
		}

		/// <summary>Gets or sets the operation code to use for the specified event.</summary>
		/// <returns>The operation code to use for the specified event. If not set, the default is <see langword="Info" /> (0).</returns>
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x000CDF17 File Offset: 0x000CC117
		// (set) Token: 0x0600350F RID: 13583 RVA: 0x000CDF1F File Offset: 0x000CC11F
		[__DynamicallyInvokable]
		public EventOpcode Opcode
		{
			[__DynamicallyInvokable]
			get
			{
				return (EventOpcode)this.opcode;
			}
			[__DynamicallyInvokable]
			set
			{
				this.opcode = checked((byte)value);
				this.valuesSet |= 8;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06003510 RID: 13584 RVA: 0x000CDF38 File Offset: 0x000CC138
		internal bool IsOpcodeSet
		{
			get
			{
				return (this.valuesSet & 8) > 0;
			}
		}

		/// <summary>Gets or sets the keywords applied to the event. If this property is not set, the event's keywords will be <see langword="None" />.</summary>
		/// <returns>The keywords applied to the event, or <see langword="None" /> if no keywords are set.</returns>
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06003511 RID: 13585 RVA: 0x000CDF45 File Offset: 0x000CC145
		// (set) Token: 0x06003512 RID: 13586 RVA: 0x000CDF4D File Offset: 0x000CC14D
		[__DynamicallyInvokable]
		public EventKeywords Keywords
		{
			[__DynamicallyInvokable]
			get
			{
				return this.keywords;
			}
			[__DynamicallyInvokable]
			set
			{
				this.keywords = value;
				this.valuesSet |= 1;
			}
		}

		/// <summary>The event tags defined for this event source.</summary>
		/// <returns>Returns <see cref="T:System.Diagnostics.Tracing.EventTags" />.</returns>
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06003513 RID: 13587 RVA: 0x000CDF65 File Offset: 0x000CC165
		// (set) Token: 0x06003514 RID: 13588 RVA: 0x000CDF6D File Offset: 0x000CC16D
		[__DynamicallyInvokable]
		public EventTags Tags
		{
			[__DynamicallyInvokable]
			get
			{
				return this.tags;
			}
			[__DynamicallyInvokable]
			set
			{
				this.tags = value;
				this.valuesSet |= 2;
			}
		}

		/// <summary>The activity options defined for this event source.</summary>
		/// <returns>Returns <see cref="T:System.Diagnostics.Tracing.EventActivityOptions" />.</returns>
		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06003515 RID: 13589 RVA: 0x000CDF85 File Offset: 0x000CC185
		// (set) Token: 0x06003516 RID: 13590 RVA: 0x000CDF8D File Offset: 0x000CC18D
		[__DynamicallyInvokable]
		public EventActivityOptions ActivityOptions
		{
			[__DynamicallyInvokable]
			get
			{
				return this.activityOptions;
			}
			[__DynamicallyInvokable]
			set
			{
				this.activityOptions = value;
				this.valuesSet |= 16;
			}
		}

		// Token: 0x0400177C RID: 6012
		internal EventKeywords keywords;

		// Token: 0x0400177D RID: 6013
		internal EventTags tags;

		// Token: 0x0400177E RID: 6014
		internal EventActivityOptions activityOptions;

		// Token: 0x0400177F RID: 6015
		internal byte level;

		// Token: 0x04001780 RID: 6016
		internal byte opcode;

		// Token: 0x04001781 RID: 6017
		internal byte valuesSet;

		// Token: 0x04001782 RID: 6018
		internal const byte keywordsSet = 1;

		// Token: 0x04001783 RID: 6019
		internal const byte tagsSet = 2;

		// Token: 0x04001784 RID: 6020
		internal const byte levelSet = 4;

		// Token: 0x04001785 RID: 6021
		internal const byte opcodeSet = 8;

		// Token: 0x04001786 RID: 6022
		internal const byte activityOptionsSet = 16;
	}
}
