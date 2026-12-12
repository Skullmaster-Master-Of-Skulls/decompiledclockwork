using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Provides data for the events of the <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control.
	/// </summary>
	// Token: 0x02001ACE RID: 6862
	public class RadMultiPageEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadMultiPageEventArgs">RadMultiPageEventArgs</see> class.
		/// </summary>
		/// <param name="pageView">
		///     A <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> which represents a page view in the
		///     <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control.
		/// </param>
		// Token: 0x060109EC RID: 68076 RVA: 0x003B52D4 File Offset: 0x003B34D4
		public RadMultiPageEventArgs(RadPageView pageView)
		{
			this._pageView = pageView;
		}

		/// <summary>
		///    Gets the referenced page view in the <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced page view in the <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control when the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the page view referenced in the <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control when the event is raised.
		/// </remarks>
		// Token: 0x170050CF RID: 20687
		// (get) Token: 0x060109ED RID: 68077 RVA: 0x003B52E3 File Offset: 0x003B34E3
		// (set) Token: 0x060109EE RID: 68078 RVA: 0x003B52EB File Offset: 0x003B34EB
		public RadPageView PageView
		{
			get
			{
				return this._pageView;
			}
			set
			{
				this._pageView = value;
			}
		}

		// Token: 0x04004A4C RID: 19020
		private RadPageView _pageView;
	}
}
