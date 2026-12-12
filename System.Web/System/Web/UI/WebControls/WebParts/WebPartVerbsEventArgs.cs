using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides event data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartZoneBase.CreateVerbs" /> event that is used by the <see cref="M:System.Web.UI.WebControls.WebParts.WebPartZoneBase.OnCreateVerbs(System.Web.UI.WebControls.WebParts.WebPartVerbsEventArgs)" /> method.</summary>
	// Token: 0x020005B5 RID: 1461
	public class WebPartVerbsEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbsEventArgs" /> class.</summary>
		// Token: 0x060049E3 RID: 18915 RVA: 0x000F51B8 File Offset: 0x000F33B8
		public WebPartVerbsEventArgs()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbsEventArgs" /> class using the specified Web Parts verb collection.</summary>
		/// <param name="verbs">A Web Parts verb collection.</param>
		// Token: 0x060049E4 RID: 18916 RVA: 0x000F51C1 File Offset: 0x000F33C1
		public WebPartVerbsEventArgs(WebPartVerbCollection verbs)
		{
			this._verbs = verbs;
		}

		/// <summary>Gets or sets the Web Parts verbs used in the event data.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" />.</returns>
		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x060049E5 RID: 18917 RVA: 0x000F51D0 File Offset: 0x000F33D0
		// (set) Token: 0x060049E6 RID: 18918 RVA: 0x000F51E6 File Offset: 0x000F33E6
		public WebPartVerbCollection Verbs
		{
			get
			{
				if (this._verbs == null)
				{
					return WebPartVerbCollection.Empty;
				}
				return this._verbs;
			}
			set
			{
				this._verbs = value;
			}
		}

		// Token: 0x040027BF RID: 10175
		private WebPartVerbCollection _verbs;
	}
}
