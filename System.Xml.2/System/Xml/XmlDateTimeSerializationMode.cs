using System;

namespace System.Xml
{
	/// <summary>Specifies how to treat the time value when converting between string and <see cref="T:System.DateTime" />.</summary>
	// Token: 0x0200007C RID: 124
	[__DynamicallyInvokable]
	public enum XmlDateTimeSerializationMode
	{
		/// <summary>Treat as local time. If the <see cref="T:System.DateTime" /> object represents a Coordinated Universal Time (UTC), it is converted to the local time.</summary>
		// Token: 0x040001E2 RID: 482
		[__DynamicallyInvokable]
		Local,
		/// <summary>Treat as a UTC. If the <see cref="T:System.DateTime" /> object represents a local time, it is converted to a UTC.</summary>
		// Token: 0x040001E3 RID: 483
		[__DynamicallyInvokable]
		Utc,
		/// <summary>Treat as a local time if a <see cref="T:System.DateTime" /> is being converted to a string.</summary>
		// Token: 0x040001E4 RID: 484
		[__DynamicallyInvokable]
		Unspecified,
		/// <summary>Time zone information should be preserved when converting.</summary>
		// Token: 0x040001E5 RID: 485
		[__DynamicallyInvokable]
		RoundtripKind
	}
}
