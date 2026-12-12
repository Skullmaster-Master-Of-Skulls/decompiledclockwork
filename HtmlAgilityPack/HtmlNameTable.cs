using System;
using System.Xml;

namespace HtmlAgilityPack
{
	// Token: 0x0200000D RID: 13
	internal class HtmlNameTable : XmlNameTable
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00007CA4 File Offset: 0x00005EA4
		public override string Add(string array)
		{
			return this._nametable.Add(array);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007CB2 File Offset: 0x00005EB2
		public override string Add(char[] array, int offset, int length)
		{
			return this._nametable.Add(array, offset, length);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00007CC2 File Offset: 0x00005EC2
		public override string Get(string array)
		{
			return this._nametable.Get(array);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public override string Get(char[] array, int offset, int length)
		{
			return this._nametable.Get(array, offset, length);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00007CE0 File Offset: 0x00005EE0
		internal string GetOrAdd(string array)
		{
			string text = this.Get(array);
			if (text == null)
			{
				return this.Add(array);
			}
			return text;
		}

		// Token: 0x04000050 RID: 80
		private NameTable _nametable = new NameTable();
	}
}
