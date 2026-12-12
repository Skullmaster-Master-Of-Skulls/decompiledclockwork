using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the values that control the behavior of the AutoComplete feature in a <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
	// Token: 0x02000377 RID: 887
	public enum AutoCompleteType
	{
		/// <summary>No category is associated with the <see cref="T:System.Web.UI.WebControls.TextBox" /> control. All <see cref="T:System.Web.UI.WebControls.TextBox" /> controls with the same <see cref="P:System.Web.UI.Control.ID" /> share the same value list.</summary>
		// Token: 0x04001E1C RID: 7708
		None,
		/// <summary>The AutoComplete feature is disabled for the <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
		// Token: 0x04001E1D RID: 7709
		Disabled,
		/// <summary>The phone number for a mobile-phone category.</summary>
		// Token: 0x04001E1E RID: 7710
		Cellular,
		/// <summary>The name of a business category.</summary>
		// Token: 0x04001E1F RID: 7711
		Company,
		/// <summary>A department within a business category.</summary>
		// Token: 0x04001E20 RID: 7712
		Department,
		/// <summary>The name to display for the user category.</summary>
		// Token: 0x04001E21 RID: 7713
		DisplayName,
		/// <summary>The user's e-mail address category.</summary>
		// Token: 0x04001E22 RID: 7714
		Email,
		/// <summary>The first name category.</summary>
		// Token: 0x04001E23 RID: 7715
		FirstName,
		/// <summary>The gender of the user category.</summary>
		// Token: 0x04001E24 RID: 7716
		Gender,
		/// <summary>The city for a home address category.</summary>
		// Token: 0x04001E25 RID: 7717
		HomeCity,
		/// <summary>The country/region for a home address category.</summary>
		// Token: 0x04001E26 RID: 7718
		HomeCountryRegion,
		/// <summary>The fax number for a home address category.</summary>
		// Token: 0x04001E27 RID: 7719
		HomeFax,
		/// <summary>The phone number for a home address category.</summary>
		// Token: 0x04001E28 RID: 7720
		HomePhone,
		/// <summary>The state for a home address category.</summary>
		// Token: 0x04001E29 RID: 7721
		HomeState,
		/// <summary>The street for a home address category.</summary>
		// Token: 0x04001E2A RID: 7722
		HomeStreetAddress,
		/// <summary>The ZIP code for a home address category.</summary>
		// Token: 0x04001E2B RID: 7723
		HomeZipCode,
		/// <summary>The URL to a Web site category.</summary>
		// Token: 0x04001E2C RID: 7724
		Homepage,
		/// <summary>The user's job title category.</summary>
		// Token: 0x04001E2D RID: 7725
		JobTitle,
		/// <summary>The last name category.</summary>
		// Token: 0x04001E2E RID: 7726
		LastName,
		/// <summary>The user's middle name category.</summary>
		// Token: 0x04001E2F RID: 7727
		MiddleName,
		/// <summary>Any supplemental information to include in the form category.</summary>
		// Token: 0x04001E30 RID: 7728
		Notes,
		/// <summary>The location of the business office category.</summary>
		// Token: 0x04001E31 RID: 7729
		Office,
		/// <summary>The phone number for a pager category.</summary>
		// Token: 0x04001E32 RID: 7730
		Pager,
		/// <summary>The city for a business address category.</summary>
		// Token: 0x04001E33 RID: 7731
		BusinessCity,
		/// <summary>The country/region for a business address category.</summary>
		// Token: 0x04001E34 RID: 7732
		BusinessCountryRegion,
		/// <summary>The fax number for a business address category.</summary>
		// Token: 0x04001E35 RID: 7733
		BusinessFax,
		/// <summary>The phone number for a business address category.</summary>
		// Token: 0x04001E36 RID: 7734
		BusinessPhone,
		/// <summary>The state for a business address category.</summary>
		// Token: 0x04001E37 RID: 7735
		BusinessState,
		/// <summary>The street for a business address category.</summary>
		// Token: 0x04001E38 RID: 7736
		BusinessStreetAddress,
		/// <summary>The URL to a business Web site category.</summary>
		// Token: 0x04001E39 RID: 7737
		BusinessUrl,
		/// <summary>The ZIP code for a business address category.</summary>
		// Token: 0x04001E3A RID: 7738
		BusinessZipCode,
		/// <summary>The keyword or keywords with which to search a Web page or Web site category.</summary>
		// Token: 0x04001E3B RID: 7739
		Search,
		/// <summary>The AutoComplete feature is enabled for the <see cref="T:System.Web.UI.WebControls.TextBox" /> control.</summary>
		// Token: 0x04001E3C RID: 7740
		Enabled
	}
}
