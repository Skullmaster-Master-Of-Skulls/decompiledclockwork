using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the way the FileAs property of a contact is automatically formatted.
	/// </summary>
	// Token: 0x02000208 RID: 520
	public enum FileAsMapping
	{
		/// <summary>
		/// No automatic formatting is used.
		/// </summary>
		// Token: 0x04000E06 RID: 3590
		None,
		/// <summary>
		/// Surname, GivenName
		/// </summary>
		// Token: 0x04000E07 RID: 3591
		[EwsEnum("LastCommaFirst")]
		SurnameCommaGivenName,
		/// <summary>
		/// GivenName Surname
		/// </summary>
		// Token: 0x04000E08 RID: 3592
		[EwsEnum("FirstSpaceLast")]
		GivenNameSpaceSurname,
		/// <summary>
		/// Company
		/// </summary>
		// Token: 0x04000E09 RID: 3593
		Company,
		/// <summary>
		/// Surname, GivenName (Company)
		/// </summary>
		// Token: 0x04000E0A RID: 3594
		[EwsEnum("LastCommaFirstCompany")]
		SurnameCommaGivenNameCompany,
		/// <summary>
		/// Company (SurnameGivenName)
		/// </summary>
		// Token: 0x04000E0B RID: 3595
		[EwsEnum("CompanyLastFirst")]
		CompanySurnameGivenName,
		/// <summary>
		/// SurnameGivenName
		/// </summary>
		// Token: 0x04000E0C RID: 3596
		[EwsEnum("LastFirst")]
		SurnameGivenName,
		/// <summary>
		/// SurnameGivenName (Company)
		/// </summary>
		// Token: 0x04000E0D RID: 3597
		[EwsEnum("LastFirstCompany")]
		SurnameGivenNameCompany,
		/// <summary>
		/// Company (Surname, GivenName)
		/// </summary>
		// Token: 0x04000E0E RID: 3598
		[EwsEnum("CompanyLastCommaFirst")]
		CompanySurnameCommaGivenName,
		/// <summary>
		/// SurnameGivenName Suffix
		/// </summary>
		// Token: 0x04000E0F RID: 3599
		[EwsEnum("LastFirstSuffix")]
		SurnameGivenNameSuffix,
		/// <summary>
		/// Surname GivenName (Company)
		/// </summary>
		// Token: 0x04000E10 RID: 3600
		[EwsEnum("LastSpaceFirstCompany")]
		SurnameSpaceGivenNameCompany,
		/// <summary>
		/// Company (Surname GivenName)
		/// </summary>
		// Token: 0x04000E11 RID: 3601
		[EwsEnum("CompanyLastSpaceFirst")]
		CompanySurnameSpaceGivenName,
		/// <summary>
		/// Surname GivenName
		/// </summary>
		// Token: 0x04000E12 RID: 3602
		[EwsEnum("LastSpaceFirst")]
		SurnameSpaceGivenName,
		/// <summary>
		/// Display Name (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E13 RID: 3603
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		DisplayName,
		/// <summary>
		/// GivenName (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E14 RID: 3604
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		[EwsEnum("FirstName")]
		GivenName,
		/// <summary>
		/// Surname GivenName Middle Suffix (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E15 RID: 3605
		[EwsEnum("LastFirstMiddleSuffix")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		SurnameGivenNameMiddleSuffix,
		/// <summary>
		/// Surname (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E16 RID: 3606
		[EwsEnum("LastName")]
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		Surname,
		/// <summary>
		/// Empty (Exchange 2010 or later).
		/// </summary>
		// Token: 0x04000E17 RID: 3607
		[RequiredServerVersion(ExchangeVersion.Exchange2010)]
		Empty
	}
}
