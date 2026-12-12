using System;

namespace System.Web.Hosting
{
	/// <summary>Defines the interface required of a replaceable application monitor for ASP.NET.</summary>
	// Token: 0x02000781 RID: 1921
	public interface IApplicationMonitor : IDisposable
	{
		/// <summary>Start monitoring and firing notifications.</summary>
		// Token: 0x06005C37 RID: 23607
		void Start();

		/// <summary>Stop monitoring and firing notifications.</summary>
		// Token: 0x06005C38 RID: 23608
		void Stop();
	}
}
