using System;

namespace System.Web
{
	/// <summary>Represents the method that handles asynchronous events such as application events. </summary>
	/// <param name="ar">The <see cref="T:System.IAsyncResult" /> that is the result of the <see cref="T:System.Web.BeginEventHandler" /> operation. </param>
	// Token: 0x02000078 RID: 120
	// (Invoke) Token: 0x060006D6 RID: 1750
	public delegate void EndEventHandler(IAsyncResult ar);
}
