using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Diagnostics;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000035 RID: 53
	public class Pipeline
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x0000775C File Offset: 0x0000675C
		public Pipeline(Pipeline pipeline)
		{
			if (pipeline == null)
			{
				throw new ArgumentNullException("pipeline");
			}
			this.inputFilters = new Collection<SoapFilter>(pipeline.inputFilters);
			this.outputFilters = new Collection<SoapFilter>(pipeline.outputFilters);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000077AC File Offset: 0x000067AC
		public Pipeline(IEnumerable<SoapFilter> inputFilters, IEnumerable<SoapFilter> outputFilters)
		{
			this.inputFilters = new Collection<SoapFilter>();
			this.outputFilters = new Collection<SoapFilter>();
			if (inputFilters != null)
			{
				foreach (SoapFilter soapFilter in inputFilters)
				{
					if (soapFilter != null)
					{
						this.inputFilters.Add(soapFilter);
					}
				}
			}
			if (outputFilters != null)
			{
				foreach (SoapFilter soapFilter2 in outputFilters)
				{
					if (soapFilter2 != null)
					{
						this.outputFilters.Add(soapFilter2);
					}
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007868 File Offset: 0x00006868
		public T GetOutputBehavior<T>() where T : class
		{
			T t = default(T);
			foreach (SoapFilter soapFilter in this.outputFilters)
			{
				t = soapFilter.GetBehavior<T>();
				if (t != null)
				{
					break;
				}
			}
			return t;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000078C8 File Offset: 0x000068C8
		public T GetInputBehavior<T>() where T : class
		{
			T t = default(T);
			foreach (SoapFilter soapFilter in this.inputFilters)
			{
				t = soapFilter.GetBehavior<T>();
				if (t != null)
				{
					break;
				}
			}
			return t;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00007928 File Offset: 0x00006928
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00007930 File Offset: 0x00006930
		public Uri Actor
		{
			get
			{
				return this._actor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._actor = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000794D File Offset: 0x0000694D
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00007955 File Offset: 0x00006955
		public bool IsIntermediary
		{
			get
			{
				return this._isIntermediary;
			}
			set
			{
				this._isIntermediary = value;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00007960 File Offset: 0x00006960
		public SoapServerMethod ProcessInputMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			SoapServerMethod soapServerMethod = null;
			SoapContext soapContext = null;
			string text = null;
			if (envelope.Context.Addressing.MessageID != null)
			{
				text = envelope.Context.Addressing.MessageID.Value.ToString();
			}
			try
			{
				if (envelope.Processed || envelope.Context.Processed)
				{
					throw new ArgumentException(SR.GetString("WSE007"));
				}
				if (!this._isIntermediary)
				{
					envelope.SetProcessed(true);
					envelope.Context.SetProcessed(true);
				}
				envelope.Context.SetIsInbound(true);
				envelope.Context.IsIntermediary = this._isIntermediary;
				envelope.Context.SetActor(this._actor);
				envelope.Context.PreProcessHeaders(envelope);
				soapContext = SoapContext.Current;
				SoapContext.Current = envelope.Context;
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("UnprocessedMessage"), envelope.DocumentElement));
				}
				foreach (SoapFilter soapFilter in this.inputFilters)
				{
					if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
					{
						SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("EnteringFilter", new object[] { soapFilter.GetType().ToString() }), null));
					}
					SoapFilterResult soapFilterResult = soapFilter.ProcessMessage(envelope);
					if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
					{
						SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ExitedFilter", new object[] { soapFilter.GetType().ToString() }), null));
					}
					if (soapFilterResult == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SoapFilter of type '{0}' did not return a valid result from ProcessMessage", new object[] { soapFilter.GetType().ToString() }));
					}
					if (soapFilterResult.TargetMethod != null)
					{
						soapServerMethod = soapFilterResult.TargetMethod;
						if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
						{
							SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("MessageProcessingTerminatedByFilter", new object[] { soapFilter.GetType().ToString() }), null));
							break;
						}
						break;
					}
				}
				if (!this._isIntermediary)
				{
					envelope.Context.Addressing.RemoveXml(envelope);
				}
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ProcessedMessage"), envelope.DocumentElement));
				}
			}
			catch (Exception ex)
			{
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ExceptionThrownWhenProcessingMessage", new object[] { ex.Message }), envelope.CreateTextNode(ex.StackTrace)));
				}
				throw;
			}
			finally
			{
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					TraceInputFilter.Instance.TraceMessage(text, SoapContext.Current.TraceEntries);
				}
				SoapContext.Current = soapContext;
			}
			return soapServerMethod;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007CD8 File Offset: 0x00006CD8
		public bool ProcessOutputMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			SoapContext soapContext = null;
			bool flag = true;
			string text = null;
			if (envelope.Context.Addressing.MessageID != null)
			{
				text = envelope.Context.Addressing.MessageID.Value.ToString();
			}
			try
			{
				if (envelope.Processed || envelope.Context.Processed)
				{
					throw new ArgumentException(SR.GetString("WSE007"));
				}
				envelope.SetProcessed(true);
				envelope.Context.SetProcessed(true);
				envelope.Context.SetIsInbound(false);
				envelope.Context.IsIntermediary = this._isIntermediary;
				envelope.Context.SetActor(this._actor);
				soapContext = SoapContext.Current;
				SoapContext.Current = envelope.Context;
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("UnprocessedMessage"), envelope.DocumentElement));
				}
				if (!this._isIntermediary)
				{
					XmlElement envelope2 = envelope.Envelope;
					envelope2.SetAttribute(string.Format(CultureInfo.InvariantCulture, "xmlns:{0}", new object[] { "wsa" }), "http://schemas.xmlsoap.org/ws/2004/08/addressing");
					envelope.Context.Addressing.GetXml(envelope);
				}
				foreach (SoapFilter soapFilter in this.outputFilters)
				{
					if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
					{
						SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("EnteringFilter", new object[] { soapFilter.GetType().ToString() }), null));
					}
					SoapFilterResult soapFilterResult = soapFilter.ProcessMessage(envelope);
					if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
					{
						SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ExitedFilter", new object[] { soapFilter.GetType().ToString() }), null));
					}
					if (soapFilterResult == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SoapFilter of type '{0}' did not return a valid result from ProcessMessage", new object[] { soapFilter.GetType().ToString() }));
					}
					if (soapFilterResult.Stop)
					{
						flag = false;
						if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
						{
							SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("MessageProcessingTerminatedByFilter", new object[] { soapFilter.GetType().ToString() }), null));
							break;
						}
						break;
					}
				}
				if (flag && WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ProcessedMessage"), envelope.DocumentElement));
				}
			}
			catch (Exception ex)
			{
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					SoapContext.Current.TraceEntries.Add(SoapFilter.CreateTraceEntry(null, SR.GetString("ExceptionThrownWhenProcessingMessage", new object[] { ex.Message }), envelope.CreateTextNode(ex.StackTrace)));
				}
				throw;
			}
			finally
			{
				if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled)
				{
					TraceOutputFilter.Instance.TraceMessage(text, SoapContext.Current.TraceEntries);
				}
				SoapContext.Current = soapContext;
			}
			return flag;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00008070 File Offset: 0x00007070
		public static Pipeline TryCreateForClient(Type type)
		{
			return Pipeline.TryCreate(type, true);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00008079 File Offset: 0x00007079
		public static Pipeline TryCreateForService(Type type)
		{
			return Pipeline.TryCreate(type, false);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00008084 File Offset: 0x00007084
		private static Pipeline TryCreate(Type type, bool forClient)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IPipelineProvider pipelineProvider = null;
			object[] customAttributes = type.GetCustomAttributes(false);
			if (customAttributes != null)
			{
				for (int i = 0; i < customAttributes.Length; i++)
				{
					if (customAttributes[i] is IPipelineProvider)
					{
						pipelineProvider = (IPipelineProvider)customAttributes[i];
						break;
					}
				}
			}
			if (pipelineProvider == null)
			{
				return null;
			}
			if (forClient)
			{
				return pipelineProvider.CreateClientPipeline(new PipelineCreationContext(type));
			}
			return pipelineProvider.CreateServicePipeline(new PipelineCreationContext(type));
		}

		// Token: 0x04000365 RID: 869
		private Collection<SoapFilter> inputFilters;

		// Token: 0x04000366 RID: 870
		private Collection<SoapFilter> outputFilters;

		// Token: 0x04000367 RID: 871
		private bool _isIntermediary;

		// Token: 0x04000368 RID: 872
		private Uri _actor = WSAddressing.AnonymousRole;
	}
}
