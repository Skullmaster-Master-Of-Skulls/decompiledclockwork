using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000244 RID: 580
	internal class TagNamespaceRegisterEntryTable : Hashtable
	{
		// Token: 0x06001AEB RID: 6891 RVA: 0x00054591 File Offset: 0x00052791
		public TagNamespaceRegisterEntryTable()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000545A0 File Offset: 0x000527A0
		public override object Clone()
		{
			TagNamespaceRegisterEntryTable tagNamespaceRegisterEntryTable = new TagNamespaceRegisterEntryTable();
			foreach (object obj in this)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				tagNamespaceRegisterEntryTable[dictionaryEntry.Key] = ((ArrayList)dictionaryEntry.Value).Clone();
			}
			return tagNamespaceRegisterEntryTable;
		}
	}
}
