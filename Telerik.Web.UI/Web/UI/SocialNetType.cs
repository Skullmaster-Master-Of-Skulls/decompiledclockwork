using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the type (network) of the Styled button.
	/// </summary>
	// Token: 0x02000F03 RID: 3843
	public enum SocialNetType
	{
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029EA RID: 10730
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		FacebookShare,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029EB RID: 10731
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		FacebookLike,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029EC RID: 10732
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		FacebookSend,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029ED RID: 10733
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		FacebookRecommend,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029EE RID: 10734
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		Twitter,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029EF RID: 10735
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		GooglePlusOne,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029F0 RID: 10736
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		LinkedInShare = 20,
		/// <summary>
		/// Creates a styled button to share on Google Bookmarks.
		/// </summary>
		/// <value>Numeric value is 6.</value>
		// Token: 0x040029F1 RID: 10737
		GoogleBookmarks = 6,
		/// <summary>
		/// Creates a styled button to share on Twitter.
		/// </summary>
		/// <value>Numeric value is 7.</value>
		// Token: 0x040029F2 RID: 10738
		ShareOnTwitter,
		/// <summary>
		/// Creates a styled button to share on LinkedIn
		/// </summary>
		/// <value>Numeric value is 8.</value>
		// Token: 0x040029F3 RID: 10739
		LinkedIn,
		/// <summary>
		/// Creates a styled button to share on Delicious.
		/// </summary>
		/// <value>Numeric value is 9.</value>
		// Token: 0x040029F4 RID: 10740
		Delicious,
		/// <summary>
		/// Creates a styled button to share on Blogger.
		/// </summary>
		/// <value>Numeric value is 10.</value>
		// Token: 0x040029F5 RID: 10741
		Blogger,
		/// <summary>
		/// Creates a styled button to share on Digg.
		/// </summary>
		/// <value>Numeric value is 11.</value>
		// Token: 0x040029F6 RID: 10742
		Digg,
		/// <summary>
		/// Creates a styled button to share on Reddit.
		/// </summary>
		/// <value>Numeric value is 12.</value>
		// Token: 0x040029F7 RID: 10743
		Reddit,
		/// <summary>
		/// Creates a styled button to share on StumbleUpon.
		/// </summary>
		/// <value>Numeric value is 13.</value>
		// Token: 0x040029F8 RID: 10744
		StumbleUpon,
		/// <summary>
		/// Creates a styled button to share on MySpace.
		/// </summary>
		/// <value>Numeric value is 14.</value>
		// Token: 0x040029F9 RID: 10745
		MySpace,
		/// <summary>
		/// Creates a styled button to share on Tumblr.
		/// </summary>
		/// <value>Numeric value is 15.</value>
		// Token: 0x040029FA RID: 10746
		Tumblr,
		/// <summary>
		/// Creates a styled button to share on Facebook.
		/// </summary>
		/// <value>Numeric value is 16.</value>
		// Token: 0x040029FB RID: 10747
		ShareOnFacebook,
		/// <summary>
		/// Creates a styled button to open the user's default mail agent to send an e-mail.
		/// </summary>
		/// <value>Numeric value is 17.</value>
		// Token: 0x040029FC RID: 10748
		MailTo,
		/// <summary>
		/// Creates a styled button to open the SendEmail popup. Its functionality requires a properly configured SMTP server.
		/// </summary>
		/// <value>Numeric value is 18.</value>
		// Token: 0x040029FD RID: 10749
		SendEmail,
		/// <exclude />
		/// <excludetoc />
		// Token: 0x040029FE RID: 10750
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		CompactButton,
		/// <summary>
		/// Defines a button related to the Yammer network
		/// </summary>
		// Token: 0x040029FF RID: 10751
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		Yammer = 21,
		/// <summary>
		/// Utilized for the button for sharing to the Yammer network
		/// </summary>
		// Token: 0x04002A00 RID: 10752
		ShareOnYammer,
		/// <summary>
		/// Defines a button related to the Pinterest network
		/// </summary>
		// Token: 0x04002A01 RID: 10753
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		Pinterest,
		/// <summary>
		/// Creates a styled button for the Pinterest network
		/// </summary>
		// Token: 0x04002A02 RID: 10754
		ShareOnPinterest,
		/// <summary>
		/// Creates a styled button for the Google Plus network
		/// </summary>
		// Token: 0x04002A03 RID: 10755
		ShareOnGooglePlus
	}
}
