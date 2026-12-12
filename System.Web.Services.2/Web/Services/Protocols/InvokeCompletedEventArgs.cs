using System;
using System.ComponentModel;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the result of an asynchronously invoked web method.</summary>
	// Token: 0x020000C9 RID: 201
	public class InvokeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x000372BE File Offset: 0x000354BE
		internal InvokeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
			: base(exception, cancelled, userState)
		{
			this.results = results;
		}

		/// <summary>Gets the results returned by the Web method.</summary>
		/// <returns>An array of objects returned by the Web method.</returns>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x000372D1 File Offset: 0x000354D1
		public object[] Results
		{
			get
			{
				return this.results;
			}
		}

		// Token: 0x040004CE RID: 1230
		private object[] results;
	}
}
