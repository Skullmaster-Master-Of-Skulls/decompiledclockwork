using System;
using System.Globalization;

namespace System.Web.Mvc
{
	/// <summary>The JQuery Form Value provider is used to handle JQuery formatted data in request Forms.</summary>
	// Token: 0x0200003A RID: 58
	public class JQueryFormValueProvider : NameValueCollectionValueProvider
	{
		/// <summary>Constructs a new instance of the JQuery form ValueProvider</summary>
		/// <param name="controllerContext">The context on which the ValueProvider operates.</param>
		// Token: 0x0600011F RID: 287 RVA: 0x000055F1 File Offset: 0x000037F1
		public JQueryFormValueProvider(ControllerContext controllerContext)
			: this(controllerContext, new UnvalidatedRequestValuesWrapper(controllerContext.HttpContext.Request.Unvalidated))
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000560F File Offset: 0x0000380F
		internal JQueryFormValueProvider(ControllerContext controllerContext, IUnvalidatedRequestValues unvalidatedValues)
			: base(controllerContext.HttpContext.Request.Form, unvalidatedValues.Form, CultureInfo.CurrentCulture, true)
		{
		}
	}
}
