using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the error codes identifying why a rule failed validation.
	/// </summary>
	// Token: 0x02000236 RID: 566
	public enum RuleErrorCode
	{
		/// <summary>
		/// Active Directory operation failed.
		/// </summary>
		// Token: 0x04000FBF RID: 4031
		ADOperationFailure,
		/// <summary>
		/// The e-mail account specified in the FromConnectedAccounts predicate
		/// was not found.
		/// </summary>
		// Token: 0x04000FC0 RID: 4032
		ConnectedAccountNotFound,
		/// <summary>
		/// The Rule object in a CreateInboxRuleOperation has an Id. The Ids of new 
		/// rules are generated server side and should not be provided by the client.
		/// </summary>
		// Token: 0x04000FC1 RID: 4033
		CreateWithRuleId,
		/// <summary>
		/// The value is empty. An empty value is not allowed for the property.
		/// </summary>
		// Token: 0x04000FC2 RID: 4034
		EmptyValueFound,
		/// <summary>
		/// There already is a rule with the same priority. 
		/// </summary>
		// Token: 0x04000FC3 RID: 4035
		DuplicatedPriority,
		/// <summary>
		/// There are multiple operations against the same rule. Only one 
		/// operation per rule is allowed.
		/// </summary>
		// Token: 0x04000FC4 RID: 4036
		DuplicatedOperationOnTheSameRule,
		/// <summary>
		/// The folder does not exist in the user's mailbox.
		/// </summary>
		// Token: 0x04000FC5 RID: 4037
		FolderDoesNotExist,
		/// <summary>
		/// The e-mail address is invalid.
		/// </summary>
		// Token: 0x04000FC6 RID: 4038
		InvalidAddress,
		/// <summary>
		/// The date range is invalid.
		/// </summary>
		// Token: 0x04000FC7 RID: 4039
		InvalidDateRange,
		/// <summary>
		/// The folder Id is invalid.
		/// </summary>
		// Token: 0x04000FC8 RID: 4040
		InvalidFolderId,
		/// <summary>
		/// The size range is invalid.
		/// </summary>
		// Token: 0x04000FC9 RID: 4041
		InvalidSizeRange,
		/// <summary>
		/// The value is invalid.
		/// </summary>
		// Token: 0x04000FCA RID: 4042
		InvalidValue,
		/// <summary>
		/// The message classification was not found.
		/// </summary>
		// Token: 0x04000FCB RID: 4043
		MessageClassificationNotFound,
		/// <summary>
		/// No action was specified. At least one action must be specified.
		/// </summary>
		// Token: 0x04000FCC RID: 4044
		MissingAction,
		/// <summary>
		/// The required parameter is missing.
		/// </summary>
		// Token: 0x04000FCD RID: 4045
		MissingParameter,
		/// <summary>
		/// The range value is missing.
		/// </summary>
		// Token: 0x04000FCE RID: 4046
		MissingRangeValue,
		/// <summary>
		/// The property cannot be modified.
		/// </summary>
		// Token: 0x04000FCF RID: 4047
		NotSettable,
		/// <summary>
		/// The recipient does not exist.
		/// </summary>
		// Token: 0x04000FD0 RID: 4048
		RecipientDoesNotExist,
		/// <summary>
		/// The rule was not found.
		/// </summary>
		// Token: 0x04000FD1 RID: 4049
		RuleNotFound,
		/// <summary>
		/// The size is less than zero.
		/// </summary>
		// Token: 0x04000FD2 RID: 4050
		SizeLessThanZero,
		/// <summary>
		/// The string value is too big.
		/// </summary>
		// Token: 0x04000FD3 RID: 4051
		StringValueTooBig,
		/// <summary>
		/// The address is unsupported.
		/// </summary>
		// Token: 0x04000FD4 RID: 4052
		UnsupportedAddress,
		/// <summary>
		/// An unexpected error occured.
		/// </summary>
		// Token: 0x04000FD5 RID: 4053
		UnexpectedError,
		/// <summary>
		/// The rule is not supported.
		/// </summary>
		// Token: 0x04000FD6 RID: 4054
		UnsupportedRule
	}
}
