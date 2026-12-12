using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.XmlSerialization
{
	// Token: 0x020005ED RID: 1517
	public class RelationsCollection : IEnumerable, ICloneable
	{
		// Token: 0x17000DF8 RID: 3576
		internal sprᦨ this[string A_0]
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				sprᦨ sprᦨ;
				this.ᜂ.TryGetValue(A_0, out sprᦨ);
				return sprᦨ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ[A_0] = value;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060059DD RID: 23005 RVA: 0x00385B28 File Offset: 0x00384B28
		public int Count
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜂ.Count;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060059DE RID: 23006 RVA: 0x00385B70 File Offset: 0x00384B70
		// (set) Token: 0x060059DF RID: 23007 RVA: 0x00385BB4 File Offset: 0x00384BB4
		public string ItemPath
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜃ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		// Token: 0x060059E0 RID: 23008 RVA: 0x00385BF8 File Offset: 0x00384BF8
		public void Remove(string id)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.Remove(id);
		}

		// Token: 0x060059E1 RID: 23009 RVA: 0x00385C40 File Offset: 0x00384C40
		public void RemoveByContentType(string contentType)
		{
			int num = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					Dictionary<string, sprᦨ>.Enumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_0119;
					case 1:
						try
						{
							num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00FE;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									KeyValuePair<string, sprᦨ> keyValuePair = enumerator.Current;
									sprᦨ value = keyValuePair.Value;
									num = 3;
									continue;
								}
								case 2:
									goto IL_00FE;
								case 3:
								{
									sprᦨ value;
									if (value.ᜃ() == contentType)
									{
										num = 4;
										continue;
									}
									break;
								}
								case 4:
								{
									KeyValuePair<string, sprᦨ> keyValuePair;
									this.ᜂ.Remove(keyValuePair.Key);
									num = 2;
									continue;
								}
								case 5:
									goto IL_0109;
								}
								IL_00C3:
								num = 1;
								continue;
								goto IL_00C3;
								IL_00FE:
								num = 5;
							}
							IL_0109:
							return;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0119;
					case 2:
						num = 4;
						continue;
					case 4:
						if (contentType.Length > 0)
						{
							goto IL_0149;
						}
						return;
					}
					if (contentType != null)
					{
						num = 2;
						continue;
					}
					return;
					IL_0119:
					enumerator = this.ᜂ.GetEnumerator();
					num = 1;
					continue;
				}
				}
				IL_0149:
				num = 0;
			}
		}

		// Token: 0x060059E2 RID: 23010 RVA: 0x00385DB4 File Offset: 0x00384DB4
		internal sprᦨ ᜀ(string A_0, out string A_1)
		{
			switch (0)
			{
			default:
			{
				sprᦨ sprᦨ;
				for (;;)
				{
					sprᦨ = null;
					A_1 = null;
					int num = 0;
					for (;;)
					{
						Dictionary<string, sprᦨ>.Enumerator enumerator;
						switch (num)
						{
						case 0:
							if (A_0 != null)
							{
								num = 3;
								continue;
							}
							return sprᦨ;
						case 1:
							goto IL_016D;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016D;
							default:
								if (false)
								{
								}
								if (A_0.Length > 0)
								{
									num = 1;
									continue;
								}
								return sprᦨ;
							}
							break;
						case 3:
							num = 2;
							continue;
						case 4:
							if (true)
							{
							}
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										sprᦨ value;
										if (value.ᜃ() == A_0)
										{
											num = 6;
											continue;
										}
										break;
									}
									case 2:
									{
										if (!enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										KeyValuePair<string, sprᦨ> keyValuePair = enumerator.Current;
										sprᦨ value = keyValuePair.Value;
										num = 0;
										continue;
									}
									case 3:
										goto IL_00F1;
									case 4:
										goto IL_00E5;
									case 5:
										goto IL_00E5;
									case 6:
									{
										sprᦨ value;
										sprᦨ = value;
										KeyValuePair<string, sprᦨ> keyValuePair;
										A_1 = keyValuePair.Key;
										num = 4;
										continue;
									}
									}
									IL_00AF:
									num = 2;
									continue;
									goto IL_00AF;
									IL_00E5:
									num = 3;
								}
								IL_00F1:
								return sprᦨ;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0101;
						}
						break;
						IL_0101:
						enumerator = this.ᜂ.GetEnumerator();
						num = 4;
						continue;
						IL_016D:
						goto IL_0101;
					}
				}
				return sprᦨ;
			}
			}
		}

		// Token: 0x060059E3 RID: 23011 RVA: 0x00385F44 File Offset: 0x00384F44
		public string FindRelationByTarget(string itemName)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						Dictionary<string, sprᦨ>.Enumerator enumerator;
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							goto IL_0167;
						case 2:
							if (itemName != null)
							{
								num = 0;
								continue;
							}
							return text;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0167;
							default:
								if (false)
								{
								}
								if (itemName.Length > 0)
								{
									num = 1;
									continue;
								}
								return text;
							}
							break;
						case 4:
							try
							{
								num = 5;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_00E7;
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										KeyValuePair<string, sprᦨ> keyValuePair = enumerator.Current;
										sprᦨ value = keyValuePair.Value;
										num = 2;
										continue;
									}
									case 2:
									{
										sprᦨ value;
										if (value.ᜂ() == itemName)
										{
											num = 6;
											continue;
										}
										break;
									}
									case 3:
										goto IL_00F3;
									case 4:
										goto IL_00E7;
									case 6:
									{
										KeyValuePair<string, sprᦨ> keyValuePair;
										text = keyValuePair.Key;
										num = 4;
										continue;
									}
									}
									IL_00B4:
									num = 1;
									continue;
									goto IL_00B4;
									IL_00E7:
									num = 3;
								}
								IL_00F3:
								return text;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0103;
						}
						break;
						IL_0103:
						enumerator = this.ᜂ.GetEnumerator();
						num = 4;
						continue;
						IL_0167:
						goto IL_0103;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060059E4 RID: 23012 RVA: 0x003860CC File Offset: 0x003850CC
		public string GenerateRelationId()
		{
			int num = 8;
			string text;
			for (;;)
			{
				text = null;
				int num2 = 1;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= 2147483647)
						{
							num3 = 1;
							continue;
						}
						text = RecordTableEnumerator.b("䰽\u093f♁", num) + num2;
						if (true)
						{
						}
						num3 = 5;
						continue;
					case 1:
						return text;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0035;
						default:
							if (false)
							{
							}
							num2++;
							num3 = 4;
							continue;
						}
						break;
					case 3:
						goto IL_0035;
					case 4:
						goto IL_0037;
					case 5:
						if (this.ᜂ.ContainsKey(text))
						{
							num3 = 2;
							continue;
						}
						return text;
					}
					break;
					IL_0037:
					num3 = 0;
					continue;
					IL_0035:
					goto IL_0037;
				}
			}
			return text;
		}

		// Token: 0x060059E5 RID: 23013 RVA: 0x003861A8 File Offset: 0x003851A8
		internal string ᜀ(sprᦨ A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			string text = this.GenerateRelationId();
			this[text] = A_0;
			return text;
		}

		// Token: 0x060059E6 RID: 23014 RVA: 0x003861F4 File Offset: 0x003851F4
		public void Clear()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ.Clear();
		}

		// Token: 0x060059E7 RID: 23015 RVA: 0x0038623C File Offset: 0x0038523C
		internal RelationsCollection ᜀ()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			RelationsCollection relationsCollection = (RelationsCollection)base.MemberwiseClone();
			relationsCollection.ᜂ = spr\u1CD3.ᜀ<string, sprᦨ>(this.ᜂ);
			return relationsCollection;
		}

		// Token: 0x060059E8 RID: 23016 RVA: 0x00386298 File Offset: 0x00385298
		object ICloneable.Clone()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ();
		}

		// Token: 0x060059E9 RID: 23017 RVA: 0x003862DC File Offset: 0x003852DC
		public IEnumerator GetEnumerator()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜂ.GetEnumerator();
		}

		// Token: 0x060059EA RID: 23018 RVA: 0x00386328 File Offset: 0x00385328
		// Note: this type is marked as 'beforefieldinit'.
		static RelationsCollection()
		{
			int num = 6;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			RelationsCollection.ᜁ = RecordTableEnumerator.b("主眽\u243f", num).Length;
		}

		// Token: 0x04002C0A RID: 11274
		private const string ᜀ = "rId";

		// Token: 0x04002C0B RID: 11275
		private byte[] \u25D8\u00A2\u0087\u008F;

		// Token: 0x04002C0C RID: 11276
		private static readonly int ᜁ;

		// Token: 0x04002C0D RID: 11277
		private Dictionary<string, sprᦨ> ᜂ = new Dictionary<string, sprᦨ>();

		// Token: 0x04002C0E RID: 11278
		private string[] \u2593\u0088\u00A4\u00A1;

		// Token: 0x04002C0F RID: 11279
		private float[] \u25D8\u0089\u0082\u0095;

		// Token: 0x04002C10 RID: 11280
		private string ᜃ;
	}
}
