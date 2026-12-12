using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Converts the result of another layout output to be XML-compliant.
	/// </summary>
	// Token: 0x0200010D RID: 269
	[ThreadAgnostic]
	[LayoutRenderer("xml-encode")]
	[AmbientProperty("XmlEncode")]
	public sealed class XmlEncodeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.XmlEncodeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x06000776 RID: 1910 RVA: 0x0001067F File Offset: 0x0000E87F
		public XmlEncodeLayoutRendererWrapper()
		{
			this.XmlEncode = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to apply XML encoding.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0001068E File Offset: 0x0000E88E
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00010696 File Offset: 0x0000E896
		[DefaultValue(true)]
		public bool XmlEncode { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x06000779 RID: 1913 RVA: 0x0001069F File Offset: 0x0000E89F
		protected override string Transform(string text)
		{
			if (!this.XmlEncode)
			{
				return text;
			}
			return XmlEncodeLayoutRendererWrapper.DoXmlEscape(text);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000106B4 File Offset: 0x0000E8B4
		private static string DoXmlEscape(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c != '"')
				{
					switch (c)
					{
					case '&':
						stringBuilder.Append("&amp;");
						break;
					case '\'':
						stringBuilder.Append("&apos;");
						break;
					default:
						switch (c)
						{
						case '<':
							stringBuilder.Append("&lt;");
							goto IL_009C;
						case '>':
							stringBuilder.Append("&gt;");
							goto IL_009C;
						}
						stringBuilder.Append(text[i]);
						break;
					}
				}
				else
				{
					stringBuilder.Append("&quot;");
				}
				IL_009C:;
			}
			return stringBuilder.ToString();
		}
	}
}
