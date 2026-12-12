using System;

namespace System.Web.Http.Routing.Constraints
{
	/// <summary>Constrains a route parameter to contain only lowercase or uppercase letters A through Z in the English alphabet.</summary>
	// Token: 0x02000089 RID: 137
	public class AlphaRouteConstraint : RegexRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.Constraints.AlphaRouteConstraint" /> class.</summary>
		// Token: 0x0600037B RID: 891 RVA: 0x0000AEB3 File Offset: 0x000090B3
		public AlphaRouteConstraint()
			: base("^[a-z]*$")
		{
		}
	}
}
