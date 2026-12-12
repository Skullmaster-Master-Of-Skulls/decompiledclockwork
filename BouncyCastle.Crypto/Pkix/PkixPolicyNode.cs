using System;
using System.Collections;
using System.Text;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E5 RID: 1509
	public class PkixPolicyNode
	{
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x000FD850 File Offset: 0x000FC850
		public virtual int Depth
		{
			get
			{
				return this.mDepth;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06002F98 RID: 12184 RVA: 0x000FD864 File Offset: 0x000FC864
		public virtual IEnumerable Children
		{
			get
			{
				return new EnumerableProxy(this.mChildren);
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x000FD87C File Offset: 0x000FC87C
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x000FD890 File Offset: 0x000FC890
		public virtual bool IsCritical
		{
			get
			{
				return this.mCritical;
			}
			set
			{
				this.mCritical = value;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x000FD8A4 File Offset: 0x000FC8A4
		public virtual ISet PolicyQualifiers
		{
			get
			{
				return new HashSet(this.mPolicyQualifiers);
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06002F9C RID: 12188 RVA: 0x000FD8BC File Offset: 0x000FC8BC
		public virtual string ValidPolicy
		{
			get
			{
				return this.mValidPolicy;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x000FD8D0 File Offset: 0x000FC8D0
		public virtual bool HasChildren
		{
			get
			{
				return this.mChildren.Count != 0;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002F9E RID: 12190 RVA: 0x000FD8F0 File Offset: 0x000FC8F0
		// (set) Token: 0x06002F9F RID: 12191 RVA: 0x000FD908 File Offset: 0x000FC908
		public virtual ISet ExpectedPolicies
		{
			get
			{
				return new HashSet(this.mExpectedPolicies);
			}
			set
			{
				this.mExpectedPolicies = new HashSet(value);
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x000FD924 File Offset: 0x000FC924
		// (set) Token: 0x06002FA1 RID: 12193 RVA: 0x000FD938 File Offset: 0x000FC938
		public virtual PkixPolicyNode Parent
		{
			get
			{
				return this.mParent;
			}
			set
			{
				this.mParent = value;
			}
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x000FD94C File Offset: 0x000FC94C
		public PkixPolicyNode(IList children, int depth, ISet expectedPolicies, PkixPolicyNode parent, ISet policyQualifiers, string validPolicy, bool critical)
		{
			if (children == null)
			{
				this.mChildren = Platform.CreateArrayList();
			}
			else
			{
				this.mChildren = Platform.CreateArrayList(children);
			}
			this.mDepth = depth;
			this.mExpectedPolicies = expectedPolicies;
			this.mParent = parent;
			this.mPolicyQualifiers = policyQualifiers;
			this.mValidPolicy = validPolicy;
			this.mCritical = critical;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000FD9AC File Offset: 0x000FC9AC
		public virtual void AddChild(PkixPolicyNode child)
		{
			child.Parent = this;
			this.mChildren.Add(child);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000FD9D0 File Offset: 0x000FC9D0
		public virtual void RemoveChild(PkixPolicyNode child)
		{
			this.mChildren.Remove(child);
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000FD9EC File Offset: 0x000FC9EC
		public override string ToString()
		{
			return this.ToString("");
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x000FDA04 File Offset: 0x000FCA04
		public virtual string ToString(string indent)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(indent);
			stringBuilder.Append(this.mValidPolicy);
			stringBuilder.Append(" {");
			stringBuilder.Append(Platform.NewLine);
			foreach (object obj in this.mChildren)
			{
				PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)obj;
				stringBuilder.Append(pkixPolicyNode.ToString(indent + "    "));
			}
			stringBuilder.Append(indent);
			stringBuilder.Append("}");
			stringBuilder.Append(Platform.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x000FDAD4 File Offset: 0x000FCAD4
		public virtual object Clone()
		{
			return this.Copy();
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x000FDAE8 File Offset: 0x000FCAE8
		public virtual PkixPolicyNode Copy()
		{
			PkixPolicyNode pkixPolicyNode = new PkixPolicyNode(Platform.CreateArrayList(), this.mDepth, new HashSet(this.mExpectedPolicies), null, new HashSet(this.mPolicyQualifiers), this.mValidPolicy, this.mCritical);
			foreach (object obj in this.mChildren)
			{
				PkixPolicyNode pkixPolicyNode2 = (PkixPolicyNode)obj;
				PkixPolicyNode pkixPolicyNode3 = pkixPolicyNode2.Copy();
				pkixPolicyNode3.Parent = pkixPolicyNode;
				pkixPolicyNode.AddChild(pkixPolicyNode3);
			}
			return pkixPolicyNode;
		}

		// Token: 0x04001752 RID: 5970
		protected IList mChildren;

		// Token: 0x04001753 RID: 5971
		protected int mDepth;

		// Token: 0x04001754 RID: 5972
		protected ISet mExpectedPolicies;

		// Token: 0x04001755 RID: 5973
		protected PkixPolicyNode mParent;

		// Token: 0x04001756 RID: 5974
		protected ISet mPolicyQualifiers;

		// Token: 0x04001757 RID: 5975
		protected string mValidPolicy;

		// Token: 0x04001758 RID: 5976
		protected bool mCritical;
	}
}
