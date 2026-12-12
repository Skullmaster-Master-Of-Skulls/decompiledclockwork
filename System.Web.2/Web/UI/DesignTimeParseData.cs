using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x020003E5 RID: 997
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DesignTimeParseData
	{
		// Token: 0x06003058 RID: 12376 RVA: 0x000D539C File Offset: 0x000D439C
		public DesignTimeParseData(IDesignerHost designerHost, string parseText)
			: this(designerHost, parseText, string.Empty)
		{
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000D53AB File Offset: 0x000D43AB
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

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x000D53DB File Offset: 0x000D43DB
		// (set) Token: 0x0600305B RID: 12379 RVA: 0x000D53E3 File Offset: 0x000D43E3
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

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x000D53EC File Offset: 0x000D43EC
		// (set) Token: 0x0600305D RID: 12381 RVA: 0x000D53F4 File Offset: 0x000D43F4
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

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x0600305E RID: 12382 RVA: 0x000D53FD File Offset: 0x000D43FD
		public IDesignerHost DesignerHost
		{
			get
			{
				return this._designerHost;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x000D5405 File Offset: 0x000D4405
		// (set) Token: 0x06003060 RID: 12384 RVA: 0x000D541B File Offset: 0x000D441B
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

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x000D5424 File Offset: 0x000D4424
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

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x000D543A File Offset: 0x000D443A
		public string ParseText
		{
			get
			{
				return this._parseText;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x000D5442 File Offset: 0x000D4442
		public ICollection UserControlRegisterEntries
		{
			get
			{
				return this._userControlRegisterEntries;
			}
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x000D544C File Offset: 0x000D444C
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

		// Token: 0x04002216 RID: 8726
		private IDesignerHost _designerHost;

		// Token: 0x04002217 RID: 8727
		private string _documentUrl;

		// Token: 0x04002218 RID: 8728
		private EventHandler _dataBindingHandler;

		// Token: 0x04002219 RID: 8729
		private string _parseText;

		// Token: 0x0400221A RID: 8730
		private string _filter;

		// Token: 0x0400221B RID: 8731
		private bool _shouldApplyTheme;

		// Token: 0x0400221C RID: 8732
		private ICollection _userControlRegisterEntries;
	}
}
