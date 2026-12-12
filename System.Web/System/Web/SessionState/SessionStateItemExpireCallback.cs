using System;

namespace System.Web.SessionState
{
	/// <summary>Represents the method that handles the <see cref="E:System.Web.SessionState.SessionStateModule.End" /> event of a session-state module.</summary>
	/// <param name="id">The <see cref="P:System.Web.SessionState.HttpSessionState.SessionID" /> parameter of the session that is ending. </param>
	/// <param name="item">A <see cref="T:System.Web.SessionState.SessionStateStoreData" /> object containing the session-state data for the session that is ending. </param>
	// Token: 0x02000131 RID: 305
	// (Invoke) Token: 0x0600124E RID: 4686
	public delegate void SessionStateItemExpireCallback(string id, SessionStateStoreData item);
}
