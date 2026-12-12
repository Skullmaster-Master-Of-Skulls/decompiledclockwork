using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the error codes that can be returned by the Exchange Web Services.
	/// </summary>
	// Token: 0x0200023F RID: 575
	public enum ServiceError
	{
		/// <summary>
		/// NoError. Indicates that an error has not occurred.
		/// </summary>
		// Token: 0x04000FF8 RID: 4088
		NoError,
		/// <summary>
		/// Access is denied. Check credentials and try again.
		/// </summary>
		// Token: 0x04000FF9 RID: 4089
		ErrorAccessDenied,
		/// <summary>
		/// The impersonation authentication header should not be included.
		/// </summary>
		// Token: 0x04000FFA RID: 4090
		ErrorAccessModeSpecified,
		/// <summary>
		/// Account is disabled. Contact the account administrator.
		/// </summary>
		// Token: 0x04000FFB RID: 4091
		ErrorAccountDisabled,
		/// <summary>
		/// Failed to add one or more delegates.
		/// </summary>
		// Token: 0x04000FFC RID: 4092
		ErrorAddDelegatesFailed,
		/// <summary>
		/// ErrorAddressSpaceNotFound
		/// </summary>
		// Token: 0x04000FFD RID: 4093
		ErrorAddressSpaceNotFound,
		/// <summary>
		/// Active Directory operation did not succeed. Try again later.
		/// </summary>
		// Token: 0x04000FFE RID: 4094
		ErrorADOperation,
		/// <summary>
		/// Invalid search criteria.
		/// </summary>
		// Token: 0x04000FFF RID: 4095
		ErrorADSessionFilter,
		/// <summary>
		/// Active Directory is unavailable. Try again later.
		/// </summary>
		// Token: 0x04001000 RID: 4096
		ErrorADUnavailable,
		/// <summary>
		/// AffectedTaskOccurrences attribute is required for Task items.
		/// </summary>
		// Token: 0x04001001 RID: 4097
		ErrorAffectedTaskOccurrencesRequired,
		/// <summary>
		/// The conversation action alwayscategorize or alwaysmove or alwaysdelete has failed.
		/// </summary>
		// Token: 0x04001002 RID: 4098
		ErrorApplyConversationActionFailed,
		/// <summary>
		/// Archive mailbox not enabled
		/// </summary>
		// Token: 0x04001003 RID: 4099
		ErrorArchiveMailboxNotEnabled,
		/// <summary>
		/// Unable to create the folder in archive mailbox to which the items will be archived
		/// </summary>
		// Token: 0x04001004 RID: 4100
		ErrorArchiveFolderPathCreation,
		/// <summary>
		/// Unable to discover archive mailbox
		/// </summary>
		// Token: 0x04001005 RID: 4101
		ErrorArchiveMailboxServiceDiscoveryFailed,
		/// <summary>
		/// The item has attachment at more than the maximum supported nest level.
		/// </summary>
		// Token: 0x04001006 RID: 4102
		ErrorAttachmentNestLevelLimitExceeded,
		/// <summary>
		/// The file attachment exceeds the maximum supported size.
		/// </summary>
		// Token: 0x04001007 RID: 4103
		ErrorAttachmentSizeLimitExceeded,
		/// <summary>
		/// ErrorAutoDiscoverFailed
		/// </summary>
		// Token: 0x04001008 RID: 4104
		ErrorAutoDiscoverFailed,
		/// <summary>
		/// ErrorAvailabilityConfigNotFound
		/// </summary>
		// Token: 0x04001009 RID: 4105
		ErrorAvailabilityConfigNotFound,
		/// <summary>
		/// Item was not processed as a result of a previous error.
		/// </summary>
		// Token: 0x0400100A RID: 4106
		ErrorBatchProcessingStopped,
		/// <summary>
		/// Can not move or copy a calendar occurrence.
		/// </summary>
		// Token: 0x0400100B RID: 4107
		ErrorCalendarCannotMoveOrCopyOccurrence,
		/// <summary>
		/// Cannot update calendar item that has already been deleted.
		/// </summary>
		// Token: 0x0400100C RID: 4108
		ErrorCalendarCannotUpdateDeletedItem,
		/// <summary>
		/// The Id specified does not represent an occurrence.
		/// </summary>
		// Token: 0x0400100D RID: 4109
		ErrorCalendarCannotUseIdForOccurrenceId,
		/// <summary>
		/// The specified Id does not represent a recurring master item.
		/// </summary>
		// Token: 0x0400100E RID: 4110
		ErrorCalendarCannotUseIdForRecurringMasterId,
		/// <summary>
		/// Calendar item duration is too long.
		/// </summary>
		// Token: 0x0400100F RID: 4111
		ErrorCalendarDurationIsTooLong,
		/// <summary>
		/// EndDate is earlier than StartDate
		/// </summary>
		// Token: 0x04001010 RID: 4112
		ErrorCalendarEndDateIsEarlierThanStartDate,
		/// <summary>
		/// Cannot request CalendarView for the folder.
		/// </summary>
		// Token: 0x04001011 RID: 4113
		ErrorCalendarFolderIsInvalidForCalendarView,
		/// <summary>
		/// Attribute has an invalid value.
		/// </summary>
		// Token: 0x04001012 RID: 4114
		ErrorCalendarInvalidAttributeValue,
		/// <summary>
		/// The value of the DaysOfWeek property is not valid for time change pattern of time zone.
		/// </summary>
		// Token: 0x04001013 RID: 4115
		ErrorCalendarInvalidDayForTimeChangePattern,
		/// <summary>
		/// The value of the DaysOfWeek property is invalid for a weekly recurrence.
		/// </summary>
		// Token: 0x04001014 RID: 4116
		ErrorCalendarInvalidDayForWeeklyRecurrence,
		/// <summary>
		/// The property has invalid state.
		/// </summary>
		// Token: 0x04001015 RID: 4117
		ErrorCalendarInvalidPropertyState,
		/// <summary>
		/// The property has an invalid value.
		/// </summary>
		// Token: 0x04001016 RID: 4118
		ErrorCalendarInvalidPropertyValue,
		/// <summary>
		/// The recurrence is invalid.
		/// </summary>
		// Token: 0x04001017 RID: 4119
		ErrorCalendarInvalidRecurrence,
		/// <summary>
		/// TimeZone is invalid.
		/// </summary>
		// Token: 0x04001018 RID: 4120
		ErrorCalendarInvalidTimeZone,
		/// <summary>
		/// A meeting that's been canceled can't be accepted.
		/// </summary>
		// Token: 0x04001019 RID: 4121
		ErrorCalendarIsCancelledForAccept,
		/// <summary>
		/// A canceled meeting can't be declined.
		/// </summary>
		// Token: 0x0400101A RID: 4122
		ErrorCalendarIsCancelledForDecline,
		/// <summary>
		/// A canceled meeting can't be removed.
		/// </summary>
		// Token: 0x0400101B RID: 4123
		ErrorCalendarIsCancelledForRemove,
		/// <summary>
		/// A canceled meeting can't be accepted tentatively.
		/// </summary>
		// Token: 0x0400101C RID: 4124
		ErrorCalendarIsCancelledForTentative,
		/// <summary>
		/// AcceptItem action is invalid for a delegated meeting message.
		/// </summary>
		// Token: 0x0400101D RID: 4125
		ErrorCalendarIsDelegatedForAccept,
		/// <summary>
		/// DeclineItem operation is invalid for a delegated meeting message.
		/// </summary>
		// Token: 0x0400101E RID: 4126
		ErrorCalendarIsDelegatedForDecline,
		/// <summary>
		/// RemoveItem action is invalid for a delegated meeting message.
		/// </summary>
		// Token: 0x0400101F RID: 4127
		ErrorCalendarIsDelegatedForRemove,
		/// <summary>
		/// The TentativelyAcceptItem action isn't valid for a delegated meeting message.
		/// </summary>
		// Token: 0x04001020 RID: 4128
		ErrorCalendarIsDelegatedForTentative,
		/// <summary>
		/// User must be an organizer for CancelCalendarItem action.
		/// </summary>
		// Token: 0x04001021 RID: 4129
		ErrorCalendarIsNotOrganizer,
		/// <summary>
		/// The user is the organizer of this meeting, and cannot, therefore, accept it.
		/// </summary>
		// Token: 0x04001022 RID: 4130
		ErrorCalendarIsOrganizerForAccept,
		/// <summary>
		/// The user is the organizer of this meeting, and cannot, therefore, decline it.
		/// </summary>
		// Token: 0x04001023 RID: 4131
		ErrorCalendarIsOrganizerForDecline,
		/// <summary>
		/// The user is the organizer of this meeting, and cannot, therefore, remove it.
		/// </summary>
		// Token: 0x04001024 RID: 4132
		ErrorCalendarIsOrganizerForRemove,
		/// <summary>
		/// The user is the organizer of this meeting, and therefore can't tentatively accept it.
		/// </summary>
		// Token: 0x04001025 RID: 4133
		ErrorCalendarIsOrganizerForTentative,
		/// <summary>
		/// The meeting request is out of date. The calendar couldn't be updated.
		/// </summary>
		// Token: 0x04001026 RID: 4134
		ErrorCalendarMeetingRequestIsOutOfDate,
		/// <summary>
		/// Occurrence index is out of recurrence range.
		/// </summary>
		// Token: 0x04001027 RID: 4135
		ErrorCalendarOccurrenceIndexIsOutOfRecurrenceRange,
		/// <summary>
		/// Occurrence with this index was previously deleted from the recurrence.
		/// </summary>
		// Token: 0x04001028 RID: 4136
		ErrorCalendarOccurrenceIsDeletedFromRecurrence,
		/// <summary>
		/// The calendar property falls out of valid range.
		/// </summary>
		// Token: 0x04001029 RID: 4137
		ErrorCalendarOutOfRange,
		/// <summary>
		/// The specified view range exceeds the maximum range of two years.
		/// </summary>
		// Token: 0x0400102A RID: 4138
		ErrorCalendarViewRangeTooBig,
		/// <summary>
		/// Failed to get valid Active Directory information for the calling account. Confirm that it
		/// is a valid Active Directory account.
		/// </summary>
		// Token: 0x0400102B RID: 4139
		ErrorCallerIsInvalidADAccount,
		/// <summary>
		/// Cannot archive items in Calendar, contact to task folders
		/// </summary>
		// Token: 0x0400102C RID: 4140
		ErrorCannotArchiveCalendarContactTaskFolderException,
		/// <summary>
		/// Cannot archive items in archive mailboxes
		/// </summary>
		// Token: 0x0400102D RID: 4141
		ErrorCannotArchiveItemsInArchiveMailbox,
		/// <summary>
		/// Cannot archive items in public folders
		/// </summary>
		// Token: 0x0400102E RID: 4142
		ErrorCannotArchiveItemsInPublicFolders,
		/// <summary>
		/// Cannot create a calendar item in a non-calendar folder.
		/// </summary>
		// Token: 0x0400102F RID: 4143
		ErrorCannotCreateCalendarItemInNonCalendarFolder,
		/// <summary>
		/// Cannot create a contact in a non-contact folder.
		/// </summary>
		// Token: 0x04001030 RID: 4144
		ErrorCannotCreateContactInNonContactFolder,
		/// <summary>
		/// Cannot create a post item in a folder that is not a mail folder.
		/// </summary>
		// Token: 0x04001031 RID: 4145
		ErrorCannotCreatePostItemInNonMailFolder,
		/// <summary>
		/// Cannot create a task in a non-task Folder.
		/// </summary>
		// Token: 0x04001032 RID: 4146
		ErrorCannotCreateTaskInNonTaskFolder,
		/// <summary>
		/// Object cannot be deleted.
		/// </summary>
		// Token: 0x04001033 RID: 4147
		ErrorCannotDeleteObject,
		/// <summary>
		/// Deleting a task occurrence is not permitted on non-recurring tasks, on the last
		/// occurrence of a recurring task or on a regenerating task.
		/// </summary>
		// Token: 0x04001034 RID: 4148
		ErrorCannotDeleteTaskOccurrence,
		/// <summary>
		/// Mandatory extensions cannot be disabled by end users
		/// </summary>
		// Token: 0x04001035 RID: 4149
		ErrorCannotDisableMandatoryExtension,
		/// <summary>
		/// Folder cannot be emptied.
		/// </summary>
		// Token: 0x04001036 RID: 4150
		ErrorCannotEmptyFolder,
		/// <summary>
		/// Cannot get external ECP URL. This might happen if external ECP URL isn't configured
		/// </summary>
		// Token: 0x04001037 RID: 4151
		ErrorCannotGetExternalEcpUrl,
		/// <summary>
		/// Unable to read the folder path for the source folder while archiving items
		/// </summary>
		// Token: 0x04001038 RID: 4152
		ErrorCannotGetSourceFolderPath,
		/// <summary>
		/// The attachment could not be opened.
		/// </summary>
		// Token: 0x04001039 RID: 4153
		ErrorCannotOpenFileAttachment,
		/// <summary>
		/// Expected a PermissionSet but received a CalendarPermissionSet.
		/// </summary>
		// Token: 0x0400103A RID: 4154
		ErrorCannotSetCalendarPermissionOnNonCalendarFolder,
		/// <summary>
		/// Expected a CalendarPermissionSet but received a PermissionSet.
		/// </summary>
		// Token: 0x0400103B RID: 4155
		ErrorCannotSetNonCalendarPermissionOnCalendarFolder,
		/// <summary>
		/// Cannot set UnknownEntries on a PermissionSet or CalendarPermissionSet.
		/// </summary>
		// Token: 0x0400103C RID: 4156
		ErrorCannotSetPermissionUnknownEntries,
		/// <summary>
		/// Cannot specify search folders as source folders while archiving items
		/// </summary>
		// Token: 0x0400103D RID: 4157
		ErrorCannotSpecifySearchFolderAsSourceFolder,
		/// <summary>
		/// Expected an item Id but received a folder Id.
		/// </summary>
		// Token: 0x0400103E RID: 4158
		ErrorCannotUseFolderIdForItemId,
		/// <summary>
		/// Expected a folder Id but received an item Id.
		/// </summary>
		// Token: 0x0400103F RID: 4159
		ErrorCannotUseItemIdForFolderId,
		/// <summary>
		/// ChangeKey is required if overriding automatic conflict resolution.
		/// </summary>
		// Token: 0x04001040 RID: 4160
		ErrorChangeKeyRequired,
		/// <summary>
		/// ChangeKey is required for this operation.
		/// </summary>
		// Token: 0x04001041 RID: 4161
		ErrorChangeKeyRequiredForWriteOperations,
		/// <summary>
		/// ErrorClientDisconnected
		/// </summary>
		// Token: 0x04001042 RID: 4162
		ErrorClientDisconnected,
		/// <summary>
		/// Connection did not succeed. Try again later.
		/// </summary>
		// Token: 0x04001043 RID: 4163
		ErrorConnectionFailed,
		/// <summary>
		/// The Contains filter can only be used for string properties.
		/// </summary>
		// Token: 0x04001044 RID: 4164
		ErrorContainsFilterWrongType,
		/// <summary>
		/// Content conversion failed.
		/// </summary>
		// Token: 0x04001045 RID: 4165
		ErrorContentConversionFailed,
		/// <summary>
		/// Data is corrupt.
		/// </summary>
		// Token: 0x04001046 RID: 4166
		ErrorCorruptData,
		/// <summary>
		/// Unable to create item. The user account does not have the right to create items.
		/// </summary>
		// Token: 0x04001047 RID: 4167
		ErrorCreateItemAccessDenied,
		/// <summary>
		/// Failed to create one or more of the specified managed folders.
		/// </summary>
		// Token: 0x04001048 RID: 4168
		ErrorCreateManagedFolderPartialCompletion,
		/// <summary>
		/// Unable to create subfolder. The user account does not have the right to create
		/// subfolders.
		/// </summary>
		// Token: 0x04001049 RID: 4169
		ErrorCreateSubfolderAccessDenied,
		/// <summary>
		/// Move and Copy operations across mailbox boundaries are not permitted.
		/// </summary>
		// Token: 0x0400104A RID: 4170
		ErrorCrossMailboxMoveCopy,
		/// <summary>
		/// This request isn't allowed because the Client Access server that's servicing the request
		/// is in a different site than the requested resource. Use Autodiscover to find the correct
		/// URL for accessing the specified resource.
		/// </summary>
		// Token: 0x0400104B RID: 4171
		ErrorCrossSiteRequest,
		/// <summary>
		/// Property exceeds the maximum supported size.
		/// </summary>
		// Token: 0x0400104C RID: 4172
		ErrorDataSizeLimitExceeded,
		/// <summary>
		/// Invalid data source operation.
		/// </summary>
		// Token: 0x0400104D RID: 4173
		ErrorDataSourceOperation,
		/// <summary>
		/// The user is already a delegate for the mailbox.
		/// </summary>
		// Token: 0x0400104E RID: 4174
		ErrorDelegateAlreadyExists,
		/// <summary>
		/// This is an invalid operation. Cannot add owner as delegate.
		/// </summary>
		// Token: 0x0400104F RID: 4175
		ErrorDelegateCannotAddOwner,
		/// <summary>
		/// Delegate is not configured properly.
		/// </summary>
		// Token: 0x04001050 RID: 4176
		ErrorDelegateMissingConfiguration,
		/// <summary>
		/// The delegate does not map to a user in the Active Directory.
		/// </summary>
		// Token: 0x04001051 RID: 4177
		ErrorDelegateNoUser,
		/// <summary>
		/// Cannot add the delegate user. Failed to validate the changes.
		/// </summary>
		// Token: 0x04001052 RID: 4178
		ErrorDelegateValidationFailed,
		/// <summary>
		/// Distinguished folders cannot be deleted.
		/// </summary>
		// Token: 0x04001053 RID: 4179
		ErrorDeleteDistinguishedFolder,
		/// <summary>
		/// The deletion failed.
		/// </summary>
		// Token: 0x04001054 RID: 4180
		ErrorDeleteItemsFailed,
		/// <summary>
		/// DistinguishedUser should not be specified for a Delegate User.
		/// </summary>
		// Token: 0x04001055 RID: 4181
		ErrorDistinguishedUserNotSupported,
		/// <summary>
		/// The group member doesn't exist.
		/// </summary>
		// Token: 0x04001056 RID: 4182
		ErrorDistributionListMemberNotExist,
		/// <summary>
		/// The specified list of managed folder names contains duplicate entries.
		/// </summary>
		// Token: 0x04001057 RID: 4183
		ErrorDuplicateInputFolderNames,
		/// <summary>
		/// A duplicate exchange legacy DN.
		/// </summary>
		// Token: 0x04001058 RID: 4184
		ErrorDuplicateLegacyDistinguishedName,
		/// <summary>
		/// A duplicate SOAP header was received.
		/// </summary>
		// Token: 0x04001059 RID: 4185
		ErrorDuplicateSOAPHeader,
		/// <summary>
		/// The specified permission set contains duplicate UserIds.
		/// </summary>
		// Token: 0x0400105A RID: 4186
		ErrorDuplicateUserIdsSpecified,
		/// <summary>
		/// The email address associated with a folder Id does not match the mailbox you are
		/// operating on.
		/// </summary>
		// Token: 0x0400105B RID: 4187
		ErrorEmailAddressMismatch,
		/// <summary>
		/// The watermark used for creating this subscription was not found.
		/// </summary>
		// Token: 0x0400105C RID: 4188
		ErrorEventNotFound,
		/// <summary>
		/// You have exceeded the available concurrent connections for your account.  Try again once
		/// your other requests have completed.
		/// </summary>
		// Token: 0x0400105D RID: 4189
		ErrorExceededConnectionCount,
		/// <summary>
		/// You have exceeded the maximum number of objects that can be returned for the find
		/// operation. Use paging to reduce the result size and try your request again.
		/// </summary>
		// Token: 0x0400105E RID: 4190
		ErrorExceededFindCountLimit,
		/// <summary>
		/// You have exceeded the available subscriptions for your account.  Remove unnecessary
		/// subscriptions and try your request again.
		/// </summary>
		// Token: 0x0400105F RID: 4191
		ErrorExceededSubscriptionCount,
		/// <summary>
		/// Subscription information is not available. Subscription is expired.
		/// </summary>
		// Token: 0x04001060 RID: 4192
		ErrorExpiredSubscription,
		/// <summary>
		/// Extension with id specified was not found
		/// </summary>
		// Token: 0x04001061 RID: 4193
		ErrorExtensionNotFound,
		/// <summary>
		/// The folder is corrupt.
		/// </summary>
		// Token: 0x04001062 RID: 4194
		ErrorFolderCorrupt,
		/// <summary>
		/// A folder with the specified name already exists.
		/// </summary>
		// Token: 0x04001063 RID: 4195
		ErrorFolderExists,
		/// <summary>
		/// The specified folder could not be found in the store.
		/// </summary>
		// Token: 0x04001064 RID: 4196
		ErrorFolderNotFound,
		/// <summary>
		/// ErrorFolderPropertRequestFailed
		/// </summary>
		// Token: 0x04001065 RID: 4197
		ErrorFolderPropertRequestFailed,
		/// <summary>
		/// The folder save operation did not succeed.
		/// </summary>
		// Token: 0x04001066 RID: 4198
		ErrorFolderSave,
		/// <summary>
		/// The save operation failed or partially succeeded.
		/// </summary>
		// Token: 0x04001067 RID: 4199
		ErrorFolderSaveFailed,
		/// <summary>
		/// The folder save operation failed due to invalid property values.
		/// </summary>
		// Token: 0x04001068 RID: 4200
		ErrorFolderSavePropertyError,
		/// <summary>
		/// ErrorFreeBusyDLLimitReached
		/// </summary>
		// Token: 0x04001069 RID: 4201
		ErrorFreeBusyDLLimitReached,
		/// <summary>
		/// ErrorFreeBusyGenerationFailed
		/// </summary>
		// Token: 0x0400106A RID: 4202
		ErrorFreeBusyGenerationFailed,
		/// <summary>
		/// ErrorGetServerSecurityDescriptorFailed
		/// </summary>
		// Token: 0x0400106B RID: 4203
		ErrorGetServerSecurityDescriptorFailed,
		/// <summary>
		/// ErrorImContactLimitReached
		/// </summary>
		// Token: 0x0400106C RID: 4204
		ErrorImContactLimitReached,
		/// <summary>
		/// ErrorImGroupDisplayNameAlreadyExists
		/// </summary>
		// Token: 0x0400106D RID: 4205
		ErrorImGroupDisplayNameAlreadyExists,
		/// <summary>
		/// ErrorImGroupLimitReached
		/// </summary>
		// Token: 0x0400106E RID: 4206
		ErrorImGroupLimitReached,
		/// <summary>
		/// The account does not have permission to impersonate the requested user.
		/// </summary>
		// Token: 0x0400106F RID: 4207
		ErrorImpersonateUserDenied,
		/// <summary>
		/// ErrorImpersonationDenied
		/// </summary>
		// Token: 0x04001070 RID: 4208
		ErrorImpersonationDenied,
		/// <summary>
		/// Impersonation failed.
		/// </summary>
		// Token: 0x04001071 RID: 4209
		ErrorImpersonationFailed,
		/// <summary>
		/// ErrorInboxRulesValidationError
		/// </summary>
		// Token: 0x04001072 RID: 4210
		ErrorInboxRulesValidationError,
		/// <summary>
		/// The request is valid but does not specify the correct server version in the
		/// RequestServerVersion SOAP header.  Ensure that the RequestServerVersion SOAP header is
		/// set with the correct RequestServerVersionValue.
		/// </summary>
		// Token: 0x04001073 RID: 4211
		ErrorIncorrectSchemaVersion,
		/// <summary>
		/// An object within a change description must contain one and only one property to modify.
		/// </summary>
		// Token: 0x04001074 RID: 4212
		ErrorIncorrectUpdatePropertyCount,
		/// <summary>
		/// ErrorIndividualMailboxLimitReached
		/// </summary>
		// Token: 0x04001075 RID: 4213
		ErrorIndividualMailboxLimitReached,
		/// <summary>
		/// Resources are unavailable. Try again later.
		/// </summary>
		// Token: 0x04001076 RID: 4214
		ErrorInsufficientResources,
		/// <summary>
		/// An internal server error occurred. The operation failed.
		/// </summary>
		// Token: 0x04001077 RID: 4215
		ErrorInternalServerError,
		/// <summary>
		/// An internal server error occurred. Try again later.
		/// </summary>
		// Token: 0x04001078 RID: 4216
		ErrorInternalServerTransientError,
		/// <summary>
		/// ErrorInvalidAccessLevel
		/// </summary>
		// Token: 0x04001079 RID: 4217
		ErrorInvalidAccessLevel,
		/// <summary>
		/// ErrorInvalidArgument
		/// </summary>
		// Token: 0x0400107A RID: 4218
		ErrorInvalidArgument,
		/// <summary>
		/// The specified attachment Id is invalid.
		/// </summary>
		// Token: 0x0400107B RID: 4219
		ErrorInvalidAttachmentId,
		/// <summary>
		/// Attachment subfilters must have a single TextFilter therein.
		/// </summary>
		// Token: 0x0400107C RID: 4220
		ErrorInvalidAttachmentSubfilter,
		/// <summary>
		/// Attachment subfilters must have a single TextFilter on the display name only.
		/// </summary>
		// Token: 0x0400107D RID: 4221
		ErrorInvalidAttachmentSubfilterTextFilter,
		/// <summary>
		/// ErrorInvalidAuthorizationContext
		/// </summary>
		// Token: 0x0400107E RID: 4222
		ErrorInvalidAuthorizationContext,
		/// <summary>
		/// The change key is invalid.
		/// </summary>
		// Token: 0x0400107F RID: 4223
		ErrorInvalidChangeKey,
		/// <summary>
		/// ErrorInvalidClientSecurityContext
		/// </summary>
		// Token: 0x04001080 RID: 4224
		ErrorInvalidClientSecurityContext,
		/// <summary>
		/// CompleteDate cannot be set to a date in the future.
		/// </summary>
		// Token: 0x04001081 RID: 4225
		ErrorInvalidCompleteDate,
		/// <summary>
		/// The e-mail address that was supplied isn't valid.
		/// </summary>
		// Token: 0x04001082 RID: 4226
		ErrorInvalidContactEmailAddress,
		/// <summary>
		/// The e-mail index supplied isn't valid.
		/// </summary>
		// Token: 0x04001083 RID: 4227
		ErrorInvalidContactEmailIndex,
		/// <summary>
		/// ErrorInvalidCrossForestCredentials
		/// </summary>
		// Token: 0x04001084 RID: 4228
		ErrorInvalidCrossForestCredentials,
		/// <summary>
		/// Invalid Delegate Folder Permission.
		/// </summary>
		// Token: 0x04001085 RID: 4229
		ErrorInvalidDelegatePermission,
		/// <summary>
		/// One or more UserId parameters are invalid. Make sure that the PrimarySmtpAddress, Sid and
		/// DisplayName properties refer to the same user when specified.
		/// </summary>
		// Token: 0x04001086 RID: 4230
		ErrorInvalidDelegateUserId,
		/// <summary>
		/// An ExchangeImpersonation SOAP header must contain a user principal name, user SID, or
		/// primary SMTP address.
		/// </summary>
		// Token: 0x04001087 RID: 4231
		ErrorInvalidExchangeImpersonationHeaderData,
		/// <summary>
		/// Second operand in Excludes expression must be uint compatible.
		/// </summary>
		// Token: 0x04001088 RID: 4232
		ErrorInvalidExcludesRestriction,
		/// <summary>
		/// FieldURI can only be used in Contains expressions.
		/// </summary>
		// Token: 0x04001089 RID: 4233
		ErrorInvalidExpressionTypeForSubFilter,
		/// <summary>
		/// The extended property attribute combination is invalid.
		/// </summary>
		// Token: 0x0400108A RID: 4234
		ErrorInvalidExtendedProperty,
		/// <summary>
		/// The extended property value is inconsistent with its type.
		/// </summary>
		// Token: 0x0400108B RID: 4235
		ErrorInvalidExtendedPropertyValue,
		/// <summary>
		/// The original sender of the message (initiator field in the sharing metadata) is not
		/// valid.
		/// </summary>
		// Token: 0x0400108C RID: 4236
		ErrorInvalidExternalSharingInitiator,
		/// <summary>
		/// The sharing message is not intended for this caller.
		/// </summary>
		// Token: 0x0400108D RID: 4237
		ErrorInvalidExternalSharingSubscriber,
		/// <summary>
		/// The organization is either not federated, or it's configured incorrectly.
		/// </summary>
		// Token: 0x0400108E RID: 4238
		ErrorInvalidFederatedOrganizationId,
		/// <summary>
		/// Folder Id is invalid.
		/// </summary>
		// Token: 0x0400108F RID: 4239
		ErrorInvalidFolderId,
		/// <summary>
		/// ErrorInvalidFolderTypeForOperation
		/// </summary>
		// Token: 0x04001090 RID: 4240
		ErrorInvalidFolderTypeForOperation,
		/// <summary>
		/// Invalid fractional paging offset values.
		/// </summary>
		// Token: 0x04001091 RID: 4241
		ErrorInvalidFractionalPagingParameters,
		/// <summary>
		/// ErrorInvalidFreeBusyViewType
		/// </summary>
		// Token: 0x04001092 RID: 4242
		ErrorInvalidFreeBusyViewType,
		/// <summary>
		/// Either DataType or SharedFolderId must be specified, but not both.
		/// </summary>
		// Token: 0x04001093 RID: 4243
		ErrorInvalidGetSharingFolderRequest,
		/// <summary>
		/// The Id is invalid.
		/// </summary>
		// Token: 0x04001094 RID: 4244
		ErrorInvalidId,
		/// <summary>
		/// The Im Contact id was invalid.
		/// </summary>
		// Token: 0x04001095 RID: 4245
		ErrorInvalidImContactId,
		/// <summary>
		/// The Im Distribution Group Smtp Address was invalid.
		/// </summary>
		// Token: 0x04001096 RID: 4246
		ErrorInvalidImDistributionGroupSmtpAddress,
		/// <summary>
		/// The Im Contact id was invalid.
		/// </summary>
		// Token: 0x04001097 RID: 4247
		ErrorInvalidImGroupId,
		/// <summary>
		/// Id must be non-empty.
		/// </summary>
		// Token: 0x04001098 RID: 4248
		ErrorInvalidIdEmpty,
		/// <summary>
		/// Id is malformed.
		/// </summary>
		// Token: 0x04001099 RID: 4249
		ErrorInvalidIdMalformed,
		/// <summary>
		/// The EWS Id is in EwsLegacyId format which is not supported by the Exchange version
		/// specified by your request. Please use the ConvertId method to convert from EwsLegacyId 
		/// to EwsId format.
		/// </summary>
		// Token: 0x0400109A RID: 4250
		ErrorInvalidIdMalformedEwsLegacyIdFormat,
		/// <summary>
		/// Moniker exceeded allowable length.
		/// </summary>
		// Token: 0x0400109B RID: 4251
		ErrorInvalidIdMonikerTooLong,
		/// <summary>
		/// The Id does not represent an item attachment.
		/// </summary>
		// Token: 0x0400109C RID: 4252
		ErrorInvalidIdNotAnItemAttachmentId,
		/// <summary>
		/// ResolveNames returned an invalid Id.
		/// </summary>
		// Token: 0x0400109D RID: 4253
		ErrorInvalidIdReturnedByResolveNames,
		/// <summary>
		/// Id exceeded allowable length.
		/// </summary>
		// Token: 0x0400109E RID: 4254
		ErrorInvalidIdStoreObjectIdTooLong,
		/// <summary>
		/// Too many attachment levels.
		/// </summary>
		// Token: 0x0400109F RID: 4255
		ErrorInvalidIdTooManyAttachmentLevels,
		/// <summary>
		/// The Id Xml is invalid.
		/// </summary>
		// Token: 0x040010A0 RID: 4256
		ErrorInvalidIdXml,
		/// <summary>
		/// The specified indexed paging values are invalid.
		/// </summary>
		// Token: 0x040010A1 RID: 4257
		ErrorInvalidIndexedPagingParameters,
		/// <summary>
		/// Only one child node is allowed when setting an Internet Message Header.
		/// </summary>
		// Token: 0x040010A2 RID: 4258
		ErrorInvalidInternetHeaderChildNodes,
		/// <summary>
		/// Item type is invalid for AcceptItem action.
		/// </summary>
		// Token: 0x040010A3 RID: 4259
		ErrorInvalidItemForOperationAcceptItem,
		/// <summary>
		/// Item type is invalid for ArchiveItem action.
		/// </summary>
		// Token: 0x040010A4 RID: 4260
		ErrorInvalidItemForOperationArchiveItem,
		/// <summary>
		/// Item type is invalid for CancelCalendarItem action.
		/// </summary>
		// Token: 0x040010A5 RID: 4261
		ErrorInvalidItemForOperationCancelItem,
		/// <summary>
		/// Item type is invalid for CreateItem operation.
		/// </summary>
		// Token: 0x040010A6 RID: 4262
		ErrorInvalidItemForOperationCreateItem,
		/// <summary>
		/// Item type is invalid for CreateItemAttachment operation.
		/// </summary>
		// Token: 0x040010A7 RID: 4263
		ErrorInvalidItemForOperationCreateItemAttachment,
		/// <summary>
		/// Item type is invalid for DeclineItem operation.
		/// </summary>
		// Token: 0x040010A8 RID: 4264
		ErrorInvalidItemForOperationDeclineItem,
		/// <summary>
		/// ExpandDL operation does not support this item type.
		/// </summary>
		// Token: 0x040010A9 RID: 4265
		ErrorInvalidItemForOperationExpandDL,
		/// <summary>
		/// Item type is invalid for RemoveItem operation.
		/// </summary>
		// Token: 0x040010AA RID: 4266
		ErrorInvalidItemForOperationRemoveItem,
		/// <summary>
		/// Item type is invalid for SendItem operation.
		/// </summary>
		// Token: 0x040010AB RID: 4267
		ErrorInvalidItemForOperationSendItem,
		/// <summary>
		/// The item of this type is invalid for TentativelyAcceptItem action.
		/// </summary>
		// Token: 0x040010AC RID: 4268
		ErrorInvalidItemForOperationTentative,
		/// <summary>
		/// The logon type isn't valid.
		/// </summary>
		// Token: 0x040010AD RID: 4269
		ErrorInvalidLogonType,
		/// <summary>
		/// Mailbox is invalid. Verify the specified Mailbox property.
		/// </summary>
		// Token: 0x040010AE RID: 4270
		ErrorInvalidMailbox,
		/// <summary>
		/// The Managed Folder property is corrupt or otherwise invalid.
		/// </summary>
		// Token: 0x040010AF RID: 4271
		ErrorInvalidManagedFolderProperty,
		/// <summary>
		/// The managed folder has an invalid quota.
		/// </summary>
		// Token: 0x040010B0 RID: 4272
		ErrorInvalidManagedFolderQuota,
		/// <summary>
		/// The managed folder has an invalid storage limit value.
		/// </summary>
		// Token: 0x040010B1 RID: 4273
		ErrorInvalidManagedFolderSize,
		/// <summary>
		/// ErrorInvalidMergedFreeBusyInterval
		/// </summary>
		// Token: 0x040010B2 RID: 4274
		ErrorInvalidMergedFreeBusyInterval,
		/// <summary>
		/// The specified value is not a valid name for name resolution.
		/// </summary>
		// Token: 0x040010B3 RID: 4275
		ErrorInvalidNameForNameResolution,
		/// <summary>
		/// ErrorInvalidNetworkServiceContext
		/// </summary>
		// Token: 0x040010B4 RID: 4276
		ErrorInvalidNetworkServiceContext,
		/// <summary>
		/// ErrorInvalidOofParameter
		/// </summary>
		// Token: 0x040010B5 RID: 4277
		ErrorInvalidOofParameter,
		/// <summary>
		/// ErrorInvalidOperation
		/// </summary>
		// Token: 0x040010B6 RID: 4278
		ErrorInvalidOperation,
		/// <summary>
		/// ErrorInvalidOrganizationRelationshipForFreeBusy
		/// </summary>
		// Token: 0x040010B7 RID: 4279
		ErrorInvalidOrganizationRelationshipForFreeBusy,
		/// <summary>
		/// MaxEntriesReturned must be greater than zero.
		/// </summary>
		// Token: 0x040010B8 RID: 4280
		ErrorInvalidPagingMaxRows,
		/// <summary>
		/// Cannot create a subfolder within a SearchFolder.
		/// </summary>
		// Token: 0x040010B9 RID: 4281
		ErrorInvalidParentFolder,
		/// <summary>
		/// PercentComplete must be an integer between 0 and 100.
		/// </summary>
		// Token: 0x040010BA RID: 4282
		ErrorInvalidPercentCompleteValue,
		/// <summary>
		/// The permission settings were not valid.
		/// </summary>
		// Token: 0x040010BB RID: 4283
		ErrorInvalidPermissionSettings,
		/// <summary>
		/// The phone call ID isn't valid.
		/// </summary>
		// Token: 0x040010BC RID: 4284
		ErrorInvalidPhoneCallId,
		/// <summary>
		/// The phone number isn't valid.
		/// </summary>
		// Token: 0x040010BD RID: 4285
		ErrorInvalidPhoneNumber,
		/// <summary>
		/// The append action is not supported for this property.
		/// </summary>
		// Token: 0x040010BE RID: 4286
		ErrorInvalidPropertyAppend,
		/// <summary>
		/// The delete action is not supported for this property.
		/// </summary>
		// Token: 0x040010BF RID: 4287
		ErrorInvalidPropertyDelete,
		/// <summary>
		/// Property cannot be used in Exists expression.  Use IsEqualTo instead.
		/// </summary>
		// Token: 0x040010C0 RID: 4288
		ErrorInvalidPropertyForExists,
		/// <summary>
		/// Property is not valid for this operation.
		/// </summary>
		// Token: 0x040010C1 RID: 4289
		ErrorInvalidPropertyForOperation,
		/// <summary>
		/// Property is not valid for this object type.
		/// </summary>
		// Token: 0x040010C2 RID: 4290
		ErrorInvalidPropertyRequest,
		/// <summary>
		/// Set action is invalid for property.
		/// </summary>
		// Token: 0x040010C3 RID: 4291
		ErrorInvalidPropertySet,
		/// <summary>
		/// Update operation is invalid for property of a sent message.
		/// </summary>
		// Token: 0x040010C4 RID: 4292
		ErrorInvalidPropertyUpdateSentMessage,
		/// <summary>
		/// The proxy security context is invalid.
		/// </summary>
		// Token: 0x040010C5 RID: 4293
		ErrorInvalidProxySecurityContext,
		/// <summary>
		/// SubscriptionId is invalid. Subscription is not a pull subscription.
		/// </summary>
		// Token: 0x040010C6 RID: 4294
		ErrorInvalidPullSubscriptionId,
		/// <summary>
		/// URL specified for push subscription is invalid.
		/// </summary>
		// Token: 0x040010C7 RID: 4295
		ErrorInvalidPushSubscriptionUrl,
		/// <summary>
		/// One or more recipients are invalid.
		/// </summary>
		// Token: 0x040010C8 RID: 4296
		ErrorInvalidRecipients,
		/// <summary>
		/// Recipient subfilters are only supported when there are two expressions within a single
		/// AND filter.
		/// </summary>
		// Token: 0x040010C9 RID: 4297
		ErrorInvalidRecipientSubfilter,
		/// <summary>
		/// Recipient subfilter must have a comparison filter that tests equality to recipient type
		/// or attendee type.
		/// </summary>
		// Token: 0x040010CA RID: 4298
		ErrorInvalidRecipientSubfilterComparison,
		/// <summary>
		/// Recipient subfilters must have a text filter and a comparison filter in that order.
		/// </summary>
		// Token: 0x040010CB RID: 4299
		ErrorInvalidRecipientSubfilterOrder,
		/// <summary>
		/// Recipient subfilter must have a TextFilter on the SMTP address only.
		/// </summary>
		// Token: 0x040010CC RID: 4300
		ErrorInvalidRecipientSubfilterTextFilter,
		/// <summary>
		/// The reference item does not support the requested operation.
		/// </summary>
		// Token: 0x040010CD RID: 4301
		ErrorInvalidReferenceItem,
		/// <summary>
		/// The request is invalid.
		/// </summary>
		// Token: 0x040010CE RID: 4302
		ErrorInvalidRequest,
		/// <summary>
		/// The restriction is invalid.
		/// </summary>
		// Token: 0x040010CF RID: 4303
		ErrorInvalidRestriction,
		/// <summary>
		/// ErrorInvalidRetentionIdTagTypeMismatch.
		/// </summary>
		// Token: 0x040010D0 RID: 4304
		ErrorInvalidRetentionTagTypeMismatch,
		/// <summary>
		/// ErrorInvalidRetentionTagInvisible.
		/// </summary>
		// Token: 0x040010D1 RID: 4305
		ErrorInvalidRetentionTagInvisible,
		/// <summary>
		/// ErrorInvalidRetentionTagInheritance.
		/// </summary>
		// Token: 0x040010D2 RID: 4306
		ErrorInvalidRetentionTagInheritance,
		/// <summary>
		/// ErrorInvalidRetentionTagIdGuid.
		/// </summary>
		// Token: 0x040010D3 RID: 4307
		ErrorInvalidRetentionTagIdGuid,
		/// <summary>
		/// The routing type format is invalid.
		/// </summary>
		// Token: 0x040010D4 RID: 4308
		ErrorInvalidRoutingType,
		/// <summary>
		/// ErrorInvalidScheduledOofDuration
		/// </summary>
		// Token: 0x040010D5 RID: 4309
		ErrorInvalidScheduledOofDuration,
		/// <summary>
		/// The mailbox that was requested doesn't support the specified RequestServerVersion.
		/// </summary>
		// Token: 0x040010D6 RID: 4310
		ErrorInvalidSchemaVersionForMailboxVersion,
		/// <summary>
		/// ErrorInvalidSecurityDescriptor
		/// </summary>
		// Token: 0x040010D7 RID: 4311
		ErrorInvalidSecurityDescriptor,
		/// <summary>
		/// Invalid combination of SaveItemToFolder attribute and SavedItemFolderId element.
		/// </summary>
		// Token: 0x040010D8 RID: 4312
		ErrorInvalidSendItemSaveSettings,
		/// <summary>
		/// Invalid serialized access token.
		/// </summary>
		// Token: 0x040010D9 RID: 4313
		ErrorInvalidSerializedAccessToken,
		/// <summary>
		/// The specified server version is invalid.
		/// </summary>
		// Token: 0x040010DA RID: 4314
		ErrorInvalidServerVersion,
		/// <summary>
		/// The sharing message metadata is not valid.
		/// </summary>
		// Token: 0x040010DB RID: 4315
		ErrorInvalidSharingData,
		/// <summary>
		/// The sharing message is not valid.
		/// </summary>
		// Token: 0x040010DC RID: 4316
		ErrorInvalidSharingMessage,
		/// <summary>
		/// A SID with an invalid format was encountered.
		/// </summary>
		// Token: 0x040010DD RID: 4317
		ErrorInvalidSid,
		/// <summary>
		/// The SIP address isn't valid.
		/// </summary>
		// Token: 0x040010DE RID: 4318
		ErrorInvalidSIPUri,
		/// <summary>
		/// The SMTP address format is invalid.
		/// </summary>
		// Token: 0x040010DF RID: 4319
		ErrorInvalidSmtpAddress,
		/// <summary>
		/// Invalid subFilterType.
		/// </summary>
		// Token: 0x040010E0 RID: 4320
		ErrorInvalidSubfilterType,
		/// <summary>
		/// SubFilterType is not attendee type.
		/// </summary>
		// Token: 0x040010E1 RID: 4321
		ErrorInvalidSubfilterTypeNotAttendeeType,
		/// <summary>
		/// SubFilterType is not recipient type.
		/// </summary>
		// Token: 0x040010E2 RID: 4322
		ErrorInvalidSubfilterTypeNotRecipientType,
		/// <summary>
		/// Subscription is invalid.
		/// </summary>
		// Token: 0x040010E3 RID: 4323
		ErrorInvalidSubscription,
		/// <summary>
		/// A subscription can only be established on a single public folder or on folders from a
		/// single mailbox.
		/// </summary>
		// Token: 0x040010E4 RID: 4324
		ErrorInvalidSubscriptionRequest,
		/// <summary>
		/// Synchronization state data is corrupt or otherwise invalid.
		/// </summary>
		// Token: 0x040010E5 RID: 4325
		ErrorInvalidSyncStateData,
		/// <summary>
		/// ErrorInvalidTimeInterval
		/// </summary>
		// Token: 0x040010E6 RID: 4326
		ErrorInvalidTimeInterval,
		/// <summary>
		/// A UserId was not valid.
		/// </summary>
		// Token: 0x040010E7 RID: 4327
		ErrorInvalidUserInfo,
		/// <summary>
		/// ErrorInvalidUserOofSettings
		/// </summary>
		// Token: 0x040010E8 RID: 4328
		ErrorInvalidUserOofSettings,
		/// <summary>
		/// The impersonation principal name is invalid.
		/// </summary>
		// Token: 0x040010E9 RID: 4329
		ErrorInvalidUserPrincipalName,
		/// <summary>
		/// The user SID is invalid or does not map to a user in the Active Directory.
		/// </summary>
		// Token: 0x040010EA RID: 4330
		ErrorInvalidUserSid,
		/// <summary>
		/// ErrorInvalidUserSidMissingUPN
		/// </summary>
		// Token: 0x040010EB RID: 4331
		ErrorInvalidUserSidMissingUPN,
		/// <summary>
		/// The specified value is invalid for property.
		/// </summary>
		// Token: 0x040010EC RID: 4332
		ErrorInvalidValueForProperty,
		/// <summary>
		/// The watermark is invalid.
		/// </summary>
		// Token: 0x040010ED RID: 4333
		ErrorInvalidWatermark,
		/// <summary>
		/// A valid IP gateway couldn't be found.
		/// </summary>
		// Token: 0x040010EE RID: 4334
		ErrorIPGatewayNotFound,
		/// <summary>
		/// The send or update operation could not be performed because the change key passed in the
		/// request does not match the current change key for the item.
		/// </summary>
		// Token: 0x040010EF RID: 4335
		ErrorIrresolvableConflict,
		/// <summary>
		/// The item is corrupt.
		/// </summary>
		// Token: 0x040010F0 RID: 4336
		ErrorItemCorrupt,
		/// <summary>
		/// The specified object was not found in the store.
		/// </summary>
		// Token: 0x040010F1 RID: 4337
		ErrorItemNotFound,
		/// <summary>
		/// One or more of the properties requested for this item could not be retrieved.
		/// </summary>
		// Token: 0x040010F2 RID: 4338
		ErrorItemPropertyRequestFailed,
		/// <summary>
		/// The item save operation did not succeed.
		/// </summary>
		// Token: 0x040010F3 RID: 4339
		ErrorItemSave,
		/// <summary>
		/// Item save operation did not succeed.
		/// </summary>
		// Token: 0x040010F4 RID: 4340
		ErrorItemSavePropertyError,
		/// <summary>
		/// ErrorLegacyMailboxFreeBusyViewTypeNotMerged
		/// </summary>
		// Token: 0x040010F5 RID: 4341
		ErrorLegacyMailboxFreeBusyViewTypeNotMerged,
		/// <summary>
		/// ErrorLocalServerObjectNotFound
		/// </summary>
		// Token: 0x040010F6 RID: 4342
		ErrorLocalServerObjectNotFound,
		/// <summary>
		/// ErrorLogonAsNetworkServiceFailed
		/// </summary>
		// Token: 0x040010F7 RID: 4343
		ErrorLogonAsNetworkServiceFailed,
		/// <summary>
		/// Unable to access an account or mailbox.
		/// </summary>
		// Token: 0x040010F8 RID: 4344
		ErrorMailboxConfiguration,
		/// <summary>
		/// ErrorMailboxDataArrayEmpty
		/// </summary>
		// Token: 0x040010F9 RID: 4345
		ErrorMailboxDataArrayEmpty,
		/// <summary>
		/// ErrorMailboxDataArrayTooBig
		/// </summary>
		// Token: 0x040010FA RID: 4346
		ErrorMailboxDataArrayTooBig,
		/// <summary>
		/// ErrorMailboxFailover
		/// </summary>
		// Token: 0x040010FB RID: 4347
		ErrorMailboxFailover,
		/// <summary>
		/// The specific mailbox hold is not found.
		/// </summary>
		// Token: 0x040010FC RID: 4348
		ErrorMailboxHoldNotFound,
		/// <summary>
		/// ErrorMailboxLogonFailed
		/// </summary>
		// Token: 0x040010FD RID: 4349
		ErrorMailboxLogonFailed,
		/// <summary>
		/// Mailbox move in progress. Try again later.
		/// </summary>
		// Token: 0x040010FE RID: 4350
		ErrorMailboxMoveInProgress,
		/// <summary>
		/// The mailbox database is temporarily unavailable.
		/// </summary>
		// Token: 0x040010FF RID: 4351
		ErrorMailboxStoreUnavailable,
		/// <summary>
		/// ErrorMailRecipientNotFound
		/// </summary>
		// Token: 0x04001100 RID: 4352
		ErrorMailRecipientNotFound,
		/// <summary>
		/// MailTips aren't available for your organization.
		/// </summary>
		// Token: 0x04001101 RID: 4353
		ErrorMailTipsDisabled,
		/// <summary>
		/// The specified Managed Folder already exists in the mailbox.
		/// </summary>
		// Token: 0x04001102 RID: 4354
		ErrorManagedFolderAlreadyExists,
		/// <summary>
		/// Unable to find the specified managed folder in the Active Directory.
		/// </summary>
		// Token: 0x04001103 RID: 4355
		ErrorManagedFolderNotFound,
		/// <summary>
		/// Failed to create or bind to the folder: Managed Folders
		/// </summary>
		// Token: 0x04001104 RID: 4356
		ErrorManagedFoldersRootFailure,
		/// <summary>
		/// ErrorMeetingSuggestionGenerationFailed
		/// </summary>
		// Token: 0x04001105 RID: 4357
		ErrorMeetingSuggestionGenerationFailed,
		/// <summary>
		/// MessageDisposition attribute is required.
		/// </summary>
		// Token: 0x04001106 RID: 4358
		ErrorMessageDispositionRequired,
		/// <summary>
		/// The message exceeds the maximum supported size.
		/// </summary>
		// Token: 0x04001107 RID: 4359
		ErrorMessageSizeExceeded,
		/// <summary>
		/// The domain specified in the tracking request doesn't exist.
		/// </summary>
		// Token: 0x04001108 RID: 4360
		ErrorMessageTrackingNoSuchDomain,
		/// <summary>
		/// The log search service can't track this message.
		/// </summary>
		// Token: 0x04001109 RID: 4361
		ErrorMessageTrackingPermanentError,
		/// <summary>
		/// The log search service isn't currently available. Please try again later.
		/// </summary>
		// Token: 0x0400110A RID: 4362
		ErrorMessageTrackingTransientError,
		/// <summary>
		/// MIME content conversion failed.
		/// </summary>
		// Token: 0x0400110B RID: 4363
		ErrorMimeContentConversionFailed,
		/// <summary>
		/// Invalid MIME content.
		/// </summary>
		// Token: 0x0400110C RID: 4364
		ErrorMimeContentInvalid,
		/// <summary>
		/// Invalid base64 string for MIME content.
		/// </summary>
		// Token: 0x0400110D RID: 4365
		ErrorMimeContentInvalidBase64String,
		/// <summary>
		/// The subscription has missed events, but will continue service on this connection.
		/// </summary>
		// Token: 0x0400110E RID: 4366
		ErrorMissedNotificationEvents,
		/// <summary>
		/// ErrorMissingArgument
		/// </summary>
		// Token: 0x0400110F RID: 4367
		ErrorMissingArgument,
		/// <summary>
		/// When making a request as an account that does not have a mailbox, you must specify the
		/// mailbox primary SMTP address for any distinguished folder Ids.
		/// </summary>
		// Token: 0x04001110 RID: 4368
		ErrorMissingEmailAddress,
		/// <summary>
		/// When making a request with an account that does not have a mailbox, you must specify the
		/// primary SMTP address for an existing mailbox.
		/// </summary>
		// Token: 0x04001111 RID: 4369
		ErrorMissingEmailAddressForManagedFolder,
		/// <summary>
		/// EmailAddress or ItemId must be included in the request.
		/// </summary>
		// Token: 0x04001112 RID: 4370
		ErrorMissingInformationEmailAddress,
		/// <summary>
		/// ReferenceItemId must be included in the request.
		/// </summary>
		// Token: 0x04001113 RID: 4371
		ErrorMissingInformationReferenceItemId,
		/// <summary>
		/// SharingFolderId must be included in the request.
		/// </summary>
		// Token: 0x04001114 RID: 4372
		ErrorMissingInformationSharingFolderId,
		/// <summary>
		/// An item must be specified when creating an item attachment.
		/// </summary>
		// Token: 0x04001115 RID: 4373
		ErrorMissingItemForCreateItemAttachment,
		/// <summary>
		/// The managed folder Id is missing.
		/// </summary>
		// Token: 0x04001116 RID: 4374
		ErrorMissingManagedFolderId,
		/// <summary>
		/// A message needs to have at least one recipient.
		/// </summary>
		// Token: 0x04001117 RID: 4375
		ErrorMissingRecipients,
		/// <summary>
		/// Missing information for delegate user. You must either specify a valid SMTP address or
		/// SID.
		/// </summary>
		// Token: 0x04001118 RID: 4376
		ErrorMissingUserIdInformation,
		/// <summary>
		/// Only one access mode header may be specified.
		/// </summary>
		// Token: 0x04001119 RID: 4377
		ErrorMoreThanOneAccessModeSpecified,
		/// <summary>
		/// The move or copy operation failed.
		/// </summary>
		// Token: 0x0400111A RID: 4378
		ErrorMoveCopyFailed,
		/// <summary>
		/// Cannot move distinguished folder.
		/// </summary>
		// Token: 0x0400111B RID: 4379
		ErrorMoveDistinguishedFolder,
		/// <summary>
		/// ErrorMultiLegacyMailboxAccess
		/// </summary>
		// Token: 0x0400111C RID: 4380
		ErrorMultiLegacyMailboxAccess,
		/// <summary>
		/// Multiple results were found.
		/// </summary>
		// Token: 0x0400111D RID: 4381
		ErrorNameResolutionMultipleResults,
		/// <summary>
		/// User must have a mailbox for name resolution operations.
		/// </summary>
		// Token: 0x0400111E RID: 4382
		ErrorNameResolutionNoMailbox,
		/// <summary>
		/// No results were found.
		/// </summary>
		// Token: 0x0400111F RID: 4383
		ErrorNameResolutionNoResults,
		/// <summary>
		/// Another connection was opened against this subscription.
		/// </summary>
		// Token: 0x04001120 RID: 4384
		ErrorNewEventStreamConnectionOpened,
		/// <summary>
		/// Exchange Web Services are not currently available for this request because there are no
		/// available Client Access Services Servers in the target AD Site.
		/// </summary>
		// Token: 0x04001121 RID: 4385
		ErrorNoApplicableProxyCASServersAvailable,
		/// <summary>
		/// ErrorNoCalendar
		/// </summary>
		// Token: 0x04001122 RID: 4386
		ErrorNoCalendar,
		/// <summary>
		/// Exchange Web Services aren't available for this request because there is no Client Access
		/// server with the necessary configuration in the Active Directory site where the mailbox is
		/// stored. If the problem continues, click Help.
		/// </summary>
		// Token: 0x04001123 RID: 4387
		ErrorNoDestinationCASDueToKerberosRequirements,
		/// <summary>
		/// Exchange Web Services aren't currently available for this request because an SSL
		/// connection couldn't be established to the Client Access server that should be used for
		/// mailbox access. If the problem continues, click Help.
		/// </summary>
		// Token: 0x04001124 RID: 4388
		ErrorNoDestinationCASDueToSSLRequirements,
		/// <summary>
		/// Exchange Web Services aren't currently available for this request because the Client
		/// Access server used for proxying has an older version of Exchange installed than the
		/// Client Access server in the mailbox Active Directory site.
		/// </summary>
		// Token: 0x04001125 RID: 4389
		ErrorNoDestinationCASDueToVersionMismatch,
		/// <summary>
		/// You cannot specify the FolderClass when creating a non-generic folder.
		/// </summary>
		// Token: 0x04001126 RID: 4390
		ErrorNoFolderClassOverride,
		/// <summary>
		/// ErrorNoFreeBusyAccess
		/// </summary>
		// Token: 0x04001127 RID: 4391
		ErrorNoFreeBusyAccess,
		/// <summary>
		/// Mailbox does not exist.
		/// </summary>
		// Token: 0x04001128 RID: 4392
		ErrorNonExistentMailbox,
		/// <summary>
		/// The primary SMTP address must be specified when referencing a mailbox.
		/// </summary>
		// Token: 0x04001129 RID: 4393
		ErrorNonPrimarySmtpAddress,
		/// <summary>
		/// Custom properties cannot be specified using property tags.  The GUID and Id/Name
		/// combination must be used instead.
		/// </summary>
		// Token: 0x0400112A RID: 4394
		ErrorNoPropertyTagForCustomProperties,
		/// <summary>
		/// ErrorNoPublicFolderReplicaAvailable
		/// </summary>
		// Token: 0x0400112B RID: 4395
		ErrorNoPublicFolderReplicaAvailable,
		/// <summary>
		/// There are no public folder servers available.
		/// </summary>
		// Token: 0x0400112C RID: 4396
		ErrorNoPublicFolderServerAvailable,
		/// <summary>
		/// Exchange Web Services are not currently available for this request because none of the
		/// Client Access Servers in the destination site could process the request.
		/// </summary>
		// Token: 0x0400112D RID: 4397
		ErrorNoRespondingCASInDestinationSite,
		/// <summary>
		/// Policy does not allow granting of permissions to external users.
		/// </summary>
		// Token: 0x0400112E RID: 4398
		ErrorNotAllowedExternalSharingByPolicy,
		/// <summary>
		/// The user is not a delegate for the mailbox.
		/// </summary>
		// Token: 0x0400112F RID: 4399
		ErrorNotDelegate,
		/// <summary>
		/// There was not enough memory to complete the request.
		/// </summary>
		// Token: 0x04001130 RID: 4400
		ErrorNotEnoughMemory,
		/// <summary>
		/// The sharing message is not supported.
		/// </summary>
		// Token: 0x04001131 RID: 4401
		ErrorNotSupportedSharingMessage,
		/// <summary>
		/// Operation would change object type, which is not permitted.
		/// </summary>
		// Token: 0x04001132 RID: 4402
		ErrorObjectTypeChanged,
		/// <summary>
		/// Modified occurrence is crossing or overlapping adjacent occurrence.
		/// </summary>
		// Token: 0x04001133 RID: 4403
		ErrorOccurrenceCrossingBoundary,
		/// <summary>
		/// One occurrence of the recurring calendar item overlaps with another occurrence of the
		/// same calendar item.
		/// </summary>
		// Token: 0x04001134 RID: 4404
		ErrorOccurrenceTimeSpanTooBig,
		/// <summary>
		/// Operation not allowed with public folder root.
		/// </summary>
		// Token: 0x04001135 RID: 4405
		ErrorOperationNotAllowedWithPublicFolderRoot,
		/// <summary>
		/// Organization is not federated.
		/// </summary>
		// Token: 0x04001136 RID: 4406
		ErrorOrganizationNotFederated,
		/// <summary>
		/// ErrorOutlookRuleBlobExists
		/// </summary>
		// Token: 0x04001137 RID: 4407
		ErrorOutlookRuleBlobExists,
		/// <summary>
		/// You must specify the parent folder Id for this operation.
		/// </summary>
		// Token: 0x04001138 RID: 4408
		ErrorParentFolderIdRequired,
		/// <summary>
		/// The specified parent folder could not be found.
		/// </summary>
		// Token: 0x04001139 RID: 4409
		ErrorParentFolderNotFound,
		/// <summary>
		/// Password change is required.
		/// </summary>
		// Token: 0x0400113A RID: 4410
		ErrorPasswordChangeRequired,
		/// <summary>
		/// Password has expired. Change password.
		/// </summary>
		// Token: 0x0400113B RID: 4411
		ErrorPasswordExpired,
		/// <summary>
		/// Policy does not allow granting permission level to user.
		/// </summary>
		// Token: 0x0400113C RID: 4412
		ErrorPermissionNotAllowedByPolicy,
		/// <summary>
		/// Dialing restrictions are preventing the phone number that was entered from being dialed.
		/// </summary>
		// Token: 0x0400113D RID: 4413
		ErrorPhoneNumberNotDialable,
		/// <summary>
		/// Property update did not succeed.
		/// </summary>
		// Token: 0x0400113E RID: 4414
		ErrorPropertyUpdate,
		/// <summary>
		/// At least one property failed validation.
		/// </summary>
		// Token: 0x0400113F RID: 4415
		ErrorPropertyValidationFailure,
		/// <summary>
		/// Subscription related request failed because EWS could not contact the appropriate CAS
		/// server for this request.  If this problem persists, recreate the subscription.
		/// </summary>
		// Token: 0x04001140 RID: 4416
		ErrorProxiedSubscriptionCallFailure,
		/// <summary>
		/// Request failed because EWS could not contact the appropriate CAS server for this request.
		/// </summary>
		// Token: 0x04001141 RID: 4417
		ErrorProxyCallFailed,
		/// <summary>
		/// Exchange Web Services (EWS) is not available for this mailbox because the user account
		/// associated with the mailbox is a member of too many groups. EWS limits the group
		/// membership it can proxy between Client Access Service Servers to 3000.
		/// </summary>
		// Token: 0x04001142 RID: 4418
		ErrorProxyGroupSidLimitExceeded,
		/// <summary>
		/// ErrorProxyRequestNotAllowed
		/// </summary>
		// Token: 0x04001143 RID: 4419
		ErrorProxyRequestNotAllowed,
		/// <summary>
		/// ErrorProxyRequestProcessingFailed
		/// </summary>
		// Token: 0x04001144 RID: 4420
		ErrorProxyRequestProcessingFailed,
		/// <summary>
		/// Exchange Web Services are not currently available for this mailbox because it could not
		/// determine the Client Access Services Server to use for the mailbox.
		/// </summary>
		// Token: 0x04001145 RID: 4421
		ErrorProxyServiceDiscoveryFailed,
		/// <summary>
		/// Proxy token has expired.
		/// </summary>
		// Token: 0x04001146 RID: 4422
		ErrorProxyTokenExpired,
		/// <summary>
		/// ErrorPublicFolderRequestProcessingFailed
		/// </summary>
		// Token: 0x04001147 RID: 4423
		ErrorPublicFolderRequestProcessingFailed,
		/// <summary>
		/// ErrorPublicFolderServerNotFound
		/// </summary>
		// Token: 0x04001148 RID: 4424
		ErrorPublicFolderServerNotFound,
		/// <summary>
		/// The search folder has a restriction that is too long to return.
		/// </summary>
		// Token: 0x04001149 RID: 4425
		ErrorQueryFilterTooLong,
		/// <summary>
		/// Mailbox has exceeded maximum mailbox size.
		/// </summary>
		// Token: 0x0400114A RID: 4426
		ErrorQuotaExceeded,
		/// <summary>
		/// Unable to retrieve events for this subscription.  The subscription must be recreated.
		/// </summary>
		// Token: 0x0400114B RID: 4427
		ErrorReadEventsFailed,
		/// <summary>
		/// Unable to suppress read receipt. Read receipts are not pending.
		/// </summary>
		// Token: 0x0400114C RID: 4428
		ErrorReadReceiptNotPending,
		/// <summary>
		/// Recurrence end date can not exceed Sep 1, 4500 00:00:00.
		/// </summary>
		// Token: 0x0400114D RID: 4429
		ErrorRecurrenceEndDateTooBig,
		/// <summary>
		/// Recurrence has no occurrences in the specified range.
		/// </summary>
		// Token: 0x0400114E RID: 4430
		ErrorRecurrenceHasNoOccurrence,
		/// <summary>
		/// Failed to remove one or more delegates.
		/// </summary>
		// Token: 0x0400114F RID: 4431
		ErrorRemoveDelegatesFailed,
		/// <summary>
		/// ErrorRequestAborted
		/// </summary>
		// Token: 0x04001150 RID: 4432
		ErrorRequestAborted,
		/// <summary>
		/// ErrorRequestStreamTooBig
		/// </summary>
		// Token: 0x04001151 RID: 4433
		ErrorRequestStreamTooBig,
		/// <summary>
		/// Required property is missing.
		/// </summary>
		// Token: 0x04001152 RID: 4434
		ErrorRequiredPropertyMissing,
		/// <summary>
		/// Cannot perform ResolveNames for non-contact folder.
		/// </summary>
		// Token: 0x04001153 RID: 4435
		ErrorResolveNamesInvalidFolderType,
		/// <summary>
		/// Only one contacts folder can be specified in request.
		/// </summary>
		// Token: 0x04001154 RID: 4436
		ErrorResolveNamesOnlyOneContactsFolderAllowed,
		/// <summary>
		/// The response failed schema validation.
		/// </summary>
		// Token: 0x04001155 RID: 4437
		ErrorResponseSchemaValidation,
		/// <summary>
		/// The restriction or sort order is too complex for this operation.
		/// </summary>
		// Token: 0x04001156 RID: 4438
		ErrorRestrictionTooComplex,
		/// <summary>
		/// Restriction contained too many elements.
		/// </summary>
		// Token: 0x04001157 RID: 4439
		ErrorRestrictionTooLong,
		/// <summary>
		/// ErrorResultSetTooBig
		/// </summary>
		// Token: 0x04001158 RID: 4440
		ErrorResultSetTooBig,
		/// <summary>
		/// ErrorRulesOverQuota
		/// </summary>
		// Token: 0x04001159 RID: 4441
		ErrorRulesOverQuota,
		/// <summary>
		/// The folder in which items were to be saved could not be found.
		/// </summary>
		// Token: 0x0400115A RID: 4442
		ErrorSavedItemFolderNotFound,
		/// <summary>
		/// The request failed schema validation.
		/// </summary>
		// Token: 0x0400115B RID: 4443
		ErrorSchemaValidation,
		/// <summary>
		/// The search folder is not initialized.
		/// </summary>
		// Token: 0x0400115C RID: 4444
		ErrorSearchFolderNotInitialized,
		/// <summary>
		/// The user account which was used to submit this request does not have the right to send
		/// mail on behalf of the specified sending account.
		/// </summary>
		// Token: 0x0400115D RID: 4445
		ErrorSendAsDenied,
		/// <summary>
		/// SendMeetingCancellations attribute is required for Calendar items.
		/// </summary>
		// Token: 0x0400115E RID: 4446
		ErrorSendMeetingCancellationsRequired,
		/// <summary>
		/// The SendMeetingInvitationsOrCancellations attribute is required for calendar items.
		/// </summary>
		// Token: 0x0400115F RID: 4447
		ErrorSendMeetingInvitationsOrCancellationsRequired,
		/// <summary>
		/// The SendMeetingInvitations attribute is required for calendar items.
		/// </summary>
		// Token: 0x04001160 RID: 4448
		ErrorSendMeetingInvitationsRequired,
		/// <summary>
		/// The meeting request has already been sent and might not be updated.
		/// </summary>
		// Token: 0x04001161 RID: 4449
		ErrorSentMeetingRequestUpdate,
		/// <summary>
		/// The task request has already been sent and may not be updated.
		/// </summary>
		// Token: 0x04001162 RID: 4450
		ErrorSentTaskRequestUpdate,
		/// <summary>
		/// The server cannot service this request right now. Try again later.
		/// </summary>
		// Token: 0x04001163 RID: 4451
		ErrorServerBusy,
		/// <summary>
		/// ErrorServiceDiscoveryFailed
		/// </summary>
		// Token: 0x04001164 RID: 4452
		ErrorServiceDiscoveryFailed,
		/// <summary>
		/// No external Exchange Web Service URL available.
		/// </summary>
		// Token: 0x04001165 RID: 4453
		ErrorSharingNoExternalEwsAvailable,
		/// <summary>
		/// Failed to synchronize the sharing folder.
		/// </summary>
		// Token: 0x04001166 RID: 4454
		ErrorSharingSynchronizationFailed,
		/// <summary>
		/// The current ChangeKey is required for this operation.
		/// </summary>
		// Token: 0x04001167 RID: 4455
		ErrorStaleObject,
		/// <summary>
		/// The message couldn't be sent because the sender's submission quota was exceeded. Please
		/// try again later.
		/// </summary>
		// Token: 0x04001168 RID: 4456
		ErrorSubmissionQuotaExceeded,
		/// <summary>
		/// Access is denied. Only the subscription owner may access the subscription.
		/// </summary>
		// Token: 0x04001169 RID: 4457
		ErrorSubscriptionAccessDenied,
		/// <summary>
		/// Subscriptions are not supported for delegate user access.
		/// </summary>
		// Token: 0x0400116A RID: 4458
		ErrorSubscriptionDelegateAccessNotSupported,
		/// <summary>
		/// The specified subscription was not found.
		/// </summary>
		// Token: 0x0400116B RID: 4459
		ErrorSubscriptionNotFound,
		/// <summary>
		/// The StreamingSubscription was unsubscribed while the current connection was servicing it.
		/// </summary>
		// Token: 0x0400116C RID: 4460
		ErrorSubscriptionUnsubscribed,
		/// <summary>
		/// The folder to be synchronized could not be found.
		/// </summary>
		// Token: 0x0400116D RID: 4461
		ErrorSyncFolderNotFound,
		/// <summary>
		/// ErrorTeamMailboxNotFound
		/// </summary>
		// Token: 0x0400116E RID: 4462
		ErrorTeamMailboxNotFound,
		/// <summary>
		/// ErrorTeamMailboxNotLinkedToSharePoint
		/// </summary>
		// Token: 0x0400116F RID: 4463
		ErrorTeamMailboxNotLinkedToSharePoint,
		/// <summary>
		/// ErrorTeamMailboxUrlValidationFailed
		/// </summary>
		// Token: 0x04001170 RID: 4464
		ErrorTeamMailboxUrlValidationFailed,
		/// <summary>
		/// ErrorTeamMailboxNotAuthorizedOwner
		/// </summary>
		// Token: 0x04001171 RID: 4465
		ErrorTeamMailboxNotAuthorizedOwner,
		/// <summary>
		/// ErrorTeamMailboxActiveToPendingDelete
		/// </summary>
		// Token: 0x04001172 RID: 4466
		ErrorTeamMailboxActiveToPendingDelete,
		/// <summary>
		/// ErrorTeamMailboxFailedSendingNotifications
		/// </summary>
		// Token: 0x04001173 RID: 4467
		ErrorTeamMailboxFailedSendingNotifications,
		/// <summary>
		/// ErrorTeamMailboxErrorUnknown
		/// </summary>
		// Token: 0x04001174 RID: 4468
		ErrorTeamMailboxErrorUnknown,
		/// <summary>
		/// ErrorTimeIntervalTooBig
		/// </summary>
		// Token: 0x04001175 RID: 4469
		ErrorTimeIntervalTooBig,
		/// <summary>
		/// ErrorTimeoutExpired
		/// </summary>
		// Token: 0x04001176 RID: 4470
		ErrorTimeoutExpired,
		/// <summary>
		/// The time zone isn't valid.
		/// </summary>
		// Token: 0x04001177 RID: 4471
		ErrorTimeZone,
		/// <summary>
		/// The specified target folder could not be found.
		/// </summary>
		// Token: 0x04001178 RID: 4472
		ErrorToFolderNotFound,
		/// <summary>
		/// The requesting account does not have permission to serialize tokens.
		/// </summary>
		// Token: 0x04001179 RID: 4473
		ErrorTokenSerializationDenied,
		/// <summary>
		/// ErrorUnableToGetUserOofSettings
		/// </summary>
		// Token: 0x0400117A RID: 4474
		ErrorUnableToGetUserOofSettings,
		/// <summary>
		/// ErrorUnableToRemoveImContactFromGroup
		/// </summary>
		// Token: 0x0400117B RID: 4475
		ErrorUnableToRemoveImContactFromGroup,
		/// <summary>
		/// A dial plan could not be found.
		/// </summary>
		// Token: 0x0400117C RID: 4476
		ErrorUnifiedMessagingDialPlanNotFound,
		/// <summary>
		/// The UnifiedMessaging request failed.
		/// </summary>
		// Token: 0x0400117D RID: 4477
		ErrorUnifiedMessagingRequestFailed,
		/// <summary>
		/// A connection couldn't be made to the Unified Messaging server.
		/// </summary>
		// Token: 0x0400117E RID: 4478
		ErrorUnifiedMessagingServerNotFound,
		/// <summary>
		/// The specified item culture is not supported on this server.
		/// </summary>
		// Token: 0x0400117F RID: 4479
		ErrorUnsupportedCulture,
		/// <summary>
		/// The MAPI property type is not supported.
		/// </summary>
		// Token: 0x04001180 RID: 4480
		ErrorUnsupportedMapiPropertyType,
		/// <summary>
		/// MIME conversion is not supported for this item type.
		/// </summary>
		// Token: 0x04001181 RID: 4481
		ErrorUnsupportedMimeConversion,
		/// <summary>
		/// The property can not be used with this type of restriction.
		/// </summary>
		// Token: 0x04001182 RID: 4482
		ErrorUnsupportedPathForQuery,
		/// <summary>
		/// The property can not be used for sorting or grouping results.
		/// </summary>
		// Token: 0x04001183 RID: 4483
		ErrorUnsupportedPathForSortGroup,
		/// <summary>
		/// PropertyDefinition is not supported in searches.
		/// </summary>
		// Token: 0x04001184 RID: 4484
		ErrorUnsupportedPropertyDefinition,
		/// <summary>
		/// QueryFilter type is not supported.
		/// </summary>
		// Token: 0x04001185 RID: 4485
		ErrorUnsupportedQueryFilter,
		/// <summary>
		/// The specified recurrence is not supported.
		/// </summary>
		// Token: 0x04001186 RID: 4486
		ErrorUnsupportedRecurrence,
		/// <summary>
		/// Unsupported subfilter type.
		/// </summary>
		// Token: 0x04001187 RID: 4487
		ErrorUnsupportedSubFilter,
		/// <summary>
		/// Unsupported type for restriction conversion.
		/// </summary>
		// Token: 0x04001188 RID: 4488
		ErrorUnsupportedTypeForConversion,
		/// <summary>
		/// Failed to update one or more delegates.
		/// </summary>
		// Token: 0x04001189 RID: 4489
		ErrorUpdateDelegatesFailed,
		/// <summary>
		/// Property for update does not match property in object.
		/// </summary>
		// Token: 0x0400118A RID: 4490
		ErrorUpdatePropertyMismatch,
		/// <summary>
		/// Policy does not allow granting permissions to user.
		/// </summary>
		// Token: 0x0400118B RID: 4491
		ErrorUserNotAllowedByPolicy,
		/// <summary>
		/// The user isn't enabled for Unified Messaging
		/// </summary>
		// Token: 0x0400118C RID: 4492
		ErrorUserNotUnifiedMessagingEnabled,
		/// <summary>
		/// The user doesn't have an SMTP proxy address from a federated domain.
		/// </summary>
		// Token: 0x0400118D RID: 4493
		ErrorUserWithoutFederatedProxyAddress,
		/// <summary>
		/// The value is out of range.
		/// </summary>
		// Token: 0x0400118E RID: 4494
		ErrorValueOutOfRange,
		/// <summary>
		/// Virus detected in the message.
		/// </summary>
		// Token: 0x0400118F RID: 4495
		ErrorVirusDetected,
		/// <summary>
		/// The item has been deleted as a result of a virus scan.
		/// </summary>
		// Token: 0x04001190 RID: 4496
		ErrorVirusMessageDeleted,
		/// <summary>
		/// The Voice Mail distinguished folder is not implemented.
		/// </summary>
		// Token: 0x04001191 RID: 4497
		ErrorVoiceMailNotImplemented,
		/// <summary>
		/// ErrorWebRequestInInvalidState
		/// </summary>
		// Token: 0x04001192 RID: 4498
		ErrorWebRequestInInvalidState,
		/// <summary>
		/// ErrorWin32InteropError
		/// </summary>
		// Token: 0x04001193 RID: 4499
		ErrorWin32InteropError,
		/// <summary>
		/// ErrorWorkingHoursSaveFailed
		/// </summary>
		// Token: 0x04001194 RID: 4500
		ErrorWorkingHoursSaveFailed,
		/// <summary>
		/// ErrorWorkingHoursXmlMalformed
		/// </summary>
		// Token: 0x04001195 RID: 4501
		ErrorWorkingHoursXmlMalformed,
		/// <summary>
		/// The Client Access server version doesn't match the Mailbox server version of the resource
		/// that was being accessed. To determine the correct URL to use to access the resource, use
		/// Autodiscover with the address of the resource.
		/// </summary>
		// Token: 0x04001196 RID: 4502
		ErrorWrongServerVersion,
		/// <summary>
		/// The mailbox of the authenticating user and the mailbox of the resource being accessed
		/// must have the same Mailbox server version.
		/// </summary>
		// Token: 0x04001197 RID: 4503
		ErrorWrongServerVersionDelegate,
		/// <summary>
		/// The client access token request is invalid.
		/// </summary>
		// Token: 0x04001198 RID: 4504
		ErrorInvalidClientAccessTokenRequest,
		/// <summary>
		/// invalid managementrole header value or usage.
		/// </summary>
		// Token: 0x04001199 RID: 4505
		ErrorInvalidManagementRoleHeader,
		/// <summary>
		/// SearchMailboxes query has too many keywords.
		/// </summary>
		// Token: 0x0400119A RID: 4506
		ErrorSearchQueryHasTooManyKeywords,
		/// <summary>
		/// SearchMailboxes on too many mailboxes.
		/// </summary>
		// Token: 0x0400119B RID: 4507
		ErrorSearchTooManyMailboxes,
		/// <summary>There are no retention tags.</summary>
		// Token: 0x0400119C RID: 4508
		ErrorInvalidRetentionTagNone,
		/// <summary>Discovery Searches are disabled.</summary>
		// Token: 0x0400119D RID: 4509
		ErrorDiscoverySearchesDisabled,
		/// <summary>SeekToConditionPageView not supported for calendar items.</summary>
		// Token: 0x0400119E RID: 4510
		ErrorCalendarSeekToConditionNotSupported,
		/// <summary>Archive mailbox search operation failed.</summary>
		// Token: 0x0400119F RID: 4511
		ErrorArchiveMailboxSearchFailed,
		/// <summary>Get remote archive mailbox folder failed.</summary>
		// Token: 0x040011A0 RID: 4512
		ErrorGetRemoteArchiveFolderFailed,
		/// <summary>Find remote archive mailbox folder failed.</summary>
		// Token: 0x040011A1 RID: 4513
		ErrorFindRemoteArchiveFolderFailed,
		/// <summary>Get remote archive mailbox item failed.</summary>
		// Token: 0x040011A2 RID: 4514
		ErrorGetRemoteArchiveItemFailed,
		/// <summary>Export remote archive mailbox items failed.</summary>
		// Token: 0x040011A3 RID: 4515
		ErrorExportRemoteArchiveItemsFailed,
		/// <summary>Invalid state definition.</summary>
		// Token: 0x040011A4 RID: 4516
		ErrorClientIntentInvalidStateDefinition,
		/// <summary>Client intent not found.</summary>
		// Token: 0x040011A5 RID: 4517
		ErrorClientIntentNotFound,
		/// <summary>The Content Indexing service is required to perform this search, but it's not enabled.</summary>
		// Token: 0x040011A6 RID: 4518
		ErrorContentIndexingNotEnabled,
		/// <summary>The custom prompt files you specified couldn't be removed.</summary>
		// Token: 0x040011A7 RID: 4519
		ErrorDeleteUnifiedMessagingPromptFailed,
		/// <summary>The location service is disabled.</summary>
		// Token: 0x040011A8 RID: 4520
		ErrorLocationServicesDisabled,
		/// <summary>Invalid location service request.</summary>
		// Token: 0x040011A9 RID: 4521
		ErrorLocationServicesInvalidRequest,
		/// <summary>The request for location information failed.</summary>
		// Token: 0x040011AA RID: 4522
		ErrorLocationServicesRequestFailed,
		/// <summary>The request for location information timed out.</summary>
		// Token: 0x040011AB RID: 4523
		ErrorLocationServicesRequestTimedOut,
		/// <summary>Weather service is disabled.</summary>
		// Token: 0x040011AC RID: 4524
		ErrorWeatherServiceDisabled,
		/// <summary>Mailbox scope not allowed without a query string.</summary>
		// Token: 0x040011AD RID: 4525
		ErrorMailboxScopeNotAllowedWithoutQueryString,
		/// <summary>No speech detected.</summary>
		// Token: 0x040011AE RID: 4526
		ErrorNoSpeechDetected,
		/// <summary>An error occurred while accessing the custom prompt publishing point.</summary>
		// Token: 0x040011AF RID: 4527
		ErrorPromptPublishingOperationFailed,
		/// <summary>Unable to discover the URL of the public folder mailbox.</summary>
		// Token: 0x040011B0 RID: 4528
		ErrorPublicFolderMailboxDiscoveryFailed,
		/// <summary>Public folder operation failed.</summary>
		// Token: 0x040011B1 RID: 4529
		ErrorPublicFolderOperationFailed,
		/// <summary>The operation succeeded on the primary public folder mailbox, but failed to sync to the secondary public folder mailbox.</summary>
		// Token: 0x040011B2 RID: 4530
		ErrorPublicFolderSyncException,
		/// <summary>Discovery Searches are disabled.</summary>
		// Token: 0x040011B3 RID: 4531
		ErrorRecipientNotFound,
		/// <summary>Recognizer not installed.</summary>
		// Token: 0x040011B4 RID: 4532
		ErrorRecognizerNotInstalled,
		/// <summary>Speech grammar error.</summary>
		// Token: 0x040011B5 RID: 4533
		ErrorSpeechGrammarError,
		/// <summary>Too many concurrent connections opened.</summary>
		// Token: 0x040011B6 RID: 4534
		ErrorTooManyObjectsOpened,
		/// <summary>Unified Messaging server unavailable.</summary>
		// Token: 0x040011B7 RID: 4535
		ErrorUMServerUnavailable,
		/// <summary>The Unified Messaging custom prompt file you specified couldn't be found.</summary>
		// Token: 0x040011B8 RID: 4536
		ErrorUnifiedMessagingPromptNotFound,
		/// <summary>Report data for the UM call summary couldn't be found.</summary>
		// Token: 0x040011B9 RID: 4537
		ErrorUnifiedMessagingReportDataNotFound,
		/// <summary>The requested size is invalid.</summary>
		// Token: 0x040011BA RID: 4538
		ErrorInvalidPhotoSize,
		/// <summary>
		/// AcceptItem action is invalid for a meeting message in group mailbox.
		/// </summary>
		// Token: 0x040011BB RID: 4539
		ErrorCalendarIsGroupMailboxForAccept,
		/// <summary>
		/// DeclineItem operation is invalid for a meeting message in group mailbox.
		/// </summary>
		// Token: 0x040011BC RID: 4540
		ErrorCalendarIsGroupMailboxForDecline,
		/// <summary>
		/// TentativelyAcceptItem action isn't valid for a meeting message in group mailbox.
		/// </summary>
		// Token: 0x040011BD RID: 4541
		ErrorCalendarIsGroupMailboxForTentative,
		/// <summary>
		/// SuppressReadReceipt action isn't valid for a meeting message in group mailbox.
		/// </summary>
		// Token: 0x040011BE RID: 4542
		ErrorCalendarIsGroupMailboxForSuppressReadReceipt
	}
}
