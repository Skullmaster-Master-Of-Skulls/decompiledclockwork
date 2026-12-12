using System;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Data.SqlTypes
{
	/// <summary>Exposes SQL Server data that is stored with the FILESTREAM column attribute as a sequence of bytes.</summary>
	// Token: 0x0200015C RID: 348
	public sealed class SqlFileStream : Stream
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlFileStream" /> class.</summary>
		/// <param name="path">The logical path to the file. The path can be retrieved by using the Transact-SQL Pathname function on the underlying FILESTREAM column in the table.</param>
		/// <param name="transactionContext">The transaction context for the <see langword="SqlFileStream" /> object. Applications should return the byte array returned by calling the GET_FILESTREAM_TRANSACTION_CONTEXT method.</param>
		/// <param name="access">The access mode to use when opening the file. Supported <see cref="T:System.IO.FileAccess" /> enumeration values are <see cref="F:System.IO.FileAccess.Read" />, <see cref="F:System.IO.FileAccess.Write" />, and <see cref="F:System.IO.FileAccess.ReadWrite" />.  
		///  When using <see langword="FileAccess.Read" />, the <see langword="SqlFileStream" /> object can be used to read all of the existing data.  
		///  When using <see langword="FileAccess.Write" />, <see langword="SqlFileStream" /> points to a zero byte file. Existing data will be overwritten when the object is closed and the transaction is committed.  
		///  When using <see langword="FileAccess.ReadWrite" />, the <see langword="SqlFileStream" /> points to a file which has all the existing data in it. The handle is positioned at the beginning of the file. You can use one of the <see langword="System.IO" /><see langword="Seek" /> methods to move the handle position within the file to write or append new data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is a null reference, or <paramref name="transactionContext" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// <paramref name="path" /> begins with "\\.\", for example "\\.\PHYSICALDRIVE0 ".  
		/// The handle returned by the call to NTCreateFile is not of type FILE_TYPE_DISK.  
		/// <paramref name="options" /> contains an unsupported value.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified <paramref name="path" /> is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The access requested is not permitted by the operating system for the specified path. This occurs when Write or ReadWrite access is specified, and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.InvalidOperationException">NtCreateFile fails with error code set to ERROR_SHARING_VIOLATION.</exception>
		// Token: 0x06001572 RID: 5490 RVA: 0x000A2298 File Offset: 0x000A1698
		public SqlFileStream(string path, byte[] transactionContext, FileAccess access)
			: this(path, transactionContext, access, FileOptions.None, 0L)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlFileStream" /> class.</summary>
		/// <param name="path">The logical path to the file. The path can be retrieved by using the Transact-SQL Pathname function on the underlying FILESTREAM column in the table.</param>
		/// <param name="transactionContext">The transaction context for the <see langword="SqlFileStream" /> object. When set to null, an implicit transaction will be used for the <see langword="SqlFileStream" /> object. Applications should return the byte array returned by calling the GET_FILESTREAM_TRANSACTION_CONTEXT method.</param>
		/// <param name="access">The access mode to use when opening the file. Supported <see cref="T:System.IO.FileAccess" /> enumeration values are <see cref="F:System.IO.FileAccess.Read" />, <see cref="F:System.IO.FileAccess.Write" />, and <see cref="F:System.IO.FileAccess.ReadWrite" />.  
		///  When using <see langword="FileAccess.Read" />, the <see langword="SqlFileStream" /> object can be used to read all of the existing data.  
		///  When using <see langword="FileAccess.Write" />, <see langword="SqlFileStream" /> points to a zero byte file. Existing data will be overwritten when the object is closed and the transaction is committed.  
		///  When using <see langword="FileAccess.ReadWrite" />, the <see langword="SqlFileStream" /> points to a file which has all the existing data in it. The handle is positioned at the beginning of the file. You can use one of the <see langword="System.IO" /><see langword="Seek" /> methods to move the handle position within the file to write or append new data.</param>
		/// <param name="options">Specifies the option to use while opening the file. Supported <see cref="T:System.IO.FileOptions" /> values are <see cref="F:System.IO.FileOptions.Asynchronous" />, <see cref="F:System.IO.FileOptions.WriteThrough" />, <see cref="F:System.IO.FileOptions.SequentialScan" />, and <see cref="F:System.IO.FileOptions.RandomAccess" />.</param>
		/// <param name="allocationSize">The allocation size to use while creating a file. If set to 0, the default value is used.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="path" /> is a null reference, or <paramref name="transactionContext" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="path" /> is an empty string (""), contains only white space, or contains one or more invalid characters.  
		/// <paramref name="path" /> begins with "\\.\", for example "\\.\PHYSICALDRIVE0 ".  
		/// The handle returned by call to NTCreateFile is not of type FILE_TYPE_DISK.  
		/// <paramref name="options" /> contains an unsupported value.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The file cannot be found.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The specified <paramref name="path" /> is invalid, such as being on an unmapped drive.</exception>
		/// <exception cref="T:System.UnauthorizedAccessException">The access requested is not permitted by the operating system for the specified path. This occurs when Write or ReadWrite access is specified, and the file or directory is set for read-only access.</exception>
		/// <exception cref="T:System.InvalidOperationException">NtCreateFile fails with error code set to ERROR_SHARING_VIOLATION.</exception>
		// Token: 0x06001573 RID: 5491 RVA: 0x000A22B4 File Offset: 0x000A16B4
		public SqlFileStream(string path, byte[] transactionContext, FileAccess access, FileOptions options, long allocationSize)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlFileStream.ctor|API> %d# access=%d options=%d path='%ls' ", this.ObjectID, (int)access, (int)options, path);
			try
			{
				if (transactionContext == null)
				{
					throw ADP.ArgumentNull("transactionContext");
				}
				if (path == null)
				{
					throw ADP.ArgumentNull("path");
				}
				this.m_disposed = false;
				this.m_fs = null;
				this.OpenSqlFileStream(path, transactionContext, access, options, allocationSize);
				this.Name = path;
				this.TransactionContext = transactionContext;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x000A2358 File Offset: 0x000A1758
		~SqlFileStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x000A2394 File Offset: 0x000A1794
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this.m_disposed)
				{
					try
					{
						if (disposing && this.m_fs != null)
						{
							this.m_fs.Close();
							this.m_fs = null;
						}
					}
					finally
					{
						this.m_disposed = true;
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		/// <summary>Gets the logical path of the <see cref="T:System.Data.SqlTypes.SqlFileStream" /> passed to the constructor.</summary>
		/// <returns>A string value indicating the name of the <see cref="T:System.Data.SqlTypes.SqlFileStream" />.</returns>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x000A2410 File Offset: 0x000A1810
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x000A2424 File Offset: 0x000A1824
		public string Name
		{
			get
			{
				return this.m_path;
			}
			private set
			{
				this.m_path = SqlFileStream.GetFullPathInternal(value);
			}
		}

		/// <summary>Gets or sets the transaction context for this <see cref="T:System.Data.SqlTypes.SqlFileStream" /> object.</summary>
		/// <returns>The <paramref name="transactionContext" /> array that was passed to the constructor for this <see cref="T:System.Data.SqlTypes.SqlFileStream" /> object.</returns>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x000A2440 File Offset: 0x000A1840
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x000A2468 File Offset: 0x000A1868
		public byte[] TransactionContext
		{
			get
			{
				if (this.m_txn == null)
				{
					return null;
				}
				return (byte[])this.m_txn.Clone();
			}
			private set
			{
				this.m_txn = (byte[])value.Clone();
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports reading.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream supports reading; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x000A2488 File Offset: 0x000A1888
		public override bool CanRead
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.CanRead;
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports seeking.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream supports seeking; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x000A24B0 File Offset: 0x000A18B0
		public override bool CanSeek
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.CanSeek;
			}
		}

		/// <summary>Gets a value indicating whether the current stream can time out.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream can time out; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x000A24D8 File Offset: 0x000A18D8
		[ComVisible(false)]
		public override bool CanTimeout
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.CanTimeout;
			}
		}

		/// <summary>Gets a value indicating whether the current stream supports writing.</summary>
		/// <returns>
		///   <see langword="true" /> if the current stream supports writing; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600157D RID: 5501 RVA: 0x000A2500 File Offset: 0x000A1900
		public override bool CanWrite
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.CanWrite;
			}
		}

		/// <summary>Gets a value indicating the length of the current stream in bytes.</summary>
		/// <returns>An <see cref="T:System.Int64" /> indicating the length of the current stream in bytes.</returns>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x000A2528 File Offset: 0x000A1928
		public override long Length
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.Length;
			}
		}

		/// <summary>Gets or sets the position within the current stream.</summary>
		/// <returns>The current position within the <see cref="T:System.Data.SqlTypes.SqlFileStream" />.</returns>
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600157F RID: 5503 RVA: 0x000A2550 File Offset: 0x000A1950
		// (set) Token: 0x06001580 RID: 5504 RVA: 0x000A2578 File Offset: 0x000A1978
		public override long Position
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.Position;
			}
			set
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				this.m_fs.Position = value;
			}
		}

		/// <summary>Gets or sets a value, in milliseconds, that determines how long the stream will attempt to read before timing out.</summary>
		/// <returns>A value, in milliseconds, that determines how long the stream will attempt to read before timing out.</returns>
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x000A25A0 File Offset: 0x000A19A0
		// (set) Token: 0x06001582 RID: 5506 RVA: 0x000A25C8 File Offset: 0x000A19C8
		[ComVisible(false)]
		public override int ReadTimeout
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.ReadTimeout;
			}
			set
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				this.m_fs.ReadTimeout = value;
			}
		}

		/// <summary>Gets or sets a value, in milliseconds, that determines how long the stream will attempt to write before timing out.</summary>
		/// <returns>A value, in milliseconds, that determines how long the stream will attempt to write before timing out.</returns>
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x000A25F0 File Offset: 0x000A19F0
		// (set) Token: 0x06001584 RID: 5508 RVA: 0x000A2618 File Offset: 0x000A1A18
		[ComVisible(false)]
		public override int WriteTimeout
		{
			get
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				return this.m_fs.WriteTimeout;
			}
			set
			{
				if (this.m_disposed)
				{
					throw ADP.ObjectDisposed(this);
				}
				this.m_fs.WriteTimeout = value;
			}
		}

		/// <summary>clears all buffers for this stream and causes any buffered data to be written to the underlying device.</summary>
		// Token: 0x06001585 RID: 5509 RVA: 0x000A2640 File Offset: 0x000A1A40
		public override void Flush()
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			this.m_fs.Flush();
		}

		/// <summary>Begins an asynchronous read operation.</summary>
		/// <param name="buffer">The buffer to read the data into.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> at which to begin writing data read from the stream.</param>
		/// <param name="count">The maximum number of bytes to read.</param>
		/// <param name="callback">An optional asynchronous callback, to be called when the read is complete.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous read request from other requests</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the asynchronous read, which could still be pending.</returns>
		/// <exception cref="T:System.NotSupportedException">Reading data is not supported on the stream.</exception>
		// Token: 0x06001586 RID: 5510 RVA: 0x000A2668 File Offset: 0x000A1A68
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			return this.m_fs.BeginRead(buffer, offset, count, callback, state);
		}

		/// <summary>Waits for the pending asynchronous read to complete.</summary>
		/// <param name="asyncResult">The reference to the pending asynchronous request to finish.</param>
		/// <returns>The number of bytes read from the stream, between zero (0) and the number of bytes you requested. Streams return zero (0) only at the end of the stream, otherwise, they should block until at least one byte is available.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding <see langword="BeginRead" /> method.</exception>
		// Token: 0x06001587 RID: 5511 RVA: 0x000A2698 File Offset: 0x000A1A98
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			return this.m_fs.EndRead(asyncResult);
		}

		/// <summary>Begins an asynchronous write operation.</summary>
		/// <param name="buffer">The buffer to write data from.</param>
		/// <param name="offset">The byte offset in <paramref name="buffer" /> from which to begin writing.</param>
		/// <param name="count">The maximum number of bytes to write.</param>
		/// <param name="callback">An optional asynchronous callback, to be called when the write is complete.</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that represents the asynchronous write, which could still be pending.</returns>
		/// <exception cref="T:System.NotSupportedException">Writing data is not supported on the stream.</exception>
		// Token: 0x06001588 RID: 5512 RVA: 0x000A26C0 File Offset: 0x000A1AC0
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			IAsyncResult asyncResult = this.m_fs.BeginWrite(buffer, offset, count, callback, state);
			if (count == 1)
			{
				this.m_fs.Flush();
			}
			return asyncResult;
		}

		/// <summary>Ends an asynchronous write operation.</summary>
		/// <param name="asyncResult">A reference to the outstanding asynchronous I/O request.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.IAsyncResult" /> object did not come from the corresponding <see langword="BeginWrite" /> method.</exception>
		// Token: 0x06001589 RID: 5513 RVA: 0x000A2700 File Offset: 0x000A1B00
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			this.m_fs.EndWrite(asyncResult);
		}

		/// <summary>Sets the position within the current stream.</summary>
		/// <param name="offset">A byte offset relative to the <paramref name="origin" /> parameter</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point used to obtain the new position</param>
		/// <returns>The new position within the current stream.</returns>
		// Token: 0x0600158A RID: 5514 RVA: 0x000A2728 File Offset: 0x000A1B28
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			return this.m_fs.Seek(offset, origin);
		}

		/// <summary>Sets the length of the current stream.</summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.NotSupportedException">The object does not support reading of data.</exception>
		// Token: 0x0600158B RID: 5515 RVA: 0x000A2754 File Offset: 0x000A1B54
		public override void SetLength(long value)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			this.m_fs.SetLength(value);
		}

		/// <summary>Reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.</summary>
		/// <param name="buffer">An array of bytes. When this method returns, the buffer contains the specified byte array with the values between offset and (offset + count - 1) replaced by the bytes read from the current source.</param>
		/// <param name="offset">The zero-based byte offset in buffer at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <returns>The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero (0) if the end of the stream has been reached.</returns>
		/// <exception cref="T:System.NotSupportedException">The object does not support reading of data.</exception>
		// Token: 0x0600158C RID: 5516 RVA: 0x000A277C File Offset: 0x000A1B7C
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			return this.m_fs.Read(buffer, offset, count);
		}

		/// <summary>Reads a byte from the stream and advances the position within the stream by one byte, or returns -1 if at the end of the stream.</summary>
		/// <returns>The unsigned byte cast to an <see cref="T:System.Int32" />, or -1 if at the end of the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">The object does not support reading of data.</exception>
		// Token: 0x0600158D RID: 5517 RVA: 0x000A27A8 File Offset: 0x000A1BA8
		public override int ReadByte()
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			return this.m_fs.ReadByte();
		}

		/// <summary>Writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.</summary>
		/// <param name="buffer">An array of bytes. This method copies <paramref name="count" /> bytes from <paramref name="buffer" /> to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <exception cref="T:System.NotSupportedException">The object does not support writing of data.</exception>
		// Token: 0x0600158E RID: 5518 RVA: 0x000A27D0 File Offset: 0x000A1BD0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			this.m_fs.Write(buffer, offset, count);
			if (count == 1)
			{
				this.m_fs.Flush();
			}
		}

		/// <summary>Writes a byte to the current position in the stream and advances the position within the stream by one byte.</summary>
		/// <param name="value">The byte to write to the stream.</param>
		/// <exception cref="T:System.NotSupportedException">The object does not support writing of data.</exception>
		// Token: 0x0600158F RID: 5519 RVA: 0x000A280C File Offset: 0x000A1C0C
		public override void WriteByte(byte value)
		{
			if (this.m_disposed)
			{
				throw ADP.ObjectDisposed(this);
			}
			this.m_fs.WriteByte(value);
			this.m_fs.Flush();
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000A2840 File Offset: 0x000A1C40
		[Conditional("DEBUG")]
		private static void AssertPathFormat(string path)
		{
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000A2850 File Offset: 0x000A1C50
		private static string GetFullPathInternal(string path)
		{
			path = path.Trim();
			if (path.Length == 0)
			{
				throw ADP.Argument(Res.GetString("SqlFileStream_InvalidPath"), "path");
			}
			if (path.Length > 32766)
			{
				throw ADP.Argument(Res.GetString("SqlFileStream_InvalidPath"), "path");
			}
			if (path.IndexOfAny(SqlFileStream.InvalidPathChars) >= 0)
			{
				throw ADP.Argument(Res.GetString("SqlFileStream_InvalidPath"), "path");
			}
			if (!path.StartsWith("\\\\", StringComparison.OrdinalIgnoreCase))
			{
				throw ADP.Argument(Res.GetString("SqlFileStream_InvalidPath"), "path");
			}
			path = UnsafeNativeMethods.SafeGetFullPathName(path);
			if (path.StartsWith("\\\\.\\", StringComparison.Ordinal))
			{
				throw ADP.Argument(Res.GetString("SqlFileStream_PathNotValidDiskResource"), "path");
			}
			return path;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x000A2918 File Offset: 0x000A1D18
		private static void DemandAccessPermission(string path, FileAccess access)
		{
			FileIOPermissionAccess fileIOPermissionAccess;
			switch (access)
			{
			case FileAccess.Read:
				fileIOPermissionAccess = FileIOPermissionAccess.Read;
				goto IL_0020;
			case FileAccess.Write:
				fileIOPermissionAccess = FileIOPermissionAccess.Write;
				goto IL_0020;
			}
			fileIOPermissionAccess = FileIOPermissionAccess.Read | FileIOPermissionAccess.Write;
			IL_0020:
			bool flag = false;
			try
			{
				FileIOPermission fileIOPermission = new FileIOPermission(fileIOPermissionAccess, path);
				fileIOPermission.Demand();
			}
			catch (PathTooLongException ex)
			{
				flag = true;
				ADP.TraceExceptionWithoutRethrow(ex);
			}
			if (flag)
			{
				new FileIOPermission(PermissionState.Unrestricted)
				{
					AllFiles = fileIOPermissionAccess
				}.Demand();
			}
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x000A2998 File Offset: 0x000A1D98
		private void OpenSqlFileStream(string path, byte[] transactionContext, FileAccess access, FileOptions options, long allocationSize)
		{
			if (access != FileAccess.Read && access != FileAccess.Write && access != FileAccess.ReadWrite)
			{
				throw ADP.ArgumentOutOfRange("access");
			}
			if ((options & (FileOptions)671088639) != FileOptions.None)
			{
				throw ADP.ArgumentOutOfRange("options");
			}
			path = SqlFileStream.GetFullPathInternal(path);
			SqlFileStream.DemandAccessPermission(path, access);
			FileFullEaInformation fileFullEaInformation = null;
			SecurityQualityOfService securityQualityOfService = null;
			UnicodeString unicodeString = null;
			SafeFileHandle safeFileHandle = null;
			int num = 1048704;
			uint num2 = 0U;
			FileShare fileShare;
			uint num3;
			switch (access)
			{
			case FileAccess.Read:
				num |= 1;
				fileShare = FileShare.Read | FileShare.Write | FileShare.Delete;
				num3 = 1U;
				goto IL_008C;
			case FileAccess.Write:
				num |= 2;
				fileShare = FileShare.Read | FileShare.Delete;
				num3 = 4U;
				goto IL_008C;
			}
			num |= 3;
			fileShare = FileShare.Read | FileShare.Delete;
			num3 = 4U;
			IL_008C:
			if ((options & FileOptions.WriteThrough) != FileOptions.None)
			{
				num2 |= 2U;
			}
			if ((options & FileOptions.Asynchronous) == FileOptions.None)
			{
				num2 |= 32U;
			}
			if ((options & FileOptions.SequentialScan) != FileOptions.None)
			{
				num2 |= 4U;
			}
			if ((options & FileOptions.RandomAccess) != FileOptions.None)
			{
				num2 |= 2048U;
			}
			try
			{
				fileFullEaInformation = new FileFullEaInformation(transactionContext);
				securityQualityOfService = new SecurityQualityOfService(UnsafeNativeMethods.SecurityImpersonationLevel.SecurityAnonymous, false, false);
				string text = SqlFileStream.InitializeNtPath(path);
				unicodeString = new UnicodeString(text);
				UnsafeNativeMethods.OBJECT_ATTRIBUTES object_ATTRIBUTES;
				object_ATTRIBUTES.length = Marshal.SizeOf(typeof(UnsafeNativeMethods.OBJECT_ATTRIBUTES));
				object_ATTRIBUTES.rootDirectory = IntPtr.Zero;
				object_ATTRIBUTES.attributes = 64;
				object_ATTRIBUTES.securityDescriptor = IntPtr.Zero;
				object_ATTRIBUTES.securityQualityOfService = securityQualityOfService;
				object_ATTRIBUTES.objectName = unicodeString;
				uint num4 = 0U;
				uint num5;
				UnsafeNativeMethods.SetErrorModeWrapper(1U, out num5);
				try
				{
					Bid.Trace("<sc.SqlFileStream.OpenSqlFileStream|ADV> %d#, desiredAccess=0x%08x, allocationSize=%I64d, fileAttributes=0x%08x, shareAccess=0x%08x, dwCreateDisposition=0x%08x, createOptions=0x%08x\n", this.ObjectID, num, allocationSize, 0U, (int)fileShare, num3, num2);
					UnsafeNativeMethods.IO_STATUS_BLOCK io_STATUS_BLOCK;
					num4 = UnsafeNativeMethods.NtCreateFile(out safeFileHandle, num, ref object_ATTRIBUTES, out io_STATUS_BLOCK, ref allocationSize, 0U, fileShare, num3, num2, fileFullEaInformation, (uint)fileFullEaInformation.Length);
				}
				finally
				{
					UnsafeNativeMethods.SetErrorModeWrapper(num5, out num5);
				}
				if (num4 <= 3221225485U)
				{
					if (num4 != 0U)
					{
						if (num4 == 3221225485U)
						{
							throw ADP.Argument(Res.GetString("SqlFileStream_InvalidParameter"));
						}
					}
					else
					{
						if (safeFileHandle.IsInvalid)
						{
							Win32Exception ex = new Win32Exception(6);
							ADP.TraceExceptionAsReturnValue(ex);
							throw ex;
						}
						UnsafeNativeMethods.FileType fileType = UnsafeNativeMethods.GetFileType(safeFileHandle);
						if (fileType != UnsafeNativeMethods.FileType.Disk)
						{
							safeFileHandle.Dispose();
							throw ADP.Argument(Res.GetString("SqlFileStream_PathNotValidDiskResource"));
						}
						if (access == FileAccess.ReadWrite)
						{
							uint num6 = UnsafeNativeMethods.CTL_CODE(9, 2392, 0, 0);
							uint num7 = 0U;
							if (!UnsafeNativeMethods.DeviceIoControl(safeFileHandle, num6, IntPtr.Zero, 0U, IntPtr.Zero, 0U, out num7, IntPtr.Zero))
							{
								Win32Exception ex2 = new Win32Exception(Marshal.GetLastWin32Error());
								ADP.TraceExceptionAsReturnValue(ex2);
								throw ex2;
							}
						}
						bool flag = false;
						try
						{
							SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
							securityPermission.Assert();
							flag = true;
							this.m_fs = new FileStream(safeFileHandle, access, 1, (options & FileOptions.Asynchronous) > FileOptions.None);
						}
						finally
						{
							if (flag)
							{
								CodeAccessPermission.RevertAssert();
							}
						}
						return;
					}
				}
				else
				{
					if (num4 == 3221225524U)
					{
						DirectoryNotFoundException ex3 = new DirectoryNotFoundException();
						ADP.TraceExceptionAsReturnValue(ex3);
						throw ex3;
					}
					if (num4 == 3221225539U)
					{
						throw ADP.InvalidOperation(Res.GetString("SqlFileStream_FileAlreadyInTransaction"));
					}
				}
				uint num8 = UnsafeNativeMethods.RtlNtStatusToDosError(num4);
				if (num8 == 317U)
				{
					num8 = num4;
				}
				Win32Exception ex4 = new Win32Exception((int)num8);
				ADP.TraceExceptionAsReturnValue(ex4);
				throw ex4;
			}
			catch
			{
				if (safeFileHandle != null && !safeFileHandle.IsInvalid)
				{
					safeFileHandle.Dispose();
				}
				throw;
			}
			finally
			{
				if (fileFullEaInformation != null)
				{
					fileFullEaInformation.Dispose();
					fileFullEaInformation = null;
				}
				if (securityQualityOfService != null)
				{
					securityQualityOfService.Dispose();
					securityQualityOfService = null;
				}
				if (unicodeString != null)
				{
					unicodeString.Dispose();
					unicodeString = null;
				}
			}
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x000A2D10 File Offset: 0x000A2110
		private static string InitializeNtPath(string path)
		{
			string text = "\\??\\UNC\\{0}\\{1}";
			string text2 = Guid.NewGuid().ToString("N");
			return string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				path.Trim(new char[] { '\\' }),
				text2
			});
		}

		// Token: 0x04000DD6 RID: 3542
		private static int _objectTypeCount;

		// Token: 0x04000DD7 RID: 3543
		internal readonly int ObjectID = Interlocked.Increment(ref SqlFileStream._objectTypeCount);

		// Token: 0x04000DD8 RID: 3544
		internal const int DefaultBufferSize = 1;

		// Token: 0x04000DD9 RID: 3545
		private const ushort IoControlCodeFunctionCode = 2392;

		// Token: 0x04000DDA RID: 3546
		private FileStream m_fs;

		// Token: 0x04000DDB RID: 3547
		private string m_path;

		// Token: 0x04000DDC RID: 3548
		private byte[] m_txn;

		// Token: 0x04000DDD RID: 3549
		private bool m_disposed;

		// Token: 0x04000DDE RID: 3550
		private static readonly char[] InvalidPathChars = Path.GetInvalidPathChars();

		// Token: 0x04000DDF RID: 3551
		private const int MaxWin32PathLength = 32766;
	}
}
