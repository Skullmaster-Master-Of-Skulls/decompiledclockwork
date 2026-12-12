using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Provides data for the Error event.
	/// </summary>
	// Token: 0x02000071 RID: 113
	public class ErrorEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the current object the error event is being raised against.
		/// </summary>
		/// <value>The current object the error event is being raised against.</value>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001B627 File Offset: 0x00019827
		public object CurrentObject { get; }

		/// <summary>
		/// Gets the error context.
		/// </summary>
		/// <value>The error context.</value>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001B62F File Offset: 0x0001982F
		public ErrorContext ErrorContext { get; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.ErrorEventArgs" /> class.
		/// </summary>
		/// <param name="currentObject">The current object.</param>
		/// <param name="errorContext">The error context.</param>
		// Token: 0x06000641 RID: 1601 RVA: 0x0001B637 File Offset: 0x00019837
		public ErrorEventArgs(object currentObject, ErrorContext errorContext)
		{
			this.CurrentObject = currentObject;
			this.ErrorContext = errorContext;
		}
	}
}
