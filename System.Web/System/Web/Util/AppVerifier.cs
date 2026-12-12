using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001C1 RID: 449
	internal static class AppVerifier
	{
		// Token: 0x06001717 RID: 5911 RVA: 0x000487B8 File Offset: 0x000469B8
		private static Action<AppVerifierException> GetAppVerifierBehaviorFromRegistry()
		{
			int valueOrDefault = (Misc.GetAspNetRegValue(null, "RuntimeVerificationBehavior", null) as int?).GetValueOrDefault();
			AppVerifier.AppVerifierErrorCodeEnableAssertMask = (Misc.GetAspNetRegValue(null, "AppVerifierErrorCodeEnableAssertMask", -1L) as long?) ?? (-1L);
			AppVerifier.AppVerifierErrorCodeCollectCallStackMask = (Misc.GetAspNetRegValue(null, "AppVerifierErrorCodeCollectCallstackMask", -1L) as long?) ?? (-1L);
			AppVerifier.AppVerifierCollectCallStackMask = (AppVerifier.CallStackCollectionBitMasks)((Misc.GetAspNetRegValue(null, "AppVerifierCollectCallStackMask", -1) as int?) ?? (-1));
			switch (valueOrDefault)
			{
			case 1:
				return new Action<AppVerifierException>(AppVerifier.WriteToEventLog);
			case 2:
				return new Action<AppVerifierException>(AppVerifier.WriteToEventLogAndSoftBreak);
			case 3:
				return new Action<AppVerifierException>(AppVerifier.WriteToEventLogAndHardBreak);
			default:
				return null;
			}
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000488C2 File Offset: 0x00046AC2
		private static void WriteToEventLog(AppVerifierException ex)
		{
			Misc.WriteUnhandledExceptionToEventLog(AppDomain.CurrentDomain, ex);
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x000488CF File Offset: 0x00046ACF
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		private static void WriteToEventLogAndSoftBreak(AppVerifierException ex)
		{
			AppVerifier.WriteToEventLog(ex);
			if (Debugger.Launch())
			{
				Debugger.Break();
			}
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x000488E3 File Offset: 0x00046AE3
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		private static void WriteToEventLogAndHardBreak(AppVerifierException ex)
		{
			AppVerifier.WriteToEventLog(ex);
			if (Debugger.IsAttached)
			{
				Debugger.Break();
				return;
			}
			AppVerifier.NativeMethods.DebugBreak();
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00048900 File Offset: 0x00046B00
		public static Func<T, AsyncCallback, object, IAsyncResult> WrapBeginMethod<T>(HttpApplication httpApplication, Func<T, AsyncCallback, object, IAsyncResult> originalDelegate)
		{
			if (!AppVerifier.IsAppVerifierEnabled)
			{
				return originalDelegate;
			}
			return (T arg, AsyncCallback callback, object state) => AppVerifier.WrapBeginMethodImpl(httpApplication, (AsyncCallback innerCallback, object innerState) => originalDelegate(arg, innerCallback, innerState), originalDelegate, new Action<AppVerifierException>(AppVerifier.HandleAppVerifierException), AppVerifier.CallStackCollectionBitMasks.AllHandlerMask)(callback, state);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0004893C File Offset: 0x00046B3C
		public static BeginEventHandler WrapBeginMethod(HttpApplication httpApplication, BeginEventHandler originalDelegate)
		{
			if (!AppVerifier.IsAppVerifierEnabled)
			{
				return originalDelegate;
			}
			return (object sender, EventArgs e, AsyncCallback cb, object extraData) => AppVerifier.WrapBeginMethodImpl(httpApplication, (AsyncCallback innerCallback, object innerState) => originalDelegate(sender, e, innerCallback, innerState), originalDelegate, new Action<AppVerifierException>(AppVerifier.HandleAppVerifierException), AppVerifier.CallStackCollectionBitMasks.AllStepMask)(cb, extraData);
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x00048978 File Offset: 0x00046B78
		internal static Func<AsyncCallback, object, IAsyncResult> WrapBeginMethodImpl(HttpApplication httpApplication, Func<AsyncCallback, object, IAsyncResult> beginMethod, Delegate originalDelegate, Action<AppVerifierException> errorHandler, AppVerifier.CallStackCollectionBitMasks callStackMask)
		{
			return delegate(AsyncCallback callback, object state)
			{
				AppVerifier.AsyncCallbackInvocationHelper asyncCallbackInvocationHelper = new AppVerifier.AsyncCallbackInvocationHelper();
				AppVerifier.CallStackCollectionBitMasks callStackCollectionBitMasks = callStackMask & AppVerifier.CallStackCollectionBitMasks.AllBeginMask;
				bool flag = (callStackCollectionBitMasks & AppVerifier.AppVerifierCollectCallStackMask) == callStackCollectionBitMasks;
				AppVerifier.InvocationInfo beginHandlerInvocationInfo = AppVerifier.InvocationInfo.Capture(flag);
				string requestUrl = null;
				RequestNotification? currentNotification = null;
				bool isPostNotification = false;
				Type httpHandlerType = null;
				if (httpApplication != null)
				{
					HttpContext context = httpApplication.Context;
					if (context != null)
					{
						if (!context.HideRequestResponse && context.Request != null)
						{
							requestUrl = AppVerifier.TryGetRequestUrl(context);
						}
						if (context.NotificationContext != null)
						{
							currentNotification = new RequestNotification?(context.NotificationContext.CurrentNotification);
							isPostNotification = context.NotificationContext.IsPostNotification;
						}
						if (context.Handler != null)
						{
							httpHandlerType = context.Handler.GetType();
						}
					}
				}
				AppVerifier.AssertDelegate assert = delegate(bool condition, AppVerifierErrorCode errorCode)
				{
					long num = 1L << (int)errorCode;
					bool flag6 = (AppVerifier.AppVerifierErrorCodeEnableAssertMask & num) == num;
					if (!condition && flag6)
					{
						bool flag7 = (AppVerifier.AppVerifierErrorCodeCollectCallStackMask & num) == num;
						AppVerifier.InvocationInfo invocationInfo = AppVerifier.InvocationInfo.Capture(flag7);
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_Title", new object[0]));
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_Subtitle", new object[0]));
						stringBuilder.AppendLine();
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_URL", new object[] { requestUrl }));
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_ErrorCode", new object[] { (int)errorCode }));
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_Description", new object[] { AppVerifier.GetLocalizedDescriptionStringForError(errorCode) }));
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_ThreadInfo", new object[]
						{
							invocationInfo.ThreadId,
							invocationInfo.Timestamp.ToLocalTime()
						}));
						stringBuilder.AppendLine(invocationInfo.StackTrace.ToString());
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BeginMethodInfo_EntryMethod", new object[] { AppVerifier.PrettyPrintDelegate(originalDelegate) }));
						if (currentNotification != null)
						{
							stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BeginMethodInfo_RequestNotification_Integrated", new object[] { currentNotification, isPostNotification }));
						}
						else
						{
							stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BeginMethodInfo_RequestNotification_NotIntegrated", new object[0]));
						}
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BeginMethodInfo_CurrentHandler", new object[] { httpHandlerType }));
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BeginMethodInfo_ThreadInfo", new object[]
						{
							beginHandlerInvocationInfo.ThreadId,
							beginHandlerInvocationInfo.Timestamp.ToLocalTime()
						}));
						stringBuilder.AppendLine(beginHandlerInvocationInfo.StackTrace.ToString());
						int num2;
						AppVerifier.InvocationInfo firstInvocationInfo = asyncCallbackInvocationHelper.GetFirstInvocationInfo(out num2);
						stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_AsyncCallbackInfo_InvocationCount", new object[] { num2 }));
						if (firstInvocationInfo != null)
						{
							stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_AsyncCallbackInfo_FirstInvocation_ThreadInfo", new object[]
							{
								firstInvocationInfo.ThreadId,
								firstInvocationInfo.Timestamp.ToLocalTime()
							}));
							stringBuilder.AppendLine(firstInvocationInfo.StackTrace.ToString());
						}
						AppVerifierException ex2 = new AppVerifierException(errorCode, stringBuilder.ToString());
						errorHandler(ex2);
						throw ex2;
					}
				};
				assert(httpApplication != null, AppVerifierErrorCode.HttpApplicationInstanceWasNull);
				assert(originalDelegate != null, AppVerifierErrorCode.BeginHandlerDelegateWasNull);
				object lockObj = new object();
				IAsyncResult asyncResult3 = null;
				IAsyncResult asyncResultPassedToCallback = null;
				object beginHandlerReturnValueHolder = null;
				Thread threadWhichCalledBeginHandler = Thread.CurrentThread;
				bool callbackRanToCompletion = false;
				HttpContext assignedContextUponCallingBeginHandler = httpApplication.Context;
				IAsyncResult asyncResult2;
				try
				{
					asyncResult3 = beginMethod(delegate(IAsyncResult asyncResult)
					{
						try
						{
							AppVerifier.CallStackCollectionBitMasks callStackCollectionBitMasks2 = callStackMask & AppVerifier.CallStackCollectionBitMasks.AllCallbackMask;
							bool flag8 = (callStackCollectionBitMasks2 & AppVerifier.AppVerifierCollectCallStackMask) == callStackCollectionBitMasks2;
							int num3 = asyncCallbackInvocationHelper.RecordInvocation(flag8);
							assert(num3 == 1, AppVerifierErrorCode.AsyncCallbackInvokedMultipleTimes);
							assert(asyncResult != null, AppVerifierErrorCode.AsyncCallbackInvokedWithNullParameter);
							object lockObj5 = lockObj;
							object beginHandlerReturnValueHolder2;
							Thread threadWhichCalledBeginHandler2;
							lock (lockObj5)
							{
								asyncResultPassedToCallback = asyncResult;
								beginHandlerReturnValueHolder2 = beginHandlerReturnValueHolder;
								threadWhichCalledBeginHandler2 = threadWhichCalledBeginHandler;
							}
							assert(asyncResult.IsCompleted, AppVerifierErrorCode.AsyncCallbackGivenAsyncResultWhichWasNotCompleted);
							if (beginHandlerReturnValueHolder2 == null)
							{
								if (!asyncResult.CompletedSynchronously)
								{
									assert(threadWhichCalledBeginHandler2 != Thread.CurrentThread, AppVerifierErrorCode.AsyncCallbackInvokedSynchronouslyButAsyncResultWasNotMarkedCompletedSynchronously);
								}
							}
							else
							{
								AppVerifier.Holder<IAsyncResult> holder = beginHandlerReturnValueHolder2 as AppVerifier.Holder<IAsyncResult>;
								if (holder != null)
								{
									assert(asyncResult == holder.Value, AppVerifierErrorCode.AsyncCallbackInvokedWithUnexpectedAsyncResultInstance);
									assert(!asyncResult.CompletedSynchronously, AppVerifierErrorCode.AsyncCallbackInvokedAsynchronouslyButAsyncResultWasMarkedCompletedSynchronously);
								}
								else
								{
									assert(false, AppVerifierErrorCode.BeginHandlerThrewThenAsyncCallbackInvokedAsynchronously);
								}
							}
							assert(asyncResult.AsyncState == state, AppVerifierErrorCode.AsyncCallbackInvokedWithUnexpectedAsyncResultAsyncState);
							assert(assignedContextUponCallingBeginHandler == httpApplication.Context, AppVerifierErrorCode.AsyncCallbackCalledAfterHttpApplicationReassigned);
						}
						catch (AppVerifierException)
						{
						}
						if (callback != null)
						{
							callback(asyncResult);
						}
						callbackRanToCompletion = true;
					}, state);
					assert(asyncResult3 != null, AppVerifierErrorCode.BeginHandlerReturnedNull);
					object lockObj6 = lockObj;
					lock (lockObj6)
					{
						beginHandlerReturnValueHolder = new AppVerifier.Holder<IAsyncResult>(asyncResult3);
					}
					if (asyncResult3.CompletedSynchronously)
					{
						assert(asyncResult3.IsCompleted, AppVerifierErrorCode.BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButWhichWasNotCompleted);
						assert(asyncCallbackInvocationHelper.TotalInvocations != 0, AppVerifierErrorCode.BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButAsyncCallbackNeverCalled);
					}
					object lockObj2 = lockObj;
					IAsyncResult asyncResultPassedToCallback3;
					lock (lockObj2)
					{
						asyncResultPassedToCallback3 = asyncResultPassedToCallback;
					}
					if (asyncResultPassedToCallback3 != null)
					{
						assert(asyncResultPassedToCallback3 == asyncResult3, AppVerifierErrorCode.BeginHandlerReturnedUnexpectedAsyncResultInstance);
					}
					assert(asyncResult3.AsyncState == state, AppVerifierErrorCode.BeginHandlerReturnedUnexpectedAsyncResultAsyncState);
					asyncResult2 = asyncResult3;
				}
				catch (AppVerifierException)
				{
					asyncResult2 = asyncResult3;
				}
				catch (Exception ex)
				{
					if (asyncResult3 == null)
					{
						object lockObj3 = lockObj;
						IAsyncResult asyncResultPassedToCallback2;
						lock (lockObj3)
						{
							beginHandlerReturnValueHolder = new AppVerifier.Holder<Exception>(ex);
							asyncResultPassedToCallback2 = asyncResultPassedToCallback;
						}
						try
						{
							if (asyncResultPassedToCallback2 != null)
							{
								assert(asyncResultPassedToCallback2.CompletedSynchronously, AppVerifierErrorCode.AsyncCallbackInvokedAsynchronouslyThenBeginHandlerThrew);
								assert(!callbackRanToCompletion, AppVerifierErrorCode.AsyncCallbackInvokedSynchronouslyThenBeginHandlerThrew);
							}
						}
						catch (AppVerifierException)
						{
						}
						throw;
					}
					asyncResult2 = asyncResult3;
				}
				finally
				{
					object lockObj4 = lockObj;
					lock (lockObj4)
					{
						threadWhichCalledBeginHandler = null;
					}
				}
				return asyncResult2;
			};
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x000489BB File Offset: 0x00046BBB
		public static Action<bool> GetSyncContextCheckDelegate(ISyncContext syncContext)
		{
			if (!AppVerifier.IsAppVerifierEnabled)
			{
				return null;
			}
			return AppVerifier.GetSyncContextCheckDelegateImpl(syncContext, new Action<AppVerifierException>(AppVerifier.HandleAppVerifierException));
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x000489D8 File Offset: 0x00046BD8
		internal static Action<bool> GetSyncContextCheckDelegateImpl(ISyncContext syncContext, Action<AppVerifierException> errorHandler)
		{
			string text = null;
			object originalThreadContextId = null;
			HttpContext httpContext = ((syncContext != null) ? syncContext.HttpContext : null);
			if (httpContext != null)
			{
				if (!httpContext.HideRequestResponse && httpContext.Request != null)
				{
					text = AppVerifier.TryGetRequestUrl(httpContext);
				}
				originalThreadContextId = httpContext.ThreadContextId;
			}
			AppVerifier.AssertDelegate assert = AppVerifier.GetAssertDelegateImpl(text, errorHandler, null);
			return delegate(bool checkForReEntry)
			{
				try
				{
					HttpContext httpContext2 = ((syncContext != null) ? syncContext.HttpContext : null);
					object obj = ((httpContext2 != null) ? httpContext2.ThreadContextId : null);
					assert(obj != null && originalThreadContextId == obj, AppVerifierErrorCode.SyncContextSendOrPostCalledAfterRequestCompleted);
					if (HttpRuntime.UsingIntegratedPipeline && !httpContext2.HasWebSocketRequestTransitionCompleted)
					{
						NotificationContext notificationContext = ((httpContext2 != null) ? httpContext2.NotificationContext : null);
						assert(notificationContext != null, AppVerifierErrorCode.SyncContextSendOrPostCalledBetweenNotifications);
						if (checkForReEntry && notificationContext != null)
						{
							assert(!notificationContext.IsReEntry, AppVerifierErrorCode.SyncContextPostCalledInNestedNotification);
						}
					}
				}
				catch (AppVerifierException)
				{
				}
			};
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x00048A54 File Offset: 0x00046C54
		internal static void InvokeVerifierCheck<T>(Action<T> verifierCheckDelegate, T result)
		{
			if (verifierCheckDelegate != null)
			{
				try
				{
					verifierCheckDelegate(result);
				}
				catch (AppVerifierException)
				{
				}
			}
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x00048A80 File Offset: 0x00046C80
		internal static Action<RequestNotificationStatus> GetRequestNotificationStatusCheckDelegate(HttpContext context, RequestNotification currentNotification, bool isPostNotification)
		{
			if (!AppVerifier.IsAppVerifierEnabled)
			{
				return null;
			}
			return AppVerifier.GetRequestNotificationStatusCheckDelegateImpl(context, currentNotification, isPostNotification, new Action<AppVerifierException>(AppVerifier.HandleAppVerifierException));
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x00048AA0 File Offset: 0x00046CA0
		internal static Action<RequestNotificationStatus> GetRequestNotificationStatusCheckDelegateImpl(HttpContext context, RequestNotification currentNotification, bool isPostNotification, Action<AppVerifierException> errorHandler)
		{
			NotificationContext originalNotificationContext = context.NotificationContext;
			bool isReentry = originalNotificationContext.IsReEntry;
			string text = null;
			if (!context.HideRequestResponse && context.Request != null)
			{
				text = AppVerifier.TryGetRequestUrl(context);
			}
			AppVerifier.AppendAdditionalInfoDelegate appendAdditionalInfoDelegate = delegate(StringBuilder errorString)
			{
				errorString.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_NotificationInfo", new object[] { currentNotification, isPostNotification, isReentry }));
			};
			AppVerifier.AssertDelegate assert = AppVerifier.GetAssertDelegateImpl(text, errorHandler, appendAdditionalInfoDelegate);
			return delegate(RequestNotificationStatus status)
			{
				if (status == RequestNotificationStatus.Pending)
				{
					assert(!isReentry, AppVerifierErrorCode.PendingProcessRequestNotificationStatusAfterCompletingNestedNotification);
					return;
				}
				assert(context.NotificationContext != null && !context.NotificationContext.PendingAsyncCompletion, AppVerifierErrorCode.RequestNotificationCompletedSynchronouslyWithNotificationContextPending);
				assert(context.NotificationContext == originalNotificationContext, AppVerifierErrorCode.NotificationContextHasChangedAfterSynchronouslyProcessingNotification);
			};
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00048B3C File Offset: 0x00046D3C
		private static AppVerifier.AssertDelegate GetAssertDelegateImpl(string requestUrl, Action<AppVerifierException> errorHandler, AppVerifier.AppendAdditionalInfoDelegate appendAdditionalInfoDelegate)
		{
			return delegate(bool condition, AppVerifierErrorCode errorCode)
			{
				long num = 1L << (int)errorCode;
				bool flag = (AppVerifier.AppVerifierErrorCodeEnableAssertMask & num) == num;
				if (!condition && flag)
				{
					bool flag2 = (AppVerifier.AppVerifierErrorCodeCollectCallStackMask & num) == num;
					AppVerifier.InvocationInfo invocationInfo = AppVerifier.InvocationInfo.Capture(flag2);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_Title", new object[0]));
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_Subtitle", new object[0]));
					stringBuilder.AppendLine();
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_URL", new object[] { requestUrl }));
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_ErrorCode", new object[] { (int)errorCode }));
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_Description", new object[] { AppVerifier.GetLocalizedDescriptionStringForError(errorCode) }));
					stringBuilder.AppendLine(AppVerifier.FormatErrorString("AppVerifier_BasicInfo_ThreadInfo", new object[]
					{
						invocationInfo.ThreadId,
						invocationInfo.Timestamp.ToLocalTime()
					}));
					if (appendAdditionalInfoDelegate != null)
					{
						appendAdditionalInfoDelegate(stringBuilder);
					}
					stringBuilder.AppendLine(invocationInfo.StackTrace.ToString());
					AppVerifierException ex = new AppVerifierException(errorCode, stringBuilder.ToString());
					errorHandler(ex);
					throw ex;
				}
			};
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00048B70 File Offset: 0x00046D70
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static void HandleAppVerifierException(AppVerifierException ex)
		{
			AppVerifierErrorCode errorCode = ex.ErrorCode;
			string message = ex.Message;
			AppVerifier.DefaultAppVerifierBehavior(ex);
			GC.KeepAlive(errorCode);
			GC.KeepAlive(message);
			GC.KeepAlive(ex);
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00048BB0 File Offset: 0x00046DB0
		private static string TryGetRequestUrl(HttpContext context)
		{
			string text;
			try
			{
				text = context.Request.EnsureRawUrl();
			}
			catch (HttpException)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00048BE4 File Offset: 0x00046DE4
		internal static string PrettyPrintDelegate(Delegate del)
		{
			return AppVerifier.PrettyPrintMemberInfo((del != null) ? del.Method : null);
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00048BF8 File Offset: 0x00046DF8
		internal static string PrettyPrintMemberInfo(MethodInfo method)
		{
			if (method == null)
			{
				return null;
			}
			string text = method.ToString();
			Type reflectedType = method.ReflectedType;
			if (reflectedType != null)
			{
				text += " [";
				if (reflectedType.Module != null)
				{
					text = text + reflectedType.Module.Name + "!";
				}
				text = text + reflectedType.FullName + "]";
			}
			return text;
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00048C6B File Offset: 0x00046E6B
		internal static string GetLocalizedDescriptionStringForError(AppVerifierErrorCode errorCode)
		{
			return AppVerifier.FormatErrorString(AppVerifier._errorStringMappings[errorCode], new object[0]);
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00048C83 File Offset: 0x00046E83
		internal static string FormatErrorString(string name, params object[] args)
		{
			return string.Format(CultureInfo.InstalledUICulture, SR.Resources.GetString(name, CultureInfo.InstalledUICulture), args);
		}

		// Token: 0x040016C8 RID: 5832
		private static readonly Dictionary<AppVerifierErrorCode, string> _errorStringMappings = new Dictionary<AppVerifierErrorCode, string>
		{
			{
				AppVerifierErrorCode.HttpApplicationInstanceWasNull,
				"AppVerifier_Errors_HttpApplicationInstanceWasNull"
			},
			{
				AppVerifierErrorCode.BeginHandlerDelegateWasNull,
				"AppVerifier_Errors_BeginHandlerDelegateWasNull"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedMultipleTimes,
				"AppVerifier_Errors_AsyncCallbackInvokedMultipleTimes"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedWithNullParameter,
				"AppVerifier_Errors_AsyncCallbackInvokedWithNullParameter"
			},
			{
				AppVerifierErrorCode.AsyncCallbackGivenAsyncResultWhichWasNotCompleted,
				"AppVerifier_Errors_AsyncCallbackGivenAsyncResultWhichWasNotCompleted"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedSynchronouslyButAsyncResultWasNotMarkedCompletedSynchronously,
				"AppVerifier_Errors_AsyncCallbackInvokedSynchronouslyButAsyncResultWasNotMarkedCompletedSynchronously"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedAsynchronouslyButAsyncResultWasMarkedCompletedSynchronously,
				"AppVerifier_Errors_AsyncCallbackInvokedAsynchronouslyButAsyncResultWasMarkedCompletedSynchronously"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedWithUnexpectedAsyncResultInstance,
				"AppVerifier_Errors_AsyncCallbackInvokedWithUnexpectedAsyncResultInstance"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedAsynchronouslyThenBeginHandlerThrew,
				"AppVerifier_Errors_AsyncCallbackInvokedEvenThoughBeginHandlerThrew"
			},
			{
				AppVerifierErrorCode.BeginHandlerThrewThenAsyncCallbackInvokedAsynchronously,
				"AppVerifier_Errors_AsyncCallbackInvokedEvenThoughBeginHandlerThrew"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedSynchronouslyThenBeginHandlerThrew,
				"AppVerifier_Errors_AsyncCallbackInvokedEvenThoughBeginHandlerThrew"
			},
			{
				AppVerifierErrorCode.AsyncCallbackInvokedWithUnexpectedAsyncResultAsyncState,
				"AppVerifier_Errors_AsyncCallbackInvokedWithUnexpectedAsyncResultAsyncState"
			},
			{
				AppVerifierErrorCode.AsyncCallbackCalledAfterHttpApplicationReassigned,
				"AppVerifier_Errors_AsyncCallbackCalledAfterHttpApplicationReassigned"
			},
			{
				AppVerifierErrorCode.BeginHandlerReturnedNull,
				"AppVerifier_Errors_BeginHandlerReturnedNull"
			},
			{
				AppVerifierErrorCode.BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButWhichWasNotCompleted,
				"AppVerifier_Errors_BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButWhichWasNotCompleted"
			},
			{
				AppVerifierErrorCode.BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButAsyncCallbackNeverCalled,
				"AppVerifier_Errors_BeginHandlerReturnedAsyncResultMarkedCompletedSynchronouslyButAsyncCallbackNeverCalled"
			},
			{
				AppVerifierErrorCode.BeginHandlerReturnedUnexpectedAsyncResultInstance,
				"AppVerifier_Errors_AsyncCallbackInvokedWithUnexpectedAsyncResultInstance"
			},
			{
				AppVerifierErrorCode.BeginHandlerReturnedUnexpectedAsyncResultAsyncState,
				"AppVerifier_Errors_BeginHandlerReturnedUnexpectedAsyncResultAsyncState"
			},
			{
				AppVerifierErrorCode.SyncContextSendOrPostCalledAfterRequestCompleted,
				"AppVerifier_Errors_SyncContextSendOrPostCalledAfterRequestCompleted"
			},
			{
				AppVerifierErrorCode.SyncContextSendOrPostCalledBetweenNotifications,
				"AppVerifier_Errors_SyncContextSendOrPostCalledBetweenNotifications"
			},
			{
				AppVerifierErrorCode.SyncContextPostCalledInNestedNotification,
				"AppVerifier_Errors_SyncContextPostCalledInNestedNotification"
			},
			{
				AppVerifierErrorCode.RequestNotificationCompletedSynchronouslyWithNotificationContextPending,
				"AppVerifier_Errors_RequestNotificationCompletedSynchronouslyWithNotificationContextPending"
			},
			{
				AppVerifierErrorCode.NotificationContextHasChangedAfterSynchronouslyProcessingNotification,
				"AppVerifier_Errors_NotificationContextHasChangedAfterSynchronouslyProcessingNotification"
			},
			{
				AppVerifierErrorCode.PendingProcessRequestNotificationStatusAfterCompletingNestedNotification,
				"AppVerifier_Errors_PendingProcessRequestNotificationStatusAfterCompletingNestedNotification"
			}
		};

		// Token: 0x040016C9 RID: 5833
		private static Action<AppVerifierException> DefaultAppVerifierBehavior = AppVerifier.GetAppVerifierBehaviorFromRegistry();

		// Token: 0x040016CA RID: 5834
		internal static readonly bool IsAppVerifierEnabled = AppVerifier.DefaultAppVerifierBehavior != null;

		// Token: 0x040016CB RID: 5835
		private static long AppVerifierErrorCodeCollectCallStackMask;

		// Token: 0x040016CC RID: 5836
		private static long AppVerifierErrorCodeEnableAssertMask;

		// Token: 0x040016CD RID: 5837
		private static AppVerifier.CallStackCollectionBitMasks AppVerifierCollectCallStackMask;

		// Token: 0x02000923 RID: 2339
		[Flags]
		internal enum CallStackCollectionBitMasks
		{
			// Token: 0x04003759 RID: 14169
			AllMask = -1,
			// Token: 0x0400375A RID: 14170
			BeginCallHandlerMask = 1,
			// Token: 0x0400375B RID: 14171
			CallHandlerCallbackMask = 2,
			// Token: 0x0400375C RID: 14172
			BeginExecutionStepMask = 4,
			// Token: 0x0400375D RID: 14173
			ExecutionStepCallbackMask = 8,
			// Token: 0x0400375E RID: 14174
			AllHandlerMask = 3,
			// Token: 0x0400375F RID: 14175
			AllStepMask = 12,
			// Token: 0x04003760 RID: 14176
			AllBeginMask = 5,
			// Token: 0x04003761 RID: 14177
			AllCallbackMask = 10
		}

		// Token: 0x02000924 RID: 2340
		// (Invoke) Token: 0x0600691F RID: 26911
		private delegate void AssertDelegate(bool condition, AppVerifierErrorCode errorCode);

		// Token: 0x02000925 RID: 2341
		// (Invoke) Token: 0x06006923 RID: 26915
		private delegate void AppendAdditionalInfoDelegate(StringBuilder errorString);

		// Token: 0x02000926 RID: 2342
		private sealed class AsyncCallbackInvocationHelper
		{
			// Token: 0x17001D1E RID: 7454
			// (get) Token: 0x06006926 RID: 26918 RVA: 0x00175FFC File Offset: 0x001741FC
			public int TotalInvocations
			{
				[MethodImpl(MethodImplOptions.Synchronized)]
				get
				{
					return this._totalInvocationCount;
				}
			}

			// Token: 0x06006927 RID: 26919 RVA: 0x00176004 File Offset: 0x00174204
			[MethodImpl(MethodImplOptions.Synchronized)]
			public AppVerifier.InvocationInfo GetFirstInvocationInfo(out int totalInvocationCount)
			{
				totalInvocationCount = this._totalInvocationCount;
				return this._firstInvocationInfo;
			}

			// Token: 0x06006928 RID: 26920 RVA: 0x00176014 File Offset: 0x00174214
			[MethodImpl(MethodImplOptions.Synchronized)]
			public int RecordInvocation(bool captureCallStack)
			{
				this._totalInvocationCount++;
				if (this._firstInvocationInfo == null)
				{
					this._firstInvocationInfo = AppVerifier.InvocationInfo.Capture(captureCallStack);
				}
				return this._totalInvocationCount;
			}

			// Token: 0x04003762 RID: 14178
			private AppVerifier.InvocationInfo _firstInvocationInfo;

			// Token: 0x04003763 RID: 14179
			private int _totalInvocationCount;
		}

		// Token: 0x02000927 RID: 2343
		private sealed class Holder<T>
		{
			// Token: 0x0600692A RID: 26922 RVA: 0x0017603E File Offset: 0x0017423E
			public Holder(T value)
			{
				this.Value = value;
			}

			// Token: 0x04003764 RID: 14180
			public readonly T Value;
		}

		// Token: 0x02000928 RID: 2344
		private sealed class InvocationInfo
		{
			// Token: 0x0600692B RID: 26923 RVA: 0x0017604D File Offset: 0x0017424D
			private InvocationInfo(bool captureStack)
			{
				this.ThreadId = Thread.CurrentThread.ManagedThreadId;
				this.Timestamp = DateTimeOffset.UtcNow;
				this.StackTrace = (captureStack ? AppVerifier.InvocationInfo.CaptureStackTrace() : "n/a");
			}

			// Token: 0x0600692C RID: 26924 RVA: 0x00176085 File Offset: 0x00174285
			public static AppVerifier.InvocationInfo Capture(bool captureStack)
			{
				return new AppVerifier.InvocationInfo(captureStack);
			}

			// Token: 0x0600692D RID: 26925 RVA: 0x00176090 File Offset: 0x00174290
			private static string CaptureStackTrace()
			{
				StackTrace stackTrace = new StackTrace(true);
				string[] array = stackTrace.ToString().Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
				int num = 0;
				while (num < stackTrace.FrameCount && num < array.Length)
				{
					StackFrame frame = stackTrace.GetFrame(num);
					if (!(frame.GetMethod().Module == typeof(AppVerifier).Module) || !frame.GetMethod().DeclaringType.FullName.StartsWith("System.Web.Util.AppVerifier", StringComparison.Ordinal))
					{
						return string.Join(Environment.NewLine, array.Skip<string>(num));
					}
					num++;
				}
				return stackTrace.ToString();
			}

			// Token: 0x04003765 RID: 14181
			public readonly int ThreadId;

			// Token: 0x04003766 RID: 14182
			public readonly DateTimeOffset Timestamp;

			// Token: 0x04003767 RID: 14183
			public readonly string StackTrace;
		}

		// Token: 0x02000929 RID: 2345
		[SuppressUnmanagedCodeSecurity]
		private static class NativeMethods
		{
			// Token: 0x0600692E RID: 26926
			[DllImport("kernel32.dll")]
			internal static extern void DebugBreak();
		}
	}
}
