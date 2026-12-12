using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000190 RID: 400
	public static class SAML
	{
		// Token: 0x040007A8 RID: 1960
		public const string NamespaceURI = "urn:oasis:names:tc:SAML:1.0:assertion";

		// Token: 0x040007A9 RID: 1961
		public const string Prefix = "saml";

		// Token: 0x02000191 RID: 401
		public static class AttributeNames
		{
			// Token: 0x040007AA RID: 1962
			public const string AssertionID = "AssertionID";

			// Token: 0x040007AB RID: 1963
			public const string Issuer = "Issuer";

			// Token: 0x040007AC RID: 1964
			public const string IssueInstant = "IssueInstant";

			// Token: 0x040007AD RID: 1965
			public const string MajorVersion = "MajorVersion";

			// Token: 0x040007AE RID: 1966
			public const string MinorVersion = "MinorVersion";

			// Token: 0x040007AF RID: 1967
			public const string NotBefore = "NotBefore";

			// Token: 0x040007B0 RID: 1968
			public const string NotOnOrAfter = "NotOnOrAfter";
		}

		// Token: 0x02000192 RID: 402
		public static class ElementNames
		{
			// Token: 0x040007B1 RID: 1969
			public const string Action = "Action";

			// Token: 0x040007B2 RID: 1970
			public const string Advice = "Advice";

			// Token: 0x040007B3 RID: 1971
			public const string Assertion = "Assertion";

			// Token: 0x040007B4 RID: 1972
			public const string AssertionIDReference = "AssertionIDReference";

			// Token: 0x040007B5 RID: 1973
			public const string AttributeStatement = "AttributeStatement";

			// Token: 0x040007B6 RID: 1974
			public const string Audience = "Audience";

			// Token: 0x040007B7 RID: 1975
			public const string AudienceRestrictionCondition = "AudienceRestrictionCondition";

			// Token: 0x040007B8 RID: 1976
			public const string AuthenticationStatement = "AuthenticationStatement";

			// Token: 0x040007B9 RID: 1977
			public const string AuthorityBinding = "AuthorityBinding";

			// Token: 0x040007BA RID: 1978
			public const string AuthorizationDecisionStatement = "AuthorizationDecisionStatement";

			// Token: 0x040007BB RID: 1979
			public const string Condition = "Condition";

			// Token: 0x040007BC RID: 1980
			public const string Conditions = "Conditions";

			// Token: 0x040007BD RID: 1981
			public const string NameIdentifier = "NameIdentifier";

			// Token: 0x040007BE RID: 1982
			public const string Subject = "Subject";

			// Token: 0x040007BF RID: 1983
			public const string SubjectConfirmation = "SubjectConfirmation";

			// Token: 0x040007C0 RID: 1984
			public const string SubjectConfirmationMethod = "SubjectConfirmationMethod";

			// Token: 0x040007C1 RID: 1985
			public const string SubjectLocality = "SubjectLocality";

			// Token: 0x040007C2 RID: 1986
			public const string SubjectStatement = "SubjectStatement";
		}
	}
}
