using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Metadata;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting
{
	/// <summary>Defines utility methods for use by the .NET Framework remoting infrastructure.</summary>
	// Token: 0x0200079E RID: 1950
	[SecurityCritical]
	[ComVisible(true)]
	public class InternalRemotingServices
	{
		/// <summary>Sends a message concerning a remoting channel to an unmanaged debugger.</summary>
		/// <param name="s">A string to place in the message.</param>
		// Token: 0x0600555C RID: 21852 RVA: 0x0012E629 File Offset: 0x0012C829
		[SecurityCritical]
		[Conditional("_LOGGING")]
		public static void DebugOutChnl(string s)
		{
			Message.OutToUnmanagedDebugger("CHNL:" + s + "\n");
		}

		/// <summary>Sends any number of messages concerning remoting channels to an internal debugger.</summary>
		/// <param name="messages">An array of type <see cref="T:System.Object" /> that contains any number of messages.</param>
		// Token: 0x0600555D RID: 21853 RVA: 0x0012E640 File Offset: 0x0012C840
		[Conditional("_LOGGING")]
		public static void RemotingTrace(params object[] messages)
		{
		}

		/// <summary>Instructs an internal debugger to check for a condition and display a message if the condition is <see langword="false" />.</summary>
		/// <param name="condition">
		///   <see langword="true" /> to prevent a message from being displayed; otherwise, <see langword="false" />.</param>
		/// <param name="message">The message to display if <paramref name="condition" /> is <see langword="false" />.</param>
		// Token: 0x0600555E RID: 21854 RVA: 0x0012E642 File Offset: 0x0012C842
		[Conditional("_DEBUG")]
		public static void RemotingAssert(bool condition, string message)
		{
		}

		/// <summary>Sets internal identifying information for a remoted server object for each method call from client to server.</summary>
		/// <param name="m">A <see cref="T:System.Runtime.Remoting.Messaging.MethodCall" /> that represents a method call on a remote object.</param>
		/// <param name="srvID">Internal identifying information for a remoted server object.</param>
		// Token: 0x0600555F RID: 21855 RVA: 0x0012E644 File Offset: 0x0012C844
		[SecurityCritical]
		[CLSCompliant(false)]
		public static void SetServerIdentity(MethodCall m, object srvID)
		{
			((IInternalMessage)m).ServerIdentityObject = (ServerIdentity)srvID;
		}

		// Token: 0x06005560 RID: 21856 RVA: 0x0012E660 File Offset: 0x0012C860
		internal static RemotingMethodCachedData GetReflectionCachedData(MethodBase mi)
		{
			RuntimeMethodInfo runtimeMethodInfo;
			if ((runtimeMethodInfo = mi as RuntimeMethodInfo) != null)
			{
				return runtimeMethodInfo.RemotingCache;
			}
			RuntimeConstructorInfo runtimeConstructorInfo;
			if ((runtimeConstructorInfo = mi as RuntimeConstructorInfo) != null)
			{
				return runtimeConstructorInfo.RemotingCache;
			}
			throw new ArgumentException(Environment.GetResourceString("Argument_MustBeRuntimeReflectionObject"));
		}

		// Token: 0x06005561 RID: 21857 RVA: 0x0012E6AE File Offset: 0x0012C8AE
		internal static RemotingTypeCachedData GetReflectionCachedData(RuntimeType type)
		{
			return type.RemotingCache;
		}

		// Token: 0x06005562 RID: 21858 RVA: 0x0012E6B8 File Offset: 0x0012C8B8
		internal static RemotingCachedData GetReflectionCachedData(MemberInfo mi)
		{
			MethodBase methodBase;
			if ((methodBase = mi as MethodBase) != null)
			{
				return InternalRemotingServices.GetReflectionCachedData(methodBase);
			}
			RuntimeType runtimeType;
			if ((runtimeType = mi as RuntimeType) != null)
			{
				return InternalRemotingServices.GetReflectionCachedData(runtimeType);
			}
			RuntimeFieldInfo runtimeFieldInfo;
			if ((runtimeFieldInfo = mi as RuntimeFieldInfo) != null)
			{
				return runtimeFieldInfo.RemotingCache;
			}
			SerializationFieldInfo serializationFieldInfo;
			if ((serializationFieldInfo = mi as SerializationFieldInfo) != null)
			{
				return serializationFieldInfo.RemotingCache;
			}
			throw new ArgumentException(Environment.GetResourceString("Argument_MustBeRuntimeReflectionObject"));
		}

		// Token: 0x06005563 RID: 21859 RVA: 0x0012E738 File Offset: 0x0012C938
		internal static RemotingCachedData GetReflectionCachedData(RuntimeParameterInfo reflectionObject)
		{
			return reflectionObject.RemotingCache;
		}

		/// <summary>Gets an appropriate SOAP-related attribute for the specified class member or method parameter.</summary>
		/// <param name="reflectionObject">A class member or method parameter.</param>
		/// <returns>The SOAP-related attribute for the specified class member or method parameter.</returns>
		// Token: 0x06005564 RID: 21860 RVA: 0x0012E740 File Offset: 0x0012C940
		[SecurityCritical]
		public static SoapAttribute GetCachedSoapAttribute(object reflectionObject)
		{
			MemberInfo memberInfo = reflectionObject as MemberInfo;
			RuntimeParameterInfo runtimeParameterInfo = reflectionObject as RuntimeParameterInfo;
			if (memberInfo != null)
			{
				return InternalRemotingServices.GetReflectionCachedData(memberInfo).GetSoapAttribute();
			}
			if (runtimeParameterInfo != null)
			{
				return InternalRemotingServices.GetReflectionCachedData(runtimeParameterInfo).GetSoapAttribute();
			}
			return null;
		}
	}
}
