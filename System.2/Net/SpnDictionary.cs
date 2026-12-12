using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200020C RID: 524
	internal class SpnDictionary : StringDictionary
	{
		// Token: 0x06001378 RID: 4984 RVA: 0x000669DF File Offset: 0x00064BDF
		internal SpnDictionary()
		{
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x000669F7 File Offset: 0x00064BF7
		public override int Count
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable.Count;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00066A0E File Offset: 0x00064C0E
		public override bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x00066A14 File Offset: 0x00064C14
		internal SpnToken InternalGet(string canonicalKey)
		{
			int num = 0;
			string text = null;
			object syncRoot = this.m_SyncTable.SyncRoot;
			lock (syncRoot)
			{
				foreach (object obj in this.m_SyncTable.Keys)
				{
					string text2 = (string)obj;
					if (text2 != null && text2.Length > num && string.Compare(text2, 0, canonicalKey, 0, text2.Length, StringComparison.OrdinalIgnoreCase) == 0)
					{
						num = text2.Length;
						text = text2;
					}
				}
			}
			if (text == null)
			{
				return null;
			}
			return (SpnToken)this.m_SyncTable[text];
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00066AEC File Offset: 0x00064CEC
		internal void InternalSet(string canonicalKey, SpnToken spnToken)
		{
			this.m_SyncTable[canonicalKey] = spnToken;
		}

		// Token: 0x1700041B RID: 1051
		public override string this[string key]
		{
			get
			{
				key = SpnDictionary.GetCanonicalKey(key);
				SpnToken spnToken = this.InternalGet(key);
				if (spnToken != null)
				{
					return spnToken.Spn;
				}
				return null;
			}
			set
			{
				key = SpnDictionary.GetCanonicalKey(key);
				this.InternalSet(key, new SpnToken(value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x00066B3B File Offset: 0x00064D3B
		public override ICollection Keys
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable.Keys;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x00066B52 File Offset: 0x00064D52
		public override object SyncRoot
		{
			[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00066B64 File Offset: 0x00064D64
		public override ICollection Values
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				if (this.m_ValuesWrapper == null)
				{
					this.m_ValuesWrapper = new SpnDictionary.ValueCollection(this);
				}
				return this.m_ValuesWrapper;
			}
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00066B8A File Offset: 0x00064D8A
		public override void Add(string key, string value)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			this.m_SyncTable.Add(key, new SpnToken(value));
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00066BA6 File Offset: 0x00064DA6
		public override void Clear()
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			this.m_SyncTable.Clear();
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00066BBD File Offset: 0x00064DBD
		public override bool ContainsKey(string key)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			return this.m_SyncTable.ContainsKey(key);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00066BD4 File Offset: 0x00064DD4
		public override bool ContainsValue(string value)
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			foreach (object obj in this.m_SyncTable.Values)
			{
				SpnToken spnToken = (SpnToken)obj;
				if (spnToken.Spn == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00066C4C File Offset: 0x00064E4C
		public override void CopyTo(Array array, int index)
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			SpnDictionary.CheckCopyToArguments(array, index, this.Count);
			int num = 0;
			foreach (object obj in this)
			{
				array.SetValue(obj, num + index);
				num++;
			}
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00066CBC File Offset: 0x00064EBC
		public override IEnumerator GetEnumerator()
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			foreach (object obj in this.m_SyncTable.Keys)
			{
				string text = (string)obj;
				SpnToken spnToken = (SpnToken)this.m_SyncTable[text];
				yield return new DictionaryEntry(text, spnToken.Spn);
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00066CCB File Offset: 0x00064ECB
		public override void Remove(string key)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			this.m_SyncTable.Remove(key);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00066CE4 File Offset: 0x00064EE4
		private static string GetCanonicalKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			try
			{
				Uri uri = new Uri(key);
				key = uri.GetParts(UriComponents.Scheme | UriComponents.Host | UriComponents.Port | UriComponents.Path, UriFormat.SafeUnescaped);
				new WebPermission(NetworkAccess.Connect, new Uri(key)).Demand();
			}
			catch (UriFormatException ex)
			{
				throw new ArgumentException(SR.GetString("net_mustbeuri", new object[] { "key" }), "key", ex);
			}
			return key;
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00066D5C File Offset: 0x00064F5C
		private static void CheckCopyToArguments(Array array, int index, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < count)
			{
				throw new ArgumentException(SR.GetString("Arg_ArrayPlusOffTooSmall"));
			}
		}

		// Token: 0x04001551 RID: 5457
		private Hashtable m_SyncTable = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04001552 RID: 5458
		private SpnDictionary.ValueCollection m_ValuesWrapper;

		// Token: 0x02000758 RID: 1880
		private class ValueCollection : ICollection, IEnumerable
		{
			// Token: 0x060041E4 RID: 16868 RVA: 0x001118E7 File Offset: 0x0010FAE7
			internal ValueCollection(SpnDictionary spnDictionary)
			{
				this.spnDictionary = spnDictionary;
			}

			// Token: 0x060041E5 RID: 16869 RVA: 0x001118F8 File Offset: 0x0010FAF8
			public void CopyTo(Array array, int index)
			{
				SpnDictionary.CheckCopyToArguments(array, index, this.Count);
				int num = 0;
				foreach (object obj in this)
				{
					array.SetValue(obj, num + index);
					num++;
				}
			}

			// Token: 0x17000F10 RID: 3856
			// (get) Token: 0x060041E6 RID: 16870 RVA: 0x00111960 File Offset: 0x0010FB60
			public int Count
			{
				get
				{
					return this.spnDictionary.m_SyncTable.Values.Count;
				}
			}

			// Token: 0x17000F11 RID: 3857
			// (get) Token: 0x060041E7 RID: 16871 RVA: 0x00111977 File Offset: 0x0010FB77
			public bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F12 RID: 3858
			// (get) Token: 0x060041E8 RID: 16872 RVA: 0x0011197A File Offset: 0x0010FB7A
			public object SyncRoot
			{
				get
				{
					return this.spnDictionary.m_SyncTable.SyncRoot;
				}
			}

			// Token: 0x060041E9 RID: 16873 RVA: 0x0011198C File Offset: 0x0010FB8C
			public IEnumerator GetEnumerator()
			{
				foreach (object obj in this.spnDictionary.m_SyncTable.Values)
				{
					SpnToken spnToken = (SpnToken)obj;
					yield return (spnToken != null) ? spnToken.Spn : null;
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x04003206 RID: 12806
			private SpnDictionary spnDictionary;
		}
	}
}
