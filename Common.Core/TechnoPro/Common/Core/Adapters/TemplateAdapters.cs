using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.Common.DataStructure.Tree;
using TechnoPro.Common.Public.Entities.Templates;

namespace TechnoPro.Common.Core.Adapters
{
	// Token: 0x02000178 RID: 376
	public static class TemplateAdapters
	{
		// Token: 0x0600104F RID: 4175 RVA: 0x000783C0 File Offset: 0x000765C0
		public static Forest<TemplateOrGroup> ConvertTemplateCollectionToForest(this TemplateCollection TemplateCollection)
		{
			Forest<TemplateOrGroup> forest = new Forest<TemplateOrGroup>();
			bool flag = TemplateCollection.Groups == null;
			if (flag)
			{
				TemplateCollection.Groups = new List<TemplateGroup>();
			}
			List<TemplateGroup> groups = TemplateCollection.Groups.ToList<TemplateGroup>();
			groups.Sort((TemplateGroup g1, TemplateGroup g2) => (g1.Title ?? "").CompareTo(g2.Title ?? ""));
			using (List<TemplateGroup>.Enumerator enumerator = groups.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TemplateGroup group = enumerator.Current;
					TreeNode<TemplateOrGroup> treeNode = forest.AppendNode(null, new TemplateOrGroup
					{
						Group = group
					});
					IEnumerable<Template> enumerable = TemplateCollection.Templates.Where<Template>((Template g) => g.IsInGroup(group));
					foreach (Template template in enumerable)
					{
						forest.AppendNode(treeNode, new TemplateOrGroup
						{
							Item = template
						});
					}
				}
			}
			List<Template> list = TemplateCollection.Templates.Where<Template>((Template g) => groups.FirstOrDefault<TemplateGroup>(new Func<TemplateGroup, bool>(g.IsInGroup)) == null).ToList<Template>();
			list.Sort((Template h1, Template h2) => (h1.TemplateTitle ?? "").CompareTo(h2.TemplateTitle ?? ""));
			foreach (Template template2 in list)
			{
				forest.AppendNode(null, new TemplateOrGroup
				{
					Item = template2
				});
			}
			return forest;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x000785A8 File Offset: 0x000767A8
		public static TemplateCollection ConvertTemplateForestToCollection(this Forest<TemplateOrGroup> Forest)
		{
			List<Template> list = new List<Template>();
			List<TemplateGroup> list2 = new List<TemplateGroup>();
			TemplateAdapters.CollectGroupsAndItems(Forest.Nodes, ref list2, ref list);
			return new TemplateCollection
			{
				Templates = list,
				Groups = list2
			};
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x000785EC File Offset: 0x000767EC
		private static void CollectGroupsAndItems(TreeNodeCollection<TemplateOrGroup> nodes, ref List<TemplateGroup> groups, ref List<Template> items)
		{
			using (IEnumerator<TreeNode<TemplateOrGroup>> enumerator = nodes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TreeNode<TemplateOrGroup> x = enumerator.Current;
					bool flag = x.Value.Item != null && items.FirstOrDefault<Template>((Template h) => h.TemplateId == x.Value.Item.TemplateId) == null;
					if (flag)
					{
						items.Add(x.Value.Item);
					}
					else
					{
						bool flag2 = x.Value.Group != null && groups.FirstOrDefault<TemplateGroup>((TemplateGroup h) => h.TemplateGroupId == x.Value.Group.TemplateGroupId) == null;
						if (flag2)
						{
							groups.Add(x.Value.Group);
						}
					}
					bool flag3 = x.Nodes.Count > 0;
					if (flag3)
					{
						TemplateAdapters.CollectGroupsAndItems(x.Nodes, ref groups, ref items);
					}
				}
			}
		}
	}
}
