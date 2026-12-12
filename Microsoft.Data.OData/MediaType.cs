using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing a media type definition.
	/// </summary>
	// Token: 0x02000273 RID: 627
	[DebuggerDisplay("MediaType [{ToText()}]")]
	internal sealed class MediaType
	{
		/// <summary>
		/// Initializes a new <see cref="T:Microsoft.Data.OData.MediaType" /> read-only instance.
		/// </summary>
		/// <param name="type">Type specification (for example, 'text').</param>
		/// <param name="subType">Sub-type specification (for example, 'plain').</param>
		// Token: 0x060014C8 RID: 5320 RVA: 0x0004DC1C File Offset: 0x0004BE1C
		internal MediaType(string type, string subType)
			: this(type, subType, null)
		{
		}

		/// <summary>
		/// Initializes a new <see cref="T:Microsoft.Data.OData.MediaType" /> read-only instance.
		/// </summary>
		/// <param name="type">Type specification (for example, 'text').</param>
		/// <param name="subType">Sub-type specification (for example, 'plain').</param>
		/// <param name="parameters">The parameters specified on the media type.</param>
		// Token: 0x060014C9 RID: 5321 RVA: 0x0004DC27 File Offset: 0x0004BE27
		internal MediaType(string type, string subType, params KeyValuePair<string, string>[] parameters)
			: this(type, subType, (IList<KeyValuePair<string, string>>)parameters)
		{
		}

		/// <summary>
		/// Initializes a new <see cref="T:Microsoft.Data.OData.MediaType" /> read-only instance.
		/// </summary>
		/// <param name="type">Type specification (for example, 'text').</param>
		/// <param name="subType">Sub-type specification (for example, 'plain').</param>
		/// <param name="parameters">Parameters specified on the media type.</param>
		// Token: 0x060014CA RID: 5322 RVA: 0x0004DC37 File Offset: 0x0004BE37
		internal MediaType(string type, string subType, IList<KeyValuePair<string, string>> parameters)
		{
			this.type = type;
			this.subType = subType;
			this.parameters = parameters;
		}

		/// <summary>Encoding to fall back to an appropriate encoding is not available.</summary>
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x0004DC54 File Offset: 0x0004BE54
		internal static Encoding FallbackEncoding
		{
			get
			{
				return MediaTypeUtils.EncodingUtf8NoPreamble;
			}
		}

		/// <summary>Encoding implied by an unspecified encoding value.</summary>
		/// <remarks>See http://tools.ietf.org/html/rfc2616#section-3.4.1 for details.</remarks>
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x0004DC5B File Offset: 0x0004BE5B
		internal static Encoding MissingEncoding
		{
			get
			{
				return Encoding.GetEncoding("ISO-8859-1", new EncoderExceptionFallback(), new DecoderExceptionFallback());
			}
		}

		/// <summary>Returns the full media type in standard type/subtype form, without parameters.</summary>
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0004DC71 File Offset: 0x0004BE71
		internal string FullTypeName
		{
			get
			{
				return this.type + "/" + this.subType;
			}
		}

		/// <summary>Returns the subtype part of the media type.</summary>
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0004DC89 File Offset: 0x0004BE89
		internal string SubTypeName
		{
			get
			{
				return this.subType;
			}
		}

		/// <summary>Returns the type part of the media type.</summary>
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0004DC91 File Offset: 0x0004BE91
		internal string TypeName
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>media type parameters</summary>
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0004DC99 File Offset: 0x0004BE99
		internal IList<KeyValuePair<string, string>> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>
		/// Selects the encoding appropriate for this media type specification
		/// (possibly null).
		/// </summary>
		/// <returns>
		/// The encoding explicitly defined on the media type specification, or
		/// the default encoding for well-known media types.
		/// </returns>
		/// <remarks>
		/// As per http://tools.ietf.org/html/rfc2616#section-3.7, the type, 
		/// subtype and parameter name attributes are case-insensitive.
		/// </remarks>
		// Token: 0x060014D1 RID: 5329 RVA: 0x0004DCD0 File Offset: 0x0004BED0
		internal Encoding SelectEncoding()
		{
			if (this.parameters != null)
			{
				using (IEnumerator<string> enumerator = (from parameter in this.parameters
					where HttpUtils.CompareMediaTypeParameterNames("charset", parameter.Key)
					select parameter.Value.Trim() into encodingName
					where encodingName.Length > 0
					select encodingName).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						return MediaType.EncodingFromName(text);
					}
				}
			}
			if (HttpUtils.CompareMediaTypeNames("text", this.type))
			{
				if (!HttpUtils.CompareMediaTypeNames("xml", this.subType))
				{
					return MediaType.MissingEncoding;
				}
				return null;
			}
			else
			{
				if (HttpUtils.CompareMediaTypeNames("application", this.type) && HttpUtils.CompareMediaTypeNames("json", this.subType))
				{
					return MediaType.FallbackEncoding;
				}
				return null;
			}
		}

		/// <summary>
		/// Converts the current <see cref="T:Microsoft.Data.OData.MediaType" /> to a string representation suitable for use in a content-type header.
		/// </summary>
		/// <returns>The string representation of media type.</returns>
		// Token: 0x060014D2 RID: 5330 RVA: 0x0004DDEC File Offset: 0x0004BFEC
		internal string ToText()
		{
			return this.ToText(null);
		}

		/// <summary>
		/// Converts the current <see cref="T:Microsoft.Data.OData.MediaType" /> to a string representation suitable for use in a content-type header.
		/// </summary>
		/// <param name="encoding">The encoding to use when converting the media type into text.</param>
		/// <returns>The string representation of the current media type.</returns>
		// Token: 0x060014D3 RID: 5331 RVA: 0x0004DDF8 File Offset: 0x0004BFF8
		internal string ToText(Encoding encoding)
		{
			if (this.parameters == null || this.parameters.Count == 0)
			{
				string text = this.FullTypeName;
				if (encoding != null)
				{
					text = string.Concat(new string[] { text, ";", "charset", "=", encoding.WebName });
				}
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(this.FullTypeName);
			foreach (KeyValuePair<string, string> keyValuePair in this.parameters)
			{
				if (!HttpUtils.CompareMediaTypeParameterNames("charset", keyValuePair.Key))
				{
					stringBuilder.Append(";");
					stringBuilder.Append(keyValuePair.Key);
					stringBuilder.Append("=");
					stringBuilder.Append(keyValuePair.Value);
				}
			}
			if (encoding != null)
			{
				stringBuilder.Append(";");
				stringBuilder.Append("charset");
				stringBuilder.Append("=");
				stringBuilder.Append(encoding.WebName);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Gets the named encoding if specified.</summary>
		/// <param name="name">Name (possibly null or empty).</param>
		/// <returns>
		/// The named encoding if specified; the encoding for HTTP missing 
		/// charset specification otherwise.
		/// </returns>
		/// <remarks>
		/// See http://tools.ietf.org/html/rfc2616#section-3.4.1 for details.
		/// </remarks>
		// Token: 0x060014D4 RID: 5332 RVA: 0x0004DF24 File Offset: 0x0004C124
		private static Encoding EncodingFromName(string name)
		{
			Encoding encodingFromCharsetName = HttpUtils.GetEncodingFromCharsetName(name);
			if (encodingFromCharsetName == null)
			{
				throw new ODataException(Strings.MediaType_EncodingNotSupported(name));
			}
			return encodingFromCharsetName;
		}

		/// <summary>Parameters specified on the media type.</summary>
		// Token: 0x04000755 RID: 1877
		private readonly IList<KeyValuePair<string, string>> parameters;

		/// <summary>Sub-type specification (for example, 'plain').</summary>
		// Token: 0x04000756 RID: 1878
		private readonly string subType;

		/// <summary>Type specification (for example, 'text').</summary>
		// Token: 0x04000757 RID: 1879
		private readonly string type;
	}
}
