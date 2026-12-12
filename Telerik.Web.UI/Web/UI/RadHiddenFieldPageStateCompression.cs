using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A class that overrides <see cref="T:Telerik.Web.UI.RadCompression" /> to provide viewstate and controlstate compression in hidden fields.
	/// </summary>
	// Token: 0x02001835 RID: 6197
	public class RadHiddenFieldPageStateCompression : RadCompression
	{
		/// <summary>
		/// If state compression is enabled returns <see cref="T:Telerik.Web.UI.RadHiddenFieldPageStatePersister" /> object which supports compressed state manipulation.
		/// Otherwise returns the default persister.
		/// </summary>
		/// <returns><see cref="T:System.Web.UI.PageStatePersister" /></returns>
		// Token: 0x0600F0DE RID: 61662 RVA: 0x0036BBCD File Offset: 0x00369DCD
		public override PageStatePersister GetStatePersister()
		{
			if (this.IsStateCompressionEnabled())
			{
				return new RadHiddenFieldPageStatePersister(base.Page);
			}
			return base.GetStatePersister();
		}
	}
}
