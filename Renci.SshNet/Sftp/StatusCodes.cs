using System;

namespace Renci.SshNet.Sftp
{
	// Token: 0x0200003E RID: 62
	internal enum StatusCodes : uint
	{
		/// <summary>
		/// SSH_FX_OK
		/// </summary>
		// Token: 0x040001B8 RID: 440
		Ok,
		/// <summary>
		/// SSH_FX_EOF
		/// </summary>
		// Token: 0x040001B9 RID: 441
		Eof,
		/// <summary>
		/// SSH_FX_NO_SUCH_FILE
		/// </summary>
		// Token: 0x040001BA RID: 442
		NoSuchFile,
		/// <summary>
		/// SSH_FX_PERMISSION_DENIED
		/// </summary>
		// Token: 0x040001BB RID: 443
		PermissionDenied,
		/// <summary>
		/// SSH_FX_FAILURE
		/// </summary>
		// Token: 0x040001BC RID: 444
		Failure,
		/// <summary>
		/// SSH_FX_BAD_MESSAGE
		/// </summary>
		// Token: 0x040001BD RID: 445
		BadMessage,
		/// <summary>
		/// SSH_FX_NO_CONNECTION
		/// </summary>
		// Token: 0x040001BE RID: 446
		NoConnection,
		/// <summary>
		/// SSH_FX_CONNECTION_LOST
		/// </summary>
		// Token: 0x040001BF RID: 447
		ConnectionLost,
		/// <summary>
		/// SSH_FX_OP_UNSUPPORTED
		/// </summary>
		// Token: 0x040001C0 RID: 448
		OperationUnsupported,
		/// <summary>
		/// SSH_FX_INVALID_HANDLE
		/// </summary>
		// Token: 0x040001C1 RID: 449
		InvalidHandle,
		/// <summary>
		/// SSH_FX_NO_SUCH_PATH
		/// </summary>
		// Token: 0x040001C2 RID: 450
		NoSuchPath,
		/// <summary>
		/// SSH_FX_FILE_ALREADY_EXISTS
		/// </summary>
		// Token: 0x040001C3 RID: 451
		FileAlreadyExists,
		/// <summary>
		/// SSH_FX_WRITE_PROTECT
		/// </summary>
		// Token: 0x040001C4 RID: 452
		WriteProtect,
		/// <summary>
		/// SSH_FX_NO_MEDIA
		/// </summary>
		// Token: 0x040001C5 RID: 453
		NoMedia,
		/// <summary>
		/// SSH_FX_NO_SPACE_ON_FILESYSTEM
		/// </summary>
		// Token: 0x040001C6 RID: 454
		NoSpaceOnFilesystem,
		/// <summary>
		/// SSH_FX_QUOTA_EXCEEDED
		/// </summary>
		// Token: 0x040001C7 RID: 455
		QuotaExceeded,
		/// <summary>
		/// SSH_FX_UNKNOWN_PRINCIPAL
		/// </summary>
		// Token: 0x040001C8 RID: 456
		UnknownPrincipal,
		/// <summary>
		/// SSH_FX_LOCK_CONFLICT
		/// </summary>
		// Token: 0x040001C9 RID: 457
		LockConflict,
		/// <summary>
		/// SSH_FX_DIR_NOT_EMPTY
		/// </summary>
		// Token: 0x040001CA RID: 458
		DirNotEmpty,
		/// <summary>
		/// SSH_FX_NOT_A_DIRECTORY
		/// </summary>
		// Token: 0x040001CB RID: 459
		NotDirectory,
		/// <summary>
		/// SSH_FX_INVALID_FILENAME
		/// </summary>
		// Token: 0x040001CC RID: 460
		InvalidFilename,
		/// <summary>
		/// SSH_FX_LINK_LOOP
		/// </summary>
		// Token: 0x040001CD RID: 461
		LinkLoop,
		/// <summary>
		/// SSH_FX_CANNOT_DELETE
		/// </summary>
		// Token: 0x040001CE RID: 462
		CannotDelete,
		/// <summary>
		/// SSH_FX_INVALID_PARAMETER
		/// </summary>
		// Token: 0x040001CF RID: 463
		InvalidParameter,
		/// <summary>
		/// SSH_FX_FILE_IS_A_DIRECTORY
		/// </summary>
		// Token: 0x040001D0 RID: 464
		FileIsADirectory,
		/// <summary>
		/// SSH_FX_BYTE_RANGE_LOCK_CONFLICT
		/// </summary>
		// Token: 0x040001D1 RID: 465
		ByteRangeLockConflict,
		/// <summary>
		/// SSH_FX_BYTE_RANGE_LOCK_REFUSED
		/// </summary>
		// Token: 0x040001D2 RID: 466
		ByteRangeLockRefused,
		/// <summary>
		/// SSH_FX_DELETE_PENDING
		/// </summary>
		// Token: 0x040001D3 RID: 467
		DeletePending,
		/// <summary>
		/// SSH_FX_FILE_CORRUPT
		/// </summary>
		// Token: 0x040001D4 RID: 468
		FileCorrupt,
		/// <summary>
		/// SSH_FX_OWNER_INVALID
		/// </summary>
		// Token: 0x040001D5 RID: 469
		OwnerInvalid,
		/// <summary>
		/// SSH_FX_GROUP_INVALID
		/// </summary>
		// Token: 0x040001D6 RID: 470
		GroupInvalid,
		/// <summary>
		/// SSH_FX_NO_MATCHING_BYTE_RANGE_LOCK
		/// </summary>
		// Token: 0x040001D7 RID: 471
		NoMatchingByteRangeLock
	}
}
