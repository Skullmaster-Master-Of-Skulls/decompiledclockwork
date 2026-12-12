using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the attributes of a match made using text pattern matching. This class cannot be inherited.</summary>
	// Token: 0x020000E4 RID: 228
	[AttributeUsage(AttributeTargets.All)]
	public sealed class MatchAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.MatchAttribute" /> class with the specified pattern.</summary>
		/// <param name="pattern">A string that represents the pattern to match. </param>
		// Token: 0x060007BC RID: 1980 RVA: 0x0003A575 File Offset: 0x00038775
		public MatchAttribute(string pattern)
		{
			this.pattern = pattern;
		}

		/// <summary>Gets or sets a regular expression that represents the pattern to match.</summary>
		/// <returns>A regular expression that represents the pattern to match.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0003A592 File Offset: 0x00038792
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x0003A5A8 File Offset: 0x000387A8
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

		/// <summary>Gets or sets a value that represents a grouping of related matches.</summary>
		/// <returns>A value that represents a grouping of related matches </returns>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0003A5B1 File Offset: 0x000387B1
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x0003A5B9 File Offset: 0x000387B9
		public int Group
		{
			get
			{
				return this.group;
			}
			set
			{
				this.group = value;
			}
		}

		/// <summary>Gets or sets a value that represents the index of a match within a grouping.</summary>
		/// <returns>A value that represents the index of a match within a grouping.</returns>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0003A5C2 File Offset: 0x000387C2
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x0003A5CA File Offset: 0x000387CA
		public int Capture
		{
			get
			{
				return this.capture;
			}
			set
			{
				this.capture = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the pattern to match is case insensitive.</summary>
		/// <returns>
		///     <see langword="true" /> if matching is case insensitive; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0003A5D3 File Offset: 0x000387D3
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0003A5DB File Offset: 0x000387DB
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

		/// <summary>Gets or sets the maximum number of values to return from the match.</summary>
		/// <returns>The maximum number of values to return from the match. The default value is -1, which refers to returning all values.</returns>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0003A5E4 File Offset: 0x000387E4
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0003A5EC File Offset: 0x000387EC
		public int MaxRepeats
		{
			get
			{
				return this.repeats;
			}
			set
			{
				this.repeats = value;
			}
		}

		// Token: 0x04000513 RID: 1299
		private string pattern;

		// Token: 0x04000514 RID: 1300
		private int group = 1;

		// Token: 0x04000515 RID: 1301
		private int capture;

		// Token: 0x04000516 RID: 1302
		private bool ignoreCase;

		// Token: 0x04000517 RID: 1303
		private int repeats = -1;
	}
}
