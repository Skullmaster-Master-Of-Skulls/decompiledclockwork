using System;

namespace Telerik.Web.UI.PersistenceFramework
{
	/// <summary>
	/// Invalid operation exception thrown by RadPersistenceFramework
	/// </summary>
	// Token: 0x0200048D RID: 1165
	public class PersistenceFrameworkNullReferenceException : NullReferenceException
	{
		// Token: 0x06002965 RID: 10597 RVA: 0x000857D3 File Offset: 0x000839D3
		public PersistenceFrameworkNullReferenceException()
		{
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000857DB File Offset: 0x000839DB
		public PersistenceFrameworkNullReferenceException(string message)
			: base(message)
		{
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000857E4 File Offset: 0x000839E4
		public PersistenceFrameworkNullReferenceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
