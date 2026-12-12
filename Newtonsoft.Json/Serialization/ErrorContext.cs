using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Provides information surrounding an error.
	/// </summary>
	// Token: 0x02000070 RID: 112
	public class ErrorContext
	{
		// Token: 0x06000636 RID: 1590 RVA: 0x0001B5C0 File Offset: 0x000197C0
		internal ErrorContext(object originalObject, object member, string path, Exception error)
		{
			this.OriginalObject = originalObject;
			this.Member = member;
			this.Error = error;
			this.Path = path;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001B5E5 File Offset: 0x000197E5
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001B5ED File Offset: 0x000197ED
		internal bool Traced { get; set; }

		/// <summary>
		/// Gets the error.
		/// </summary>
		/// <value>The error.</value>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001B5F6 File Offset: 0x000197F6
		public Exception Error { get; }

		/// <summary>
		/// Gets the original object that caused the error.
		/// </summary>
		/// <value>The original object that caused the error.</value>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001B5FE File Offset: 0x000197FE
		public object OriginalObject { get; }

		/// <summary>
		/// Gets the member that caused the error.
		/// </summary>
		/// <value>The member that caused the error.</value>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001B606 File Offset: 0x00019806
		public object Member { get; }

		/// <summary>
		/// Gets the path of the JSON location where the error occurred.
		/// </summary>
		/// <value>The path of the JSON location where the error occurred.</value>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001B60E File Offset: 0x0001980E
		public string Path { get; }

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:Newtonsoft.Json.Serialization.ErrorContext" /> is handled.
		/// </summary>
		/// <value><c>true</c> if handled; otherwise, <c>false</c>.</value>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001B616 File Offset: 0x00019816
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001B61E File Offset: 0x0001981E
		public bool Handled { get; set; }
	}
}
