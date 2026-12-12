using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the available properties of a rule. 
	/// </summary>
	// Token: 0x02000235 RID: 565
	public enum RuleProperty
	{
		/// <summary>
		/// The RuleId property of a rule.
		/// </summary>
		// Token: 0x04000F63 RID: 3939
		[EwsEnum("RuleId")]
		RuleId,
		/// <summary>
		/// The DisplayName property of a rule.
		/// </summary>
		// Token: 0x04000F64 RID: 3940
		[EwsEnum("DisplayName")]
		DisplayName,
		/// <summary>
		/// The Priority property of a rule.
		/// </summary>
		// Token: 0x04000F65 RID: 3941
		[EwsEnum("Priority")]
		Priority,
		/// <summary>
		/// The IsNotSupported property of a rule.
		/// </summary>
		// Token: 0x04000F66 RID: 3942
		[EwsEnum("IsNotSupported")]
		IsNotSupported,
		/// <summary>
		/// The Actions property of a rule.
		/// </summary>
		// Token: 0x04000F67 RID: 3943
		[EwsEnum("Actions")]
		Actions,
		/// <summary>
		/// The Categories property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F68 RID: 3944
		[EwsEnum("Condition:Categories")]
		ConditionCategories,
		/// <summary>
		/// The ContainsBodyStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F69 RID: 3945
		[EwsEnum("Condition:ContainsBodyStrings")]
		ConditionContainsBodyStrings,
		/// <summary>
		/// The ContainsHeaderStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6A RID: 3946
		[EwsEnum("Condition:ContainsHeaderStrings")]
		ConditionContainsHeaderStrings,
		/// <summary>
		/// The ContainsRecipientStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6B RID: 3947
		[EwsEnum("Condition:ContainsRecipientStrings")]
		ConditionContainsRecipientStrings,
		/// <summary>
		/// The ContainsSenderStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6C RID: 3948
		[EwsEnum("Condition:ContainsSenderStrings")]
		ConditionContainsSenderStrings,
		/// <summary>
		/// The ContainsSubjectOrBodyStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6D RID: 3949
		[EwsEnum("Condition:ContainsSubjectOrBodyStrings")]
		ConditionContainsSubjectOrBodyStrings,
		/// <summary>
		/// The ContainsSubjectStrings property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6E RID: 3950
		[EwsEnum("Condition:ContainsSubjectStrings")]
		ConditionContainsSubjectStrings,
		/// <summary>
		/// The FlaggedForAction property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F6F RID: 3951
		[EwsEnum("Condition:FlaggedForAction")]
		ConditionFlaggedForAction,
		/// <summary>
		/// The FromAddresses property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F70 RID: 3952
		[EwsEnum("Condition:FromAddresses")]
		ConditionFromAddresses,
		/// <summary>
		/// The FromConnectedAccounts property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F71 RID: 3953
		[EwsEnum("Condition:FromConnectedAccounts")]
		ConditionFromConnectedAccounts,
		/// <summary>
		/// The HasAttachments property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F72 RID: 3954
		[EwsEnum("Condition:HasAttachments")]
		ConditionHasAttachments,
		/// <summary>
		/// The Importance property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F73 RID: 3955
		[EwsEnum("Condition:Importance")]
		ConditionImportance,
		/// <summary>
		/// The IsApprovalRequest property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F74 RID: 3956
		[EwsEnum("Condition:IsApprovalRequest")]
		ConditionIsApprovalRequest,
		/// <summary>
		/// The IsAutomaticForward property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F75 RID: 3957
		[EwsEnum("Condition:IsAutomaticForward")]
		ConditionIsAutomaticForward,
		/// <summary>
		/// The IsAutomaticReply property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F76 RID: 3958
		[EwsEnum("Condition:IsAutomaticReply")]
		ConditionIsAutomaticReply,
		/// <summary>
		/// The IsEncrypted property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F77 RID: 3959
		[EwsEnum("Condition:IsEncrypted")]
		ConditionIsEncrypted,
		/// <summary>
		/// The IsMeetingRequest property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F78 RID: 3960
		[EwsEnum("Condition:IsMeetingRequest")]
		ConditionIsMeetingRequest,
		/// <summary>
		/// The IsMeetingResponse property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F79 RID: 3961
		[EwsEnum("Condition:IsMeetingResponse")]
		ConditionIsMeetingResponse,
		/// <summary>
		/// The IsNonDeliveryReport property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7A RID: 3962
		[EwsEnum("Condition:IsNDR")]
		ConditionIsNonDeliveryReport,
		/// <summary>
		/// The IsPermissionControlled property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7B RID: 3963
		[EwsEnum("Condition:IsPermissionControlled")]
		ConditionIsPermissionControlled,
		/// <summary>
		/// The IsRead property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7C RID: 3964
		[EwsEnum("Condition:IsRead")]
		ConditionIsRead,
		/// <summary>
		/// The IsSigned property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7D RID: 3965
		[EwsEnum("Condition:IsSigned")]
		ConditionIsSigned,
		/// <summary>
		/// The IsVoicemail property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7E RID: 3966
		[EwsEnum("Condition:IsVoicemail")]
		ConditionIsVoicemail,
		/// <summary>
		/// The IsReadReceipt property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F7F RID: 3967
		[EwsEnum("Condition:IsReadReceipt")]
		ConditionIsReadReceipt,
		/// <summary>
		/// The ItemClasses property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F80 RID: 3968
		[EwsEnum("Condition:ItemClasses")]
		ConditionItemClasses,
		/// <summary>
		/// The MessageClassifications property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F81 RID: 3969
		[EwsEnum("Condition:MessageClassifications")]
		ConditionMessageClassifications,
		/// <summary>
		/// The NotSentToMe property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F82 RID: 3970
		[EwsEnum("Condition:NotSentToMe")]
		ConditionNotSentToMe,
		/// <summary>
		/// The SentCcMe property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F83 RID: 3971
		[EwsEnum("Condition:SentCcMe")]
		ConditionSentCcMe,
		/// <summary>
		/// The SentOnlyToMe property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F84 RID: 3972
		[EwsEnum("Condition:SentOnlyToMe")]
		ConditionSentOnlyToMe,
		/// <summary>
		/// The SentToAddresses property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F85 RID: 3973
		[EwsEnum("Condition:SentToAddresses")]
		ConditionSentToAddresses,
		/// <summary>
		/// The SentToMe property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F86 RID: 3974
		[EwsEnum("Condition:SentToMe")]
		ConditionSentToMe,
		/// <summary>
		/// The SentToOrCcMe property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F87 RID: 3975
		[EwsEnum("Condition:SentToOrCcMe")]
		ConditionSentToOrCcMe,
		/// <summary>
		/// The Sensitivity property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F88 RID: 3976
		[EwsEnum("Condition:Sensitivity")]
		ConditionSensitivity,
		/// <summary>
		/// The WithinDateRange property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F89 RID: 3977
		[EwsEnum("Condition:WithinDateRange")]
		ConditionWithinDateRange,
		/// <summary>
		/// The WithinSizeRange property of a rule's set of conditions.
		/// </summary>
		// Token: 0x04000F8A RID: 3978
		[EwsEnum("Condition:WithinSizeRange")]
		ConditionWithinSizeRange,
		/// <summary>
		/// The Categories property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F8B RID: 3979
		[EwsEnum("Exception:Categories")]
		ExceptionCategories,
		/// <summary>
		/// The ContainsBodyStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F8C RID: 3980
		[EwsEnum("Exception:ContainsBodyStrings")]
		ExceptionContainsBodyStrings,
		/// <summary>
		/// The ContainsHeaderStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F8D RID: 3981
		[EwsEnum("Exception:ContainsHeaderStrings")]
		ExceptionContainsHeaderStrings,
		/// <summary>
		/// The ContainsRecipientStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F8E RID: 3982
		[EwsEnum("Exception:ContainsRecipientStrings")]
		ExceptionContainsRecipientStrings,
		/// <summary>
		/// The ContainsSenderStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F8F RID: 3983
		[EwsEnum("Exception:ContainsSenderStrings")]
		ExceptionContainsSenderStrings,
		/// <summary>
		/// The ContainsSubjectOrBodyStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F90 RID: 3984
		[EwsEnum("Exception:ContainsSubjectOrBodyStrings")]
		ExceptionContainsSubjectOrBodyStrings,
		/// <summary>
		/// The ContainsSubjectStrings property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F91 RID: 3985
		[EwsEnum("Exception:ContainsSubjectStrings")]
		ExceptionContainsSubjectStrings,
		/// <summary>
		/// The FlaggedForAction property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F92 RID: 3986
		[EwsEnum("Exception:FlaggedForAction")]
		ExceptionFlaggedForAction,
		/// <summary>
		/// The FromAddresses property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F93 RID: 3987
		[EwsEnum("Exception:FromAddresses")]
		ExceptionFromAddresses,
		/// <summary>
		/// The FromConnectedAccounts property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F94 RID: 3988
		[EwsEnum("Exception:FromConnectedAccounts")]
		ExceptionFromConnectedAccounts,
		/// <summary>
		/// The HasAttachments property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F95 RID: 3989
		[EwsEnum("Exception:HasAttachments")]
		ExceptionHasAttachments,
		/// <summary>
		/// The Importance property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F96 RID: 3990
		[EwsEnum("Exception:Importance")]
		ExceptionImportance,
		/// <summary>
		/// The IsApprovalRequest property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F97 RID: 3991
		[EwsEnum("Exception:IsApprovalRequest")]
		ExceptionIsApprovalRequest,
		/// <summary>
		/// The IsAutomaticForward property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F98 RID: 3992
		[EwsEnum("Exception:IsAutomaticForward")]
		ExceptionIsAutomaticForward,
		/// <summary>
		/// The IsAutomaticReply property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F99 RID: 3993
		[EwsEnum("Exception:IsAutomaticReply")]
		ExceptionIsAutomaticReply,
		/// <summary>
		/// The IsEncrypted property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9A RID: 3994
		[EwsEnum("Exception:IsEncrypted")]
		ExceptionIsEncrypted,
		/// <summary>
		/// The IsMeetingRequest property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9B RID: 3995
		[EwsEnum("Exception:IsMeetingRequest")]
		ExceptionIsMeetingRequest,
		/// <summary>
		/// The IsMeetingResponse property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9C RID: 3996
		[EwsEnum("Exception:IsMeetingResponse")]
		ExceptionIsMeetingResponse,
		/// <summary>
		/// The IsNonDeliveryReport property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9D RID: 3997
		[EwsEnum("Exception:IsNDR")]
		ExceptionIsNonDeliveryReport,
		/// <summary>
		/// The IsPermissionControlled property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9E RID: 3998
		[EwsEnum("Exception:IsPermissionControlled")]
		ExceptionIsPermissionControlled,
		/// <summary>
		/// The IsRead property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000F9F RID: 3999
		[EwsEnum("Exception:IsRead")]
		ExceptionIsRead,
		/// <summary>
		/// The IsSigned property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA0 RID: 4000
		[EwsEnum("Exception:IsSigned")]
		ExceptionIsSigned,
		/// <summary>
		/// The IsVoicemail property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA1 RID: 4001
		[EwsEnum("Exception:IsVoicemail")]
		ExceptionIsVoicemail,
		/// <summary>
		/// The ItemClasses property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA2 RID: 4002
		[EwsEnum("Exception:ItemClasses")]
		ExceptionItemClasses,
		/// <summary>
		/// The MessageClassifications property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA3 RID: 4003
		[EwsEnum("Exception:MessageClassifications")]
		ExceptionMessageClassifications,
		/// <summary>
		/// The NotSentToMe property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA4 RID: 4004
		[EwsEnum("Exception:NotSentToMe")]
		ExceptionNotSentToMe,
		/// <summary>
		/// The SentCcMe property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA5 RID: 4005
		[EwsEnum("Exception:SentCcMe")]
		ExceptionSentCcMe,
		/// <summary>
		/// The SentOnlyToMe property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA6 RID: 4006
		[EwsEnum("Exception:SentOnlyToMe")]
		ExceptionSentOnlyToMe,
		/// <summary>
		/// The SentToAddresses property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA7 RID: 4007
		[EwsEnum("Exception:SentToAddresses")]
		ExceptionSentToAddresses,
		/// <summary>
		/// The SentToMe property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA8 RID: 4008
		[EwsEnum("Exception:SentToMe")]
		ExceptionSentToMe,
		/// <summary>
		/// The SentToOrCcMe property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FA9 RID: 4009
		[EwsEnum("Exception:SentToOrCcMe")]
		ExceptionSentToOrCcMe,
		/// <summary>
		/// The Sensitivity property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FAA RID: 4010
		[EwsEnum("Exception:Sensitivity")]
		ExceptionSensitivity,
		/// <summary>
		/// The WithinDateRange property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FAB RID: 4011
		[EwsEnum("Exception:WithinDateRange")]
		ExceptionWithinDateRange,
		/// <summary>
		/// The WithinSizeRange property of a rule's set of exceptions.
		/// </summary>
		// Token: 0x04000FAC RID: 4012
		[EwsEnum("Exception:WithinSizeRange")]
		ExceptionWithinSizeRange,
		/// <summary>
		/// The Categories property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FAD RID: 4013
		[EwsEnum("Action:Categories")]
		ActionCategories,
		/// <summary>
		/// The CopyToFolder property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FAE RID: 4014
		[EwsEnum("Action:CopyToFolder")]
		ActionCopyToFolder,
		/// <summary>
		/// The Delete property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FAF RID: 4015
		[EwsEnum("Action:Delete")]
		ActionDelete,
		/// <summary>
		/// The ForwardAsAttachmentToRecipients property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB0 RID: 4016
		[EwsEnum("Action:ForwardAsAttachmentToRecipients")]
		ActionForwardAsAttachmentToRecipients,
		/// <summary>
		/// The ForwardToRecipients property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB1 RID: 4017
		[EwsEnum("Action:ForwardToRecipients")]
		ActionForwardToRecipients,
		/// <summary>
		/// The Importance property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB2 RID: 4018
		[EwsEnum("Action:Importance")]
		ActionImportance,
		/// <summary>
		/// The MarkAsRead property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB3 RID: 4019
		[EwsEnum("Action:MarkAsRead")]
		ActionMarkAsRead,
		/// <summary>
		/// The MoveToFolder property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB4 RID: 4020
		[EwsEnum("Action:MoveToFolder")]
		ActionMoveToFolder,
		/// <summary>
		/// The PermanentDelete property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB5 RID: 4021
		[EwsEnum("Action:PermanentDelete")]
		ActionPermanentDelete,
		/// <summary>
		/// The RedirectToRecipients property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB6 RID: 4022
		[EwsEnum("Action:RedirectToRecipients")]
		ActionRedirectToRecipients,
		/// <summary>
		/// The SendSMSAlertToRecipients property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB7 RID: 4023
		[EwsEnum("Action:SendSMSAlertToRecipients")]
		ActionSendSMSAlertToRecipients,
		/// <summary>
		/// The ServerReplyWithMessage property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB8 RID: 4024
		[EwsEnum("Action:ServerReplyWithMessage")]
		ActionServerReplyWithMessage,
		/// <summary>
		/// The StopProcessingRules property in a rule's set of actions.
		/// </summary>
		// Token: 0x04000FB9 RID: 4025
		[EwsEnum("Action:StopProcessingRules")]
		ActionStopProcessingRules,
		/// <summary>
		/// The IsEnabled property of a rule, indicating if the rule is enabled.
		/// </summary>
		// Token: 0x04000FBA RID: 4026
		[EwsEnum("IsEnabled")]
		IsEnabled,
		/// <summary>
		/// The IsInError property of a rule, indicating if the rule is in error.
		/// </summary>
		// Token: 0x04000FBB RID: 4027
		[EwsEnum("IsInError")]
		IsInError,
		/// <summary>
		/// The Conditions property of a rule, contains all conditions of the rule.
		/// </summary>
		// Token: 0x04000FBC RID: 4028
		[EwsEnum("Conditions")]
		Conditions,
		/// <summary>
		/// The Exceptions property of a rule, contains all exceptions of the rule.
		/// </summary>
		// Token: 0x04000FBD RID: 4029
		[EwsEnum("Exceptions")]
		Exceptions
	}
}
