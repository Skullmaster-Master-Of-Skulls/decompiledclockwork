using System;
using System.Globalization;

namespace System.Web.Mvc
{
	/// <summary>Represents a value provider for form values that are contained in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
	// Token: 0x0200010E RID: 270
	public sealed class FormValueProvider : NameValueCollectionValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.FormValueProvider" /> class.</summary>
		/// <param name="controllerContext">An object that encapsulates information about the current HTTP request.</param>
		// Token: 0x06000743 RID: 1859 RVA: 0x000139A5 File Offset: 0x00011BA5
		public FormValueProvider(ControllerContext controllerContext)
			: this(controllerContext, new UnvalidatedRequestValuesWrapper(controllerContext.HttpContext.Request.Unvalidated))
		{
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x000139C3 File Offset: 0x00011BC3
		internal FormValueProvider(ControllerContext controllerContext, IUnvalidatedRequestValues unvalidatedValues)
			: base(controllerContext.HttpContext.Request.Form, unvalidatedValues.Form, CultureInfo.CurrentCulture)
		{
		}
	}
}
