using System;

namespace Renci.SshNet.Sftp
{
	// Token: 0x0200003A RID: 58
	internal enum SftpMessageTypes : byte
	{
		/// <summary>
		/// SSH_FXP_INIT
		/// </summary>
		// Token: 0x0400018D RID: 397
		Init = 1,
		/// <summary>
		/// SSH_FXP_VERSION
		/// </summary>
		// Token: 0x0400018E RID: 398
		Version,
		/// <summary>
		/// SSH_FXP_OPEN
		/// </summary>
		// Token: 0x0400018F RID: 399
		Open,
		/// <summary>
		/// SSH_FXP_CLOSE
		/// </summary>
		// Token: 0x04000190 RID: 400
		Close,
		/// <summary>
		/// SSH_FXP_READ
		/// </summary>
		// Token: 0x04000191 RID: 401
		Read,
		/// <summary>
		/// SSH_FXP_WRITE
		/// </summary>
		// Token: 0x04000192 RID: 402
		Write,
		/// <summary>
		/// SSH_FXP_LSTAT
		/// </summary>
		// Token: 0x04000193 RID: 403
		LStat,
		/// <summary>
		/// SSH_FXP_FSTAT
		/// </summary>
		// Token: 0x04000194 RID: 404
		FStat,
		/// <summary>
		/// SSH_FXP_SETSTAT
		/// </summary>
		// Token: 0x04000195 RID: 405
		SetStat,
		/// <summary>
		/// SSH_FXP_FSETSTAT
		/// </summary>
		// Token: 0x04000196 RID: 406
		FSetStat,
		/// <summary>
		/// SSH_FXP_OPENDIR
		/// </summary>
		// Token: 0x04000197 RID: 407
		OpenDir,
		/// <summary>
		/// SSH_FXP_READDIR
		/// </summary>
		// Token: 0x04000198 RID: 408
		ReadDir,
		/// <summary>
		/// SSH_FXP_REMOVE
		/// </summary>
		// Token: 0x04000199 RID: 409
		Remove,
		/// <summary>
		/// SSH_FXP_MKDIR
		/// </summary>
		// Token: 0x0400019A RID: 410
		MkDir,
		/// <summary>
		/// SSH_FXP_RMDIR
		/// </summary>
		// Token: 0x0400019B RID: 411
		RmDir,
		/// <summary>
		/// SSH_FXP_REALPATH
		/// </summary>
		// Token: 0x0400019C RID: 412
		RealPath,
		/// <summary>
		/// SSH_FXP_STAT
		/// </summary>
		// Token: 0x0400019D RID: 413
		Stat,
		/// <summary>
		/// SSH_FXP_RENAME
		/// </summary>
		// Token: 0x0400019E RID: 414
		Rename,
		/// <summary>
		/// SSH_FXP_READLINK
		/// </summary>
		// Token: 0x0400019F RID: 415
		ReadLink,
		/// <summary>
		/// SSH_FXP_SYMLINK
		/// </summary>
		// Token: 0x040001A0 RID: 416
		SymLink,
		/// <summary>
		/// SSH_FXP_LINK
		/// </summary>
		// Token: 0x040001A1 RID: 417
		Link,
		/// <summary>
		/// SSH_FXP_BLOCK
		/// </summary>
		// Token: 0x040001A2 RID: 418
		Block,
		/// <summary>
		/// SSH_FXP_UNBLOCK
		/// </summary>
		// Token: 0x040001A3 RID: 419
		Unblock,
		/// <summary>
		/// SSH_FXP_STATUS
		/// </summary>
		// Token: 0x040001A4 RID: 420
		Status = 101,
		/// <summary>
		/// SSH_FXP_HANDLE
		/// </summary>
		// Token: 0x040001A5 RID: 421
		Handle,
		/// <summary>
		/// SSH_FXP_DATA
		/// </summary>
		// Token: 0x040001A6 RID: 422
		Data,
		/// <summary>
		/// SSH_FXP_NAME
		/// </summary>
		// Token: 0x040001A7 RID: 423
		Name,
		/// <summary>
		/// SSH_FXP_ATTRS
		/// </summary>
		// Token: 0x040001A8 RID: 424
		Attrs,
		/// <summary>
		/// SSH_FXP_EXTENDED
		/// </summary>
		// Token: 0x040001A9 RID: 425
		Extended = 200,
		/// <summary>
		/// SSH_FXP_EXTENDED_REPLY
		/// </summary>
		// Token: 0x040001AA RID: 426
		ExtendedReply
	}
}
