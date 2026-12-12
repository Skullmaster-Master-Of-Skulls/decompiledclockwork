using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
///     Provides asynchronous wrappers for .NET Framework operations.
/// </summary>
// Token: 0x02000003 RID: 3
public static class AsyncExtensions
{
	/// <summary>
	/// Reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.
	/// </summary>
	/// <returns>A Task that represents the asynchronous read.</returns>
	/// <param name="source">The source.</param>
	/// <param name="buffer">The buffer to read data into. </param>
	/// <param name="offset">The byte offset in  at which to begin reading. </param>
	/// <param name="count">The maximum number of bytes to read. </param>
	/// <exception cref="T:System.ArgumentException">The array length minus  is less than <paramref name="count" />. </exception>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException"> or <paramref name="count" /> is negative. </exception>
	/// <exception cref="T:System.IO.IOException">An asynchronous read was attempted past the end of the file. </exception>
	// Token: 0x06000007 RID: 7 RVA: 0x000021BC File Offset: 0x000003BC
	public static Task<int> ReadAsync(this Stream source, byte[] buffer, int offset, int count)
	{
		return source.ReadAsync(buffer, offset, count, CancellationToken.None);
	}

	/// <summary>
	/// Reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.
	/// </summary>
	/// <returns>A Task that represents the asynchronous read.</returns>
	/// <param name="source">The source.</param>
	/// <param name="buffer">The buffer to read data into. </param>
	/// <param name="offset">The byte offset in  at which to begin reading. </param>
	/// <param name="count">The maximum number of bytes to read. </param>
	///  <param name="cancellationToken">The cancellation token.</param>
	/// <exception cref="T:System.ArgumentException">The array length minus  is less than <paramref name="count" />. </exception>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException"> or <paramref name="count" /> is negative. </exception>
	/// <exception cref="T:System.IO.IOException">An asynchronous read was attempted past the end of the file. </exception>
	// Token: 0x06000008 RID: 8 RVA: 0x000021CC File Offset: 0x000003CC
	public static Task<int> ReadAsync(this Stream source, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation<int>(cancellationToken);
		}
		return Task<int>.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(source.BeginRead), new Func<IAsyncResult, int>(source.EndRead), buffer, offset, count, null);
	}

	/// <summary>
	/// Writes asynchronously a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.
	/// </summary>
	/// <returns>A Task that represents the asynchronous write.</returns>
	/// <param name="source">The source.</param>
	/// <param name="buffer">The buffer containing data to write to the current stream.</param>
	/// <param name="offset">The zero-based byte offset in  at which to begin copying bytes to the current stream.</param>
	/// <param name="count">The maximum number of bytes to write. </param>
	/// <exception cref="T:System.ArgumentException"> length minus <paramref name="offset" /> is less than <paramref name="count" />. </exception>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException"> or <paramref name="count" /> is negative. </exception>
	/// <exception cref="T:System.NotSupportedException">The stream does not support writing. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The stream is closed. </exception>
	/// <exception cref="T:System.IO.IOException">An I/O error occurred. </exception>
	// Token: 0x06000009 RID: 9 RVA: 0x00002207 File Offset: 0x00000407
	public static Task WriteAsync(this Stream source, byte[] buffer, int offset, int count)
	{
		return source.WriteAsync(buffer, offset, count, CancellationToken.None);
	}

	/// <summary>
	/// Writes asynchronously a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.
	/// </summary>
	/// <returns>A Task that represents the asynchronous write.</returns>
	/// <param name="source">The source.</param>
	/// <param name="buffer">The buffer containing data to write to the current stream.</param>
	/// <param name="offset">The zero-based byte offset in  at which to begin copying bytes to the current stream.</param>
	/// <param name="count">The maximum number of bytes to write. </param>
	///  <param name="cancellationToken">The cancellation token.</param>
	/// <exception cref="T:System.ArgumentException"> length minus <paramref name="offset" /> is less than <paramref name="count" />. </exception>
	/// <exception cref="T:System.ArgumentNullException"> is null. </exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException"> or <paramref name="count" /> is negative. </exception>
	/// <exception cref="T:System.NotSupportedException">The stream does not support writing. </exception>
	/// <exception cref="T:System.ObjectDisposedException">The stream is closed. </exception>
	/// <exception cref="T:System.IO.IOException">An I/O error occurred. </exception>
	// Token: 0x0600000A RID: 10 RVA: 0x00002217 File Offset: 0x00000417
	public static Task WriteAsync(this Stream source, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation(cancellationToken);
		}
		return Task.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(source.BeginWrite), new Action<IAsyncResult>(source.EndWrite), buffer, offset, count, null);
	}

	/// <summary>
	/// Flushes asynchronously the current stream.
	/// </summary>
	/// <returns>A Task that represents the asynchronous flush.</returns>
	// Token: 0x0600000B RID: 11 RVA: 0x00002252 File Offset: 0x00000452
	public static Task FlushAsync(this Stream source)
	{
		return source.FlushAsync(CancellationToken.None);
	}

	/// <summary>
	/// Flushes asynchronously the current stream.
	/// </summary>
	/// <returns>A Task that represents the asynchronous flush.</returns>
	// Token: 0x0600000C RID: 12 RVA: 0x0000226C File Offset: 0x0000046C
	public static Task FlushAsync(this Stream source, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return TaskServices.FromCancellation(cancellationToken);
		}
		return Task.Factory.StartNew(delegate(object s)
		{
			((Stream)s).Flush();
		}, source, cancellationToken, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>
	/// Reads all the bytes from the current stream and writes them to the destination stream.
	/// </summary>
	/// <param name="source">The source stream.</param>
	/// <param name="destination">The stream that will contain the contents of the current stream.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x0600000D RID: 13 RVA: 0x000022B8 File Offset: 0x000004B8
	public static Task CopyToAsync(this Stream source, Stream destination)
	{
		return source.CopyToAsync(destination, 4096);
	}

	/// <summary>
	/// Reads all the bytes from the current stream and writes them to the destination stream.
	/// </summary>
	/// <param name="source">The source stream.</param>
	/// <param name="destination">The stream that will contain the contents of the current stream.</param>
	/// <param name="bufferSize">The size of the buffer. This value must be greater than zero. The default size is 4096.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x0600000E RID: 14 RVA: 0x000022C6 File Offset: 0x000004C6
	public static Task CopyToAsync(this Stream source, Stream destination, int bufferSize)
	{
		return source.CopyToAsync(destination, bufferSize, CancellationToken.None);
	}

	/// <summary>
	/// Reads all the bytes from the current stream and writes them to the destination stream.
	/// </summary>
	/// <param name="source">The source stream.</param>
	/// <param name="destination">The stream that will contain the contents of the current stream.</param>
	/// <param name="bufferSize">The size of the buffer. This value must be greater than zero. The default size is 4096.</param>
	/// <param name="cancellationToken">The cancellation token to use to cancel the asynchronous operation.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x0600000F RID: 15 RVA: 0x000022D8 File Offset: 0x000004D8
	public static Task CopyToAsync(this Stream source, Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (bufferSize <= 0)
		{
			throw new ArgumentOutOfRangeException("bufferSize");
		}
		if (!source.CanRead && !source.CanWrite)
		{
			throw new ObjectDisposedException("source");
		}
		if (!destination.CanRead && !destination.CanWrite)
		{
			throw new ObjectDisposedException("destination");
		}
		if (!source.CanRead)
		{
			throw new NotSupportedException();
		}
		if (!destination.CanWrite)
		{
			throw new NotSupportedException();
		}
		return source.CopyToAsyncInternal(destination, bufferSize, cancellationToken);
	}

	/// <summary>
	/// Reads all the bytes from the current stream and writes them to the destination stream.
	/// </summary>
	/// <param name="source">The source stream.</param>
	/// <param name="destination">The stream that will contain the contents of the current stream.</param>
	/// <param name="bufferSize">The size of the buffer. This value must be greater than zero. The default size is 4096.</param>
	/// <param name="cancellationToken">The cancellation token to use to cancel the asynchronous operation.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000010 RID: 16 RVA: 0x00002528 File Offset: 0x00000728
	private static async Task CopyToAsyncInternal(this Stream source, Stream destination, int bufferSize, CancellationToken cancellationToken)
	{
		byte[] buffer = new byte[bufferSize];
		int bytesRead;
		while ((bytesRead = await source.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait<int>(false)) > 0)
		{
			await destination.WriteAsync(buffer, 0, bytesRead, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Reads a maximum of count characters from the reader asynchronously and writes
	/// the data to buffer, beginning at index.
	/// </summary>
	/// <param name="buffer">
	/// When the operation completes, contains the specified character array with the
	/// values between index and (index + count - 1) replaced by the characters read
	/// from the current source.
	/// </param>
	/// <param name="count">
	/// The maximum number of characters to read. If the end of the stream is reached
	/// before count of characters is read into buffer, the current method returns.
	/// </param>
	/// <param name="index">The place in buffer at which to begin writing.</param>
	/// <param name="source">the source reader.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000011 RID: 17 RVA: 0x000025B0 File Offset: 0x000007B0
	public static Task<int> ReadAsync(this TextReader source, char[] buffer, int index, int count)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return Task.Factory.StartNew<int>(() => source.Read(buffer, index, count), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>
	/// Reads asynchronously a maximum of count characters from the current stream, and writes the
	/// data to buffer, beginning at index.
	/// </summary>
	/// <param name="source">The source reader.</param>
	/// <param name="buffer">
	/// When this method returns, this parameter contains the specified character
	/// array with the values between index and (index + count -1) replaced by the
	/// characters read from the current source.
	/// </param>
	/// <param name="index">The position in buffer at which to begin writing.</param>
	/// <param name="count">The maximum number of characters to read.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000012 RID: 18 RVA: 0x0000263C File Offset: 0x0000083C
	public static Task<int> ReadBlockAsync(this TextReader source, char[] buffer, int index, int count)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return Task.Factory.StartNew<int>(() => source.ReadBlock(buffer, index, count), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>
	/// Reads a line of characters from the reader and returns the string asynchronously.
	/// </summary>
	/// <param name="source">the source reader.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000013 RID: 19 RVA: 0x000026B4 File Offset: 0x000008B4
	public static Task<string> ReadLineAsync(this TextReader source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return Task.Factory.StartNew<string>(() => source.ReadLine(), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>
	/// Reads all characters from the current position to the end of the TextReader
	/// and returns them as one string asynchronously.
	/// </summary>
	/// <param name="source">the source reader.</param>
	/// <returns>A Task that represents the asynchronous operation.</returns>
	// Token: 0x06000014 RID: 20 RVA: 0x00002718 File Offset: 0x00000918
	public static Task<string> ReadToEndAsync(this TextReader source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		return Task.Factory.StartNew<string>(() => source.ReadToEnd(), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a string asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="value">The string to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x06000015 RID: 21 RVA: 0x00002784 File Offset: 0x00000984
	public static Task WriteAsync(this TextWriter target, string value)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.Write(value);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a char asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="value">The char to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x06000016 RID: 22 RVA: 0x000027F4 File Offset: 0x000009F4
	public static Task WriteAsync(this TextWriter target, char value)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.Write(value);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a char array asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="buffer">The buffer to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x06000017 RID: 23 RVA: 0x00002849 File Offset: 0x00000A49
	public static Task WriteAsync(this TextWriter target, char[] buffer)
	{
		return target.WriteAsync(buffer, 0, buffer.Length);
	}

	/// <summary>Writes a subarray of characters asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="buffer">The buffer to write.</param>
	/// <param name="index">Starting index in the buffer.</param>
	/// <param name="count">The number of characters to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x06000018 RID: 24 RVA: 0x00002880 File Offset: 0x00000A80
	public static Task WriteAsync(this TextWriter target, char[] buffer, int index, int count)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.Write(buffer, index, count);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a line terminator asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x06000019 RID: 25 RVA: 0x000028F8 File Offset: 0x00000AF8
	public static Task WriteLineAsync(this TextWriter target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.WriteLine();
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a string followed by a line terminator asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="value">The string to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x0600001A RID: 26 RVA: 0x00002964 File Offset: 0x00000B64
	public static Task WriteLineAsync(this TextWriter target, string value)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.WriteLine(value);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a char followed by a line terminator asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="value">The char to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x0600001B RID: 27 RVA: 0x000029D4 File Offset: 0x00000BD4
	public static Task WriteLineAsync(this TextWriter target, char value)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.WriteLine(value);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Writes a char array followed by a line terminator asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="buffer">The buffer to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x0600001C RID: 28 RVA: 0x00002A29 File Offset: 0x00000C29
	public static Task WriteLineAsync(this TextWriter target, char[] buffer)
	{
		return target.WriteLineAsync(buffer, 0, buffer.Length);
	}

	/// <summary>Writes a subarray of characters followed by a line terminator asynchronously to a text stream.</summary>
	/// <param name="target">The writer.</param>
	/// <param name="buffer">The buffer to write.</param>
	/// <param name="index">Starting index in the buffer.</param>
	/// <param name="count">The number of characters to write.</param>
	/// <returns>A Task representing the asynchronous write.</returns>
	// Token: 0x0600001D RID: 29 RVA: 0x00002A60 File Offset: 0x00000C60
	public static Task WriteLineAsync(this TextWriter target, char[] buffer, int index, int count)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.WriteLine(buffer, index, count);
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>
	/// Clears all buffers for the current writer and causes any buffered data to
	/// be written to the underlying device.
	/// </summary>
	/// <param name="target">The writer.</param>
	/// <returns>A Task representing the asynchronous flush.</returns>
	// Token: 0x0600001E RID: 30 RVA: 0x00002AD8 File Offset: 0x00000CD8
	public static Task FlushAsync(this TextWriter target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		return Task.Factory.StartNew(delegate
		{
			target.Flush();
		}, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
	}

	/// <summary>Starts an asynchronous request for a web resource.</summary>
	/// <returns>Task that represents the asynchronous request.</returns>
	/// <exception cref="T:System.InvalidOperationException">The stream is already in use by a previous call to . </exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x0600001F RID: 31 RVA: 0x00002B60 File Offset: 0x00000D60
	public static Task<WebResponse> GetResponseAsync(this WebRequest source)
	{
		return Task.Factory.StartNew<Task<WebResponse>>(() => Task<WebResponse>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetResponse), new Func<IAsyncResult, WebResponse>(source.EndGetResponse), null), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).Unwrap<WebResponse>();
	}

	/// <summary>Starts an asynchronous request for a  object to use to write data.</summary>
	/// <returns>Task that represents the asynchronous request.</returns>
	/// <exception cref="T:System.Net.ProtocolViolationException">The  property is GET and the application writes to the stream. </exception>
	/// <exception cref="T:System.InvalidOperationException">The stream is being used by a previous call to . </exception>
	/// <exception cref="T:System.ApplicationException">No write stream is available. </exception>
	/// <PermissionSet>    <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />  </PermissionSet>
	/// <param name="source">The source.</param>
	// Token: 0x06000020 RID: 32 RVA: 0x00002BDC File Offset: 0x00000DDC
	public static Task<Stream> GetRequestStreamAsync(this WebRequest source)
	{
		return Task.Factory.StartNew<Task<Stream>>(() => Task<Stream>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(source.BeginGetRequestStream), new Func<IAsyncResult, Stream>(source.EndGetRequestStream), null), CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default).Unwrap<Stream>();
	}
}
