using System;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions
{
	/// <summary>Provides information about a regular expression that is used to compile a regular expression to a stand-alone assembly.</summary>
	// Token: 0x0200068F RID: 1679
	[Serializable]
	public class RegexCompilationInfo
	{
		// Token: 0x06003E13 RID: 15891 RVA: 0x000FFF01 File Offset: 0x000FE101
		[OnDeserializing]
		private void InitMatchTimeoutDefaultForOldVersionDeserialization(StreamingContext unusedContext)
		{
			this.matchTimeout = Regex.DefaultMatchTimeout;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexCompilationInfo" /> class that contains information about a regular expression to be included in an assembly.</summary>
		/// <param name="pattern">The regular expression to compile.</param>
		/// <param name="options">The regular expression options to use when compiling the regular expression.</param>
		/// <param name="name">The name of the type that represents the compiled regular expression.</param>
		/// <param name="fullnamespace">The namespace to which the new type belongs.</param>
		/// <param name="ispublic">
		///   <see langword="true" /> to make the compiled regular expression publicly visible; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="pattern" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="fullnamespace" /> is <see langword="null" />.</exception>
		// Token: 0x06003E14 RID: 15892 RVA: 0x000FFF0E File Offset: 0x000FE10E
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic)
			: this(pattern, options, name, fullnamespace, ispublic, Regex.DefaultMatchTimeout)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexCompilationInfo" /> class that contains information about a regular expression with a specified time-out value to be included in an assembly.</summary>
		/// <param name="pattern">The regular expression to compile.</param>
		/// <param name="options">The regular expression options to use when compiling the regular expression.</param>
		/// <param name="name">The name of the type that represents the compiled regular expression.</param>
		/// <param name="fullnamespace">The namespace to which the new type belongs.</param>
		/// <param name="ispublic">
		///   <see langword="true" /> to make the compiled regular expression publicly visible; otherwise, <see langword="false" />.</param>
		/// <param name="matchTimeout">The default time-out interval for the regular expression.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="pattern" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="fullnamespace" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="matchTimeout" /> is negative, zero, or greater than approximately 24 days.</exception>
		// Token: 0x06003E15 RID: 15893 RVA: 0x000FFF22 File Offset: 0x000FE122
		public RegexCompilationInfo(string pattern, RegexOptions options, string name, string fullnamespace, bool ispublic, TimeSpan matchTimeout)
		{
			this.Pattern = pattern;
			this.Name = name;
			this.Namespace = fullnamespace;
			this.options = options;
			this.isPublic = ispublic;
			this.MatchTimeout = matchTimeout;
		}

		/// <summary>Gets or sets the regular expression to compile.</summary>
		/// <returns>The regular expression to compile.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value for this property is <see langword="null" />.</exception>
		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003E16 RID: 15894 RVA: 0x000FFF57 File Offset: 0x000FE157
		// (set) Token: 0x06003E17 RID: 15895 RVA: 0x000FFF5F File Offset: 0x000FE15F
		public string Pattern
		{
			get
			{
				return this.pattern;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.pattern = value;
			}
		}

		/// <summary>Gets or sets the options to use when compiling the regular expression.</summary>
		/// <returns>A bitwise combination of the enumeration values.</returns>
		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x000FFF76 File Offset: 0x000FE176
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x000FFF7E File Offset: 0x000FE17E
		public RegexOptions Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		/// <summary>Gets or sets the name of the type that represents the compiled regular expression.</summary>
		/// <returns>The name of the new type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value for this property is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The value for this property is an empty string.</exception>
		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x000FFF87 File Offset: 0x000FE187
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x000FFF90 File Offset: 0x000FE190
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[] { "value" }), "value");
				}
				this.name = value;
			}
		}

		/// <summary>Gets or sets the namespace to which the new type belongs.</summary>
		/// <returns>The namespace of the new type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value for this property is <see langword="null" />.</exception>
		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x000FFFDD File Offset: 0x000FE1DD
		// (set) Token: 0x06003E1D RID: 15901 RVA: 0x000FFFE5 File Offset: 0x000FE1E5
		public string Namespace
		{
			get
			{
				return this.nspace;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.nspace = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the compiled regular expression has public visibility.</summary>
		/// <returns>
		///   <see langword="true" /> if the regular expression has public visibility; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x000FFFFC File Offset: 0x000FE1FC
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x00100004 File Offset: 0x000FE204
		public bool IsPublic
		{
			get
			{
				return this.isPublic;
			}
			set
			{
				this.isPublic = value;
			}
		}

		/// <summary>Gets or sets the regular expression's default time-out interval.</summary>
		/// <returns>The default maximum time interval that can elapse in a pattern-matching operation before a <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> is thrown, or <see cref="F:System.Text.RegularExpressions.Regex.InfiniteMatchTimeout" /> if time-outs are disabled.</returns>
		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x0010000D File Offset: 0x000FE20D
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x00100015 File Offset: 0x000FE215
		public TimeSpan MatchTimeout
		{
			get
			{
				return this.matchTimeout;
			}
			set
			{
				Regex.ValidateMatchTimeout(value);
				this.matchTimeout = value;
			}
		}

		// Token: 0x04002D50 RID: 11600
		private string pattern;

		// Token: 0x04002D51 RID: 11601
		private RegexOptions options;

		// Token: 0x04002D52 RID: 11602
		private string name;

		// Token: 0x04002D53 RID: 11603
		private string nspace;

		// Token: 0x04002D54 RID: 11604
		private bool isPublic;

		// Token: 0x04002D55 RID: 11605
		[OptionalField(VersionAdded = 2)]
		private TimeSpan matchTimeout;
	}
}
