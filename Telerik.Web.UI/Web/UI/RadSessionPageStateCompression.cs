using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A class that overrides <see cref="T:Telerik.Web.UI.RadCompression" /> to provide viewstate compression in session.
	/// </summary>
	// Token: 0x02001837 RID: 6199
	public class RadSessionPageStateCompression : RadCompression
	{
		/// <summary>
		/// If state compression is enabled returns <see cref="T:Telerik.Web.UI.RadSessionPageStatePersister" /> object which supports compressed state manipulation.
		/// Otherwise returns the default persister.
		/// </summary>
		/// <returns><see cref="T:System.Web.UI.PageStatePersister" /></returns>
		// Token: 0x0600F0E5 RID: 61669 RVA: 0x0036BD55 File Offset: 0x00369F55
		public override PageStatePersister GetStatePersister()
		{
			if (this.IsStateCompressionEnabled())
			{
				return new RadSessionPageStatePersister(base.Page);
			}
			return base.GetStatePersister();
		}
	}
}
