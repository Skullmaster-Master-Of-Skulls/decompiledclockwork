using System;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;

namespace System.IO.Compression
{
	// Token: 0x02000423 RID: 1059
	internal static class ZLibNative
	{
		// Token: 0x06002792 RID: 10130 RVA: 0x000B6430 File Offset: 0x000B4630
		[SecurityCritical]
		public static ZLibNative.ErrorCode CreateZLibStreamForDeflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle)
		{
			return ZLibNative.CreateZLibStreamForDeflate(out zLibStreamHandle, ZLibNative.CompressionLevel.DefaultCompression, -15, 8, ZLibNative.CompressionStrategy.DefaultStrategy);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000B643D File Offset: 0x000B463D
		[SecurityCritical]
		public static ZLibNative.ErrorCode CreateZLibStreamForDeflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle, ZLibNative.CompressionLevel level, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy)
		{
			zLibStreamHandle = new ZLibNative.ZLibStreamHandle();
			return zLibStreamHandle.DeflateInit2_(level, windowBits, memLevel, strategy);
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000B6452 File Offset: 0x000B4652
		[SecurityCritical]
		public static ZLibNative.ErrorCode CreateZLibStreamForInflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle)
		{
			return ZLibNative.CreateZLibStreamForInflate(out zLibStreamHandle, -15);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000B645C File Offset: 0x000B465C
		[SecurityCritical]
		public static ZLibNative.ErrorCode CreateZLibStreamForInflate(out ZLibNative.ZLibStreamHandle zLibStreamHandle, int windowBits)
		{
			zLibStreamHandle = new ZLibNative.ZLibStreamHandle();
			return zLibStreamHandle.InflateInit2_(windowBits);
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000B646D File Offset: 0x000B466D
		[SecurityCritical]
		public static int ZLibCompileFlags()
		{
			return ZLibNative.ZLibStreamHandle.ZLibCompileFlags();
		}

		// Token: 0x0400216E RID: 8558
		public const string ZLibNativeDllName = "clrcompression.dll";

		// Token: 0x0400216F RID: 8559
		private const string Kernel32DllName = "kernel32.dll";

		// Token: 0x04002170 RID: 8560
		public const string ZLibVersion = "1.2.11";

		// Token: 0x04002171 RID: 8561
		internal static readonly IntPtr ZNullPtr = (IntPtr)0;

		// Token: 0x04002172 RID: 8562
		public const int Deflate_DefaultWindowBits = -15;

		// Token: 0x04002173 RID: 8563
		public const int Deflate_DefaultMemLevel = 8;

		// Token: 0x02000816 RID: 2070
		public enum FlushCode
		{
			// Token: 0x0400357D RID: 13693
			NoFlush,
			// Token: 0x0400357E RID: 13694
			PartialFlush,
			// Token: 0x0400357F RID: 13695
			SyncFlush,
			// Token: 0x04003580 RID: 13696
			FullFlush,
			// Token: 0x04003581 RID: 13697
			Finish,
			// Token: 0x04003582 RID: 13698
			Block
		}

		// Token: 0x02000817 RID: 2071
		public enum ErrorCode
		{
			// Token: 0x04003584 RID: 13700
			Ok,
			// Token: 0x04003585 RID: 13701
			StreamEnd,
			// Token: 0x04003586 RID: 13702
			NeedDictionary,
			// Token: 0x04003587 RID: 13703
			ErrorNo = -1,
			// Token: 0x04003588 RID: 13704
			StreamError = -2,
			// Token: 0x04003589 RID: 13705
			DataError = -3,
			// Token: 0x0400358A RID: 13706
			MemError = -4,
			// Token: 0x0400358B RID: 13707
			BufError = -5,
			// Token: 0x0400358C RID: 13708
			VersionError = -6
		}

		// Token: 0x02000818 RID: 2072
		public enum CompressionLevel
		{
			// Token: 0x0400358E RID: 13710
			NoCompression,
			// Token: 0x0400358F RID: 13711
			BestSpeed,
			// Token: 0x04003590 RID: 13712
			BestCompression = 9,
			// Token: 0x04003591 RID: 13713
			DefaultCompression = -1
		}

		// Token: 0x02000819 RID: 2073
		public enum CompressionStrategy
		{
			// Token: 0x04003593 RID: 13715
			Filtered = 1,
			// Token: 0x04003594 RID: 13716
			HuffmanOnly,
			// Token: 0x04003595 RID: 13717
			Rle,
			// Token: 0x04003596 RID: 13718
			Fixed,
			// Token: 0x04003597 RID: 13719
			DefaultStrategy = 0
		}

		// Token: 0x0200081A RID: 2074
		public enum CompressionMethod
		{
			// Token: 0x04003599 RID: 13721
			Deflated = 8
		}

		// Token: 0x0200081B RID: 2075
		internal struct ZStream
		{
			// Token: 0x0400359A RID: 13722
			internal IntPtr nextIn;

			// Token: 0x0400359B RID: 13723
			internal uint availIn;

			// Token: 0x0400359C RID: 13724
			internal uint totalIn;

			// Token: 0x0400359D RID: 13725
			internal IntPtr nextOut;

			// Token: 0x0400359E RID: 13726
			internal uint availOut;

			// Token: 0x0400359F RID: 13727
			internal uint totalOut;

			// Token: 0x040035A0 RID: 13728
			internal IntPtr msg;

			// Token: 0x040035A1 RID: 13729
			internal IntPtr state;

			// Token: 0x040035A2 RID: 13730
			internal IntPtr zalloc;

			// Token: 0x040035A3 RID: 13731
			internal IntPtr zfree;

			// Token: 0x040035A4 RID: 13732
			internal IntPtr opaque;

			// Token: 0x040035A5 RID: 13733
			internal int dataType;

			// Token: 0x040035A6 RID: 13734
			internal uint adler;

			// Token: 0x040035A7 RID: 13735
			internal uint reserved;
		}

		// Token: 0x0200081C RID: 2076
		// (Invoke) Token: 0x060044E0 RID: 17632
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode DeflateInit2_Delegate(ZLibNative.ZStream* stream, ZLibNative.CompressionLevel level, ZLibNative.CompressionMethod method, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy, [MarshalAs(UnmanagedType.LPStr)] string version, int streamSize);

		// Token: 0x0200081D RID: 2077
		// (Invoke) Token: 0x060044E4 RID: 17636
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode DeflateDelegate(ZLibNative.ZStream* stream, ZLibNative.FlushCode flush);

		// Token: 0x0200081E RID: 2078
		// (Invoke) Token: 0x060044E8 RID: 17640
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode DeflateEndDelegate(ZLibNative.ZStream* stream);

		// Token: 0x0200081F RID: 2079
		// (Invoke) Token: 0x060044EC RID: 17644
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode InflateInit2_Delegate(ZLibNative.ZStream* stream, int windowBits, [MarshalAs(UnmanagedType.LPStr)] string version, int streamSize);

		// Token: 0x02000820 RID: 2080
		// (Invoke) Token: 0x060044F0 RID: 17648
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode InflateDelegate(ZLibNative.ZStream* stream, ZLibNative.FlushCode flush);

		// Token: 0x02000821 RID: 2081
		// (Invoke) Token: 0x060044F4 RID: 17652
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private unsafe delegate ZLibNative.ErrorCode InflateEndDelegate(ZLibNative.ZStream* stream);

		// Token: 0x02000822 RID: 2082
		// (Invoke) Token: 0x060044F8 RID: 17656
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		[SuppressUnmanagedCodeSecurity]
		[SecurityCritical]
		private delegate int ZlibCompileFlagsDelegate();

		// Token: 0x02000823 RID: 2083
		private class NativeMethods
		{
			// Token: 0x060044FB RID: 17659
			[SuppressUnmanagedCodeSecurity]
			[SecurityCritical]
			[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi)]
			internal static extern IntPtr GetProcAddress(ZLibNative.SafeLibraryHandle moduleHandle, string procName);

			// Token: 0x060044FC RID: 17660
			[SuppressUnmanagedCodeSecurity]
			[SecurityCritical]
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern ZLibNative.SafeLibraryHandle LoadLibrary(string libPath);

			// Token: 0x060044FD RID: 17661
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[SuppressUnmanagedCodeSecurity]
			[SecurityCritical]
			[DllImport("kernel32.dll", ExactSpelling = true)]
			internal static extern bool FreeLibrary(IntPtr moduleHandle);
		}

		// Token: 0x02000824 RID: 2084
		[SecurityCritical]
		private class SafeLibraryHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x060044FF RID: 17663 RVA: 0x00120224 File Offset: 0x0011E424
			[SecurityCritical]
			internal SafeLibraryHandle()
				: base(true)
			{
			}

			// Token: 0x06004500 RID: 17664 RVA: 0x00120230 File Offset: 0x0011E430
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
			[SecurityCritical]
			protected override bool ReleaseHandle()
			{
				bool flag = ZLibNative.NativeMethods.FreeLibrary(this.handle);
				this.handle = IntPtr.Zero;
				return flag;
			}
		}

		// Token: 0x02000825 RID: 2085
		[SecurityCritical]
		public sealed class ZLibStreamHandle : SafeHandleMinusOneIsInvalid
		{
			// Token: 0x06004501 RID: 17665 RVA: 0x00120255 File Offset: 0x0011E455
			public unsafe ZLibStreamHandle()
				: base(true)
			{
				this.zStreamPtr = (ZLibNative.ZStream*)(void*)ZLibNative.ZLibStreamHandle.AllocWithZeroOut(sizeof(ZLibNative.ZStream));
				this.initializationState = ZLibNative.ZLibStreamHandle.State.NotInitialized;
				this.handle = IntPtr.Zero;
			}

			// Token: 0x17000FA3 RID: 4003
			// (get) Token: 0x06004502 RID: 17666 RVA: 0x00120288 File Offset: 0x0011E488
			public ZLibNative.ZLibStreamHandle.State InitializationState
			{
				[SecurityCritical]
				get
				{
					return this.initializationState;
				}
			}

			// Token: 0x06004503 RID: 17667 RVA: 0x00120294 File Offset: 0x0011E494
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
			[SecurityCritical]
			protected unsafe override bool ReleaseHandle()
			{
				bool flag;
				try
				{
					if (ZLibNative.ZLibStreamHandle.zlibLibraryHandle == null || ZLibNative.ZLibStreamHandle.zlibLibraryHandle.IsInvalid)
					{
						flag = false;
					}
					else
					{
						switch (this.InitializationState)
						{
						case ZLibNative.ZLibStreamHandle.State.NotInitialized:
							flag = true;
							break;
						case ZLibNative.ZLibStreamHandle.State.InitializedForDeflate:
							flag = this.DeflateEnd() == ZLibNative.ErrorCode.Ok;
							break;
						case ZLibNative.ZLibStreamHandle.State.InitializedForInflate:
							flag = this.InflateEnd() == ZLibNative.ErrorCode.Ok;
							break;
						case ZLibNative.ZLibStreamHandle.State.Disposed:
							flag = true;
							break;
						default:
							flag = false;
							break;
						}
					}
				}
				finally
				{
					if (this.zStreamPtr != null)
					{
						Marshal.FreeHGlobal((IntPtr)((void*)this.zStreamPtr));
						this.zStreamPtr = null;
					}
				}
				return flag;
			}

			// Token: 0x17000FA4 RID: 4004
			// (get) Token: 0x06004504 RID: 17668 RVA: 0x00120330 File Offset: 0x0011E530
			// (set) Token: 0x06004505 RID: 17669 RVA: 0x0012033D File Offset: 0x0011E53D
			public unsafe IntPtr NextIn
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->nextIn;
				}
				[SecurityCritical]
				set
				{
					if (this.zStreamPtr != null)
					{
						this.zStreamPtr->nextIn = value;
					}
				}
			}

			// Token: 0x17000FA5 RID: 4005
			// (get) Token: 0x06004506 RID: 17670 RVA: 0x00120355 File Offset: 0x0011E555
			// (set) Token: 0x06004507 RID: 17671 RVA: 0x00120362 File Offset: 0x0011E562
			public unsafe uint AvailIn
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->availIn;
				}
				[SecurityCritical]
				set
				{
					if (this.zStreamPtr != null)
					{
						this.zStreamPtr->availIn = value;
					}
				}
			}

			// Token: 0x17000FA6 RID: 4006
			// (get) Token: 0x06004508 RID: 17672 RVA: 0x0012037A File Offset: 0x0011E57A
			public unsafe uint TotalIn
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->totalIn;
				}
			}

			// Token: 0x17000FA7 RID: 4007
			// (get) Token: 0x06004509 RID: 17673 RVA: 0x00120387 File Offset: 0x0011E587
			// (set) Token: 0x0600450A RID: 17674 RVA: 0x00120394 File Offset: 0x0011E594
			public unsafe IntPtr NextOut
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->nextOut;
				}
				[SecurityCritical]
				set
				{
					if (this.zStreamPtr != null)
					{
						this.zStreamPtr->nextOut = value;
					}
				}
			}

			// Token: 0x17000FA8 RID: 4008
			// (get) Token: 0x0600450B RID: 17675 RVA: 0x001203AC File Offset: 0x0011E5AC
			// (set) Token: 0x0600450C RID: 17676 RVA: 0x001203B9 File Offset: 0x0011E5B9
			public unsafe uint AvailOut
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->availOut;
				}
				[SecurityCritical]
				set
				{
					if (this.zStreamPtr != null)
					{
						this.zStreamPtr->availOut = value;
					}
				}
			}

			// Token: 0x17000FA9 RID: 4009
			// (get) Token: 0x0600450D RID: 17677 RVA: 0x001203D1 File Offset: 0x0011E5D1
			public unsafe uint TotalOut
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->totalOut;
				}
			}

			// Token: 0x17000FAA RID: 4010
			// (get) Token: 0x0600450E RID: 17678 RVA: 0x001203DE File Offset: 0x0011E5DE
			public unsafe int DataType
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->dataType;
				}
			}

			// Token: 0x17000FAB RID: 4011
			// (get) Token: 0x0600450F RID: 17679 RVA: 0x001203EB File Offset: 0x0011E5EB
			public unsafe uint Adler
			{
				[SecurityCritical]
				get
				{
					return this.zStreamPtr->adler;
				}
			}

			// Token: 0x06004510 RID: 17680 RVA: 0x001203F8 File Offset: 0x0011E5F8
			[SecurityCritical]
			private void EnsureNotDisposed()
			{
				if (this.InitializationState == ZLibNative.ZLibStreamHandle.State.Disposed)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
			}

			// Token: 0x06004511 RID: 17681 RVA: 0x00120414 File Offset: 0x0011E614
			[SecurityCritical]
			private void EnsureState(ZLibNative.ZLibStreamHandle.State requiredState)
			{
				if (this.InitializationState != requiredState)
				{
					throw new InvalidOperationException("InitializationState != " + requiredState.ToString());
				}
			}

			// Token: 0x06004512 RID: 17682 RVA: 0x0012043C File Offset: 0x0011E63C
			[SecurityCritical]
			public unsafe ZLibNative.ErrorCode DeflateInit2_(ZLibNative.CompressionLevel level, int windowBits, int memLevel, ZLibNative.CompressionStrategy strategy)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.NotInitialized);
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				ZLibNative.ErrorCode errorCode;
				try
				{
				}
				finally
				{
					errorCode = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateInit2_Delegate(this.zStreamPtr, level, ZLibNative.CompressionMethod.Deflated, windowBits, memLevel, strategy, "1.2.11", sizeof(ZLibNative.ZStream));
					this.initializationState = ZLibNative.ZLibStreamHandle.State.InitializedForDeflate;
					ZLibNative.ZLibStreamHandle.zlibLibraryHandle.DangerousAddRef(ref flag);
				}
				return errorCode;
			}

			// Token: 0x06004513 RID: 17683 RVA: 0x001204A8 File Offset: 0x0011E6A8
			[SecurityCritical]
			public ZLibNative.ErrorCode Deflate(ZLibNative.FlushCode flush)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForDeflate);
				return ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateDelegate(this.zStreamPtr, flush);
			}

			// Token: 0x06004514 RID: 17684 RVA: 0x001204C8 File Offset: 0x0011E6C8
			[SecurityCritical]
			public ZLibNative.ErrorCode DeflateEnd()
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForDeflate);
				RuntimeHelpers.PrepareConstrainedRegions();
				ZLibNative.ErrorCode errorCode;
				try
				{
				}
				finally
				{
					errorCode = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateEndDelegate(this.zStreamPtr);
					this.initializationState = ZLibNative.ZLibStreamHandle.State.Disposed;
					ZLibNative.ZLibStreamHandle.zlibLibraryHandle.DangerousRelease();
				}
				return errorCode;
			}

			// Token: 0x06004515 RID: 17685 RVA: 0x00120520 File Offset: 0x0011E720
			[SecurityCritical]
			public unsafe ZLibNative.ErrorCode InflateInit2_(int windowBits)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.NotInitialized);
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				ZLibNative.ErrorCode errorCode;
				try
				{
				}
				finally
				{
					errorCode = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateInit2_Delegate(this.zStreamPtr, windowBits, "1.2.11", sizeof(ZLibNative.ZStream));
					this.initializationState = ZLibNative.ZLibStreamHandle.State.InitializedForInflate;
					ZLibNative.ZLibStreamHandle.zlibLibraryHandle.DangerousAddRef(ref flag);
				}
				return errorCode;
			}

			// Token: 0x06004516 RID: 17686 RVA: 0x00120588 File Offset: 0x0011E788
			[SecurityCritical]
			public ZLibNative.ErrorCode Inflate(ZLibNative.FlushCode flush)
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForInflate);
				return ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateDelegate(this.zStreamPtr, flush);
			}

			// Token: 0x06004517 RID: 17687 RVA: 0x001205A8 File Offset: 0x0011E7A8
			[SecurityCritical]
			public ZLibNative.ErrorCode InflateEnd()
			{
				this.EnsureNotDisposed();
				this.EnsureState(ZLibNative.ZLibStreamHandle.State.InitializedForInflate);
				RuntimeHelpers.PrepareConstrainedRegions();
				ZLibNative.ErrorCode errorCode;
				try
				{
				}
				finally
				{
					errorCode = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateEndDelegate(this.zStreamPtr);
					this.initializationState = ZLibNative.ZLibStreamHandle.State.Disposed;
					ZLibNative.ZLibStreamHandle.zlibLibraryHandle.DangerousRelease();
				}
				return errorCode;
			}

			// Token: 0x06004518 RID: 17688 RVA: 0x00120600 File Offset: 0x0011E800
			[SecurityCritical]
			public unsafe string GetErrorMessage()
			{
				if (ZLibNative.ZNullPtr.Equals(this.zStreamPtr->msg))
				{
					return string.Empty;
				}
				return new string((sbyte*)(void*)this.zStreamPtr->msg);
			}

			// Token: 0x06004519 RID: 17689 RVA: 0x00120649 File Offset: 0x0011E849
			[SecurityCritical]
			internal static int ZLibCompileFlags()
			{
				return ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.zlibCompileFlagsDelegate();
			}

			// Token: 0x0600451A RID: 17690 RVA: 0x00120658 File Offset: 0x0011E858
			[SecurityCritical]
			private unsafe static IntPtr AllocWithZeroOut(int byteCount)
			{
				IntPtr intPtr = Marshal.AllocHGlobal(byteCount);
				byte* ptr = (byte*)(void*)intPtr;
				int num = byteCount / 4;
				int* ptr2 = (int*)ptr;
				for (int i = 0; i < num; i++)
				{
					ptr2[i] = 0;
				}
				num *= 4;
				ptr += num;
				int num2 = byteCount - num;
				for (int j = 0; j < num2; j++)
				{
					ptr[j] = 0;
				}
				return intPtr;
			}

			// Token: 0x040035A8 RID: 13736
			[SecurityCritical]
			private static ZLibNative.SafeLibraryHandle zlibLibraryHandle;

			// Token: 0x040035A9 RID: 13737
			[SecurityCritical]
			private unsafe ZLibNative.ZStream* zStreamPtr;

			// Token: 0x040035AA RID: 13738
			[SecurityCritical]
			private volatile ZLibNative.ZLibStreamHandle.State initializationState;

			// Token: 0x0200092B RID: 2347
			[SecurityCritical]
			private static class NativeZLibDLLStub
			{
				// Token: 0x06004671 RID: 18033 RVA: 0x00125CD0 File Offset: 0x00123ED0
				[SecuritySafeCritical]
				private static void LoadZLibDLL()
				{
					new FileIOPermission(PermissionState.Unrestricted).Assert();
					string runtimeDirectory = RuntimeEnvironment.GetRuntimeDirectory();
					string text = Path.Combine(runtimeDirectory, "clrcompression.dll");
					if (!File.Exists(text))
					{
						throw new DllNotFoundException("clrcompression.dll");
					}
					ZLibNative.SafeLibraryHandle safeLibraryHandle = ZLibNative.NativeMethods.LoadLibrary(text);
					if (safeLibraryHandle.IsInvalid)
					{
						int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
						Marshal.ThrowExceptionForHR(hrforLastWin32Error, new IntPtr(-1));
						throw new InvalidOperationException();
					}
					ZLibNative.ZLibStreamHandle.zlibLibraryHandle = safeLibraryHandle;
				}

				// Token: 0x06004672 RID: 18034 RVA: 0x00125D3C File Offset: 0x00123F3C
				[SecurityCritical]
				private static DT CreateDelegate<DT>(string entryPointName)
				{
					IntPtr procAddress = ZLibNative.NativeMethods.GetProcAddress(ZLibNative.ZLibStreamHandle.zlibLibraryHandle, entryPointName);
					if (IntPtr.Zero == procAddress)
					{
						throw new EntryPointNotFoundException("clrcompression.dll!" + entryPointName);
					}
					return (DT)((object)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(DT)));
				}

				// Token: 0x06004673 RID: 18035 RVA: 0x00125D88 File Offset: 0x00123F88
				[SecuritySafeCritical]
				private static void InitDelegates()
				{
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateInit2_Delegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.DeflateInit2_Delegate>("deflateInit2_");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateDelegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.DeflateDelegate>("deflate");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateEndDelegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.DeflateEndDelegate>("deflateEnd");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateInit2_Delegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.InflateInit2_Delegate>("inflateInit2_");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateDelegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.InflateDelegate>("inflate");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateEndDelegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.InflateEndDelegate>("inflateEnd");
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.zlibCompileFlagsDelegate = ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.CreateDelegate<ZLibNative.ZlibCompileFlagsDelegate>("zlibCompileFlags");
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateInit2_Delegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateDelegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.deflateEndDelegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateInit2_Delegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateDelegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.inflateEndDelegate);
					RuntimeHelpers.PrepareDelegate(ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.zlibCompileFlagsDelegate);
				}

				// Token: 0x06004674 RID: 18036 RVA: 0x00125E44 File Offset: 0x00124044
				[SecuritySafeCritical]
				static NativeZLibDLLStub()
				{
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.LoadZLibDLL();
					ZLibNative.ZLibStreamHandle.NativeZLibDLLStub.InitDelegates();
				}

				// Token: 0x04003DAD RID: 15789
				[SecurityCritical]
				internal static ZLibNative.DeflateInit2_Delegate deflateInit2_Delegate;

				// Token: 0x04003DAE RID: 15790
				[SecurityCritical]
				internal static ZLibNative.DeflateDelegate deflateDelegate;

				// Token: 0x04003DAF RID: 15791
				[SecurityCritical]
				internal static ZLibNative.DeflateEndDelegate deflateEndDelegate;

				// Token: 0x04003DB0 RID: 15792
				[SecurityCritical]
				internal static ZLibNative.InflateInit2_Delegate inflateInit2_Delegate;

				// Token: 0x04003DB1 RID: 15793
				[SecurityCritical]
				internal static ZLibNative.InflateDelegate inflateDelegate;

				// Token: 0x04003DB2 RID: 15794
				[SecurityCritical]
				internal static ZLibNative.InflateEndDelegate inflateEndDelegate;

				// Token: 0x04003DB3 RID: 15795
				[SecurityCritical]
				internal static ZLibNative.ZlibCompileFlagsDelegate zlibCompileFlagsDelegate;
			}

			// Token: 0x0200092C RID: 2348
			public enum State
			{
				// Token: 0x04003DB5 RID: 15797
				NotInitialized,
				// Token: 0x04003DB6 RID: 15798
				InitializedForDeflate,
				// Token: 0x04003DB7 RID: 15799
				InitializedForInflate,
				// Token: 0x04003DB8 RID: 15800
				Disposed
			}
		}
	}
}
