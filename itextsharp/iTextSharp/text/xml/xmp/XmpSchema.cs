using System;
using System.Text;
using System.util;

namespace iTextSharp.text.xml.xmp
{
	/// Abstract superclass of the XmpSchemas supported by iText.
	// Token: 0x020000BC RID: 188
	public abstract class XmpSchema : Properties
	{
		/// Constructs an XMP schema. 
		/// @param xmlns
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001E56F File Offset: 0x0001D56F
		public XmpSchema(string xmlns)
		{
			this.xmlns = xmlns;
		}

		/// The String representation of the contents.
		/// @return a String representation.
		// Token: 0x060005E1 RID: 1505 RVA: 0x0001E580 File Offset: 0x0001D580
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in base.Keys)
			{
				this.Process(stringBuilder, obj);
			}
			return stringBuilder.ToString();
		}

		/// Processes a property
		/// @param buf
		/// @param p
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001E5E0 File Offset: 0x0001D5E0
		protected void Process(StringBuilder buf, object p)
		{
			buf.Append('<');
			buf.Append(p);
			buf.Append('>');
			buf.Append(this[p.ToString()]);
			buf.Append("</");
			buf.Append(p);
			buf.Append('>');
		}

		/// @return Returns the xmlns.
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001E637 File Offset: 0x0001D637
		public string Xmlns
		{
			get
			{
				return this.xmlns;
			}
		}

		/// @param key
		/// @param value
		/// @return the previous property (null if there wasn't one)
		// Token: 0x060005E4 RID: 1508 RVA: 0x0001E63F File Offset: 0x0001D63F
		public void AddProperty(string key, string value)
		{
			this[key] = value;
		}

		// Token: 0x17000110 RID: 272
		public override string this[string key]
		{
			set
			{
				base[key] = XmpSchema.Escape(value);
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001E658 File Offset: 0x0001D658
		public void SetProperty(string key, XmpArray value)
		{
			base[key] = value.ToString();
		}

		/// @see java.util.Properties#setProperty(java.lang.String, java.lang.String)
		///
		/// @param key
		/// @param value
		/// @return the previous property (null if there wasn't one)
		// Token: 0x060005E7 RID: 1511 RVA: 0x0001E667 File Offset: 0x0001D667
		public void SetProperty(string key, LangAlt value)
		{
			base[key] = value.ToString();
		}

		/// @param content
		/// @return
		// Token: 0x060005E8 RID: 1512 RVA: 0x0001E678 File Offset: 0x0001D678
		public static string Escape(string content)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < content.Length; i++)
			{
				char c = content[i];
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
							goto IL_0096;
						case '>':
							stringBuilder.Append("&gt;");
							goto IL_0096;
						}
						stringBuilder.Append(content[i]);
						break;
					}
				}
				else
				{
					stringBuilder.Append("&quot;");
				}
				IL_0096:;
			}
			return stringBuilder.ToString();
		}

		/// the namesspace 
		// Token: 0x040002D1 RID: 721
		protected string xmlns;
	}
}
