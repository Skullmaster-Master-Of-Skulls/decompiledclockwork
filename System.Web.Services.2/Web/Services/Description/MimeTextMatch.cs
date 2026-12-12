using System;
using System.ComponentModel;
using System.Globalization;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents a text pattern for which the HTTP transmission is searched. This class cannot be inherited.</summary>
	// Token: 0x0200003E RID: 62
	public sealed class MimeTextMatch
	{
		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Services.Description.MimeTextMatch" />.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Services.Description.MimeTextMatch" />.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00006FBE File Offset: 0x000051BE
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00006FD4 File Offset: 0x000051D4
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets a value indicating the MIME format of the text to be searched.</summary>
		/// <returns>A string indicating the MIME format of the text to be searched.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00006FDD File Offset: 0x000051DD
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00006FF3 File Offset: 0x000051F3
		[XmlAttribute("type")]
		public string Type
		{
			get
			{
				if (this.type != null)
				{
					return this.type;
				}
				return string.Empty;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of groups in which to place the results of the text search.</summary>
		/// <returns>A 32-bit signed integer. The default value is 1.</returns>
		/// <exception cref="T:System.ArgumentException">The property value is negative. </exception>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00006FFC File Offset: 0x000051FC
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007004 File Offset: 0x00005204
		[XmlAttribute("group")]
		[DefaultValue(1)]
		public int Group
		{
			get
			{
				return this.group;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("WebNegativeValue", new object[] { "group" }));
				}
				this.group = value;
			}
		}

		/// <summary>Gets or sets a value indicating the zero-based index of a <see cref="T:System.Web.Services.Description.MimeTextMatch" /> within a group.</summary>
		/// <returns>A 32-bit signed integer. The default value is 0, indicating that the <see cref="T:System.Web.Services.Description.MimeTextMatch" /> is the first instance within a group.</returns>
		/// <exception cref="T:System.ArgumentException">The property value is negative. </exception>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000702F File Offset: 0x0000522F
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007037 File Offset: 0x00005237
		[XmlAttribute("capture")]
		[DefaultValue(0)]
		public int Capture
		{
			get
			{
				return this.capture;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("WebNegativeValue", new object[] { "capture" }));
				}
				this.capture = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of times the search is to be performed.</summary>
		/// <returns>A 32-bit signed integer. The default value is 1.</returns>
		/// <exception cref="T:System.ArgumentException">The property value is negative. </exception>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007062 File Offset: 0x00005262
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000706A File Offset: 0x0000526A
		[XmlIgnore]
		public int Repeats
		{
			get
			{
				return this.repeats;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("WebNegativeValue", new object[] { "repeats" }));
				}
				this.repeats = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of times the search is to be performed.</summary>
		/// <returns>A string indicating the number of times the search is to be performed. The default value is "1".</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00007095 File Offset: 0x00005295
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000070BA File Offset: 0x000052BA
		[XmlAttribute("repeats")]
		[DefaultValue("1")]
		public string RepeatsString
		{
			get
			{
				if (this.repeats != 2147483647)
				{
					return this.repeats.ToString(CultureInfo.InvariantCulture);
				}
				return "*";
			}
			set
			{
				if (value == "*")
				{
					this.repeats = int.MaxValue;
					return;
				}
				this.Repeats = int.Parse(value, CultureInfo.InvariantCulture);
			}
		}

		/// <summary>Gets or sets the text pattern for the search.</summary>
		/// <returns>A string representing the text for which to search the HTTP transmission. The default value is an empty string ("").</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600019B RID: 411 RVA: 0x000070E6 File Offset: 0x000052E6
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000070FC File Offset: 0x000052FC
		[XmlAttribute("pattern")]
		public string Pattern
		{
			get
			{
				if (this.pattern != null)
				{
					return this.pattern;
				}
				return string.Empty;
			}
			set
			{
				this.pattern = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the search should disregard the case of the text to be searched.</summary>
		/// <returns>
		///     <see langword="true" /> if the search should disregard case; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00007105 File Offset: 0x00005305
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000710D File Offset: 0x0000530D
		[XmlAttribute("ignoreCase")]
		public bool IgnoreCase
		{
			get
			{
				return this.ignoreCase;
			}
			set
			{
				this.ignoreCase = value;
			}
		}

		/// <summary>Gets the collection of text pattern matches that have been found by the search.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.MimeTextMatchCollection" /> representing the members of the <see cref="P:System.Web.Services.Description.MimeTextMatch.Group" /> property.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00007116 File Offset: 0x00005316
		[XmlElement("match")]
		public MimeTextMatchCollection Matches
		{
			get
			{
				return this.matches;
			}
		}

		// Token: 0x04000261 RID: 609
		private string name;

		// Token: 0x04000262 RID: 610
		private string type;

		// Token: 0x04000263 RID: 611
		private int repeats = 1;

		// Token: 0x04000264 RID: 612
		private string pattern;

		// Token: 0x04000265 RID: 613
		private int group = 1;

		// Token: 0x04000266 RID: 614
		private int capture;

		// Token: 0x04000267 RID: 615
		private bool ignoreCase;

		// Token: 0x04000268 RID: 616
		private MimeTextMatchCollection matches = new MimeTextMatchCollection();
	}
}
