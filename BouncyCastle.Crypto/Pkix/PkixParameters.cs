using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005D6 RID: 1494
	public class PkixParameters
	{
		// Token: 0x06002ED7 RID: 11991 RVA: 0x000F844C File Offset: 0x000F744C
		public PkixParameters(ISet trustAnchors)
		{
			this.SetTrustAnchors(trustAnchors);
			this.initialPolicies = new HashSet();
			this.certPathCheckers = Platform.CreateArrayList();
			this.stores = Platform.CreateArrayList();
			this.additionalStores = Platform.CreateArrayList();
			this.trustedACIssuers = new HashSet();
			this.necessaryACAttributes = new HashSet();
			this.prohibitedACAttributes = new HashSet();
			this.attrCertCheckers = new HashSet();
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000F84F0 File Offset: 0x000F74F0
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x000F8504 File Offset: 0x000F7504
		public virtual bool IsRevocationEnabled
		{
			get
			{
				return this.revocationEnabled;
			}
			set
			{
				this.revocationEnabled = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002EDA RID: 11994 RVA: 0x000F8518 File Offset: 0x000F7518
		// (set) Token: 0x06002EDB RID: 11995 RVA: 0x000F852C File Offset: 0x000F752C
		public virtual bool IsExplicitPolicyRequired
		{
			get
			{
				return this.explicitPolicyRequired;
			}
			set
			{
				this.explicitPolicyRequired = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x000F8540 File Offset: 0x000F7540
		// (set) Token: 0x06002EDD RID: 11997 RVA: 0x000F8554 File Offset: 0x000F7554
		public virtual bool IsAnyPolicyInhibited
		{
			get
			{
				return this.anyPolicyInhibited;
			}
			set
			{
				this.anyPolicyInhibited = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x000F8568 File Offset: 0x000F7568
		// (set) Token: 0x06002EDF RID: 11999 RVA: 0x000F857C File Offset: 0x000F757C
		public virtual bool IsPolicyMappingInhibited
		{
			get
			{
				return this.policyMappingInhibited;
			}
			set
			{
				this.policyMappingInhibited = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x000F8590 File Offset: 0x000F7590
		// (set) Token: 0x06002EE1 RID: 12001 RVA: 0x000F85A4 File Offset: 0x000F75A4
		public virtual bool IsPolicyQualifiersRejected
		{
			get
			{
				return this.policyQualifiersRejected;
			}
			set
			{
				this.policyQualifiersRejected = value;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x000F85B8 File Offset: 0x000F75B8
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x000F85CC File Offset: 0x000F75CC
		public virtual DateTimeObject Date
		{
			get
			{
				return this.date;
			}
			set
			{
				this.date = value;
			}
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000F85E0 File Offset: 0x000F75E0
		public virtual ISet GetTrustAnchors()
		{
			return new HashSet(this.trustAnchors);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000F85F8 File Offset: 0x000F75F8
		public virtual void SetTrustAnchors(ISet tas)
		{
			if (tas == null)
			{
				throw new ArgumentNullException("value");
			}
			if (tas.IsEmpty)
			{
				throw new ArgumentException("non-empty set required", "value");
			}
			this.trustAnchors = new HashSet();
			foreach (object obj in tas)
			{
				TrustAnchor trustAnchor = (TrustAnchor)obj;
				if (trustAnchor != null)
				{
					this.trustAnchors.Add(trustAnchor);
				}
			}
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000F8694 File Offset: 0x000F7694
		public virtual X509CertStoreSelector GetTargetCertConstraints()
		{
			if (this.certSelector == null)
			{
				return null;
			}
			return (X509CertStoreSelector)this.certSelector.Clone();
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000F86BC File Offset: 0x000F76BC
		public virtual void SetTargetCertConstraints(IX509Selector selector)
		{
			if (selector == null)
			{
				this.certSelector = null;
				return;
			}
			this.certSelector = (IX509Selector)selector.Clone();
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000F86E8 File Offset: 0x000F76E8
		public virtual ISet GetInitialPolicies()
		{
			ISet set = this.initialPolicies;
			if (this.initialPolicies == null)
			{
				set = new HashSet();
			}
			return new HashSet(set);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000F8710 File Offset: 0x000F7710
		public virtual void SetInitialPolicies(ISet initialPolicies)
		{
			this.initialPolicies = new HashSet();
			if (initialPolicies != null)
			{
				foreach (object obj in initialPolicies)
				{
					string text = (string)obj;
					if (text != null)
					{
						this.initialPolicies.Add(text);
					}
				}
			}
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000F8788 File Offset: 0x000F7788
		public virtual void SetCertPathCheckers(IList checkers)
		{
			this.certPathCheckers = Platform.CreateArrayList();
			if (checkers != null)
			{
				foreach (object obj in checkers)
				{
					PkixCertPathChecker pkixCertPathChecker = (PkixCertPathChecker)obj;
					this.certPathCheckers.Add(pkixCertPathChecker.Clone());
				}
			}
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000F8804 File Offset: 0x000F7804
		public virtual IList GetCertPathCheckers()
		{
			IList list = Platform.CreateArrayList();
			foreach (object obj in this.certPathCheckers)
			{
				PkixCertPathChecker pkixCertPathChecker = (PkixCertPathChecker)obj;
				list.Add(pkixCertPathChecker.Clone());
			}
			return list;
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000F8878 File Offset: 0x000F7878
		public virtual void AddCertPathChecker(PkixCertPathChecker checker)
		{
			if (checker != null)
			{
				this.certPathCheckers.Add(checker.Clone());
			}
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000F889C File Offset: 0x000F789C
		public virtual object Clone()
		{
			PkixParameters pkixParameters = new PkixParameters(this.GetTrustAnchors());
			pkixParameters.SetParams(this);
			return pkixParameters;
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x000F88C0 File Offset: 0x000F78C0
		protected virtual void SetParams(PkixParameters parameters)
		{
			this.Date = parameters.Date;
			this.SetCertPathCheckers(parameters.GetCertPathCheckers());
			this.IsAnyPolicyInhibited = parameters.IsAnyPolicyInhibited;
			this.IsExplicitPolicyRequired = parameters.IsExplicitPolicyRequired;
			this.IsPolicyMappingInhibited = parameters.IsPolicyMappingInhibited;
			this.IsRevocationEnabled = parameters.IsRevocationEnabled;
			this.SetInitialPolicies(parameters.GetInitialPolicies());
			this.IsPolicyQualifiersRejected = parameters.IsPolicyQualifiersRejected;
			this.SetTargetCertConstraints(parameters.GetTargetCertConstraints());
			this.SetTrustAnchors(parameters.GetTrustAnchors());
			this.validityModel = parameters.validityModel;
			this.useDeltas = parameters.useDeltas;
			this.additionalLocationsEnabled = parameters.additionalLocationsEnabled;
			this.selector = ((parameters.selector == null) ? null : ((IX509Selector)parameters.selector.Clone()));
			this.stores = Platform.CreateArrayList(parameters.stores);
			this.additionalStores = Platform.CreateArrayList(parameters.additionalStores);
			this.trustedACIssuers = new HashSet(parameters.trustedACIssuers);
			this.prohibitedACAttributes = new HashSet(parameters.prohibitedACAttributes);
			this.necessaryACAttributes = new HashSet(parameters.necessaryACAttributes);
			this.attrCertCheckers = new HashSet(parameters.attrCertCheckers);
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06002EEF RID: 12015 RVA: 0x000F89F0 File Offset: 0x000F79F0
		// (set) Token: 0x06002EF0 RID: 12016 RVA: 0x000F8A04 File Offset: 0x000F7A04
		public virtual bool IsUseDeltasEnabled
		{
			get
			{
				return this.useDeltas;
			}
			set
			{
				this.useDeltas = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x000F8A18 File Offset: 0x000F7A18
		// (set) Token: 0x06002EF2 RID: 12018 RVA: 0x000F8A2C File Offset: 0x000F7A2C
		public virtual int ValidityModel
		{
			get
			{
				return this.validityModel;
			}
			set
			{
				this.validityModel = value;
			}
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000F8A40 File Offset: 0x000F7A40
		public virtual void SetStores(IList stores)
		{
			if (stores == null)
			{
				this.stores = Platform.CreateArrayList();
				return;
			}
			foreach (object obj in stores)
			{
				if (!(obj is IX509Store))
				{
					throw new InvalidCastException("All elements of list must be of type " + typeof(IX509Store).FullName);
				}
			}
			this.stores = Platform.CreateArrayList(stores);
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000F8AD8 File Offset: 0x000F7AD8
		public virtual void AddStore(IX509Store store)
		{
			if (store != null)
			{
				this.stores.Add(store);
			}
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000F8AF8 File Offset: 0x000F7AF8
		public virtual void AddAdditionalStore(IX509Store store)
		{
			if (store != null)
			{
				this.additionalStores.Add(store);
			}
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000F8B18 File Offset: 0x000F7B18
		public virtual IList GetAdditionalStores()
		{
			return Platform.CreateArrayList(this.additionalStores);
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000F8B30 File Offset: 0x000F7B30
		public virtual IList GetStores()
		{
			return Platform.CreateArrayList(this.stores);
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x000F8B48 File Offset: 0x000F7B48
		public virtual bool IsAdditionalLocationsEnabled
		{
			get
			{
				return this.additionalLocationsEnabled;
			}
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000F8B5C File Offset: 0x000F7B5C
		public virtual void SetAdditionalLocationsEnabled(bool enabled)
		{
			this.additionalLocationsEnabled = enabled;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000F8B70 File Offset: 0x000F7B70
		public virtual IX509Selector GetTargetConstraints()
		{
			if (this.selector != null)
			{
				return (IX509Selector)this.selector.Clone();
			}
			return null;
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000F8B98 File Offset: 0x000F7B98
		public virtual void SetTargetConstraints(IX509Selector selector)
		{
			if (selector != null)
			{
				this.selector = (IX509Selector)selector.Clone();
				return;
			}
			this.selector = null;
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000F8BC4 File Offset: 0x000F7BC4
		public virtual ISet GetTrustedACIssuers()
		{
			return new HashSet(this.trustedACIssuers);
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000F8BDC File Offset: 0x000F7BDC
		public virtual void SetTrustedACIssuers(ISet trustedACIssuers)
		{
			if (trustedACIssuers == null)
			{
				this.trustedACIssuers = new HashSet();
				return;
			}
			foreach (object obj in trustedACIssuers)
			{
				if (!(obj is TrustAnchor))
				{
					throw new InvalidCastException("All elements of set must be of type " + typeof(TrustAnchor).FullName + ".");
				}
			}
			this.trustedACIssuers = new HashSet(trustedACIssuers);
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000F8C78 File Offset: 0x000F7C78
		public virtual ISet GetNecessaryACAttributes()
		{
			return new HashSet(this.necessaryACAttributes);
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000F8C90 File Offset: 0x000F7C90
		public virtual void SetNecessaryACAttributes(ISet necessaryACAttributes)
		{
			if (necessaryACAttributes == null)
			{
				this.necessaryACAttributes = new HashSet();
				return;
			}
			foreach (object obj in necessaryACAttributes)
			{
				if (!(obj is string))
				{
					throw new InvalidCastException("All elements of set must be of type string.");
				}
			}
			this.necessaryACAttributes = new HashSet(necessaryACAttributes);
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000F8D14 File Offset: 0x000F7D14
		public virtual ISet GetProhibitedACAttributes()
		{
			return new HashSet(this.prohibitedACAttributes);
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x000F8D2C File Offset: 0x000F7D2C
		public virtual void SetProhibitedACAttributes(ISet prohibitedACAttributes)
		{
			if (prohibitedACAttributes == null)
			{
				this.prohibitedACAttributes = new HashSet();
				return;
			}
			foreach (object obj in prohibitedACAttributes)
			{
				if (!(obj is string))
				{
					throw new InvalidCastException("All elements of set must be of type string.");
				}
			}
			this.prohibitedACAttributes = new HashSet(prohibitedACAttributes);
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x000F8DB0 File Offset: 0x000F7DB0
		public virtual ISet GetAttrCertCheckers()
		{
			return new HashSet(this.attrCertCheckers);
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x000F8DC8 File Offset: 0x000F7DC8
		public virtual void SetAttrCertCheckers(ISet attrCertCheckers)
		{
			if (attrCertCheckers == null)
			{
				this.attrCertCheckers = new HashSet();
				return;
			}
			foreach (object obj in attrCertCheckers)
			{
				if (!(obj is PkixAttrCertChecker))
				{
					throw new InvalidCastException("All elements of set must be of type " + typeof(PkixAttrCertChecker).FullName + ".");
				}
			}
			this.attrCertCheckers = new HashSet(attrCertCheckers);
		}

		// Token: 0x04001720 RID: 5920
		public const int PkixValidityModel = 0;

		// Token: 0x04001721 RID: 5921
		public const int ChainValidityModel = 1;

		// Token: 0x04001722 RID: 5922
		private ISet trustAnchors;

		// Token: 0x04001723 RID: 5923
		private DateTimeObject date;

		// Token: 0x04001724 RID: 5924
		private IList certPathCheckers;

		// Token: 0x04001725 RID: 5925
		private bool revocationEnabled = true;

		// Token: 0x04001726 RID: 5926
		private ISet initialPolicies;

		// Token: 0x04001727 RID: 5927
		private bool explicitPolicyRequired = false;

		// Token: 0x04001728 RID: 5928
		private bool anyPolicyInhibited = false;

		// Token: 0x04001729 RID: 5929
		private bool policyMappingInhibited = false;

		// Token: 0x0400172A RID: 5930
		private bool policyQualifiersRejected = true;

		// Token: 0x0400172B RID: 5931
		private IX509Selector certSelector;

		// Token: 0x0400172C RID: 5932
		private IList stores;

		// Token: 0x0400172D RID: 5933
		private IX509Selector selector;

		// Token: 0x0400172E RID: 5934
		private bool additionalLocationsEnabled;

		// Token: 0x0400172F RID: 5935
		private IList additionalStores;

		// Token: 0x04001730 RID: 5936
		private ISet trustedACIssuers;

		// Token: 0x04001731 RID: 5937
		private ISet necessaryACAttributes;

		// Token: 0x04001732 RID: 5938
		private ISet prohibitedACAttributes;

		// Token: 0x04001733 RID: 5939
		private ISet attrCertCheckers;

		// Token: 0x04001734 RID: 5940
		private int validityModel = 0;

		// Token: 0x04001735 RID: 5941
		private bool useDeltas = false;
	}
}
