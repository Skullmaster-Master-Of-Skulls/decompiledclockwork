using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000673 RID: 1651
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TreeNodeStyleCollection : StateManagedCollection
	{
		// Token: 0x060050EB RID: 20715 RVA: 0x0014526A File Offset: 0x0014426A
		internal TreeNodeStyleCollection()
		{
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x00145274 File Offset: 0x00144274
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is TreeNodeStyle)
			{
				TreeNodeStyle treeNodeStyle = (TreeNodeStyle)value;
				treeNodeStyle.Font.Underline = treeNodeStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("TreeNodeStyleCollection_InvalidArgument"), "value");
		}

		// Token: 0x1700148D RID: 5261
		public TreeNodeStyle this[int i]
		{
			get
			{
				return (TreeNodeStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		// Token: 0x060050EF RID: 20719 RVA: 0x001452DB File Offset: 0x001442DB
		public int Add(TreeNodeStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x060050F0 RID: 20720 RVA: 0x001452E4 File Offset: 0x001442E4
		public bool Contains(TreeNodeStyle style)
		{
			return ((IList)this).Contains(style);
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x001452ED File Offset: 0x001442ED
		public void CopyTo(TreeNodeStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x001452F7 File Offset: 0x001442F7
		public int IndexOf(TreeNodeStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x00145300 File Offset: 0x00144300
		public void Insert(int index, TreeNodeStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x0014530A File Offset: 0x0014430A
		protected override object CreateKnownType(int index)
		{
			return new TreeNodeStyle();
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x00145311 File Offset: 0x00144311
		protected override Type[] GetKnownTypes()
		{
			return TreeNodeStyleCollection.knownTypes;
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x00145318 File Offset: 0x00144318
		public void Remove(TreeNodeStyle style)
		{
			((IList)this).Remove(style);
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x00145321 File Offset: 0x00144321
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x0014532A File Offset: 0x0014432A
		protected override void SetDirtyObject(object o)
		{
			if (o is TreeNodeStyle)
			{
				((TreeNodeStyle)o).SetDirty();
			}
		}

		// Token: 0x04002D43 RID: 11587
		private static readonly Type[] knownTypes = new Type[] { typeof(TreeNodeStyle) };
	}
}
