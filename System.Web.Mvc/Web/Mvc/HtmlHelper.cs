using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.Helpers;
using System.Web.Mvc.Properties;
using System.Web.Routing;
using System.Web.WebPages;
using System.Web.WebPages.Html;
using System.Web.WebPages.Scope;

namespace System.Web.Mvc
{
	/// <summary>Supports the rendering of HTML controls in a view.</summary>
	// Token: 0x0200017F RID: 383
	public class HtmlHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.HtmlHelper" /> class by using the specified view context and view data container.</summary>
		/// <param name="viewContext">The view context.</param>
		/// <param name="viewDataContainer">The view data container.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.Mvc.ViewContext" /> or the viewDataContainer parameter is null.</exception>
		// Token: 0x06000A41 RID: 2625 RVA: 0x0001C259 File Offset: 0x0001A459
		public HtmlHelper(ViewContext viewContext, IViewDataContainer viewDataContainer)
			: this(viewContext, viewDataContainer, RouteTable.Routes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.HtmlHelper" /> class by using the specified view context, view data container, and route collection.</summary>
		/// <param name="viewContext">The view context.</param>
		/// <param name="viewDataContainer">The view data container.</param>
		/// <param name="routeCollection">The route collection.</param>
		/// <exception cref="T:System.ArgumentNullException">One or more parameters is null.</exception>
		// Token: 0x06000A42 RID: 2626 RVA: 0x0001C2C0 File Offset: 0x0001A4C0
		public HtmlHelper(ViewContext viewContext, IViewDataContainer viewDataContainer, RouteCollection routeCollection)
		{
			if (viewContext == null)
			{
				throw new ArgumentNullException("viewContext");
			}
			if (viewDataContainer == null)
			{
				throw new ArgumentNullException("viewDataContainer");
			}
			if (routeCollection == null)
			{
				throw new ArgumentNullException("routeCollection");
			}
			this.ViewContext = viewContext;
			this.ViewDataContainer = viewDataContainer;
			this.RouteCollection = routeCollection;
			this.ClientValidationRuleFactory = (string name, ModelMetadata metadata) => ModelValidatorProviders.Providers.GetValidators(metadata ?? ModelMetadata.FromStringExpression(name, this.ViewData), this.ViewContext).SelectMany<ModelValidator, ModelClientValidationRule>((ModelValidator v) => v.GetClientValidationRules());
		}

		/// <summary>Gets or sets a value that indicates whether client validation is enabled.</summary>
		/// <returns>true if enable client validation is enabled; otherwise, false.</returns>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0001C32B File Offset: 0x0001A52B
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x0001C334 File Offset: 0x0001A534
		public static bool ClientValidationEnabled
		{
			get
			{
				return ViewContext.GetClientValidationEnabled(null, null);
			}
			set
			{
				ViewContext.SetClientValidationEnabled(value, null, null);
			}
		}

		/// <summary>Gets or sets the character that replaces periods in the ID attribute of an element.</summary>
		/// <returns>The character that replaces periods in the ID attribute of an element.</returns>
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0001C33E File Offset: 0x0001A53E
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x0001C345 File Offset: 0x0001A545
		public static string IdAttributeDotReplacement
		{
			get
			{
				return HtmlHelper.IdAttributeDotReplacement;
			}
			set
			{
				HtmlHelper.IdAttributeDotReplacement = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0001C34D File Offset: 0x0001A54D
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x0001C355 File Offset: 0x0001A555
		internal Func<string, ModelMetadata, IEnumerable<ModelClientValidationRule>> ClientValidationRuleFactory { get; set; }

		/// <summary>Gets or sets the collection of routes for the application.</summary>
		/// <returns>The collection of routes for the application.</returns>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0001C35E File Offset: 0x0001A55E
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x0001C366 File Offset: 0x0001A566
		public RouteCollection RouteCollection { get; private set; }

		/// <summary>Gets or sets a value that indicates whether unobtrusive JavaScript is enabled.</summary>
		/// <returns>true if unobtrusive JavaScript is enabled; otherwise, false.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0001C36F File Offset: 0x0001A56F
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x0001C378 File Offset: 0x0001A578
		public static bool UnobtrusiveJavaScriptEnabled
		{
			get
			{
				return ViewContext.GetUnobtrusiveJavaScriptEnabled(null, null);
			}
			set
			{
				ViewContext.SetUnobtrusiveJavaScriptEnabled(value, null, null);
			}
		}

		/// <summary>Element name used to wrap a top-level message in <see cref="M:System.Web.Mvc.Html.ValidationExtensions.ValidationSummary(System.Web.Mvc.HtmlHelper)" /> and other overloads.</summary>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0001C382 File Offset: 0x0001A582
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x0001C38B File Offset: 0x0001A58B
		public static string ValidationSummaryMessageElement
		{
			get
			{
				return ViewContext.GetValidationSummaryMessageElement(null, null);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw Error.ParameterCannotBeNullOrEmpty("value");
				}
				ViewContext.SetValidationSummaryMessageElement(value, null, null);
			}
		}

		/// <summary>Element name used to wrap the validation message generated by <see cref="M:System.Web.Mvc.Html.ValidationExtensions.ValidationMessage(System.Web.Mvc.HtmlHelper,System.String)" /> and other overloads.</summary>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x0001C3B1 File Offset: 0x0001A5B1
		public static string ValidationMessageElement
		{
			get
			{
				return ViewContext.GetValidationMessageElement(null, null);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw Error.ParameterCannotBeNullOrEmpty("value");
				}
				ViewContext.SetValidationMessageElement(value, null, null);
			}
		}

		/// <summary>Gets the view bag.</summary>
		/// <returns>The view bag.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		[Dynamic]
		public dynamic ViewBag
		{
			[return: Dynamic]
			get
			{
				if (this._dynamicViewDataDictionary == null)
				{
					this._dynamicViewDataDictionary = new DynamicViewDataDictionary(() => this.ViewData);
				}
				return this._dynamicViewDataDictionary;
			}
		}

		/// <summary>Gets or sets the context information about the view.</summary>
		/// <returns>The context of the view.</returns>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0001C411 File Offset: 0x0001A611
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x0001C419 File Offset: 0x0001A619
		public ViewContext ViewContext { get; private set; }

		/// <summary>Gets the current view data dictionary.</summary>
		/// <returns>The view data dictionary.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0001C422 File Offset: 0x0001A622
		public ViewDataDictionary ViewData
		{
			get
			{
				return this.ViewDataContainer.ViewData;
			}
		}

		/// <summary>Gets or sets the view data container.</summary>
		/// <returns>The view data container.</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0001C42F File Offset: 0x0001A62F
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0001C437 File Offset: 0x0001A637
		public IViewDataContainer ViewDataContainer { get; internal set; }

		/// <summary>Replaces underscore characters (_) with hyphens (-) in the specified HTML attributes.</summary>
		/// <returns>The HTML attributes with underscore characters replaced by hyphens.</returns>
		/// <param name="htmlAttributes">The HTML attributes.</param>
		// Token: 0x06000A57 RID: 2647 RVA: 0x0001C440 File Offset: 0x0001A640
		public static RouteValueDictionary AnonymousObjectToHtmlAttributes(object htmlAttributes)
		{
			return HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);
		}

		/// <summary>Generates a hidden form field (anti-forgery token) that is validated when the form is submitted.</summary>
		/// <returns>The generated form field (anti-forgery token).</returns>
		// Token: 0x06000A58 RID: 2648 RVA: 0x0001C448 File Offset: 0x0001A648
		public MvcHtmlString AntiForgeryToken()
		{
			return new MvcHtmlString(AntiForgery.GetHtml().ToString());
		}

		/// <summary>Gets or sets the HTML5 date rendering mode.</summary>
		/// <returns>The HTML5 date rendering mode.</returns>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0001C45C File Offset: 0x0001A65C
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0001C484 File Offset: 0x0001A684
		public Html5DateRenderingMode Html5DateRenderingMode
		{
			get
			{
				object obj;
				if (ScopeStorage.CurrentScope.TryGetValue(HtmlHelper._html5InputsModeKey, out obj))
				{
					return (Html5DateRenderingMode)obj;
				}
				return Html5DateRenderingMode.CurrentCulture;
			}
			set
			{
				ScopeStorage.CurrentScope[HtmlHelper._html5InputsModeKey] = value;
			}
		}

		/// <summary>Generates a hidden form field (anti-forgery token) that is validated when the form is submitted. The field value is generated using the specified salt value.</summary>
		/// <returns>The generated form field (anti-forgery token).</returns>
		/// <param name="salt">The salt value, which can be any non-empty string.</param>
		// Token: 0x06000A5B RID: 2651 RVA: 0x0001C49B File Offset: 0x0001A69B
		[Obsolete("This method is deprecated. Use the AntiForgeryToken() method instead. To specify custom data to be embedded within the token, use the static AntiForgeryConfig.AdditionalDataProvider property.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MvcHtmlString AntiForgeryToken(string salt)
		{
			if (!string.IsNullOrEmpty(salt))
			{
				throw new NotSupportedException("This method is deprecated. Use the AntiForgeryToken() method instead. To specify custom data to be embedded within the token, use the static AntiForgeryConfig.AdditionalDataProvider property.");
			}
			return this.AntiForgeryToken();
		}

		/// <summary>Generates a hidden form field (anti-forgery token) that is validated when the form is submitted. The field value is generated using the specified salt value, domain, and path.</summary>
		/// <returns>The generated form field (anti-forgery token).</returns>
		/// <param name="salt">The salt value, which can be any non-empty string.</param>
		/// <param name="domain">The application domain.</param>
		/// <param name="path">The virtual path.</param>
		// Token: 0x06000A5C RID: 2652 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is deprecated. Use the AntiForgeryToken() method instead. To specify a custom domain for the generated cookie, use the <httpCookies> configuration element. To specify custom data to be embedded within the token, use the static AntiForgeryConfig.AdditionalDataProvider property.", true)]
		public MvcHtmlString AntiForgeryToken(string salt, string domain, string path)
		{
			if (!string.IsNullOrEmpty(salt) || !string.IsNullOrEmpty(domain) || !string.IsNullOrEmpty(path))
			{
				throw new NotSupportedException("This method is deprecated. Use the AntiForgeryToken() method instead. To specify a custom domain for the generated cookie, use the <httpCookies> configuration element. To specify custom data to be embedded within the token, use the static AntiForgeryConfig.AdditionalDataProvider property.");
			}
			return this.AntiForgeryToken();
		}

		/// <summary>Converts the specified attribute value to an HTML-encoded string.</summary>
		/// <returns>The HTML-encoded string. If the value parameter is null or empty, this method returns an empty string.</returns>
		/// <param name="value">The string to encode.</param>
		// Token: 0x06000A5D RID: 2653 RVA: 0x0001C4E1 File Offset: 0x0001A6E1
		public string AttributeEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			return HttpUtility.HtmlAttributeEncode(value);
		}

		/// <summary>Converts the specified attribute value to an HTML-encoded string.</summary>
		/// <returns>The HTML-encoded string. If the value parameter is null or empty, this method returns an empty string.</returns>
		/// <param name="value">The object to encode.</param>
		// Token: 0x06000A5E RID: 2654 RVA: 0x0001C4F7 File Offset: 0x0001A6F7
		public string AttributeEncode(object value)
		{
			return this.AttributeEncode(Convert.ToString(value, CultureInfo.InvariantCulture));
		}

		/// <summary>Enables input validation that is performed by using client script in the browser.</summary>
		// Token: 0x06000A5F RID: 2655 RVA: 0x0001C50A File Offset: 0x0001A70A
		public void EnableClientValidation()
		{
			this.EnableClientValidation(true);
		}

		/// <summary>Enables or disables client validation.</summary>
		/// <param name="enabled">true to enable client validation; otherwise, false.</param>
		// Token: 0x06000A60 RID: 2656 RVA: 0x0001C513 File Offset: 0x0001A713
		public void EnableClientValidation(bool enabled)
		{
			this.ViewContext.ClientValidationEnabled = enabled;
		}

		/// <summary>Enables or disables unobtrusive JavaScript.</summary>
		// Token: 0x06000A61 RID: 2657 RVA: 0x0001C521 File Offset: 0x0001A721
		public void EnableUnobtrusiveJavaScript()
		{
			this.EnableUnobtrusiveJavaScript(true);
		}

		/// <summary>Enables or disables unobtrusive JavaScript.</summary>
		/// <param name="enabled">true to enable unobtrusive JavaScript; otherwise, false.</param>
		// Token: 0x06000A62 RID: 2658 RVA: 0x0001C52A File Offset: 0x0001A72A
		public void EnableUnobtrusiveJavaScript(bool enabled)
		{
			this.ViewContext.UnobtrusiveJavaScriptEnabled = enabled;
		}

		/// <summary>Converts the specified string to an HTML-encoded string.</summary>
		/// <returns>The HTML-encoded string.</returns>
		/// <param name="value">The string to encode.</param>
		// Token: 0x06000A63 RID: 2659 RVA: 0x0001C538 File Offset: 0x0001A738
		public string Encode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			return HttpUtility.HtmlEncode(value);
		}

		/// <summary>Converts the value of the specified object to an HTML-encoded string.</summary>
		/// <returns>The HTML-encoded string.</returns>
		/// <param name="value">The object to encode.</param>
		// Token: 0x06000A64 RID: 2660 RVA: 0x0001C54E File Offset: 0x0001A74E
		public string Encode(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return HttpUtility.HtmlEncode(value);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0001C55F File Offset: 0x0001A75F
		internal string EvalString(string key)
		{
			return Convert.ToString(this.ViewData.Eval(key), CultureInfo.CurrentCulture);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0001C577 File Offset: 0x0001A777
		internal string EvalString(string key, string format)
		{
			return Convert.ToString(this.ViewData.Eval(key, format), CultureInfo.CurrentCulture);
		}

		/// <summary>Formats the value.</summary>
		/// <returns>The formatted value.</returns>
		/// <param name="value">The value.</param>
		/// <param name="format">The format string.</param>
		// Token: 0x06000A67 RID: 2663 RVA: 0x0001C590 File Offset: 0x0001A790
		public string FormatValue(object value, string format)
		{
			return ViewDataDictionary.FormatValueInternal(value, format);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0001C599 File Offset: 0x0001A799
		internal bool EvalBoolean(string key)
		{
			return Convert.ToBoolean(this.ViewData.Eval(key), CultureInfo.InvariantCulture);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0001C5B4 File Offset: 0x0001A7B4
		internal static IView FindPartialView(ViewContext viewContext, string partialViewName, ViewEngineCollection viewEngineCollection)
		{
			ViewEngineResult viewEngineResult = viewEngineCollection.FindPartialView(viewContext, partialViewName);
			if (viewEngineResult.View != null)
			{
				return viewEngineResult.View;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in viewEngineResult.SearchedLocations)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append(text);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.Common_PartialViewNotFound, new object[] { partialViewName, stringBuilder }));
		}

		/// <summary>Creates an HTML element ID using the specified element name.</summary>
		/// <returns>The ID of the HTML element.</returns>
		/// <param name="name">The name of the HTML element.</param>
		/// <exception cref="T:System.ArgumentNullException">The name parameter is null.</exception>
		// Token: 0x06000A6A RID: 2666 RVA: 0x0001C650 File Offset: 0x0001A850
		public static string GenerateIdFromName(string name)
		{
			return HtmlHelper.GenerateIdFromName(name, HtmlHelper.IdAttributeDotReplacement);
		}

		/// <summary>Creates an HTML element ID using the specified element name and a string that replaces dots in the name.</summary>
		/// <returns>The ID of the HTML element.</returns>
		/// <param name="name">The name of the HTML element.</param>
		/// <param name="idAttributeDotReplacement">The string that replaces dots (.) in the name parameter.</param>
		/// <exception cref="T:System.ArgumentNullException">The name parameter or the idAttributeDotReplacement parameter is null.</exception>
		// Token: 0x06000A6B RID: 2667 RVA: 0x0001C65D File Offset: 0x0001A85D
		public static string GenerateIdFromName(string name, string idAttributeDotReplacement)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (idAttributeDotReplacement == null)
			{
				throw new ArgumentNullException("idAttributeDotReplacement");
			}
			if (name.Length == 0)
			{
				return string.Empty;
			}
			return TagBuilder.CreateSanitizedId(name, idAttributeDotReplacement);
		}

		/// <summary>Generates an HTML anchor element (a element) that links to the specified action method.</summary>
		/// <returns>An HTML element that links to the specified action method.</returns>
		/// <param name="requestContext">The context of the HTTP request.</param>
		/// <param name="routeCollection">The collection of URL routes.</param>
		/// <param name="linkText">The text caption to display for the link.</param>
		/// <param name="routeName">The name of the route that is used to return a virtual path.</param>
		/// <param name="actionName">The name of the action method.</param>
		/// <param name="controllerName">The name of the controller.</param>
		/// <param name="routeValues">An object that contains the parameters for a route.</param>
		/// <param name="htmlAttributes">An object that contains the HTML attributes for the element.</param>
		// Token: 0x06000A6C RID: 2668 RVA: 0x0001C690 File Offset: 0x0001A890
		public static string GenerateLink(RequestContext requestContext, RouteCollection routeCollection, string linkText, string routeName, string actionName, string controllerName, RouteValueDictionary routeValues, IDictionary<string, object> htmlAttributes)
		{
			return HtmlHelper.GenerateLink(requestContext, routeCollection, linkText, routeName, actionName, controllerName, null, null, null, routeValues, htmlAttributes);
		}

		/// <summary>Generates an HTML anchor element (a element) that links to the specified action method, and enables the user to specify the communication protocol, name of the host, and a URL fragment.</summary>
		/// <returns>An HTML element that links to the specified action method.</returns>
		/// <param name="requestContext">The context of the HTTP request.</param>
		/// <param name="routeCollection">The collection of URL routes.</param>
		/// <param name="linkText">The text caption to display for the link.</param>
		/// <param name="routeName">The name of the route that is used to return a virtual path.</param>
		/// <param name="actionName">The name of the action method.</param>
		/// <param name="controllerName">The name of the controller.</param>
		/// <param name="protocol">The communication protocol, such as HTTP or HTTPS. If this parameter is null, the protocol defaults to HTTP.</param>
		/// <param name="hostName">The name of the host.</param>
		/// <param name="fragment">The fragment identifier.</param>
		/// <param name="routeValues">An object that contains the parameters for a route.</param>
		/// <param name="htmlAttributes">An object that contains the HTML attributes for the element.</param>
		// Token: 0x06000A6D RID: 2669 RVA: 0x0001C6B4 File Offset: 0x0001A8B4
		public static string GenerateLink(RequestContext requestContext, RouteCollection routeCollection, string linkText, string routeName, string actionName, string controllerName, string protocol, string hostName, string fragment, RouteValueDictionary routeValues, IDictionary<string, object> htmlAttributes)
		{
			return HtmlHelper.GenerateLinkInternal(requestContext, routeCollection, linkText, routeName, actionName, controllerName, protocol, hostName, fragment, routeValues, htmlAttributes, true);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0001C6DC File Offset: 0x0001A8DC
		private static string GenerateLinkInternal(RequestContext requestContext, RouteCollection routeCollection, string linkText, string routeName, string actionName, string controllerName, string protocol, string hostName, string fragment, RouteValueDictionary routeValues, IDictionary<string, object> htmlAttributes, bool includeImplicitMvcValues)
		{
			string text = UrlHelper.GenerateUrl(routeName, actionName, controllerName, protocol, hostName, fragment, routeValues, routeCollection, requestContext, includeImplicitMvcValues);
			TagBuilder tagBuilder = new TagBuilder("a")
			{
				InnerHtml = ((!string.IsNullOrEmpty(linkText)) ? HttpUtility.HtmlEncode(linkText) : string.Empty)
			};
			tagBuilder.MergeAttributes<string, object>(htmlAttributes);
			tagBuilder.MergeAttribute("href", text);
			return tagBuilder.ToString(TagRenderMode.Normal);
		}

		/// <summary>Generates an HTML anchor element (a element) that links to the specified URL route.</summary>
		/// <returns>An HTML element that links to the specified URL route.</returns>
		/// <param name="requestContext">The context of the HTTP request.</param>
		/// <param name="routeCollection">The collection of URL routes.</param>
		/// <param name="linkText">The text caption to display for the link.</param>
		/// <param name="routeName">The name of the route that is used to return a virtual path.</param>
		/// <param name="routeValues">An object that contains the parameters for a route.</param>
		/// <param name="htmlAttributes">An object that contains the HTML attributes for the element.</param>
		// Token: 0x06000A6F RID: 2671 RVA: 0x0001C744 File Offset: 0x0001A944
		public static string GenerateRouteLink(RequestContext requestContext, RouteCollection routeCollection, string linkText, string routeName, RouteValueDictionary routeValues, IDictionary<string, object> htmlAttributes)
		{
			return HtmlHelper.GenerateRouteLink(requestContext, routeCollection, linkText, routeName, null, null, null, routeValues, htmlAttributes);
		}

		/// <summary>Generates an HTML anchor element (a element) that links to the specified URL route, and enables the user to specify the communication protocol, name of the host, and a URL fragment.</summary>
		/// <returns>An HTML element that links to the specified URL route.</returns>
		/// <param name="requestContext">The context of the HTTP request.</param>
		/// <param name="routeCollection">The collection of URL routes.</param>
		/// <param name="linkText">The text caption to display for the link.</param>
		/// <param name="routeName">The name of the route that is used to return a virtual path.</param>
		/// <param name="protocol">The communication protocol, such as HTTP or HTTPS. If this parameter is null, the protocol defaults to HTTP.</param>
		/// <param name="hostName">The name of the host.</param>
		/// <param name="fragment">The fragment identifier.</param>
		/// <param name="routeValues">An object that contains the parameters for a route.</param>
		/// <param name="htmlAttributes">An object that contains the HTML attributes for the element.</param>
		// Token: 0x06000A70 RID: 2672 RVA: 0x0001C764 File Offset: 0x0001A964
		public static string GenerateRouteLink(RequestContext requestContext, RouteCollection routeCollection, string linkText, string routeName, string protocol, string hostName, string fragment, RouteValueDictionary routeValues, IDictionary<string, object> htmlAttributes)
		{
			return HtmlHelper.GenerateLinkInternal(requestContext, routeCollection, linkText, routeName, null, null, protocol, hostName, fragment, routeValues, htmlAttributes, false);
		}

		/// <summary>Returns the HTTP method that handles form input (GET or POST) as a string.</summary>
		/// <returns>The form method string, either "get" or "post".</returns>
		/// <param name="method">The HTTP method that handles the form.</param>
		// Token: 0x06000A71 RID: 2673 RVA: 0x0001C788 File Offset: 0x0001A988
		public static string GetFormMethodString(FormMethod method)
		{
			switch (method)
			{
			case FormMethod.Get:
				return "get";
			case FormMethod.Post:
				return "post";
			default:
				return "post";
			}
		}

		/// <summary>Returns the HTML input control type as a string.</summary>
		/// <returns>The input type string ("checkbox", "hidden", "password", "radio", or "text").</returns>
		/// <param name="inputType">The enumerated input type.</param>
		// Token: 0x06000A72 RID: 2674 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		public static string GetInputTypeString(InputType inputType)
		{
			switch (inputType)
			{
			case InputType.CheckBox:
				return "checkbox";
			case InputType.Hidden:
				return "hidden";
			case InputType.Password:
				return "password";
			case InputType.Radio:
				return "radio";
			case InputType.Text:
				return "text";
			default:
				return "text";
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0001C808 File Offset: 0x0001AA08
		internal object GetModelStateValue(string key, Type destinationType)
		{
			ModelState modelState;
			if (this.ViewData.ModelState.TryGetValue(key, out modelState) && modelState.Value != null)
			{
				return modelState.Value.ConvertTo(destinationType, null);
			}
			return null;
		}

		/// <summary>Gets the collection of unobtrusive JavaScript validation attributes using the specified HTML name attribute.</summary>
		/// <returns>The collection of unobtrusive JavaScript validation attributes.</returns>
		/// <param name="name">The HTML name attribute.</param>
		// Token: 0x06000A74 RID: 2676 RVA: 0x0001C841 File Offset: 0x0001AA41
		public IDictionary<string, object> GetUnobtrusiveValidationAttributes(string name)
		{
			return this.GetUnobtrusiveValidationAttributes(name, null);
		}

		/// <summary>Gets the collection of unobtrusive JavaScript validation attributes using the specified HTML name attribute and model metadata.</summary>
		/// <returns>The collection of unobtrusive JavaScript validation attributes.</returns>
		/// <param name="name">The HTML name attribute.</param>
		/// <param name="metadata">The model metadata.</param>
		// Token: 0x06000A75 RID: 2677 RVA: 0x0001C84C File Offset: 0x0001AA4C
		public IDictionary<string, object> GetUnobtrusiveValidationAttributes(string name, ModelMetadata metadata)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (!this.ViewContext.UnobtrusiveJavaScriptEnabled)
			{
				return dictionary;
			}
			FormContext formContextForClientValidation = this.ViewContext.GetFormContextForClientValidation();
			if (formContextForClientValidation == null)
			{
				return dictionary;
			}
			string fullHtmlFieldName = this.ViewData.TemplateInfo.GetFullHtmlFieldName(name);
			if (formContextForClientValidation.RenderedField(fullHtmlFieldName))
			{
				return dictionary;
			}
			formContextForClientValidation.RenderedField(fullHtmlFieldName, true);
			IEnumerable<ModelClientValidationRule> enumerable = this.ClientValidationRuleFactory(name, metadata);
			UnobtrusiveValidationAttributesGenerator.GetValidationAttributes(enumerable, dictionary);
			return dictionary;
		}

		/// <summary>Returns a hidden input element that identifies the override method for the specified verb that represents the HTTP data-transfer method used by the client.</summary>
		/// <returns>The override method that uses the verb that represents the HTTP data-transfer method used by the client.</returns>
		/// <param name="httpVerb">The verb that represents the HTTP data-transfer method used by the client.</param>
		/// <exception cref="T:System.ArgumentNullException">The httpVerb parameter is not "PUT", "DELETE", or "HEAD".</exception>
		// Token: 0x06000A76 RID: 2678 RVA: 0x0001C8BC File Offset: 0x0001AABC
		public MvcHtmlString HttpMethodOverride(HttpVerbs httpVerb)
		{
			string text;
			if (httpVerb <= HttpVerbs.Delete)
			{
				if (httpVerb == HttpVerbs.Put)
				{
					text = "PUT";
					goto IL_0059;
				}
				if (httpVerb == HttpVerbs.Delete)
				{
					text = "DELETE";
					goto IL_0059;
				}
			}
			else
			{
				if (httpVerb == HttpVerbs.Head)
				{
					text = "HEAD";
					goto IL_0059;
				}
				if (httpVerb == HttpVerbs.Patch)
				{
					text = "PATCH";
					goto IL_0059;
				}
				if (httpVerb == HttpVerbs.Options)
				{
					text = "OPTIONS";
					goto IL_0059;
				}
			}
			throw new ArgumentException(MvcResources.HtmlHelper_InvalidHttpVerb, "httpVerb");
			IL_0059:
			return this.HttpMethodOverride(text);
		}

		/// <summary>Returns a hidden input element that identifies the override method for the specified HTTP data-transfer method that was used by the client.</summary>
		/// <returns>The override method that uses the HTTP data-transfer method that was used by the client.</returns>
		/// <param name="httpMethod">The HTTP data-transfer method that was used by the client (DELETE, HEAD, or PUT).</param>
		/// <exception cref="T:System.ArgumentNullException">The httpVerb parameter is not "PUT", "DELETE", or "HEAD".</exception>
		// Token: 0x06000A77 RID: 2679 RVA: 0x0001C92C File Offset: 0x0001AB2C
		public MvcHtmlString HttpMethodOverride(string httpMethod)
		{
			if (string.IsNullOrEmpty(httpMethod))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "httpMethod");
			}
			if (string.Equals(httpMethod, "GET", StringComparison.OrdinalIgnoreCase) || string.Equals(httpMethod, "POST", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(MvcResources.HtmlHelper_InvalidHttpMethod, "httpMethod");
			}
			TagBuilder tagBuilder = new TagBuilder("input");
			tagBuilder.Attributes["type"] = "hidden";
			tagBuilder.Attributes["name"] = "X-HTTP-Method-Override";
			tagBuilder.Attributes["value"] = httpMethod;
			return tagBuilder.ToMvcHtmlString(TagRenderMode.SelfClosing);
		}

		/// <summary>Returns markup that is not HTML encoded.</summary>
		/// <returns>The HTML markup without encoding.</returns>
		/// <param name="value">The HTML markup.</param>
		// Token: 0x06000A78 RID: 2680 RVA: 0x0001C9CA File Offset: 0x0001ABCA
		public IHtmlString Raw(string value)
		{
			return new HtmlString(value);
		}

		/// <summary>Returns markup that is not HTML encoded.</summary>
		/// <returns>The HTML markup without encoding.</returns>
		/// <param name="value">The HTML markup.</param>
		// Token: 0x06000A79 RID: 2681 RVA: 0x0001C9D2 File Offset: 0x0001ABD2
		public IHtmlString Raw(object value)
		{
			return new HtmlString((value == null) ? null : value.ToString());
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
		internal virtual void RenderPartialInternal(string partialViewName, ViewDataDictionary viewData, object model, TextWriter writer, ViewEngineCollection viewEngineCollection)
		{
			if (string.IsNullOrEmpty(partialViewName))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "partialViewName");
			}
			ViewDataDictionary viewDataDictionary;
			if (model == null)
			{
				if (viewData == null)
				{
					viewDataDictionary = new ViewDataDictionary(this.ViewData);
				}
				else
				{
					viewDataDictionary = new ViewDataDictionary(viewData);
				}
			}
			else if (viewData == null)
			{
				viewDataDictionary = new ViewDataDictionary(model);
			}
			else
			{
				viewDataDictionary = new ViewDataDictionary(viewData)
				{
					Model = model
				};
			}
			ViewContext viewContext = new ViewContext(this.ViewContext, this.ViewContext.View, viewDataDictionary, this.ViewContext.TempData, writer);
			IView view = HtmlHelper.FindPartialView(viewContext, partialViewName, viewEngineCollection);
			view.Render(viewContext, writer);
		}

		/// <summary>Set element name used to wrap a top-level message in <see cref="M:System.Web.Mvc.Html.ValidationExtensions.ValidationSummary(System.Web.Mvc.HtmlHelper)" /> and other overloads.</summary>
		// Token: 0x06000A7B RID: 2683 RVA: 0x0001CA80 File Offset: 0x0001AC80
		public void SetValidationSummaryMessageElement(string elementName)
		{
			if (string.IsNullOrEmpty(elementName))
			{
				throw Error.ParameterCannotBeNullOrEmpty("elementName");
			}
			this.ViewContext.ValidationSummaryMessageElement = elementName;
		}

		/// <summary>Set element name used to wrap the validation message generated by <see cref="M:System.Web.Mvc.Html.ValidationExtensions.ValidationMessage(System.Web.Mvc.HtmlHelper,System.String)" /> and other overloads.</summary>
		// Token: 0x06000A7C RID: 2684 RVA: 0x0001CAA1 File Offset: 0x0001ACA1
		public void SetValidationMessageElement(string elementName)
		{
			if (string.IsNullOrEmpty(elementName))
			{
				throw Error.ParameterCannotBeNullOrEmpty("elementName");
			}
			this.ViewContext.ValidationMessageElement = elementName;
		}

		/// <summary>Creates a dictionary from an object, by adding each public instance property as a key with its associated value to the dictionary. It will expose public properties from derived types as well. This is typically used with objects of an anonymous type.</summary>
		/// <returns>The created dictionary of property names and property values.</returns>
		/// <param name="value">The object to be converted.</param>
		// Token: 0x06000A7D RID: 2685 RVA: 0x0001CAC2 File Offset: 0x0001ACC2
		public static IDictionary<string, object> ObjectToDictionary(object value)
		{
			return TypeHelper.ObjectToDictionary(value);
		}

		/// <summary>The name of the CSS class that is used to style an input field when a validation error occurs.</summary>
		// Token: 0x040002C4 RID: 708
		public static readonly string ValidationInputCssClassName = "input-validation-error";

		/// <summary>The name of the CSS class that is used to style an input field when the input is valid.</summary>
		// Token: 0x040002C5 RID: 709
		public static readonly string ValidationInputValidCssClassName = "input-validation-valid";

		/// <summary>The name of the CSS class that is used to style the error message when a validation error occurs.</summary>
		// Token: 0x040002C6 RID: 710
		public static readonly string ValidationMessageCssClassName = "field-validation-error";

		/// <summary>The name of the CSS class that is used to style the validation message when the input is valid.</summary>
		// Token: 0x040002C7 RID: 711
		public static readonly string ValidationMessageValidCssClassName = "field-validation-valid";

		/// <summary>The name of the CSS class that is used to style validation summary error messages.</summary>
		// Token: 0x040002C8 RID: 712
		public static readonly string ValidationSummaryCssClassName = "validation-summary-errors";

		/// <summary>The name of the CSS class that is used to style the validation summary when the input is valid.</summary>
		// Token: 0x040002C9 RID: 713
		public static readonly string ValidationSummaryValidCssClassName = "validation-summary-valid";

		// Token: 0x040002CA RID: 714
		private static readonly object _html5InputsModeKey = new object();

		// Token: 0x040002CB RID: 715
		private DynamicViewDataDictionary _dynamicViewDataDictionary;
	}
}
