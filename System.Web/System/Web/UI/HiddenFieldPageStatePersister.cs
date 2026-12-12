using System;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	/// <summary>Stores ASP.NET page view state on the Web client in a hidden HTML element. </summary>
	// Token: 0x0200028C RID: 652
	public class HiddenFieldPageStatePersister : PageStatePersister
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HiddenFieldPageStatePersister" /> class.</summary>
		/// <param name="page">The <see cref="T:System.Web.UI.Page" /> that the view state persistence mechanism is created for.</param>
		// Token: 0x06001EBB RID: 7867 RVA: 0x000622C9 File Offset: 0x000604C9
		public HiddenFieldPageStatePersister(Page page)
			: base(page)
		{
		}

		/// <summary>Deserializes and loads persisted state information from an <see cref="T:System.Web.HttpRequest" /> object when a <see cref="T:System.Web.UI.Page" /> object initializes its control hierarchy.</summary>
		/// <exception cref="T:System.Web.HttpException">The <see cref="M:System.Web.UI.HiddenFieldPageStatePersister.Load" /> method could not successfully deserialize the state information contained in the request to the Web server.</exception>
		// Token: 0x06001EBC RID: 7868 RVA: 0x000622D4 File Offset: 0x000604D4
		public override void Load()
		{
			if (base.Page.RequestValueCollection == null)
			{
				return;
			}
			string text = null;
			try
			{
				text = base.Page.RequestViewStateString;
				if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(base.Page.ViewStateUserKey))
				{
					Pair pair = (Pair)Util.DeserializeWithAssert(base.StateFormatter2, text, Purpose.WebForms_HiddenFieldPageStatePersister_ClientState);
					base.ViewState = pair.First;
					base.ControlState = pair.Second;
				}
			}
			catch (Exception ex)
			{
				if (ex.InnerException is ViewStateException)
				{
					throw;
				}
				ViewStateException.ThrowViewStateError(ex, text);
			}
		}

		/// <summary>Serializes any object state contained in the <see cref="P:System.Web.UI.PageStatePersister.ViewState" /> or <see cref="P:System.Web.UI.PageStatePersister.ControlState" /> property and writes the state to the response stream.</summary>
		// Token: 0x06001EBD RID: 7869 RVA: 0x00062374 File Offset: 0x00060574
		public override void Save()
		{
			if (base.ViewState != null || base.ControlState != null)
			{
				base.Page.ClientState = Util.SerializeWithAssert(base.StateFormatter2, new Pair(base.ViewState, base.ControlState), Purpose.WebForms_HiddenFieldPageStatePersister_ClientState);
			}
		}
	}
}
