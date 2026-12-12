using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Handles <see cref="T:Newtonsoft.Json.JsonSerializer" /> serialization error callback events.
	/// </summary>
	/// <param name="o">The object that raised the callback event.</param>
	/// <param name="context">The streaming context.</param>
	/// <param name="errorContext">The error context.</param>
	// Token: 0x0200007D RID: 125
	// (Invoke) Token: 0x06000673 RID: 1651
	public delegate void SerializationErrorCallback(object o, StreamingContext context, ErrorContext errorContext);
}
