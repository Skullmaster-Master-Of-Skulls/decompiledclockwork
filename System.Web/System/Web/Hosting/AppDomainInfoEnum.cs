using System;

namespace System.Web.Hosting
{
	/// <summary>Provides access to an application domain.</summary>
	// Token: 0x020007DD RID: 2013
	public class AppDomainInfoEnum : IAppDomainInfoEnum
	{
		// Token: 0x0600603E RID: 24638 RVA: 0x0014C294 File Offset: 0x0014A494
		internal AppDomainInfoEnum(AppDomainInfo[] appDomainInfos)
		{
			this._appDomainInfos = appDomainInfos;
			this._curPos = -1;
		}

		/// <summary>Retrieves the number of application domains.</summary>
		/// <returns>The number of application domains.</returns>
		// Token: 0x0600603F RID: 24639 RVA: 0x0014C2AA File Offset: 0x0014A4AA
		public int Count()
		{
			return this._appDomainInfos.Length;
		}

		/// <summary>Gets an <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		/// <returns>An <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</returns>
		// Token: 0x06006040 RID: 24640 RVA: 0x0014C2B4 File Offset: 0x0014A4B4
		public IAppDomainInfo GetData()
		{
			return this._appDomainInfos[this._curPos];
		}

		/// <summary>Moves to the next <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		/// <returns>Returns <see langword="true" /> if a new interface is available; otherwise returns <see langword="false" />.</returns>
		// Token: 0x06006041 RID: 24641 RVA: 0x0014C2C3 File Offset: 0x0014A4C3
		public bool MoveNext()
		{
			this._curPos++;
			return this._curPos < this._appDomainInfos.Length;
		}

		/// <summary>Initializes the <see cref="T:System.Web.Hosting.IAppDomainInfo" /> interface.</summary>
		// Token: 0x06006042 RID: 24642 RVA: 0x0014C2E6 File Offset: 0x0014A4E6
		public void Reset()
		{
			this._curPos = -1;
		}

		// Token: 0x04003244 RID: 12868
		private AppDomainInfo[] _appDomainInfos;

		// Token: 0x04003245 RID: 12869
		private int _curPos;
	}
}
