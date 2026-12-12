using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x0200027D RID: 637
	internal sealed class ExclusiveCanonicalNamespaceManager
	{
		// Token: 0x06001268 RID: 4712 RVA: 0x00050FB8 File Offset: 0x0004FFB8
		public ExclusiveCanonicalNamespaceManager()
		{
			this.Reset();
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00050FE9 File Offset: 0x0004FFE9
		public void AddLocalNamespaceIfNotRedundant(string prefix, string namespaceUri)
		{
			if (this.IsNonRedundantNamespaceDeclaration(prefix, namespaceUri))
			{
				this.namespaceContext.Add(this.CreateNamespaceEntry(prefix, namespaceUri));
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00051008 File Offset: 0x00050008
		private ExclusiveCanonicalNamespaceManager.NamespaceEntry CloneNamespaceEntryToRender(ExclusiveCanonicalNamespaceManager.NamespaceEntry ne)
		{
			ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.pool.Take();
			if (namespaceEntry == null)
			{
				namespaceEntry = new ExclusiveCanonicalNamespaceManager.NamespaceEntry();
			}
			namespaceEntry.CopyAndSetToRender(ne);
			return namespaceEntry;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00051032 File Offset: 0x00050032
		private ExclusiveCanonicalNamespaceManager.NamespaceEntry CreateNamespaceEntry(string prefix, string namespaceUri)
		{
			return this.CreateNamespaceEntry(prefix, namespaceUri, false);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00051040 File Offset: 0x00050040
		private ExclusiveCanonicalNamespaceManager.NamespaceEntry CreateNamespaceEntry(string prefix, string namespaceUri, bool render)
		{
			ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.pool.Take();
			if (namespaceEntry == null)
			{
				namespaceEntry = new ExclusiveCanonicalNamespaceManager.NamespaceEntry();
			}
			namespaceEntry.Init(prefix, namespaceUri, render);
			return namespaceEntry;
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0005106C File Offset: 0x0005006C
		public void EnterElementContext()
		{
			this.namespaceContext.Add(null);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0005107C File Offset: 0x0005007C
		public void ExitElementContext()
		{
			int count = this.namespaceContext.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				this.namespaceContext.RemoveAt(i);
				if (namespaceEntry == null)
				{
					break;
				}
				namespaceEntry.Clear();
				this.pool.Return(namespaceEntry);
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x000510D4 File Offset: 0x000500D4
		private bool IsNonRedundantNamespaceDeclaration(string prefix, string namespaceUri)
		{
			for (int i = this.namespaceContext.Count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				if (namespaceEntry != null && namespaceEntry.Prefix == prefix)
				{
					return namespaceEntry.NamespaceUri != namespaceUri;
				}
			}
			return !C14nUtil.IsEmptyDefaultNamespaceDeclaration(prefix, namespaceUri) && !C14nUtil.IsXmlPrefixDeclaration(prefix, namespaceUri);
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x0005113C File Offset: 0x0005013C
		public string LookupNamespace(string prefix)
		{
			for (int i = this.namespaceContext.Count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				if (namespaceEntry != null && namespaceEntry.Prefix == prefix)
				{
					return namespaceEntry.NamespaceUri;
				}
			}
			return null;
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00051188 File Offset: 0x00050188
		public string LookupPrefix(string ne, bool isForAttribute)
		{
			for (int i = this.namespaceContext.Count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				if (namespaceEntry != null && namespaceEntry.NamespaceUri == ne && (!isForAttribute || namespaceEntry.Prefix.Length > 0))
				{
					string prefix = namespaceEntry.Prefix;
					for (int j = i + 1; j < this.namespaceContext.Count; j++)
					{
						ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry2 = this.namespaceContext[j];
						if (namespaceEntry2 != null && namespaceEntry2.Prefix == prefix)
						{
							return null;
						}
					}
					return prefix;
				}
			}
			return null;
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00051221 File Offset: 0x00050221
		public void MarkToRenderForInclusivePrefix(string prefix, bool searchOuterContext, IAncestralNamespaceContextProvider context)
		{
			this.MarkToRender(prefix, searchOuterContext, context, true);
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00051230 File Offset: 0x00050230
		public void MarkToRenderForVisiblyUsedPrefix(string prefix, bool searchOuterContext, IAncestralNamespaceContextProvider context)
		{
			if (!this.MarkToRender(prefix, searchOuterContext, context, false))
			{
				string text = ((context != null) ? context.CurrentNodeName : null);
				throw new XmlException(SR.GetString("WSE2459", new object[] { prefix, text }));
			}
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00051278 File Offset: 0x00050278
		private bool MarkToRender(string prefix, bool searchOuterContext, IAncestralNamespaceContextProvider context, bool isInclusivePrefix)
		{
			if (prefix == "xml")
			{
				return true;
			}
			bool flag = true;
			for (int i = this.namespaceContext.Count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				if (namespaceEntry == null)
				{
					if (!isInclusivePrefix)
					{
						flag = false;
					}
				}
				else if (namespaceEntry.Prefix == prefix)
				{
					if (flag)
					{
						if (!isInclusivePrefix && namespaceEntry.Prefix.Length == 0 && !namespaceEntry.Rendered)
						{
							int j;
							for (j = i - 1; j >= 0; j--)
							{
								ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry2 = this.namespaceContext[j];
								if (namespaceEntry2 != null && namespaceEntry2.Prefix == prefix && namespaceEntry2.Rendered)
								{
									namespaceEntry.Rendered = namespaceEntry2.NamespaceUri != namespaceEntry.NamespaceUri;
									break;
								}
							}
							if (j < 0 && namespaceEntry.NamespaceUri.Length > 0)
							{
								namespaceEntry.Rendered = true;
							}
						}
						else
						{
							namespaceEntry.Rendered = true;
						}
					}
					else if (!namespaceEntry.Rendered)
					{
						this.namespaceContext.Add(this.CloneNamespaceEntryToRender(namespaceEntry));
					}
					return true;
				}
			}
			if (!searchOuterContext)
			{
				return true;
			}
			string text;
			if (context != null)
			{
				text = context.LookupNamespace(prefix);
			}
			else
			{
				text = null;
			}
			if (text != null && text.Length > 0)
			{
				this.namespaceContext.Add(this.CreateNamespaceEntry(prefix, text, true));
				return true;
			}
			return prefix.Length == 0 || isInclusivePrefix;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x000513E0 File Offset: 0x000503E0
		public void Render(CanonicalEncoder encoder)
		{
			for (int i = this.namespaceContext.Count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				if (namespaceEntry == null)
				{
					break;
				}
				if (namespaceEntry.Rendered)
				{
					this.localNamespacesToRender.Add(namespaceEntry);
				}
			}
			if (this.localNamespacesToRender.Count == 0)
			{
				return;
			}
			this.localNamespacesToRender.Sort(ExclusiveCanonicalNamespaceManager.NamespaceComparer.Instance);
			for (int j = 0; j < this.localNamespacesToRender.Count; j++)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry2 = this.localNamespacesToRender[j];
				encoder.Encode(" xmlns");
				if (namespaceEntry2.Prefix != null && namespaceEntry2.Prefix.Length > 0)
				{
					encoder.Encode(':');
					encoder.Encode(namespaceEntry2.Prefix);
				}
				encoder.Encode("=\"");
				encoder.EncodeWithTranslation(namespaceEntry2.NamespaceUri, CanonicalEncoder.XmlStringType.AttributeValue);
				encoder.Encode('"');
			}
			this.localNamespacesToRender.Clear();
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000514CC File Offset: 0x000504CC
		public void Reset()
		{
			this.localNamespacesToRender.Clear();
			int count = this.namespaceContext.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				ExclusiveCanonicalNamespaceManager.NamespaceEntry namespaceEntry = this.namespaceContext[i];
				this.namespaceContext.RemoveAt(i);
				if (namespaceEntry != null)
				{
					namespaceEntry.Clear();
					this.pool.Return(namespaceEntry);
				}
			}
		}

		// Token: 0x04000B14 RID: 2836
		private const int MaxPoolSize = 32;

		// Token: 0x04000B15 RID: 2837
		private List<ExclusiveCanonicalNamespaceManager.NamespaceEntry> localNamespacesToRender = new List<ExclusiveCanonicalNamespaceManager.NamespaceEntry>();

		// Token: 0x04000B16 RID: 2838
		private List<ExclusiveCanonicalNamespaceManager.NamespaceEntry> namespaceContext = new List<ExclusiveCanonicalNamespaceManager.NamespaceEntry>();

		// Token: 0x04000B17 RID: 2839
		private Pool<ExclusiveCanonicalNamespaceManager.NamespaceEntry> pool = new Pool<ExclusiveCanonicalNamespaceManager.NamespaceEntry>(32);

		// Token: 0x0200027E RID: 638
		private class NamespaceEntry
		{
			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x06001278 RID: 4728 RVA: 0x00051535 File Offset: 0x00050535
			public string Prefix
			{
				get
				{
					return this._prefix;
				}
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06001279 RID: 4729 RVA: 0x0005153D File Offset: 0x0005053D
			public string NamespaceUri
			{
				get
				{
					return this._namespaceUri;
				}
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x0600127A RID: 4730 RVA: 0x00051545 File Offset: 0x00050545
			// (set) Token: 0x0600127B RID: 4731 RVA: 0x0005154D File Offset: 0x0005054D
			public bool Rendered
			{
				get
				{
					return this._rendered;
				}
				set
				{
					this._rendered = value;
				}
			}

			// Token: 0x0600127C RID: 4732 RVA: 0x00051556 File Offset: 0x00050556
			public void Clear()
			{
				this._prefix = null;
				this._namespaceUri = null;
				this._rendered = false;
			}

			// Token: 0x0600127D RID: 4733 RVA: 0x0005156D File Offset: 0x0005056D
			public void CopyAndSetToRender(ExclusiveCanonicalNamespaceManager.NamespaceEntry src)
			{
				this.Init(src._prefix, src._namespaceUri, true);
			}

			// Token: 0x0600127E RID: 4734 RVA: 0x00051582 File Offset: 0x00050582
			public void Init(string prefix, string namespaceUri, bool rendered)
			{
				this._prefix = prefix;
				this._namespaceUri = namespaceUri;
				this._rendered = rendered;
			}

			// Token: 0x04000B18 RID: 2840
			private string _prefix;

			// Token: 0x04000B19 RID: 2841
			private string _namespaceUri;

			// Token: 0x04000B1A RID: 2842
			private bool _rendered;
		}

		// Token: 0x0200027F RID: 639
		private class NamespaceComparer : IComparer<ExclusiveCanonicalNamespaceManager.NamespaceEntry>
		{
			// Token: 0x0600127F RID: 4735 RVA: 0x00051599 File Offset: 0x00050599
			private NamespaceComparer()
			{
			}

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x06001280 RID: 4736 RVA: 0x000515A1 File Offset: 0x000505A1
			public static ExclusiveCanonicalNamespaceManager.NamespaceComparer Instance
			{
				get
				{
					return ExclusiveCanonicalNamespaceManager.NamespaceComparer.instance;
				}
			}

			// Token: 0x06001281 RID: 4737 RVA: 0x000515A8 File Offset: 0x000505A8
			public int Compare(ExclusiveCanonicalNamespaceManager.NamespaceEntry x, ExclusiveCanonicalNamespaceManager.NamespaceEntry y)
			{
				if (x == null)
				{
					throw new ArgumentNullException("x");
				}
				if (y == null)
				{
					throw new ArgumentNullException("y");
				}
				return string.CompareOrdinal(x.Prefix, y.Prefix);
			}

			// Token: 0x04000B1B RID: 2843
			private static ExclusiveCanonicalNamespaceManager.NamespaceComparer instance = new ExclusiveCanonicalNamespaceManager.NamespaceComparer();
		}
	}
}
