using System;

namespace System.Web.SessionState
{
	/// <summary>Represents session-state data for a session store.</summary>
	// Token: 0x02000124 RID: 292
	public class SessionStateStoreData
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.SessionState.SessionStateStoreData" /> class.</summary>
		/// <param name="sessionItems">The session variables and values for the current session.</param>
		/// <param name="staticObjects">The <see cref="T:System.Web.HttpStaticObjectsCollection" /> for the current session.</param>
		/// <param name="timeout">The <see cref="P:System.Web.SessionState.SessionStateStoreData.Timeout" /> for the current session.</param>
		// Token: 0x06001192 RID: 4498 RVA: 0x00030FEC File Offset: 0x0002F1EC
		public SessionStateStoreData(ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout)
		{
			this._sessionItems = sessionItems;
			this._staticObjects = staticObjects;
			this._timeout = timeout;
		}

		/// <summary>The session variables and values for the current session.</summary>
		/// <returns>An <see cref="T:System.Web.SessionState.ISessionStateItemCollection" /> object that contains variables and values for the current session.</returns>
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00031009 File Offset: 0x0002F209
		public virtual ISessionStateItemCollection Items
		{
			get
			{
				return this._sessionItems;
			}
		}

		/// <summary>Gets a collection of objects declared by <see langword="&lt;object Runat=&quot;Server&quot; Scope=&quot;Session&quot;/&gt;" /> tags within the ASP.NET application file Global.asax.</summary>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> containing objects declared in the Global.asax file.</returns>
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00031011 File Offset: 0x0002F211
		public virtual HttpStaticObjectsCollection StaticObjects
		{
			get
			{
				return this._staticObjects;
			}
		}

		/// <summary>Gets and sets the amount of time, in minutes, allowed between requests before the session-state provider terminates the session.</summary>
		/// <returns>The time-out period in minutes.</returns>
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00031019 File Offset: 0x0002F219
		// (set) Token: 0x06001196 RID: 4502 RVA: 0x00031021 File Offset: 0x0002F221
		public virtual int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				this._timeout = value;
			}
		}

		// Token: 0x040013EC RID: 5100
		private ISessionStateItemCollection _sessionItems;

		// Token: 0x040013ED RID: 5101
		private HttpStaticObjectsCollection _staticObjects;

		// Token: 0x040013EE RID: 5102
		private int _timeout;
	}
}
