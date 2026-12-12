using System;

namespace System.Web.Mvc.Routing.Constraints
{
	/// <summary>Constrains a route parameter to contain only lowercase or uppercase letters A through Z in the English alphabet.</summary>
	// Token: 0x02000016 RID: 22
	public class AlphaRouteConstraint : RegexRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.Constraints.AlphaRouteConstraint" /> class.</summary>
		// Token: 0x06000084 RID: 132 RVA: 0x00003C3B File Offset: 0x00001E3B
		public AlphaRouteConstraint()
			: base("^[a-z]*$")
		{
		}
	}
}
