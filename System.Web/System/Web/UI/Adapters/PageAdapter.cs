using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.Security.Cryptography;
using System.Web.UI.WebControls;

namespace System.Web.UI.Adapters
{
	/// <summary>Adapts a Web page for a specific browser and provides the base class from which all page adapters inherit, directly or indirectly. </summary>
	// Token: 0x02000337 RID: 823
	public abstract class PageAdapter : ControlAdapter
	{
		/// <summary>Gets a list of additional HTTP headers by which caching is varied for the Web page to which this derived page adapter is attached.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> that contains a list of HTTP headers; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual StringCollection CacheVaryByHeaders
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets a list of additional parameters from HTTP GET and POST requests by which caching is varied for the Web page to which this derived page adapter is attached.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> that contains a list of the GET and POST parameters; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual StringCollection CacheVaryByParams
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets an encoded string that contains the view and control states data of the Web page to which this derived page adapter is attached.</summary>
		/// <returns>An encoded <see cref="T:System.String" /> containing the combined view and control states of the controls on the associated <see cref="T:System.Web.UI.Page" />.</returns>
		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x0007D693 File Offset: 0x0007B893
		protected string ClientState
		{
			get
			{
				if (base.Page != null)
				{
					return base.Page.ClientState;
				}
				return null;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x0007D6AA File Offset: 0x0007B8AA
		internal virtual char IdSeparator
		{
			get
			{
				return '$';
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x0007D6B0 File Offset: 0x0007B8B0
		internal string QueryString
		{
			get
			{
				string text = base.Page.ClientQueryString;
				if (base.Page.Request.Browser.RequiresUniqueFilePathSuffix)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += "&";
					}
					text += base.Page.UniqueFilePathSuffix;
				}
				return text;
			}
		}

		/// <summary>Determines whether the Web page is in postback and returns a name/value collection of the postback variables.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.NameValueCollection" /> of the postback variables, if any; otherwise <see langword="null" />. </returns>
		// Token: 0x0600261E RID: 9758 RVA: 0x0007D707 File Offset: 0x0007B907
		public virtual NameValueCollection DeterminePostBackMode()
		{
			if (base.Control != null)
			{
				return base.Control.Page.DeterminePostBackMode();
			}
			return null;
		}

		/// <summary>Returns a name-value collection of data that was posted to the page using either a POST or a GET command, without performing ASP.NET request validation on the request.</summary>
		/// <returns>The unvalidated form data.</returns>
		// Token: 0x0600261F RID: 9759 RVA: 0x0007D723 File Offset: 0x0007B923
		public virtual NameValueCollection DeterminePostBackModeUnvalidated()
		{
			if (base.Control != null)
			{
				return base.Control.Page.DeterminePostBackModeUnvalidated();
			}
			return null;
		}

		/// <summary>Retrieves a collection of radio button controls specified by <paramref name="groupName" />.</summary>
		/// <param name="groupName">A <see cref="T:System.String" /> that is the name of the <see cref="T:System.Web.UI.WebControls.RadioButton" /> group to retrieve. </param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.RadioButton" /> controls that make up <paramref name="groupName" />.</returns>
		// Token: 0x06002620 RID: 9760 RVA: 0x0007D73F File Offset: 0x0007B93F
		public virtual ICollection GetRadioButtonsByGroup(string groupName)
		{
			if (this._radioButtonGroups == null)
			{
				return null;
			}
			return (ICollection)this._radioButtonGroups[groupName];
		}

		/// <summary>Returns a DHTML code fragment that the client browser can use to reference the form on the page that was posted.</summary>
		/// <param name="formId">A <see cref="T:System.String" /> containing the client ID of the form that was posted. </param>
		/// <returns>A <see cref="T:System.String" /> with a reference to the form on the page that was posted.</returns>
		// Token: 0x06002621 RID: 9761 RVA: 0x0007D75C File Offset: 0x0007B95C
		protected internal virtual string GetPostBackFormReference(string formId)
		{
			return "document.forms['" + formId + "']";
		}

		/// <summary>Returns an object that is used by the Web page to maintain the control and view states.</summary>
		/// <returns>An object derived from <see cref="T:System.Web.UI.PageStatePersister" /> that supports creating and extracting the combined control and view states for the <see cref="T:System.Web.UI.Page" />.</returns>
		// Token: 0x06002622 RID: 9762 RVA: 0x0007D76E File Offset: 0x0007B96E
		public virtual PageStatePersister GetStatePersister()
		{
			return new HiddenFieldPageStatePersister(base.Page);
		}

		/// <summary>Adds a radio button control to the collection for a specified radio button group.</summary>
		/// <param name="radioButton">The <see cref="T:System.Web.UI.WebControls.RadioButton" /> to add to the collection. </param>
		// Token: 0x06002623 RID: 9763 RVA: 0x0007D77C File Offset: 0x0007B97C
		public virtual void RegisterRadioButton(RadioButton radioButton)
		{
			string groupName = radioButton.GroupName;
			if (string.IsNullOrEmpty(groupName))
			{
				return;
			}
			if (this._radioButtonGroups == null)
			{
				this._radioButtonGroups = new ListDictionary();
			}
			ArrayList arrayList;
			if (this._radioButtonGroups.Contains(groupName))
			{
				arrayList = (ArrayList)this._radioButtonGroups[groupName];
			}
			else
			{
				arrayList = new ArrayList();
				this._radioButtonGroups[groupName] = arrayList;
			}
			arrayList.Add(radioButton);
		}

		/// <summary>Renders an opening hyperlink tag that includes the target URL to the response stream.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		/// <param name="targetUrl">The <see cref="T:System.String" /> value holding the target URL of the link. </param>
		/// <param name="encodeUrl">
		///       <see langword="true" /> to use <see cref="M:System.Web.HttpUtility.HtmlAttributeEncode(System.String)" /> to encode the stream output; otherwise, <see langword="false" />. </param>
		/// <param name="softkeyLabel">The <see cref="T:System.String" /> value to use as a soft key label. </param>
		// Token: 0x06002624 RID: 9764 RVA: 0x0007D7EB File Offset: 0x0007B9EB
		public virtual void RenderBeginHyperlink(HtmlTextWriter writer, string targetUrl, bool encodeUrl, string softkeyLabel)
		{
			this.RenderBeginHyperlink(writer, targetUrl, encodeUrl, softkeyLabel, null);
		}

		/// <summary>Renders an opening hyperlink tag that includes the target URL and an access key to the response stream.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		/// <param name="targetUrl">The <see cref="T:System.String" /> value holding the target URL of the link. </param>
		/// <param name="encodeUrl">
		///       <see langword="true" /> to use <see cref="M:System.Web.HttpUtility.HtmlAttributeEncode(System.String)" /> to encode the stream output; otherwise, <see langword="false" />. </param>
		/// <param name="softkeyLabel">The <see cref="T:System.String" /> value to use as a soft key label. </param>
		/// <param name="accessKey">The <see cref="T:System.String" /> value to assign to the <see langword="accessKey" /> attribute of the link to create. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="accessKey" /> is longer than one character.</exception>
		// Token: 0x06002625 RID: 9765 RVA: 0x0007D7FC File Offset: 0x0007B9FC
		public virtual void RenderBeginHyperlink(HtmlTextWriter writer, string targetUrl, bool encodeUrl, string softkeyLabel, string accessKey)
		{
			if (accessKey != null && accessKey.Length > 1)
			{
				throw new ArgumentOutOfRangeException("accessKey");
			}
			string text;
			if (encodeUrl)
			{
				text = HttpUtility.HtmlAttributeEncode(targetUrl);
			}
			else
			{
				text = targetUrl;
			}
			writer.AddAttribute("href", text);
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.AddAttribute("accessKey", accessKey);
			}
			writer.RenderBeginTag("a");
		}

		/// <summary>Renders a closing hyperlink tag to the response stream.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains methods to render the target-specific output. </param>
		// Token: 0x06002626 RID: 9766 RVA: 0x0007D85D File Offset: 0x0007BA5D
		public virtual void RenderEndHyperlink(HtmlTextWriter writer)
		{
			writer.WriteEndTag("a");
		}

		/// <summary>Renders a postback event into the response stream as a hyperlink, including the encoded and possibly encrypted view state, and event target and argument.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		/// <param name="target">The <see cref="T:System.String" /> value holding the postback event target name. </param>
		/// <param name="argument">The <see cref="T:System.String" /> value holding the argument to pass to the postback target event. </param>
		/// <param name="softkeyLabel">The <see cref="T:System.String" /> value to use as a soft key label. </param>
		/// <param name="text">The <see cref="T:System.String" /> value of the text to display as the link. </param>
		// Token: 0x06002627 RID: 9767 RVA: 0x0007D86A File Offset: 0x0007BA6A
		public virtual void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text)
		{
			this.RenderPostBackEvent(writer, target, argument, softkeyLabel, text, null, null);
		}

		/// <summary>Renders a postback event into the response stream as a hyperlink, including the encoded and possibly encrypted view state, an event target and argument, a previous-page parameter, and an access key.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		/// <param name="target">The <see cref="T:System.String" /> value holding the postback event target name. </param>
		/// <param name="argument">The <see cref="T:System.String" /> value holding the argument to pass to the postback target event. </param>
		/// <param name="softkeyLabel">The <see cref="T:System.String" /> value to use as a soft key label. </param>
		/// <param name="text">The <see cref="T:System.String" /> value of the text to display as the link. </param>
		/// <param name="postUrl">The <see cref="T:System.String" /> value holding the URL target page of the postback. </param>
		/// <param name="accessKey">The <see cref="T:System.String" /> value used to assign to the <see langword="accessKey" /> attribute of the created link. </param>
		// Token: 0x06002628 RID: 9768 RVA: 0x0007D87C File Offset: 0x0007BA7C
		public virtual void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text, string postUrl, string accessKey)
		{
			this.RenderPostBackEvent(writer, target, argument, softkeyLabel, text, postUrl, accessKey, false);
		}

		/// <summary>Renders a postback event into the response stream as a hyperlink, including the encoded view state, an event target and argument, a previous-page parameter, and an access key.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to render the target-specific output. </param>
		/// <param name="target">The <see cref="T:System.String" /> value holding the postback event target name. </param>
		/// <param name="argument">The <see cref="T:System.String" /> value holding the argument to pass to the postback target event. </param>
		/// <param name="softkeyLabel">The <see cref="T:System.String" /> value to use as a soft key label. </param>
		/// <param name="text">The <see cref="T:System.String" /> value of the text to display as the link. </param>
		/// <param name="postUrl">The <see cref="T:System.String" /> value holding the URL target page of the postback. </param>
		/// <param name="accessKey">The <see cref="T:System.String" /> value to assign to the <see langword="accessKey" /> attribute of the created link. </param>
		/// <param name="encode">
		///       <see langword="true" /> to use &amp;amp; as the URL parameter separator; <see langword="false" /> to use &amp;. </param>
		// Token: 0x06002629 RID: 9769 RVA: 0x0007D89C File Offset: 0x0007BA9C
		protected void RenderPostBackEvent(HtmlTextWriter writer, string target, string argument, string softkeyLabel, string text, string postUrl, string accessKey, bool encode)
		{
			string text2 = (encode ? "&amp;" : "&");
			bool flag = !string.IsNullOrEmpty(postUrl);
			writer.WriteBeginTag("a");
			writer.Write(" href=\"");
			string text3;
			if (!flag)
			{
				if (base.Browser["requiresAbsolutePostbackUrl"] == "true")
				{
					text3 = base.Page.Response.ApplyAppPathModifier(base.Page.Request.CurrentExecutionFilePath);
				}
				else
				{
					text3 = base.Page.RelativeFilePath;
				}
			}
			else
			{
				text3 = postUrl;
				base.Page.ContainsCrossPagePost = true;
			}
			writer.WriteEncodedUrl(text3);
			writer.Write("?");
			string clientState = this.ClientState;
			if (clientState != null)
			{
				ICollection collection = base.Page.DecomposeViewStateIntoChunks();
				if (collection.Count > 1)
				{
					writer.Write("__VIEWSTATEFIELDCOUNT=" + collection.Count.ToString() + text2);
				}
				int num = 0;
				foreach (object obj in collection)
				{
					string text4 = (string)obj;
					writer.Write("__VIEWSTATE");
					if (num > 0)
					{
						writer.Write(num.ToString(CultureInfo.CurrentCulture));
					}
					writer.Write("=" + HttpUtility.UrlEncode(text4));
					writer.Write(text2);
					num++;
				}
			}
			if (flag)
			{
				writer.Write("__PREVIOUSPAGE");
				writer.Write("=" + Page.EncryptString(base.Page.Request.CurrentExecutionFilePath, Purpose.WebForms_Page_PreviousPageID));
				writer.Write(text2);
			}
			writer.Write("__EVENTTARGET=" + HttpUtility.UrlEncode(target));
			writer.Write(text2);
			writer.Write("__EVENTARGUMENT=" + HttpUtility.UrlEncode(argument));
			string queryString = this.QueryString;
			if (!string.IsNullOrEmpty(queryString))
			{
				writer.Write(text2);
				writer.Write(queryString);
			}
			writer.Write("\"");
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.WriteAttribute("accessKey", accessKey);
			}
			writer.Write(">");
			writer.Write(text);
			writer.WriteEndTag("a");
		}

		/// <summary>Transforms text for the target browser.</summary>
		/// <param name="text">A <see cref="T:System.String" /> that is the text to transform.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the transformed text.</returns>
		// Token: 0x0600262A RID: 9770 RVA: 0x000363DC File Offset: 0x000345DC
		public virtual string TransformText(string text)
		{
			return text;
		}

		// Token: 0x04001DB2 RID: 7602
		private IDictionary _radioButtonGroups;
	}
}
