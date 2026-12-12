using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Provides simple <see cref="T:System.IO.Stream" />" utilities.
	/// </summary>
	// Token: 0x0200007A RID: 122
	public sealed class StreamUtils
	{
		/// <summary>
		/// Read from a <see cref="T:System.IO.Stream" /> ensuring all the required data is read.
		/// </summary>
		/// <param name="stream">The stream to read.</param>
		/// <param name="buffer">The buffer to fill.</param>
		/// <seealso cref="M:ICSharpCode.SharpZipLib.Core.StreamUtils.ReadFully(System.IO.Stream,System.Byte[],System.Int32,System.Int32)" />
		// Token: 0x060004C8 RID: 1224 RVA: 0x00018404 File Offset: 0x00017404
		public static void ReadFully(Stream stream, byte[] buffer)
		{
			StreamUtils.ReadFully(stream, buffer, 0, buffer.Length);
		}

		/// <summary>
		/// Read from a <see cref="T:System.IO.Stream" />" ensuring all the required data is read.
		/// </summary>
		/// <param name="stream">The stream to read data from.</param>
		/// <param name="buffer">The buffer to store data in.</param>
		/// <param name="offset">The offset at which to begin storing data.</param>
		/// <param name="count">The number of bytes of data to store.</param>
		/// <exception cref="T:System.ArgumentNullException">Required parameter is null</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> and or <paramref name="count" /> are invalid.</exception>
		/// <exception cref="T:System.IO.EndOfStreamException">End of stream is encountered before all the data has been read.</exception>
		// Token: 0x060004C9 RID: 1225 RVA: 0x00018414 File Offset: 0x00017414
		public static void ReadFully(Stream stream, byte[] buffer, int offset, int count)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			while (count > 0)
			{
				int num = stream.Read(buffer, offset, count);
				if (num <= 0)
				{
					throw new EndOfStreamException();
				}
				offset += num;
				count -= num;
			}
		}

		/// <summary>
		/// Copy the contents of one <see cref="T:System.IO.Stream" /> to another.
		/// </summary>
		/// <param name="source">The stream to source data from.</param>
		/// <param name="destination">The stream to write data to.</param>
		/// <param name="buffer">The buffer to use during copying.</param>
		// Token: 0x060004CA RID: 1226 RVA: 0x0001848C File Offset: 0x0001748C
		public static void Copy(Stream source, Stream destination, byte[] buffer)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (buffer.Length < 128)
			{
				throw new ArgumentException("Buffer is too small", "buffer");
			}
			bool flag = true;
			while (flag)
			{
				int num = source.Read(buffer, 0, buffer.Length);
				if (num > 0)
				{
					destination.Write(buffer, 0, num);
				}
				else
				{
					destination.Flush();
					flag = false;
				}
			}
		}

		/// <summary>
		/// Copy the contents of one <see cref="T:System.IO.Stream" /> to another.
		/// </summary>
		/// <param name="source">The stream to source data from.</param>
		/// <param name="destination">The stream to write data to.</param>
		/// <param name="buffer">The buffer to use during copying.</param>
		/// <param name="progressHandler">The <see cref="T:ICSharpCode.SharpZipLib.Core.ProgressHandler">progress handler delegate</see> to use.</param>
		/// <param name="updateInterval">The minimum <see cref="T:System.TimeSpan" /> between progress updates.</param>
		/// <param name="sender">The source for this event.</param>
		/// <param name="name">The name to use with the event.</param>
		/// <remarks>This form is specialised for use within #Zip to support events during archive operations.</remarks>
		// Token: 0x060004CB RID: 1227 RVA: 0x00018507 File Offset: 0x00017507
		public static void Copy(Stream source, Stream destination, byte[] buffer, ProgressHandler progressHandler, TimeSpan updateInterval, object sender, string name)
		{
			StreamUtils.Copy(source, destination, buffer, progressHandler, updateInterval, sender, name, -1L);
		}

		/// <summary>
		/// Copy the contents of one <see cref="T:System.IO.Stream" /> to another.
		/// </summary>
		/// <param name="source">The stream to source data from.</param>
		/// <param name="destination">The stream to write data to.</param>
		/// <param name="buffer">The buffer to use during copying.</param>
		/// <param name="progressHandler">The <see cref="T:ICSharpCode.SharpZipLib.Core.ProgressHandler">progress handler delegate</see> to use.</param>
		/// <param name="updateInterval">The minimum <see cref="T:System.TimeSpan" /> between progress updates.</param>
		/// <param name="sender">The source for this event.</param>
		/// <param name="name">The name to use with the event.</param>
		/// <param name="fixedTarget">A predetermined fixed target value to use with progress updates.
		/// If the value is negative the target is calculated by looking at the stream.</param>
		/// <remarks>This form is specialised for use within #Zip to support events during archive operations.</remarks>
		// Token: 0x060004CC RID: 1228 RVA: 0x0001851C File Offset: 0x0001751C
		public static void Copy(Stream source, Stream destination, byte[] buffer, ProgressHandler progressHandler, TimeSpan updateInterval, object sender, string name, long fixedTarget)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (buffer.Length < 128)
			{
				throw new ArgumentException("Buffer is too small", "buffer");
			}
			if (progressHandler == null)
			{
				throw new ArgumentNullException("progressHandler");
			}
			bool flag = true;
			DateTime dateTime = DateTime.Now;
			long num = 0L;
			long num2 = 0L;
			if (fixedTarget >= 0L)
			{
				num2 = fixedTarget;
			}
			else if (source.CanSeek)
			{
				num2 = source.Length - source.Position;
			}
			ProgressEventArgs e = new ProgressEventArgs(name, num, num2);
			progressHandler(sender, e);
			bool flag2 = true;
			while (flag)
			{
				int num3 = source.Read(buffer, 0, buffer.Length);
				if (num3 > 0)
				{
					num += (long)num3;
					flag2 = false;
					destination.Write(buffer, 0, num3);
				}
				else
				{
					destination.Flush();
					flag = false;
				}
				if (DateTime.Now - dateTime > updateInterval)
				{
					flag2 = true;
					dateTime = DateTime.Now;
					e = new ProgressEventArgs(name, num, num2);
					progressHandler(sender, e);
					flag = e.ContinueRunning;
				}
			}
			if (!flag2)
			{
				e = new ProgressEventArgs(name, num, num2);
				progressHandler(sender, e);
			}
		}

		/// <summary>
		/// Initialise an instance of <see cref="T:ICSharpCode.SharpZipLib.Core.StreamUtils"></see>
		/// </summary>
		// Token: 0x060004CD RID: 1229 RVA: 0x00018649 File Offset: 0x00017649
		private StreamUtils()
		{
		}
	}
}
