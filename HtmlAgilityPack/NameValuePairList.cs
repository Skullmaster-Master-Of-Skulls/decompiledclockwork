using System;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	// Token: 0x02000020 RID: 32
	internal class NameValuePairList
	{
		// Token: 0x0600020D RID: 525 RVA: 0x00010152 File Offset: 0x0000E352
		internal NameValuePairList()
			: this(null)
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001015B File Offset: 0x0000E35B
		internal NameValuePairList(string text)
		{
			this.Text = text;
			this._allPairs = new List<KeyValuePair<string, string>>();
			this._pairsWithName = new Dictionary<string, List<KeyValuePair<string, string>>>();
			this.Parse(text);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00010187 File Offset: 0x0000E387
		internal static string GetNameValuePairsValue(string text, string name)
		{
			return new NameValuePairList(text).GetNameValuePairValue(name);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00010195 File Offset: 0x0000E395
		internal List<KeyValuePair<string, string>> GetNameValuePairs(string name)
		{
			if (name == null)
			{
				return this._allPairs;
			}
			if (!this._pairsWithName.ContainsKey(name))
			{
				return new List<KeyValuePair<string, string>>();
			}
			return this._pairsWithName[name];
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000101C4 File Offset: 0x0000E3C4
		internal string GetNameValuePairValue(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException();
			}
			List<KeyValuePair<string, string>> nameValuePairs = this.GetNameValuePairs(name);
			if (nameValuePairs.Count == 0)
			{
				return string.Empty;
			}
			return nameValuePairs[0].Value.Trim();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00010204 File Offset: 0x0000E404
		private void Parse(string text)
		{
			this._allPairs.Clear();
			this._pairsWithName.Clear();
			if (text == null)
			{
				return;
			}
			foreach (string text2 in text.Split(new char[] { ';' }))
			{
				if (text2.Length != 0)
				{
					string[] array2 = text2.Split(new char[] { '=' }, 2);
					if (array2.Length != 0)
					{
						KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(array2[0].Trim().ToLower(), (array2.Length < 2) ? "" : array2[1]);
						this._allPairs.Add(keyValuePair);
						List<KeyValuePair<string, string>> list;
						if (!this._pairsWithName.ContainsKey(keyValuePair.Key))
						{
							list = new List<KeyValuePair<string, string>>();
							this._pairsWithName[keyValuePair.Key] = list;
						}
						else
						{
							list = this._pairsWithName[keyValuePair.Key];
						}
						list.Add(keyValuePair);
					}
				}
			}
		}

		// Token: 0x040000B9 RID: 185
		internal readonly string Text;

		// Token: 0x040000BA RID: 186
		private List<KeyValuePair<string, string>> _allPairs;

		// Token: 0x040000BB RID: 187
		private Dictionary<string, List<KeyValuePair<string, string>>> _pairsWithName;
	}
}
