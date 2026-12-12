using System;
using System.Globalization;

namespace System.Web.Mvc
{
	/// <summary>Represents a value provider for query strings that are contained in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
	// Token: 0x02000112 RID: 274
	public sealed class QueryStringValueProvider : NameValueCollectionValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.QueryStringValueProvider" /> class.</summary>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		// Token: 0x06000752 RID: 1874 RVA: 0x00013BB7 File Offset: 0x00011DB7
		public QueryStringValueProvider(ControllerContext controllerContext)
			: this(controllerContext, new UnvalidatedRequestValuesWrapper(controllerContext.HttpContext.Request.Unvalidated))
		{
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00013BD5 File Offset: 0x00011DD5
		internal QueryStringValueProvider(ControllerContext controllerContext, IUnvalidatedRequestValues unvalidatedValues)
			: base(controllerContext.HttpContext.Request.QueryString, unvalidatedValues.QueryString, CultureInfo.InvariantCulture)
		{
		}
	}
}
