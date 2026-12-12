using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Handles <see cref="T:Newtonsoft.Json.JsonSerializer" /> serialization callback events.
	/// </summary>
	/// <param name="o">The object that raised the callback event.</param>
	/// <param name="context">The streaming context.</param>
	// Token: 0x0200007C RID: 124
	// (Invoke) Token: 0x0600066F RID: 1647
	public delegate void SerializationCallback(object o, StreamingContext context);
}
