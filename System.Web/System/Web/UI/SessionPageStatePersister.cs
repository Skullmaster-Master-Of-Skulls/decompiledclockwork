using System;
using System.Collections;
using System.Web.Configuration;
using System.Web.Security.Cryptography;
using System.Web.SessionState;

namespace System.Web.UI
{
	/// <summary>Stores ASP.NET page view state on the Web server.</summary>
	// Token: 0x020002F6 RID: 758
	public class SessionPageStatePersister : PageStatePersister
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.SessionPageStatePersister" /> class.</summary>
		/// <param name="page">The <see cref="T:System.Web.UI.Page" /> that the view state persistence mechanism is created for.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Web.SessionState.HttpSessionState" /> is null (<see langword="Nothing" /> in Visual Basic)</exception>
		// Token: 0x06002318 RID: 8984 RVA: 0x000721EC File Offset: 0x000703EC
		public SessionPageStatePersister(Page page)
			: base(page)
		{
			HttpSessionState httpSessionState = null;
			try
			{
				httpSessionState = page.Session;
			}
			catch
			{
			}
			if (httpSessionState == null)
			{
				throw new ArgumentException(SR.GetString("SessionPageStatePersister_SessionMustBeEnabled"));
			}
		}

		/// <summary>Deserializes and loads persisted state from the server-side session object when a <see cref="T:System.Web.UI.Page" /> object initializes its control hierarchy.</summary>
		/// <exception cref="T:System.Web.HttpException">The <see cref="M:System.Web.UI.SessionPageStatePersister.Load" /> method could not successfully deserialize the state contained in the request to the Web server.</exception>
		// Token: 0x06002319 RID: 8985 RVA: 0x00072234 File Offset: 0x00070434
		public override void Load()
		{
			if (base.Page.RequestValueCollection == null)
			{
				return;
			}
			try
			{
				string requestViewStateString = base.Page.RequestViewStateString;
				string text = null;
				bool flag = false;
				if (!string.IsNullOrEmpty(requestViewStateString))
				{
					Pair pair = (Pair)Util.DeserializeWithAssert(base.StateFormatter2, requestViewStateString, Purpose.WebForms_SessionPageStatePersister_ClientState);
					if ((bool)pair.First)
					{
						text = (string)pair.Second;
						flag = true;
					}
					else
					{
						Pair pair2 = (Pair)pair.Second;
						text = (string)pair2.First;
						base.ControlState = pair2.Second;
					}
				}
				if (text != null)
				{
					object obj = base.Page.Session["__SESSIONVIEWSTATE" + text];
					if (flag)
					{
						Pair pair3 = obj as Pair;
						if (pair3 != null)
						{
							base.ViewState = pair3.First;
							base.ControlState = pair3.Second;
						}
					}
					else
					{
						base.ViewState = obj;
					}
				}
			}
			catch (Exception ex)
			{
				HttpException ex2 = new HttpException(SR.GetString("Invalid_ControlState"), ex);
				ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
				throw ex2;
			}
		}

		/// <summary>Serializes any object state contained in the <see cref="P:System.Web.UI.PageStatePersister.ViewState" /> or the <see cref="P:System.Web.UI.PageStatePersister.ControlState" /> property and writes the state to the session object.</summary>
		// Token: 0x0600231A RID: 8986 RVA: 0x00072358 File Offset: 0x00070558
		public override void Save()
		{
			bool flag = false;
			object obj = null;
			Triplet triplet = base.ViewState as Triplet;
			if (base.ControlState != null || ((triplet == null || triplet.Second != null || triplet.Third != null) && base.ViewState != null))
			{
				HttpSessionState session = base.Page.Session;
				string text = Convert.ToString(DateTime.Now.Ticks, 16);
				flag = base.Page.Request.Browser.RequiresControlStateInSession;
				object obj2;
				if (flag)
				{
					obj2 = new Pair(base.ViewState, base.ControlState);
					obj = text;
				}
				else
				{
					obj2 = base.ViewState;
					obj = new Pair(text, base.ControlState);
				}
				string text2 = "__SESSIONVIEWSTATE" + text;
				session[text2] = obj2;
				Queue queue = session["__VIEWSTATEQUEUE"] as Queue;
				if (queue == null)
				{
					queue = new Queue();
					session["__VIEWSTATEQUEUE"] = queue;
				}
				queue.Enqueue(text2);
				SessionPageStateSection sessionPageState = RuntimeConfig.GetConfig(base.Page.Request.Context).SessionPageState;
				int count = queue.Count;
				if ((sessionPageState != null && count > sessionPageState.HistorySize) || (sessionPageState == null && count > 9))
				{
					string text3 = (string)queue.Dequeue();
					session.Remove(text3);
				}
			}
			if (obj != null)
			{
				base.Page.ClientState = Util.SerializeWithAssert(base.StateFormatter2, new Pair(flag, obj), Purpose.WebForms_SessionPageStatePersister_ClientState);
			}
		}

		// Token: 0x04001C9B RID: 7323
		private const string _viewStateSessionKey = "__SESSIONVIEWSTATE";

		// Token: 0x04001C9C RID: 7324
		private const string _viewStateQueueKey = "__VIEWSTATEQUEUE";
	}
}
