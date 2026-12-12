using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to set the "Prefer" header on an <see cref="T:Microsoft.Data.OData.IODataRequestMessage" /> or 
	/// the "Preference-Applied" header on an <see cref="T:Microsoft.Data.OData.IODataResponseMessage" />.
	/// </summary>
	// Token: 0x02000136 RID: 310
	public sealed class ODataPreferenceHeader
	{
		/// <summary>
		/// Internal constructor to instantiate an <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> from an <see cref="T:Microsoft.Data.OData.IODataRequestMessage" />.
		/// </summary>
		/// <param name="requestMessage">The request message to get and set the "Prefer" header.</param>
		// Token: 0x0600081E RID: 2078 RVA: 0x0001AA0B File Offset: 0x00018C0B
		internal ODataPreferenceHeader(IODataRequestMessage requestMessage)
		{
			this.message = new ODataRequestMessage(requestMessage, true, false, -1L);
			this.preferenceHeaderName = "Prefer";
		}

		/// <summary>
		/// Internal constructor to instantiate an <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> from an <see cref="T:Microsoft.Data.OData.IODataResponseMessage" />.
		/// </summary>
		/// <param name="responseMessage">The response message to get and set the "Preference-Applied" header.</param>
		// Token: 0x0600081F RID: 2079 RVA: 0x0001AA2E File Offset: 0x00018C2E
		internal ODataPreferenceHeader(IODataResponseMessage responseMessage)
		{
			this.message = new ODataResponseMessage(responseMessage, true, false, -1L);
			this.preferenceHeaderName = "Preference-Applied";
		}

		/// <summary>
		/// Property to get and set the "return-content" and "return-no-content" preferences to the "Prefer" header on the underlying IODataRequestMessage or
		/// the "Preference-Applied" header on the underlying IODataResponseMessage.
		/// Setting true sets the "return-content" preference and clears the "return-no-content" preference.
		/// Setting false sets the "return-no-content" preference and clears the "return-content" preference.
		/// Setting null clears the "return-content" and "return-no-content" preferences.
		/// Returns true if the "return-content" preference is on the header. Otherwise returns false if the "return-no-content" is on the header.
		/// Returning null indicates that "return-content" and "return-no-content" are not on the header.
		/// </summary>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0001AA54 File Offset: 0x00018C54
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x0001AA94 File Offset: 0x00018C94
		public bool? ReturnContent
		{
			get
			{
				if (this.PreferenceExists("return-content"))
				{
					return new bool?(true);
				}
				if (this.PreferenceExists("return-no-content"))
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				this.Clear("return-content");
				this.Clear("return-no-content");
				if (value == true)
				{
					this.Set(ODataPreferenceHeader.ReturnContentPreference);
				}
				if (value == false)
				{
					this.Set(ODataPreferenceHeader.ReturnNoContentPreference);
				}
			}
		}

		/// <summary>
		/// Property to get and set the "odata.include-annotations" preference with the given filter to the "Prefer" header on the underlying IODataRequestMessage or
		/// the "Preference-Applied" header on the underlying IODataResponseMessage.
		/// If the "odata-annotations" preference is already on the header, set replaces the existing instance.
		/// Returning null indicates that the "odata.include-annotations" preference is not on the header.
		///
		/// The filter string may be a comma delimited list of any of the following supported patterns:
		///   "*"        -- Matches all annotation names.
		///   "ns.*"     -- Matches all annotation names under the namespace "ns".
		///   "ns.name"  -- Matches only the annotation name "ns.name".
		///   "-"        -- The exclude operator may be used with any of the supported pattern, for example:
		///                 "-ns.*"    -- Excludes all annotation names under the namespace "ns".
		///                 "-ns.name" -- Excludes only the annotation name "ns.name".
		/// Null or empty filter is equivalent to "-*".
		///
		/// The relative priority of the pattern is base on the relative specificity of the patterns being compared. If pattern1 is under the namespace pattern2,
		/// pattern1 is more specific than pattern2 because pattern1 matches a subset of what pattern2 matches. We give higher priority to the pattern that is more specific.
		/// For example:
		///  "ns.*" has higher priority than "*"
		///  "ns.name" has higher priority than "ns.*"
		///  "ns1.name" has same priority as "ns2.*"
		///
		/// Patterns with the exclude operator takes higher precedence than the same pattern without.
		/// For example: "-ns.name" has higher priority than "ns.name".
		///
		/// Examples:
		///   "ns1.*,ns.name"       -- Matches any annotation name under the "ns1" namespace and the "ns.name" annotation.
		///   "*,-ns.*,ns.name"     -- Matches any annotation name outside of the "ns" namespace and only "ns.name" under the "ns" namespace.
		/// </summary>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0001AAFC File Offset: 0x00018CFC
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0001AB32 File Offset: 0x00018D32
		public string AnnotationFilter
		{
			get
			{
				HttpHeaderValueElement httpHeaderValueElement = this.Get("odata.include-annotations");
				if (httpHeaderValueElement != null)
				{
					return httpHeaderValueElement.Value.Trim(new char[] { '"' });
				}
				return null;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotEmpty(value, "AnnotationFilter");
				if (value == null)
				{
					this.Clear("odata.include-annotations");
					return;
				}
				this.Set(new HttpHeaderValueElement("odata.include-annotations", ODataPreferenceHeader.AddQuotes(value), ODataPreferenceHeader.EmptyParameters));
			}
		}

		/// <summary>
		/// Dictionary of preferences in the header.
		/// </summary>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0001AB6C File Offset: 0x00018D6C
		private HttpHeaderValue Preferences
		{
			get
			{
				HttpHeaderValue httpHeaderValue;
				if ((httpHeaderValue = this.preferences) == null)
				{
					httpHeaderValue = (this.preferences = this.ParsePreferences());
				}
				return httpHeaderValue;
			}
		}

		/// <summary>
		/// Adds quotes around the given text value.
		/// </summary>
		/// <param name="text">text to quote.</param>
		/// <returns>Returns the quoted text.</returns>
		// Token: 0x06000825 RID: 2085 RVA: 0x0001AB92 File Offset: 0x00018D92
		private static string AddQuotes(string text)
		{
			return "\"" + text + "\"";
		}

		/// <summary>
		/// Returns true if the given preference exists in the header, false otherwise.
		/// </summary>
		/// <param name="preference">Preference in question.</param>
		/// <returns>Returns true if the given preference exists in the header, false otherwise.</returns>
		// Token: 0x06000826 RID: 2086 RVA: 0x0001ABA4 File Offset: 0x00018DA4
		private bool PreferenceExists(string preference)
		{
			return this.Get(preference) != null;
		}

		/// <summary>
		/// Clears the <paramref name="preference" /> from the "Prefer" header on the underlying IODataRequestMessage or
		/// the "Preference-Applied" header on the underlying IODataResponseMessage.
		/// </summary>
		/// <param name="preference">The preference to clear.</param>
		// Token: 0x06000827 RID: 2087 RVA: 0x0001ABB3 File Offset: 0x00018DB3
		private void Clear(string preference)
		{
			if (this.Preferences.Remove(preference))
			{
				this.SetPreferencesToMessageHeader();
			}
		}

		/// <summary>
		/// Sets the <paramref name="preference" /> to the "Prefer" header on the underlying IODataRequestMessage or
		/// the "Preference-Applied" header on the underlying IODataResponseMessage.
		/// </summary>
		/// <param name="preference">The preference to set.</param>
		/// <remarks>
		/// If <paramref name="preference" /> is already on the header, this method does a replace rather than adding another instance of the same preference.
		/// </remarks>
		// Token: 0x06000828 RID: 2088 RVA: 0x0001ABC9 File Offset: 0x00018DC9
		private void Set(HttpHeaderValueElement preference)
		{
			this.Preferences[preference.Name] = preference;
			this.SetPreferencesToMessageHeader();
		}

		/// <summary>
		/// Gets the <paramref name="preferenceName" /> from the "Prefer" header from the underlying <see cref="T:Microsoft.Data.OData.IODataRequestMessage" /> or
		/// the "Preference-Applied" header from the underlying <see cref="T:Microsoft.Data.OData.IODataResponseMessage" />.
		/// </summary>
		/// <param name="preferenceName">The preference to get.</param>
		/// <returns>Returns a key value pair of the <paramref name="preferenceName" /> and its value. The Value property of the key value pair may be null since not
		/// all preferences have value. If the <paramref name="preferenceName" /> is missing from the header, null is returned.</returns>
		// Token: 0x06000829 RID: 2089 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		private HttpHeaderValueElement Get(string preferenceName)
		{
			HttpHeaderValueElement httpHeaderValueElement;
			if (!this.Preferences.TryGetValue(preferenceName, out httpHeaderValueElement))
			{
				return null;
			}
			return httpHeaderValueElement;
		}

		/// <summary>
		/// Parses the current preference values to a dictionary of preference and value pairs.
		/// </summary>
		/// <returns>Returns a dictionary of preference and value pairs; null if the preference header has not been set.</returns>
		// Token: 0x0600082A RID: 2090 RVA: 0x0001AC04 File Offset: 0x00018E04
		private HttpHeaderValue ParsePreferences()
		{
			string header = this.message.GetHeader(this.preferenceHeaderName);
			HttpHeaderValueLexer httpHeaderValueLexer = HttpHeaderValueLexer.Create(this.preferenceHeaderName, header);
			return httpHeaderValueLexer.ToHttpHeaderValue();
		}

		/// <summary>
		/// Sets the "Prefer" or the "Preference-Applied" header to the underlying message.
		/// </summary>
		// Token: 0x0600082B RID: 2091 RVA: 0x0001AC36 File Offset: 0x00018E36
		private void SetPreferencesToMessageHeader()
		{
			this.message.SetHeader(this.preferenceHeaderName, this.Preferences.ToString());
		}

		/// <summary>
		/// The return-no-content preference token.
		/// </summary>
		// Token: 0x04000315 RID: 789
		private const string ReturnNoContentPreferenceToken = "return-no-content";

		/// <summary>
		/// The return-content preference token.
		/// </summary>
		// Token: 0x04000316 RID: 790
		private const string ReturnContentPreferenceToken = "return-content";

		/// <summary>
		/// The odata-annotations preference-extensions token.
		/// </summary>
		// Token: 0x04000317 RID: 791
		private const string ODataAnnotationPreferenceToken = "odata.include-annotations";

		/// <summary>
		/// The Prefer header name.
		/// </summary>
		// Token: 0x04000318 RID: 792
		private const string PreferHeaderName = "Prefer";

		/// <summary>
		/// The Preference-Applied header name.
		/// </summary>
		// Token: 0x04000319 RID: 793
		private const string PreferenceAppliedHeaderName = "Preference-Applied";

		/// <summary>
		/// Empty header parameters
		/// </summary>
		// Token: 0x0400031A RID: 794
		private static readonly KeyValuePair<string, string>[] EmptyParameters = new KeyValuePair<string, string>[0];

		/// <summary>
		/// The return-no-content preference.
		/// </summary>
		// Token: 0x0400031B RID: 795
		private static readonly HttpHeaderValueElement ReturnNoContentPreference = new HttpHeaderValueElement("return-no-content", null, ODataPreferenceHeader.EmptyParameters);

		/// <summary>
		/// The return-content preference.
		/// </summary>
		// Token: 0x0400031C RID: 796
		private static readonly HttpHeaderValueElement ReturnContentPreference = new HttpHeaderValueElement("return-content", null, ODataPreferenceHeader.EmptyParameters);

		/// <summary>
		/// The message to set the preference header to and to get the preference header from.
		/// </summary>
		// Token: 0x0400031D RID: 797
		private readonly ODataMessage message;

		/// <summary>
		/// "Prefer" if message is an IODataRequestMessage; "Preference-Applied" if message is an IODataResponseMessage.
		/// </summary>
		// Token: 0x0400031E RID: 798
		private readonly string preferenceHeaderName;

		/// <summary>
		/// Dictionary of preferences in the header
		/// </summary>
		// Token: 0x0400031F RID: 799
		private HttpHeaderValue preferences;
	}
}
