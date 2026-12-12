using System;

namespace System.Web.UI
{
	/// <summary>Provides data for any events that occur when a user clicks an image-based ASP.NET server control, such as the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> or <see cref="T:System.Web.UI.WebControls.ImageButton" /> server controls. This class cannot be inherited.</summary>
	// Token: 0x020002A8 RID: 680
	public sealed class ImageClickEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ImageClickEventArgs" /> class using the <paramref name="x" /> and <paramref name="y" /> parameters.</summary>
		/// <param name="x">The x-coordinate where the user clicked an image-based ASP.NET server control. </param>
		/// <param name="y">The y-coordinate where the user clicked an image-based ASP.NET server control. </param>
		// Token: 0x06001F98 RID: 8088 RVA: 0x000653C8 File Offset: 0x000635C8
		public ImageClickEventArgs(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ImageClickEventArgs" /> class using the <paramref name="x" />, <paramref name="y" />, <paramref name="xRaw" />, and <paramref name="yRaw" /> parameters.</summary>
		/// <param name="x">The x-coordinate where a user clicked an image-based ASP.NET server control.</param>
		/// <param name="y">The y-coordinate where a user clicked an image-based ASP.NET server control.</param>
		/// <param name="xRaw">The raw x-coordinate where a user clicked an image-based ASP.NET server control.</param>
		/// <param name="yRaw">The raw y-coordinate where a user clicked an image-based ASP.NET server control.</param>
		// Token: 0x06001F99 RID: 8089 RVA: 0x000653DE File Offset: 0x000635DE
		public ImageClickEventArgs(int x, int y, double xRaw, double yRaw)
		{
			this.X = x;
			this.Y = y;
			this.XRaw = xRaw;
			this.YRaw = yRaw;
		}

		/// <summary>An integer that represents the x-coordinate where a user clicked an image-based ASP.NET server control.</summary>
		// Token: 0x04001AB0 RID: 6832
		public int X;

		/// <summary>An integer that represents the y-coordinate where a user clicked an image-based ASP.NET server control.</summary>
		// Token: 0x04001AB1 RID: 6833
		public int Y;

		/// <summary>An integer that represents the raw x-coordinate where a user clicked an image-based ASP.NET server control.</summary>
		// Token: 0x04001AB2 RID: 6834
		public double XRaw;

		/// <summary>An integer that represents the raw y-coordinate where a user clicked an image-based ASP.NET server control.</summary>
		// Token: 0x04001AB3 RID: 6835
		public double YRaw;
	}
}
