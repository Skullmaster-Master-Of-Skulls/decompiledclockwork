using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web.Configuration;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.Caching
{
	// Token: 0x02000898 RID: 2200
	internal sealed class OutputCacheModule : IHttpModule
	{
		// Token: 0x06006721 RID: 26401 RVA: 0x000030B5 File Offset: 0x000012B5
		internal OutputCacheModule()
		{
		}

		// Token: 0x06006722 RID: 26402 RVA: 0x0016BF44 File Offset: 0x0016A144
		internal static string CreateOutputCachedItemKey(string path, HttpVerb verb, HttpContext context, CachedVary cachedVary)
		{
			StringBuilder stringBuilder;
			if (verb == HttpVerb.POST)
			{
				stringBuilder = new StringBuilder("a1", path.Length + "a1".Length);
			}
			else
			{
				stringBuilder = new StringBuilder("a2", path.Length + "a2".Length);
			}
			stringBuilder.Append(CultureInfo.InvariantCulture.TextInfo.ToLower(path));
			if (cachedVary != null)
			{
				HttpRequest request = context.Request;
				int i = 0;
				while (i <= 2)
				{
					string[] array = null;
					NameValueCollection nameValueCollection = null;
					bool flag = false;
					switch (i)
					{
					case 0:
						stringBuilder.Append("H");
						array = cachedVary._headers;
						if (array != null)
						{
							nameValueCollection = request.GetServerVarsWithoutDemand();
						}
						break;
					case 1:
						stringBuilder.Append("Q");
						array = cachedVary._params;
						if (request.HasQueryString && (array != null || cachedVary._varyByAllParams))
						{
							nameValueCollection = request.QueryString;
							flag = cachedVary._varyByAllParams;
						}
						break;
					case 2:
						goto IL_00E9;
					default:
						goto IL_00E9;
					}
					IL_0127:
					if (flag && nameValueCollection.Count > 0)
					{
						array = nameValueCollection.AllKeys;
						for (int j = array.Length - 1; j >= 0; j--)
						{
							if (array[j] != null)
							{
								array[j] = CultureInfo.InvariantCulture.TextInfo.ToLower(array[j]);
							}
						}
						Array.Sort(array, InvariantComparer.Default);
					}
					if (array != null)
					{
						int j = 0;
						int num = array.Length;
						while (j < num)
						{
							string text = array[j];
							string text2;
							if (nameValueCollection == null)
							{
								text2 = "+n+";
							}
							else
							{
								text2 = nameValueCollection[text];
								if (text2 == null)
								{
									text2 = "+n+";
								}
							}
							stringBuilder.Append("N");
							stringBuilder.Append(text);
							stringBuilder.Append("V");
							stringBuilder.Append(text2);
							j++;
						}
					}
					i++;
					continue;
					IL_00E9:
					stringBuilder.Append("F");
					if (verb != HttpVerb.POST)
					{
						goto IL_0127;
					}
					array = cachedVary._params;
					if (request.HasForm && (array != null || cachedVary._varyByAllParams))
					{
						nameValueCollection = request.Form;
						flag = cachedVary._varyByAllParams;
						goto IL_0127;
					}
					goto IL_0127;
				}
				stringBuilder.Append("C");
				if (cachedVary._varyByCustom != null)
				{
					stringBuilder.Append("N");
					stringBuilder.Append(cachedVary._varyByCustom);
					stringBuilder.Append("V");
					string text2;
					try
					{
						text2 = context.ApplicationInstance.GetVaryByCustomString(context, cachedVary._varyByCustom);
						if (text2 == null)
						{
							text2 = "+n+";
						}
					}
					catch (Exception ex)
					{
						text2 = "+e+";
						HttpApplicationFactory.RaiseError(ex);
					}
					stringBuilder.Append(text2);
				}
				stringBuilder.Append("D");
				if (verb == HttpVerb.POST && cachedVary._varyByAllParams && request.Form.Count == 0)
				{
					int contentLength = request.ContentLength;
					if (contentLength > 15000 || contentLength < 0)
					{
						return null;
					}
					if (contentLength > 0)
					{
						byte[] asByteArray = ((HttpInputStream)request.InputStream).GetAsByteArray();
						if (asByteArray == null)
						{
							return null;
						}
						string text2 = Convert.ToBase64String(CryptoUtil.ComputeSHA256Hash(asByteArray));
						stringBuilder.Append(text2);
					}
				}
				stringBuilder.Append("E");
				string[] contentEncodings = cachedVary._contentEncodings;
				if (contentEncodings != null)
				{
					string httpHeaderContentEncoding = context.Response.GetHttpHeaderContentEncoding();
					if (httpHeaderContentEncoding != null)
					{
						for (int k = 0; k < contentEncodings.Length; k++)
						{
							if (contentEncodings[k] == httpHeaderContentEncoding)
							{
								stringBuilder.Append(httpHeaderContentEncoding);
								break;
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06006723 RID: 26403 RVA: 0x0016C290 File Offset: 0x0016A490
		private string CreateOutputCachedItemKey(HttpContext context, CachedVary cachedVary)
		{
			return OutputCacheModule.CreateOutputCachedItemKey(context.Request.Path, context.Request.HttpVerb, context, cachedVary);
		}

		// Token: 0x06006724 RID: 26404 RVA: 0x0016C2B0 File Offset: 0x0016A4B0
		private static int GetAcceptableEncoding(string[] contentEncodings, int startIndex, string acceptEncoding)
		{
			if (string.IsNullOrEmpty(acceptEncoding))
			{
				return -1;
			}
			int num = acceptEncoding.IndexOf(',');
			if (num != -1)
			{
				int num2 = -1;
				double num3 = 0.0;
				for (int i = startIndex; i < contentEncodings.Length; i++)
				{
					string text = contentEncodings[i];
					double acceptableEncodingHelper = OutputCacheModule.GetAcceptableEncodingHelper(text, acceptEncoding);
					if (acceptableEncodingHelper == 1.0)
					{
						return i;
					}
					if (acceptableEncodingHelper > num3)
					{
						num2 = i;
						num3 = acceptableEncodingHelper;
					}
				}
				if (num2 == -1 && !OutputCacheModule.IsIdentityAcceptable(acceptEncoding))
				{
					num2 = -2;
				}
				return num2;
			}
			string text2 = acceptEncoding;
			num = acceptEncoding.IndexOf(';');
			if (num > -1)
			{
				int num4 = acceptEncoding.IndexOf(' ');
				if (num4 > -1 && num4 < num)
				{
					num = num4;
				}
				text2 = acceptEncoding.Substring(0, num);
				if (OutputCacheModule.ParseWeight(acceptEncoding, num) == 0.0)
				{
					if (!(text2 != "identity") || !(text2 != "*"))
					{
						return -2;
					}
					return -1;
				}
			}
			if (text2 == "*")
			{
				return startIndex;
			}
			for (int j = startIndex; j < contentEncodings.Length; j++)
			{
				if (StringUtil.EqualsIgnoreCase(contentEncodings[j], text2))
				{
					return j;
				}
			}
			return -1;
		}

		// Token: 0x06006725 RID: 26405 RVA: 0x0016C3CC File Offset: 0x0016A5CC
		private static double GetAcceptableEncodingHelper(string coding, string acceptEncoding)
		{
			double num = -1.0;
			int i = 0;
			int length = coding.Length;
			int length2 = acceptEncoding.Length;
			int num2 = length2 - length;
			while (i < num2)
			{
				int num3 = acceptEncoding.IndexOf(coding, i, StringComparison.OrdinalIgnoreCase);
				if (num3 != -1)
				{
					if (num3 != 0)
					{
						char c = acceptEncoding[num3 - 1];
						if (c != ' ' && c != ',')
						{
							i = num3 + 1;
							continue;
						}
					}
					int num4 = num3 + length;
					char c2 = '\0';
					if (num4 < length2)
					{
						c2 = acceptEncoding[num4];
						while (c2 == ' ' && ++num4 < length2)
						{
							c2 = acceptEncoding[num4];
						}
						if (c2 != ' ' && c2 != ',' && c2 != ';')
						{
							i = num3 + 1;
							continue;
						}
					}
					num = ((c2 == ';') ? OutputCacheModule.ParseWeight(acceptEncoding, num4) : 1.0);
					break;
				}
				break;
			}
			return num;
		}

		// Token: 0x06006726 RID: 26406 RVA: 0x0016C4A8 File Offset: 0x0016A6A8
		private static double ParseWeight(string acceptEncoding, int startIndex)
		{
			double num = 1.0;
			int num2 = acceptEncoding.IndexOf(',', startIndex);
			if (num2 == -1)
			{
				num2 = acceptEncoding.Length;
			}
			int num3 = acceptEncoding.IndexOf('q', startIndex);
			if (num3 > -1 && num3 < num2)
			{
				int num4 = acceptEncoding.IndexOf('=', num3);
				if (num4 > -1 && num4 < num2)
				{
					string text = acceptEncoding.Substring(num4 + 1, num2 - (num4 + 1));
					double num5;
					if (double.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out num5))
					{
						num = ((num5 >= 0.0 && num5 <= 1.0) ? num5 : 1.0);
					}
				}
			}
			return num;
		}

		// Token: 0x06006727 RID: 26407 RVA: 0x0016C544 File Offset: 0x0016A744
		private static bool IsIdentityAcceptable(string acceptEncoding)
		{
			bool flag = true;
			double acceptableEncodingHelper = OutputCacheModule.GetAcceptableEncodingHelper("identity", acceptEncoding);
			if (acceptableEncodingHelper == 0.0 || (acceptableEncodingHelper <= 0.0 && OutputCacheModule.GetAcceptableEncodingHelper("*", acceptEncoding) == 0.0))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06006728 RID: 26408 RVA: 0x0016C590 File Offset: 0x0016A790
		private static bool IsAcceptableEncoding(string contentEncoding, string acceptEncoding)
		{
			if (string.IsNullOrEmpty(contentEncoding))
			{
				contentEncoding = "identity";
			}
			if (string.IsNullOrEmpty(acceptEncoding))
			{
				return contentEncoding == "identity";
			}
			double acceptableEncodingHelper = OutputCacheModule.GetAcceptableEncodingHelper(contentEncoding, acceptEncoding);
			return acceptableEncodingHelper != 0.0 && (acceptableEncodingHelper > 0.0 || OutputCacheModule.GetAcceptableEncodingHelper("*", acceptEncoding) != 0.0);
		}

		// Token: 0x06006729 RID: 26409 RVA: 0x0016C5F9 File Offset: 0x0016A7F9
		private void RecordCacheMiss()
		{
			if (!this._recordedCacheMiss)
			{
				PerfCounters.IncrementCounter(AppPerfCounter.OUTPUT_CACHE_RATIO_BASE);
				PerfCounters.IncrementCounter(AppPerfCounter.OUTPUT_CACHE_MISSES);
				this._recordedCacheMiss = true;
			}
		}

		// Token: 0x0600672A RID: 26410 RVA: 0x0016C618 File Offset: 0x0016A818
		void IHttpModule.Init(HttpApplication app)
		{
			OutputCacheSection outputCache = RuntimeConfig.GetAppConfig().OutputCache;
			if (outputCache.EnableOutputCache)
			{
				app.ResolveRequestCache += this.OnEnter;
				app.UpdateRequestCache += this.OnLeave;
			}
		}

		// Token: 0x0600672B RID: 26411 RVA: 0x00006164 File Offset: 0x00004364
		void IHttpModule.Dispose()
		{
		}

		// Token: 0x0600672C RID: 26412 RVA: 0x0016C65C File Offset: 0x0016A85C
		internal void OnEnter(object source, EventArgs eventArgs)
		{
			this._key = null;
			this._recordedCacheMiss = false;
			if (!OutputCache.InUse)
			{
				return;
			}
			string[] array = null;
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			CachedPathData filePathData = context.GetFilePathData();
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			HttpVerb httpVerb = request.HttpVerb;
			if (httpVerb != HttpVerb.GET && httpVerb - HttpVerb.HEAD > 1)
			{
				return;
			}
			string text = (this._key = this.CreateOutputCachedItemKey(context, null));
			object obj = OutputCache.Get(text);
			if (obj == null)
			{
				return;
			}
			CachedVary cachedVary = obj as CachedVary;
			if (cachedVary != null)
			{
				text = this.CreateOutputCachedItemKey(context, cachedVary);
				if (text == null)
				{
					return;
				}
				if (cachedVary._contentEncodings == null)
				{
					obj = OutputCache.Get(text);
				}
				else
				{
					obj = null;
					bool flag = true;
					string knownRequestHeader = context.WorkerRequest.GetKnownRequestHeader(22);
					if (knownRequestHeader != null)
					{
						string[] contentEncodings = cachedVary._contentEncodings;
						int num = 0;
						bool flag2 = false;
						while (!flag2)
						{
							flag2 = true;
							int acceptableEncoding = OutputCacheModule.GetAcceptableEncoding(contentEncodings, num, knownRequestHeader);
							if (acceptableEncoding > -1)
							{
								flag = false;
								obj = OutputCache.Get(text + contentEncodings[acceptableEncoding]);
								if (obj == null)
								{
									num = acceptableEncoding + 1;
									if (num < contentEncodings.Length)
									{
										flag2 = false;
									}
								}
							}
							else if (acceptableEncoding == -2)
							{
								flag = false;
							}
						}
					}
					if (obj == null && flag)
					{
						obj = OutputCache.Get(text);
					}
				}
				if (obj == null || ((CachedRawResponse)obj)._cachedVaryId != cachedVary.CachedVaryId)
				{
					if (obj != null)
					{
						OutputCache.Remove(text, context);
					}
					return;
				}
			}
			CachedRawResponse cachedRawResponse = (CachedRawResponse)obj;
			HttpCachePolicySettings settings = cachedRawResponse._settings;
			if (cachedVary == null && !settings.IgnoreParams)
			{
				if (request.HttpVerb == HttpVerb.POST)
				{
					this.RecordCacheMiss();
					return;
				}
				if (request.HasQueryString)
				{
					this.RecordCacheMiss();
					return;
				}
			}
			if (settings.IgnoreRangeRequests)
			{
				string text2 = request.Headers["Range"];
				if (StringUtil.StringStartsWithIgnoreCase(text2, "bytes"))
				{
					return;
				}
			}
			if (!settings.HasValidationPolicy())
			{
				string text3 = request.Headers["Cache-Control"];
				if (text3 != null)
				{
					foreach (string text4 in text3.Split(OutputCacheModule.s_fieldSeparators))
					{
						if (text4 == "no-cache" || text4 == "no-store")
						{
							this.RecordCacheMiss();
							return;
						}
						if (StringUtil.StringStartsWith(text4, "max-age="))
						{
							int num2;
							try
							{
								num2 = Convert.ToInt32(text4.Substring(8), CultureInfo.InvariantCulture);
							}
							catch
							{
								num2 = -1;
							}
							if (num2 >= 0)
							{
								int num3 = (int)((context.UtcTimestamp.Ticks - settings.UtcTimestampCreated.Ticks) / 10000000L);
								if (num3 >= num2)
								{
									this.RecordCacheMiss();
									return;
								}
							}
						}
						else if (StringUtil.StringStartsWith(text4, "min-fresh="))
						{
							int num4;
							try
							{
								num4 = Convert.ToInt32(text4.Substring(10), CultureInfo.InvariantCulture);
							}
							catch
							{
								num4 = -1;
							}
							if (num4 >= 0 && settings.IsExpiresSet && !settings.SlidingExpiration)
							{
								int num5 = (int)((settings.UtcExpires.Ticks - context.UtcTimestamp.Ticks) / 10000000L);
								if (num5 < num4)
								{
									this.RecordCacheMiss();
									return;
								}
							}
						}
					}
				}
				string text5 = request.Headers["Pragma"];
				if (text5 != null)
				{
					string[] array2 = text5.Split(OutputCacheModule.s_fieldSeparators);
					for (int i = 0; i < array2.Length; i++)
					{
						if (array2[i] == "no-cache")
						{
							this.RecordCacheMiss();
							return;
						}
					}
				}
			}
			else if (settings.ValidationCallbackInfo != null)
			{
				HttpValidationStatus httpValidationStatus = HttpValidationStatus.Valid;
				HttpValidationStatus httpValidationStatus2 = httpValidationStatus;
				int i = 0;
				int num6 = settings.ValidationCallbackInfo.Length;
				while (i < num6)
				{
					ValidationCallbackInfo validationCallbackInfo = settings.ValidationCallbackInfo[i];
					try
					{
						validationCallbackInfo.handler(context, validationCallbackInfo.data, ref httpValidationStatus);
					}
					catch (Exception ex)
					{
						httpValidationStatus = HttpValidationStatus.Invalid;
						HttpApplicationFactory.RaiseError(ex);
					}
					switch (httpValidationStatus)
					{
					case HttpValidationStatus.Invalid:
						OutputCache.Remove(text, context);
						this.RecordCacheMiss();
						return;
					case HttpValidationStatus.IgnoreThisRequest:
						httpValidationStatus2 = HttpValidationStatus.IgnoreThisRequest;
						break;
					case HttpValidationStatus.Valid:
						break;
					default:
						httpValidationStatus = httpValidationStatus2;
						break;
					}
					i++;
				}
				if (httpValidationStatus2 == HttpValidationStatus.IgnoreThisRequest)
				{
					this.RecordCacheMiss();
					return;
				}
			}
			HttpRawResponse rawResponse = cachedRawResponse._rawResponse;
			if (cachedVary == null || cachedVary._contentEncodings == null)
			{
				string text6 = request.Headers["Accept-Encoding"];
				string text7 = null;
				ArrayList headers = rawResponse.Headers;
				if (headers != null)
				{
					foreach (object obj2 in headers)
					{
						HttpResponseHeader httpResponseHeader = (HttpResponseHeader)obj2;
						if (httpResponseHeader.Name == "Content-Encoding")
						{
							text7 = httpResponseHeader.Value;
							break;
						}
					}
				}
				if (!OutputCacheModule.IsAcceptableEncoding(text7, text6))
				{
					this.RecordCacheMiss();
					return;
				}
			}
			int num7 = -1;
			if (!rawResponse.HasSubstBlocks)
			{
				string ifModifiedSince = request.IfModifiedSince;
				if (ifModifiedSince != null)
				{
					num7 = 0;
					try
					{
						DateTime dateTime = HttpDate.UtcParse(ifModifiedSince);
						if (settings.IsLastModifiedSet && settings.UtcLastModified <= dateTime && dateTime <= context.UtcTimestamp)
						{
							num7 = 1;
						}
					}
					catch
					{
					}
				}
				if (num7 != 0)
				{
					string ifNoneMatch = request.IfNoneMatch;
					if (ifNoneMatch != null)
					{
						num7 = 0;
						string[] array3 = ifNoneMatch.Split(OutputCacheModule.s_fieldSeparators);
						int i = 0;
						int num6 = array3.Length;
						while (i < num6)
						{
							if (i == 0 && array3[i].Equals("*"))
							{
								num7 = 1;
								break;
							}
							if (array3[i].Equals(settings.ETag))
							{
								num7 = 1;
								break;
							}
							i++;
						}
					}
				}
			}
			if (num7 == 1)
			{
				response.ClearAll();
				response.StatusCode = 304;
			}
			else
			{
				bool flag3 = request.HttpVerb != HttpVerb.HEAD;
				response.UseSnapshot(rawResponse, flag3);
			}
			response.Cache.ResetFromHttpCachePolicySettings(settings, context.UtcTimestamp);
			string kernelCacheUrl = cachedRawResponse._kernelCacheUrl;
			if (kernelCacheUrl != null)
			{
				response.SetupKernelCaching(kernelCacheUrl);
			}
			PerfCounters.IncrementCounter(AppPerfCounter.OUTPUT_CACHE_RATIO_BASE);
			PerfCounters.IncrementCounter(AppPerfCounter.OUTPUT_CACHE_HITS);
			this._key = null;
			this._recordedCacheMiss = false;
			httpApplication.CompleteRequest();
		}

		// Token: 0x0600672D RID: 26413 RVA: 0x0016CCA4 File Offset: 0x0016AEA4
		internal void OnLeave(object source, EventArgs eventArgs)
		{
			HttpApplication httpApplication = (HttpApplication)source;
			HttpContext context = httpApplication.Context;
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			HttpCachePolicy httpCachePolicy = null;
			bool flag = false;
			if (response.HasCachePolicy)
			{
				httpCachePolicy = response.Cache;
				if (httpCachePolicy.IsModified() && response.StatusCode == 200 && (request.HttpVerb == HttpVerb.GET || request.HttpVerb == HttpVerb.POST) && response.IsBuffered())
				{
					bool flag2 = false;
					if (httpCachePolicy.GetCacheability() == HttpCacheability.Public && context.RequestRequiresAuthorization())
					{
						httpCachePolicy.SetCacheability(HttpCacheability.Private);
						flag2 = true;
					}
					if ((httpCachePolicy.GetCacheability() == HttpCacheability.Public || httpCachePolicy.GetCacheability() == HttpCacheability.ServerAndPrivate || httpCachePolicy.GetCacheability() == HttpCacheability.Server || flag2) && !httpCachePolicy.GetNoServerCaching() && !response.ContainsNonShareableCookies() && (httpCachePolicy.HasExpirationPolicy() || httpCachePolicy.HasValidationPolicy()) && !httpCachePolicy.VaryByHeaders.GetVaryByUnspecifiedParameters() && (httpCachePolicy.VaryByParams.AcceptsParams() || (request.HttpVerb != HttpVerb.POST && !request.HasQueryString)) && (!httpCachePolicy.VaryByContentEncodings.IsModified() || httpCachePolicy.VaryByContentEncodings.IsCacheableEncoding(context.Response.GetHttpHeaderContentEncoding())))
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			this.RecordCacheMiss();
			HttpCachePolicySettings currentSettings = httpCachePolicy.GetCurrentSettings(response);
			string[] varyByContentEncodings = currentSettings.VaryByContentEncodings;
			string[] varyByHeaders = currentSettings.VaryByHeaders;
			string[] array;
			if (currentSettings.IgnoreParams)
			{
				array = null;
			}
			else
			{
				array = currentSettings.VaryByParams;
			}
			if (this._key == null)
			{
				this._key = this.CreateOutputCachedItemKey(context, null);
			}
			string text;
			CachedVary cachedVary;
			if (varyByContentEncodings == null && varyByHeaders == null && array == null && currentSettings.VaryByCustom == null)
			{
				text = this._key;
				cachedVary = null;
			}
			else
			{
				if (varyByHeaders != null)
				{
					int i = 0;
					int num = varyByHeaders.Length;
					while (i < num)
					{
						varyByHeaders[i] = "HTTP_" + CultureInfo.InvariantCulture.TextInfo.ToUpper(varyByHeaders[i].Replace('-', '_'));
						i++;
					}
				}
				bool flag3 = false;
				if (array != null)
				{
					flag3 = array.Length == 1 && array[0] == "*";
					if (flag3)
					{
						array = null;
					}
					else
					{
						int i = 0;
						int num = array.Length;
						while (i < num)
						{
							array[i] = CultureInfo.InvariantCulture.TextInfo.ToLower(array[i]);
							i++;
						}
					}
				}
				cachedVary = new CachedVary(varyByContentEncodings, varyByHeaders, array, flag3, currentSettings.VaryByCustom);
				text = this.CreateOutputCachedItemKey(context, cachedVary);
				if (text == null)
				{
					return;
				}
				if (!response.IsBuffered())
				{
					return;
				}
			}
			DateTime dateTime = Cache.NoAbsoluteExpiration;
			TimeSpan timeSpan = Cache.NoSlidingExpiration;
			if (currentSettings.SlidingExpiration)
			{
				timeSpan = currentSettings.SlidingDelta;
			}
			else if (currentSettings.IsMaxAgeSet)
			{
				DateTime dateTime2 = ((currentSettings.UtcTimestampCreated != DateTime.MinValue) ? currentSettings.UtcTimestampCreated : context.UtcTimestamp);
				dateTime = dateTime2 + currentSettings.MaxAge;
			}
			else if (currentSettings.IsExpiresSet)
			{
				dateTime = currentSettings.UtcExpires;
			}
			if (dateTime > DateTime.UtcNow)
			{
				HttpRawResponse snapshot = response.GetSnapshot();
				string text2 = response.SetupKernelCaching(null);
				Guid guid = ((cachedVary != null) ? cachedVary.CachedVaryId : Guid.Empty);
				CachedRawResponse cachedRawResponse = new CachedRawResponse(snapshot, currentSettings, text2, guid);
				CacheDependency cacheDependency = response.CreateCacheDependencyForResponse();
				try
				{
					OutputCache.InsertResponse(this._key, cachedVary, text, cachedRawResponse, cacheDependency, dateTime, timeSpan);
				}
				catch
				{
					if (cacheDependency != null)
					{
						cacheDependency.Dispose();
					}
					throw;
				}
			}
			this._key = null;
		}

		// Token: 0x0400354C RID: 13644
		private const int MAX_POST_KEY_LENGTH = 15000;

		// Token: 0x0400354D RID: 13645
		private const string NULL_VARYBY_VALUE = "+n+";

		// Token: 0x0400354E RID: 13646
		private const string ERROR_VARYBY_VALUE = "+e+";

		// Token: 0x0400354F RID: 13647
		internal const string TAG_OUTPUTCACHE = "OutputCache";

		// Token: 0x04003550 RID: 13648
		private const string OUTPUTCACHE_KEYPREFIX_POST = "a1";

		// Token: 0x04003551 RID: 13649
		private const string OUTPUTCACHE_KEYPREFIX_GET = "a2";

		// Token: 0x04003552 RID: 13650
		private const string IDENTITY = "identity";

		// Token: 0x04003553 RID: 13651
		private const string ASTERISK = "*";

		// Token: 0x04003554 RID: 13652
		internal static readonly char[] s_fieldSeparators = new char[] { ',', ' ' };

		// Token: 0x04003555 RID: 13653
		private string _key;

		// Token: 0x04003556 RID: 13654
		private bool _recordedCacheMiss;
	}
}
