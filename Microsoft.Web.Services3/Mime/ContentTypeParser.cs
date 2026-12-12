using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000DA RID: 218
	internal class ContentTypeParser
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0001E780 File Offset: 0x0001D780
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0001E788 File Offset: 0x0001D788
		public string Base
		{
			get
			{
				return this._base;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001E790 File Offset: 0x0001D790
		public string MediaType
		{
			get
			{
				return this._mediaType;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0001E798 File Offset: 0x0001D798
		public string SubType
		{
			get
			{
				return this._subType;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001E7A0 File Offset: 0x0001D7A0
		public StringDictionary Parameters
		{
			get
			{
				return this._parameters;
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001E7A8 File Offset: 0x0001D7A8
		public ContentTypeParser(string s)
		{
			this._contentType = s;
			this.Initialize(s);
			ContentTypeParser.Token token = this.GetToken();
			if (token != null)
			{
				if (token.paramValue != null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The content type {0} has an illegal base. ", new object[] { s }));
				}
				this._base = token.paramName;
				this.ParseBase(this._base);
				while ((token = this.GetToken()) != null)
				{
					this._parameters.Add(token.paramName, token.paramValue);
				}
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001E842 File Offset: 0x0001D842
		private void Initialize(string s)
		{
			this._pos = 0;
			this._endPos = s.Length;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001E858 File Offset: 0x0001D858
		private void ParseBase(string s)
		{
			int num = s.IndexOf('/');
			if (num < 0 || num == s.Length - 1)
			{
				throw new ArgumentException(SR.GetString("WSE2168"));
			}
			this._mediaType = s.Substring(0, num);
			this._subType = s.Substring(num + 1);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001E8AC File Offset: 0x0001D8AC
		private ContentTypeParser.Token GetToken()
		{
			if (this._pos >= this._endPos)
			{
				return null;
			}
			ContentTypeParser.Token token = new ContentTypeParser.Token();
			StringBuilder stringBuilder = new StringBuilder();
			while (this._pos < this._endPos)
			{
				char c = this._contentType[this._pos++];
				if (c == ';')
				{
					break;
				}
				if (c == '=')
				{
					token.paramName = stringBuilder.ToString().Trim();
					stringBuilder = new StringBuilder();
				}
				else if (c == '"')
				{
					if (token.paramName == null)
					{
						throw new ArgumentException("The content type contains a parameter with a quoted name.");
					}
					this.ConsumeQuotedString(stringBuilder);
				}
				else
				{
					if (c == '\\')
					{
						throw new ArgumentException(SR.GetString("WSE2167"));
					}
					stringBuilder.Append(c);
				}
			}
			if (token.paramName != null)
			{
				token.paramValue = stringBuilder.ToString().Trim();
			}
			else
			{
				token.paramName = stringBuilder.ToString().Trim();
			}
			return token;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001E994 File Offset: 0x0001D994
		private void ConsumeQuotedString(StringBuilder sb)
		{
			char c = '\0';
			while (this._pos < this._endPos)
			{
				c = this._contentType[this._pos++];
				if (c == '"')
				{
					break;
				}
				if (c == '\\')
				{
					c = this._contentType[this._pos++];
				}
				sb.Append(c);
			}
			if (c != '"')
			{
				throw new ArgumentException(SR.GetString("WSE2166"));
			}
		}

		// Token: 0x0400057A RID: 1402
		private string _contentType;

		// Token: 0x0400057B RID: 1403
		private string _base;

		// Token: 0x0400057C RID: 1404
		private string _mediaType;

		// Token: 0x0400057D RID: 1405
		private string _subType;

		// Token: 0x0400057E RID: 1406
		private StringDictionary _parameters = new StringDictionary();

		// Token: 0x0400057F RID: 1407
		private int _pos;

		// Token: 0x04000580 RID: 1408
		private int _endPos;

		// Token: 0x020000DB RID: 219
		private class Token
		{
			// Token: 0x04000581 RID: 1409
			public string paramName;

			// Token: 0x04000582 RID: 1410
			public string paramValue;
		}
	}
}
