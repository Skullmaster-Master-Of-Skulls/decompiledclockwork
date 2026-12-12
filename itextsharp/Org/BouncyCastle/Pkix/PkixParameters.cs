using System;
using System.Collections;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	/// <summary>
	/// Summary description for PkixParameters.
	/// </summary>
	// Token: 0x020001DA RID: 474
	public class PkixParameters
	{
		/// Creates an instance of PKIXParameters with the specified Set of
		/// most-trusted CAs. Each element of the set is a TrustAnchor.<br />
		/// <br />
		/// Note that the Set is copied to protect against subsequent modifications.
		///
		/// @param trustAnchors
		///            a Set of TrustAnchors
		///
		/// @exception InvalidAlgorithmParameterException
		///                if the specified Set is empty
		///                <code>(trustAnchors.isEmpty() == true)</code>
		/// @exception NullPointerException
		///                if the specified Set is <code>null</code>
		/// @exception ClassCastException
		///                if any of the elements in the Set are not of type
		///                <code>java.security.cert.TrustAnchor</code>
		// Token: 0x06001294 RID: 4756 RVA: 0x0006AA8C File Offset: 0x00069A8C
		public PkixParameters(ISet trustAnchors)
		{
			this.SetTrustAnchors(trustAnchors);
			this.initialPolicies = new HashSet();
			this.certPathCheckers = new ArrayList();
			this.stores = new ArrayList();
			this.additionalStores = new ArrayList();
			this.trustedACIssuers = new HashSet();
			this.necessaryACAttributes = new HashSet();
			this.prohibitedACAttributes = new HashSet();
			this.attrCertCheckers = new HashSet();
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x0006AB0C File Offset: 0x00069B0C
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x0006AB14 File Offset: 0x00069B14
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

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0006AB1D File Offset: 0x00069B1D
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x0006AB25 File Offset: 0x00069B25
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

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0006AB2E File Offset: 0x00069B2E
		// (set) Token: 0x0600129A RID: 4762 RVA: 0x0006AB36 File Offset: 0x00069B36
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

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0006AB3F File Offset: 0x00069B3F
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x0006AB47 File Offset: 0x00069B47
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

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x0006AB50 File Offset: 0x00069B50
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x0006AB58 File Offset: 0x00069B58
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

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x0006AB61 File Offset: 0x00069B61
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x0006AB69 File Offset: 0x00069B69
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

		// Token: 0x060012A1 RID: 4769 RVA: 0x0006AB72 File Offset: 0x00069B72
		public virtual ISet GetTrustAnchors()
		{
			return new HashSet(this.trustAnchors);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0006AB80 File Offset: 0x00069B80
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

		/// Returns the required constraints on the target certificate. The
		/// constraints are returned as an instance of CertSelector. If
		/// <code>null</code>, no constraints are defined.<br />
		/// <br />
		/// Note that the CertSelector returned is cloned to protect against
		/// subsequent modifications.
		///
		/// @return a CertSelector specifying the constraints on the target
		///         certificate (or <code>null</code>)
		///
		/// @see #setTargetCertConstraints(CertSelector)
		// Token: 0x060012A3 RID: 4771 RVA: 0x0006AC10 File Offset: 0x00069C10
		public virtual X509CertStoreSelector GetTargetCertConstraints()
		{
			if (this.certSelector == null)
			{
				return null;
			}
			return (X509CertStoreSelector)this.certSelector.Clone();
		}

		/// Sets the required constraints on the target certificate. The constraints
		/// are specified as an instance of CertSelector. If null, no constraints are
		/// defined.<br />
		/// <br />
		/// Note that the CertSelector specified is cloned to protect against
		/// subsequent modifications.
		///
		/// @param selector
		///            a CertSelector specifying the constraints on the target
		///            certificate (or <code>null</code>)
		///
		/// @see #getTargetCertConstraints()
		// Token: 0x060012A4 RID: 4772 RVA: 0x0006AC2C File Offset: 0x00069C2C
		public virtual void SetTargetCertConstraints(IX509Selector selector)
		{
			if (selector == null)
			{
				this.certSelector = null;
				return;
			}
			this.certSelector = (IX509Selector)selector.Clone();
		}

		/// Returns an immutable Set of initial policy identifiers (OID strings),
		/// indicating that any one of these policies would be acceptable to the
		/// certificate user for the purposes of certification path processing. The
		/// default return value is an empty <code>Set</code>, which is
		/// interpreted as meaning that any policy would be acceptable.
		///
		/// @return an immutable <code>Set</code> of initial policy OIDs in String
		///         format, or an empty <code>Set</code> (implying any policy is
		///         acceptable). Never returns <code>null</code>.
		///
		/// @see #setInitialPolicies(java.util.Set)
		// Token: 0x060012A5 RID: 4773 RVA: 0x0006AC4C File Offset: 0x00069C4C
		public virtual ISet GetInitialPolicies()
		{
			ISet set = this.initialPolicies;
			if (this.initialPolicies == null)
			{
				set = new HashSet();
			}
			return new HashSet(set);
		}

		/// Sets the <code>Set</code> of initial policy identifiers (OID strings),
		/// indicating that any one of these policies would be acceptable to the
		/// certificate user for the purposes of certification path processing. By
		/// default, any policy is acceptable (i.e. all policies), so a user that
		/// wants to allow any policy as acceptable does not need to call this
		/// method, or can call it with an empty <code>Set</code> (or
		/// <code>null</code>).<br />
		/// <br />
		/// Note that the Set is copied to protect against subsequent modifications.<br />
		/// <br />
		///
		/// @param initialPolicies
		///            a Set of initial policy OIDs in String format (or
		///            <code>null</code>)
		///
		/// @exception ClassCastException
		///                if any of the elements in the set are not of type String
		///
		/// @see #getInitialPolicies()
		// Token: 0x060012A6 RID: 4774 RVA: 0x0006AC74 File Offset: 0x00069C74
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

		/// Sets a <code>List</code> of additional certification path checkers. If
		/// the specified List contains an object that is not a PKIXCertPathChecker,
		/// it is ignored.<br />
		/// <br />
		/// Each <code>PKIXCertPathChecker</code> specified implements additional
		/// checks on a certificate. Typically, these are checks to process and
		/// verify private extensions contained in certificates. Each
		/// <code>PKIXCertPathChecker</code> should be instantiated with any
		/// initialization parameters needed to execute the check.<br />
		/// <br />
		/// This method allows sophisticated applications to extend a PKIX
		/// <code>CertPathValidator</code> or <code>CertPathBuilder</code>. Each
		/// of the specified PKIXCertPathCheckers will be called, in turn, by a PKIX
		/// <code>CertPathValidator</code> or <code>CertPathBuilder</code> for
		/// each certificate processed or validated.<br />
		/// <br />
		/// Regardless of whether these additional PKIXCertPathCheckers are set, a
		/// PKIX <code>CertPathValidator</code> or <code>CertPathBuilder</code>
		/// must perform all of the required PKIX checks on each certificate. The one
		/// exception to this rule is if the RevocationEnabled flag is set to false
		/// (see the {@link #setRevocationEnabled(boolean) setRevocationEnabled}
		/// method).<br />
		/// <br />
		/// Note that the List supplied here is copied and each PKIXCertPathChecker
		/// in the list is cloned to protect against subsequent modifications.
		///
		/// @param checkers
		///            a List of PKIXCertPathCheckers. May be null, in which case no
		///            additional checkers will be used.
		/// @exception ClassCastException
		///                if any of the elements in the list are not of type
		///                <code>java.security.cert.PKIXCertPathChecker</code>
		/// @see #getCertPathCheckers()
		// Token: 0x060012A7 RID: 4775 RVA: 0x0006ACE0 File Offset: 0x00069CE0
		public virtual void SetCertPathCheckers(IList checkers)
		{
			this.certPathCheckers = new ArrayList();
			if (checkers != null)
			{
				foreach (object obj in checkers)
				{
					PkixCertPathChecker pkixCertPathChecker = (PkixCertPathChecker)obj;
					this.certPathCheckers.Add(pkixCertPathChecker.Clone());
				}
			}
		}

		/// Returns the List of certification path checkers. The returned List is
		/// immutable, and each PKIXCertPathChecker in the List is cloned to protect
		/// against subsequent modifications.
		///
		/// @return an immutable List of PKIXCertPathCheckers (may be empty, but not
		///         <code>null</code>)
		///
		/// @see #setCertPathCheckers(java.util.List)
		// Token: 0x060012A8 RID: 4776 RVA: 0x0006AD50 File Offset: 0x00069D50
		public virtual IList GetCertPathCheckers()
		{
			IList list = new ArrayList();
			foreach (object obj in this.certPathCheckers)
			{
				PkixCertPathChecker pkixCertPathChecker = (PkixCertPathChecker)obj;
				list.Add(pkixCertPathChecker.Clone());
			}
			return list;
		}

		/// Adds a <code>PKIXCertPathChecker</code> to the list of certification 
		/// path checkers. See the {@link #setCertPathCheckers setCertPathCheckers}
		/// method for more details.
		/// <p>
		/// Note that the <code>PKIXCertPathChecker</code> is cloned to protect
		/// against subsequent modifications.</p>
		///
		/// @param checker a <code>PKIXCertPathChecker</code> to add to the list of 
		/// checks. If <code>null</code>, the checker is ignored (not added to list).
		// Token: 0x060012A9 RID: 4777 RVA: 0x0006ADB8 File Offset: 0x00069DB8
		public virtual void AddCertPathChecker(PkixCertPathChecker checker)
		{
			if (checker != null)
			{
				this.certPathCheckers.Add(checker.Clone());
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0006ADD0 File Offset: 0x00069DD0
		public virtual object Clone()
		{
			PkixParameters pkixParameters = new PkixParameters(this.GetTrustAnchors());
			pkixParameters.SetParams(this);
			return pkixParameters;
		}

		/// Method to support <code>Clone()</code> under J2ME.
		/// <code>super.Clone()</code> does not exist and fields are not copied.
		///
		/// @param params Parameters to set. If this are
		///            <code>ExtendedPkixParameters</code> they are copied to.
		// Token: 0x060012AB RID: 4779 RVA: 0x0006ADF4 File Offset: 0x00069DF4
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
			this.stores = new ArrayList(parameters.stores);
			this.additionalStores = new ArrayList(parameters.additionalStores);
			this.trustedACIssuers = new HashSet(parameters.trustedACIssuers);
			this.prohibitedACAttributes = new HashSet(parameters.prohibitedACAttributes);
			this.necessaryACAttributes = new HashSet(parameters.necessaryACAttributes);
			this.attrCertCheckers = new HashSet(parameters.attrCertCheckers);
		}

		/// Whether delta CRLs should be used for checking the revocation status.
		/// Defaults to <code>false</code>.
		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x0006AF24 File Offset: 0x00069F24
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x0006AF2C File Offset: 0x00069F2C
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

		/// The validity model.
		/// @see #CHAIN_VALIDITY_MODEL
		/// @see #PKIX_VALIDITY_MODEL
		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x0006AF35 File Offset: 0x00069F35
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x0006AF3D File Offset: 0x00069F3D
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

		/// Sets the Bouncy Castle Stores for finding CRLs, certificates, attribute
		/// certificates or cross certificates.
		/// <p>
		/// The <code>IList</code> is cloned.
		/// </p>
		///
		/// @param stores A list of stores to use.
		/// @see #getStores
		/// @throws ClassCastException if an element of <code>stores</code> is not
		///             a {@link Store}.
		// Token: 0x060012B0 RID: 4784 RVA: 0x0006AF48 File Offset: 0x00069F48
		public virtual void SetStores(IList stores)
		{
			if (stores == null)
			{
				this.stores = new ArrayList();
				return;
			}
			foreach (object obj in stores)
			{
				if (!(obj is IX509Store))
				{
					throw new InvalidCastException("All elements of list must be of type " + typeof(IX509Store).FullName);
				}
			}
			this.stores = new ArrayList(stores);
		}

		/// Adds a Bouncy Castle {@link Store} to find CRLs, certificates, attribute
		/// certificates or cross certificates.
		/// <p>
		/// This method should be used to add local stores, like collection based
		/// X.509 stores, if available. Local stores should be considered first,
		/// before trying to use additional (remote) locations, because they do not
		/// need possible additional network traffic.
		/// </p><p>
		/// If <code>store</code> is <code>null</code> it is ignored.
		/// </p>
		///
		/// @param store The store to add.
		/// @see #getStores
		// Token: 0x060012B1 RID: 4785 RVA: 0x0006AFD4 File Offset: 0x00069FD4
		public virtual void AddStore(IX509Store store)
		{
			if (store != null)
			{
				this.stores.Add(store);
			}
		}

		/// Adds an additional Bouncy Castle {@link Store} to find CRLs, certificates,
		/// attribute certificates or cross certificates.
		/// <p>
		/// You should not use this method. This method is used for adding additional
		/// X.509 stores, which are used to add (remote) locations, e.g. LDAP, found
		/// during X.509 object processing, e.g. in certificates or CRLs. This method
		/// is used in PKIX certification path processing.
		/// </p><p>
		/// If <code>store</code> is <code>null</code> it is ignored.
		/// </p>
		///
		/// @param store The store to add.
		/// @see #getStores()
		// Token: 0x060012B2 RID: 4786 RVA: 0x0006AFE6 File Offset: 0x00069FE6
		public virtual void AddAdditionalStore(IX509Store store)
		{
			if (store != null)
			{
				this.additionalStores.Add(store);
			}
		}

		/// Returns an immutable <code>IList</code> of additional Bouncy Castle
		/// <code>Store</code>s used for finding CRLs, certificates, attribute
		/// certificates or cross certificates.
		///
		/// @return an immutable <code>IList</code> of additional Bouncy Castle
		///         <code>Store</code>s. Never <code>null</code>.
		///
		/// @see #addAddionalStore(Store)
		// Token: 0x060012B3 RID: 4787 RVA: 0x0006AFF8 File Offset: 0x00069FF8
		public virtual IList GetAdditionalStores()
		{
			return new ArrayList(this.additionalStores);
		}

		/// Returns an immutable <code>IList</code> of Bouncy Castle
		/// <code>Store</code>s used for finding CRLs, certificates, attribute
		/// certificates or cross certificates.
		///
		/// @return an immutable <code>IList</code> of Bouncy Castle
		///         <code>Store</code>s. Never <code>null</code>.
		///
		/// @see #setStores(IList)
		// Token: 0x060012B4 RID: 4788 RVA: 0x0006B005 File Offset: 0x0006A005
		public virtual IList GetStores()
		{
			return new ArrayList(this.stores);
		}

		/// Returns if additional {@link X509Store}s for locations like LDAP found
		/// in certificates or CRLs should be used.
		///
		/// @return Returns <code>true</code> if additional stores are used.
		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x0006B012 File Offset: 0x0006A012
		public virtual bool IsAdditionalLocationsEnabled
		{
			get
			{
				return this.additionalLocationsEnabled;
			}
		}

		/// Sets if additional {@link X509Store}s for locations like LDAP found in
		/// certificates or CRLs should be used.
		///
		/// @param enabled <code>true</code> if additional stores are used.
		// Token: 0x060012B6 RID: 4790 RVA: 0x0006B01A File Offset: 0x0006A01A
		public virtual void SetAdditionalLocationsEnabled(bool enabled)
		{
			this.additionalLocationsEnabled = enabled;
		}

		/// Returns the required constraints on the target certificate or attribute
		/// certificate. The constraints are returned as an instance of
		/// <code>IX509Selector</code>. If <code>null</code>, no constraints are
		/// defined.
		///
		/// <p>
		/// The target certificate in a PKIX path may be a certificate or an
		/// attribute certificate.
		/// </p><p>
		/// Note that the <code>IX509Selector</code> returned is cloned to protect
		/// against subsequent modifications.
		/// </p>
		/// @return a <code>IX509Selector</code> specifying the constraints on the
		///         target certificate or attribute certificate (or <code>null</code>)
		/// @see #setTargetConstraints
		/// @see X509CertStoreSelector
		/// @see X509AttributeCertStoreSelector
		// Token: 0x060012B7 RID: 4791 RVA: 0x0006B023 File Offset: 0x0006A023
		public virtual IX509Selector GetTargetConstraints()
		{
			if (this.selector != null)
			{
				return (IX509Selector)this.selector.Clone();
			}
			return null;
		}

		/// Sets the required constraints on the target certificate or attribute
		/// certificate. The constraints are specified as an instance of
		/// <code>IX509Selector</code>. If <code>null</code>, no constraints are
		/// defined.
		/// <p>
		/// The target certificate in a PKIX path may be a certificate or an
		/// attribute certificate.
		/// </p><p>
		/// Note that the <code>IX509Selector</code> specified is cloned to protect
		/// against subsequent modifications.
		/// </p>
		///
		/// @param selector a <code>IX509Selector</code> specifying the constraints on
		///            the target certificate or attribute certificate (or
		///            <code>null</code>)
		/// @see #getTargetConstraints
		/// @see X509CertStoreSelector
		/// @see X509AttributeCertStoreSelector
		// Token: 0x060012B8 RID: 4792 RVA: 0x0006B03F File Offset: 0x0006A03F
		public virtual void SetTargetConstraints(IX509Selector selector)
		{
			if (selector != null)
			{
				this.selector = (IX509Selector)selector.Clone();
				return;
			}
			this.selector = null;
		}

		/// Returns the trusted attribute certificate issuers. If attribute
		/// certificates is verified the trusted AC issuers must be set.
		/// <p>
		/// The returned <code>ISet</code> consists of <code>TrustAnchor</code>s.
		/// </p><p>
		/// The returned <code>ISet</code> is immutable. Never <code>null</code>
		/// </p>
		///
		/// @return Returns an immutable set of the trusted AC issuers.
		// Token: 0x060012B9 RID: 4793 RVA: 0x0006B05D File Offset: 0x0006A05D
		public virtual ISet GetTrustedACIssuers()
		{
			return new HashSet(this.trustedACIssuers);
		}

		/// Sets the trusted attribute certificate issuers. If attribute certificates
		/// is verified the trusted AC issuers must be set.
		/// <p>
		/// The <code>trustedACIssuers</code> must be a <code>ISet</code> of
		/// <code>TrustAnchor</code>
		/// </p><p>
		/// The given set is cloned.
		/// </p>
		///
		/// @param trustedACIssuers The trusted AC issuers to set. Is never
		///            <code>null</code>.
		/// @throws ClassCastException if an element of <code>stores</code> is not
		///             a <code>TrustAnchor</code>.
		// Token: 0x060012BA RID: 4794 RVA: 0x0006B06C File Offset: 0x0006A06C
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
					throw new InvalidCastException("All elements of set must be of type " + typeof(TrustAnchor).Name + ".");
				}
			}
			this.trustedACIssuers = new HashSet(trustedACIssuers);
		}

		/// Returns the neccessary attributes which must be contained in an attribute
		/// certificate.
		/// <p>
		/// The returned <code>ISet</code> is immutable and contains
		/// <code>String</code>s with the OIDs.
		/// </p>
		///
		/// @return Returns the necessary AC attributes.
		// Token: 0x060012BB RID: 4795 RVA: 0x0006B0FC File Offset: 0x0006A0FC
		public virtual ISet GetNecessaryACAttributes()
		{
			return new HashSet(this.necessaryACAttributes);
		}

		/// Sets the neccessary which must be contained in an attribute certificate.
		/// <p>
		/// The <code>ISet</code> must contain <code>String</code>s with the
		/// OIDs.
		/// </p><p>
		/// The set is cloned.
		/// </p>
		///
		/// @param necessaryACAttributes The necessary AC attributes to set.
		/// @throws ClassCastException if an element of
		///             <code>necessaryACAttributes</code> is not a
		///             <code>String</code>.
		// Token: 0x060012BC RID: 4796 RVA: 0x0006B10C File Offset: 0x0006A10C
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

		/// Returns the attribute certificates which are not allowed.
		/// <p>
		/// The returned <code>ISet</code> is immutable and contains
		/// <code>String</code>s with the OIDs.
		/// </p>
		///
		/// @return Returns the prohibited AC attributes. Is never <code>null</code>.
		// Token: 0x060012BD RID: 4797 RVA: 0x0006B184 File Offset: 0x0006A184
		public virtual ISet GetProhibitedACAttributes()
		{
			return new HashSet(this.prohibitedACAttributes);
		}

		/// Sets the attribute certificates which are not allowed.
		/// <p>
		/// The <code>ISet</code> must contain <code>String</code>s with the
		/// OIDs.
		/// </p><p>
		/// The set is cloned.
		/// </p>
		///
		/// @param prohibitedACAttributes The prohibited AC attributes to set.
		/// @throws ClassCastException if an element of
		///             <code>prohibitedACAttributes</code> is not a
		///             <code>String</code>.
		// Token: 0x060012BE RID: 4798 RVA: 0x0006B194 File Offset: 0x0006A194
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

		/// Returns the attribute certificate checker. The returned set contains
		/// {@link PKIXAttrCertChecker}s and is immutable.
		///
		/// @return Returns the attribute certificate checker. Is never
		///         <code>null</code>.
		// Token: 0x060012BF RID: 4799 RVA: 0x0006B20C File Offset: 0x0006A20C
		public virtual ISet GetAttrCertCheckers()
		{
			return new HashSet(this.attrCertCheckers);
		}

		/// Sets the attribute certificate checkers.
		/// <p>
		/// All elements in the <code>ISet</code> must a {@link PKIXAttrCertChecker}.
		/// </p>
		/// <p>
		/// The given set is cloned.
		/// </p>
		///
		/// @param attrCertCheckers The attribute certificate checkers to set. Is
		///            never <code>null</code>.
		/// @throws ClassCastException if an element of <code>attrCertCheckers</code>
		///             is not a <code>PKIXAttrCertChecker</code>.
		// Token: 0x060012C0 RID: 4800 RVA: 0x0006B21C File Offset: 0x0006A21C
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

		/// This is the default PKIX validity model. Actually there are two variants
		/// of this: The PKIX model and the modified PKIX model. The PKIX model
		/// verifies that all involved certificates must have been valid at the
		/// current time. The modified PKIX model verifies that all involved
		/// certificates were valid at the signing time. Both are indirectly choosen
		/// with the {@link PKIXParameters#setDate(java.util.Date)} method, so this
		/// methods sets the Date when <em>all</em> certificates must have been
		/// valid.
		// Token: 0x04000D30 RID: 3376
		public const int PkixValidityModel = 0;

		/// This model uses the following validity model. Each certificate must have
		/// been valid at the moment where is was used. That means the end
		/// certificate must have been valid at the time the signature was done. The
		/// CA certificate which signed the end certificate must have been valid,
		/// when the end certificate was signed. The CA (or Root CA) certificate must
		/// have been valid, when the CA certificate was signed and so on. So the
		/// {@link PKIXParameters#setDate(java.util.Date)} method sets the time, when
		/// the <em>end certificate</em> must have been valid. <p /> It is used e.g.
		/// in the German signature law.
		// Token: 0x04000D31 RID: 3377
		public const int ChainValidityModel = 1;

		// Token: 0x04000D32 RID: 3378
		private ISet trustAnchors;

		// Token: 0x04000D33 RID: 3379
		private DateTimeObject date;

		// Token: 0x04000D34 RID: 3380
		private IList certPathCheckers;

		// Token: 0x04000D35 RID: 3381
		private bool revocationEnabled = true;

		// Token: 0x04000D36 RID: 3382
		private ISet initialPolicies;

		// Token: 0x04000D37 RID: 3383
		private bool explicitPolicyRequired;

		// Token: 0x04000D38 RID: 3384
		private bool anyPolicyInhibited;

		// Token: 0x04000D39 RID: 3385
		private bool policyMappingInhibited;

		// Token: 0x04000D3A RID: 3386
		private bool policyQualifiersRejected = true;

		// Token: 0x04000D3B RID: 3387
		private IX509Selector certSelector;

		// Token: 0x04000D3C RID: 3388
		private IList stores;

		// Token: 0x04000D3D RID: 3389
		private IX509Selector selector;

		// Token: 0x04000D3E RID: 3390
		private bool additionalLocationsEnabled;

		// Token: 0x04000D3F RID: 3391
		private IList additionalStores;

		// Token: 0x04000D40 RID: 3392
		private ISet trustedACIssuers;

		// Token: 0x04000D41 RID: 3393
		private ISet necessaryACAttributes;

		// Token: 0x04000D42 RID: 3394
		private ISet prohibitedACAttributes;

		// Token: 0x04000D43 RID: 3395
		private ISet attrCertCheckers;

		// Token: 0x04000D44 RID: 3396
		private int validityModel;

		// Token: 0x04000D45 RID: 3397
		private bool useDeltas;
	}
}
