using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	/// <summary>Provides information to the parser during design time.</summary>
	// Token: 0x02000281 RID: 641
	public sealed class DesignTimeParseData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DesignTimeParseData" /> class without a specified filter. </summary>
		/// <param name="designerHost">The object for managing designer transactions and components.</param>
		/// <param name="parseText">The text to parse during design time.</param>
		// Token: 0x06001E4F RID: 7759 RVA: 0x000615B4 File Offset: 0x0005F7B4
		public DesignTimeParseData(IDesignerHost designerHost, string parseText)
			: this(designerHost, parseText, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DesignTimeParseData" /> class with the specified filter. </summary>
		/// <param name="designerHost">The object for managing designer transactions and components.</param>
		/// <param name="parseText">The text to parse during design time.</param>
		/// <param name="filter">The filter to apply during design time.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="parseText" /> is <see langword="null" />.</exception>
		// Token: 0x06001E50 RID: 7760 RVA: 0x000615C3 File Offset: 0x0005F7C3
		public DesignTimeParseData(IDesignerHost designerHost, string parseText, string filter)
		{
			if (string.IsNullOrEmpty(parseText))
			{
				throw new ArgumentNullException("parseText");
			}
			this._designerHost = designerHost;
			this._parseText = parseText;
			this._filter = filter;
		}

		/// <summary>Gets or sets a value that indicates whether a theme should be applied.</summary>
		/// <returns>
		///     <see langword="true" /> if a theme should be applied; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001E51 RID: 7761 RVA: 0x000615F3 File Offset: 0x0005F7F3
		// (set) Token: 0x06001E52 RID: 7762 RVA: 0x000615FB File Offset: 0x0005F7FB
		public bool ShouldApplyTheme
		{
			get
			{
				return this._shouldApplyTheme;
			}
			set
			{
				this._shouldApplyTheme = value;
			}
		}

		/// <summary>Gets or sets the delegate for data binding at design time.</summary>
		/// <returns>An <see cref="T:System.EventHandler" /> for data binding at design time.</returns>
		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x00061604 File Offset: 0x0005F804
		// (set) Token: 0x06001E54 RID: 7764 RVA: 0x0006160C File Offset: 0x0005F80C
		public EventHandler DataBindingHandler
		{
			get
			{
				return this._dataBindingHandler;
			}
			set
			{
				this._dataBindingHandler = value;
			}
		}

		/// <summary>Gets the object for managing designer transactions and components.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.Design.IDesignerHost" /> object for managing designer transactions and components.</returns>
		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x00061615 File Offset: 0x0005F815
		public IDesignerHost DesignerHost
		{
			get
			{
				return this._designerHost;
			}
		}

		/// <summary>Gets or sets the URL at which the document is located.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the URL.</returns>
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x0006161D File Offset: 0x0005F81D
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x00061633 File Offset: 0x0005F833
		public string DocumentUrl
		{
			get
			{
				if (this._documentUrl == null)
				{
					return string.Empty;
				}
				return this._documentUrl;
			}
			set
			{
				this._documentUrl = value;
			}
		}

		/// <summary>Gets the filter used at design time.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the filter.</returns>
		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x0006163C File Offset: 0x0005F83C
		public string Filter
		{
			get
			{
				if (this._filter == null)
				{
					return string.Empty;
				}
				return this._filter;
			}
		}

		/// <summary>Gets the text to parse.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the text to parse.</returns>
		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x00061652 File Offset: 0x0005F852
		public string ParseText
		{
			get
			{
				return this._parseText;
			}
		}

		/// <summary>Gets a collection of information about user control registrations.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the tag prefix, tag name, and location of the user control. The collection is populated automatically by the .NET Framework at parse time.</returns>
		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x0006165A File Offset: 0x0005F85A
		public ICollection UserControlRegisterEntries
		{
			get
			{
				return this._userControlRegisterEntries;
			}
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00061664 File Offset: 0x0005F864
		internal void SetUserControlRegisterEntries(ICollection userControlRegisterEntries, List<TagNamespaceRegisterEntry> tagRegisterEntries)
		{
			if (userControlRegisterEntries == null && tagRegisterEntries == null)
			{
				return;
			}
			List<Triplet> list = new List<Triplet>();
			if (userControlRegisterEntries != null)
			{
				foreach (object obj in userControlRegisterEntries)
				{
					UserControlRegisterEntry userControlRegisterEntry = (UserControlRegisterEntry)obj;
					list.Add(new Triplet(userControlRegisterEntry.TagPrefix, new Pair(userControlRegisterEntry.TagName, userControlRegisterEntry.UserControlSource.ToString()), null));
				}
			}
			if (tagRegisterEntries != null)
			{
				foreach (TagNamespaceRegisterEntry tagNamespaceRegisterEntry in tagRegisterEntries)
				{
					list.Add(new Triplet(tagNamespaceRegisterEntry.TagPrefix, null, new Pair(tagNamespaceRegisterEntry.Namespace, tagNamespaceRegisterEntry.AssemblyName)));
				}
			}
			this._userControlRegisterEntries = list;
		}

		// Token: 0x04001989 RID: 6537
		private IDesignerHost _designerHost;

		// Token: 0x0400198A RID: 6538
		private string _documentUrl;

		// Token: 0x0400198B RID: 6539
		private EventHandler _dataBindingHandler;

		// Token: 0x0400198C RID: 6540
		private string _parseText;

		// Token: 0x0400198D RID: 6541
		private string _filter;

		// Token: 0x0400198E RID: 6542
		private bool _shouldApplyTheme;

		// Token: 0x0400198F RID: 6543
		private ICollection _userControlRegisterEntries;
	}
}
