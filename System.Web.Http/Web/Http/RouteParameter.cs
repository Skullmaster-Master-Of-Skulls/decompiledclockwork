using System;

namespace System.Web.Http
{
	/// <summary>The <see cref="T:System.Web.Http.RouteParameter" /> class can be used to indicate properties about a route parameter (the literals and placeholders  located within segments of a <see cref="M:IHttpRoute.RouteTemplate" />).  It can for example be used to indicate that a route parameter is optional. </summary>
	// Token: 0x02000102 RID: 258
	public sealed class RouteParameter
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x00014D15 File Offset: 0x00012F15
		private RouteParameter()
		{
		}

		/// <summary>Returns a <see cref="T:System.String" /> that represents this instance.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents this instance.</returns>
		// Token: 0x06000651 RID: 1617 RVA: 0x00014D1D File Offset: 0x00012F1D
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>An optional parameter.</summary>
		// Token: 0x040001C4 RID: 452
		public static readonly RouteParameter Optional = new RouteParameter();
	}
}
