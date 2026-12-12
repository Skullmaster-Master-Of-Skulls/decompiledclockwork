using System;

namespace System.Web.UI
{
	// Token: 0x02000243 RID: 579
	internal class UserControlRegisterEntry : RegisterDirectiveEntry
	{
		// Token: 0x06001AE4 RID: 6884 RVA: 0x0005453F File Offset: 0x0005273F
		internal UserControlRegisterEntry(string tagPrefix, string tagName)
			: base(tagPrefix)
		{
			this._tagName = tagName;
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0005454F File Offset: 0x0005274F
		internal string TagName
		{
			get
			{
				return this._tagName;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x00054557 File Offset: 0x00052757
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x0005455F File Offset: 0x0005275F
		internal VirtualPath UserControlSource
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x00054568 File Offset: 0x00052768
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x00054570 File Offset: 0x00052770
		internal bool ComesFromConfig
		{
			get
			{
				return this._comesFromConfig;
			}
			set
			{
				this._comesFromConfig = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x00054579 File Offset: 0x00052779
		internal string Key
		{
			get
			{
				return base.TagPrefix + ":" + this._tagName;
			}
		}

		// Token: 0x04001874 RID: 6260
		private string _tagName;

		// Token: 0x04001875 RID: 6261
		private VirtualPath _source;

		// Token: 0x04001876 RID: 6262
		private bool _comesFromConfig;
	}
}
