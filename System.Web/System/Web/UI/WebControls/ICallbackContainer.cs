using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines a method that enables controls to obtain a callback script.</summary>
	// Token: 0x0200043A RID: 1082
	public interface ICallbackContainer
	{
		/// <summary>Creates a script for initiating a client callback to a Web server.</summary>
		/// <param name="buttonControl">The control initiating the callback request.</param>
		/// <param name="argument">The arguments used to build the callback script.</param>
		/// <returns>A script that, when run on a client, will initiate a callback to the Web server.</returns>
		// Token: 0x0600347A RID: 13434
		string GetCallbackScript(IButtonControl buttonControl, string argument);
	}
}
