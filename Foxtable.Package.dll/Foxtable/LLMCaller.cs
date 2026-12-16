using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x020001E0 RID: 480
	public class LLMCaller
	{
		// Token: 0x0600172B RID: 5931 RVA: 0x00094B48 File Offset: 0x00092D48
		public LLMCaller()
		{
			this.KeepToolCallsInHistory = new bool?(true);
			this.MaxToolSteps = 10;
			this.o_o.0O_0_O0__O. = -1L;
			this.o0.O_oo00O. = -1;
			this.o_o.0O_0_O0__O. = 0.33333333333333331;
			this.PrefixKey = "prefix";
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00094B98 File Offset: 0x00092D98
		public LLMCaller(string A_0)
		{
			this.KeepToolCallsInHistory = new bool?(true);
			this.MaxToolSteps = 10;
			this.o_o.0O_0_O0__O. = -1L;
			this.o0.O_oo00O. = -1;
			this.o_o.0O_0_O0__O. = 0.33333333333333331;
			this.PrefixKey = "prefix";
			this.BaseUrl = A_0;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00094BF0 File Offset: 0x00092DF0
		public LLMCaller(string A_0, string A_1)
		{
			this.KeepToolCallsInHistory = new bool?(true);
			this.MaxToolSteps = 10;
			this.o_o.0O_0_O0__O. = -1L;
			this.o0.O_oo00O. = -1;
			this.o_o.0O_0_O0__O. = 0.33333333333333331;
			this.PrefixKey = "prefix";
			this.BaseUrl = A_0;
			this.model = A_1;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00094C50 File Offset: 0x00092E50
		public LLMCaller(string A_0, string A_1, string A_2)
		{
			this.KeepToolCallsInHistory = new bool?(true);
			this.MaxToolSteps = 10;
			this.o_o.0O_0_O0__O. = -1L;
			this.o0.O_oo00O. = -1;
			this.o_o.0O_0_O0__O. = 0.33333333333333331;
			this.PrefixKey = "prefix";
			this.BaseUrl = A_0;
			this.model = A_1;
			this.ApiKey = A_2;
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x00094CB5 File Offset: 0x00092EB5
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x00094CBD File Offset: 0x00092EBD
		public string BaseUrl { get; set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00094CC6 File Offset: 0x00092EC6
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x00094CCE File Offset: 0x00092ECE
		public string ApiKey
		{
			get
			{
				return this.Oo.0_oO_oooo.;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && !value.StartsWith("Bearer "))
				{
					value = "Bearer " + value;
				}
				this.Oo.0_oO_oooo. = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x00094CF9 File Offset: 0x00092EF9
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x00094D01 File Offset: 0x00092F01
		public JArray Messages { get; set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00094D0A File Offset: 0x00092F0A
		// (set) Token: 0x06001736 RID: 5942 RVA: 0x00094D12 File Offset: 0x00092F12
		public object UserMessage
		{
			[CompilerGenerated]
			get
			{
				return this.O0.0_0oOO0_.;
			}
			[CompilerGenerated]
			set
			{
				this.O0.0_0oOO0_. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00094D20 File Offset: 0x00092F20
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x00094D28 File Offset: 0x00092F28
		public string SystemPrompt { get; set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00094D31 File Offset: 0x00092F31
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x00094D39 File Offset: 0x00092F39
		public bool? KeepReasoningInHistory { get; set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00094D42 File Offset: 0x00092F42
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x00094D4A File Offset: 0x00092F4A
		public bool? KeepToolCallsInHistory { get; set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x00094D53 File Offset: 0x00092F53
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x00094D6E File Offset: 0x00092F6E
		public AIToolBuilder Tools
		{
			get
			{
				if (this.o_o.0O_0_O0__O. == null)
				{
					this.o_o.0O_0_O0__O. = new AIToolBuilder();
				}
				return this.o_o.0O_0_O0__O.;
			}
			set
			{
				this.o_o.0O_0_O0__O. = value;
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x00094D77 File Offset: 0x00092F77
		public AITool AddTool(string name, string description)
		{
			return this.Tools.AddFunction(name, description);
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00094D88 File Offset: 0x00092F88
		public void AddJsonTool(JToken tooldef)
		{
			if (tooldef is JObject)
			{
				this.Tools.JsonTools.Add((JObject)tooldef);
				return;
			}
			if (tooldef is JArray)
			{
				try
				{
					foreach (JToken jtoken in ((JArray)tooldef))
					{
						this.Tools.JsonTools.Add((JObject)jtoken);
					}
				}
				finally
				{
					IEnumerator<JToken> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x00094E0C File Offset: 0x0009300C
		public void AddJsonTool(string tooldef)
		{
			JToken jtoken = JsonConvert.DeserializeObject<JToken>(tooldef);
			if (jtoken is JObject)
			{
				this.Tools.JsonTools.Add((JObject)jtoken);
				return;
			}
			if (jtoken is JArray)
			{
				try
				{
					foreach (JToken jtoken2 in ((JArray)jtoken))
					{
						this.Tools.JsonTools.Add((JObject)jtoken2);
					}
				}
				finally
				{
					IEnumerator<JToken> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00094E98 File Offset: 0x00093098
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x00094EA0 File Offset: 0x000930A0
		public Func<string, JObject, string> ToolExecutor { get; set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00094EA9 File Offset: 0x000930A9
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00094EB1 File Offset: 0x000930B1
		public Action<string, string> SSEStreamHandler { get; set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00094EBA File Offset: 0x000930BA
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x00094EC2 File Offset: 0x000930C2
		public int MaxToolSteps { get; set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00094ECB File Offset: 0x000930CB
		public JObject Headers
		{
			get
			{
				if (this.O0oOoO0.oO_. == null)
				{
					this.O0oOoO0.oO_. = new JObject();
				}
				return this.O0oOoO0.oO_.;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x00094EE6 File Offset: 0x000930E6
		// (set) Token: 0x0600174A RID: 5962 RVA: 0x00094EEE File Offset: 0x000930EE
		public string model { get; set; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00094EF7 File Offset: 0x000930F7
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x00094EFF File Offset: 0x000930FF
		public bool stream { get; set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00094F08 File Offset: 0x00093108
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x00094F10 File Offset: 0x00093110
		public double? temperature { get; set; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00094F19 File Offset: 0x00093119
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00094F21 File Offset: 0x00093121
		public double? top_p { get; set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x00094F2A File Offset: 0x0009312A
		// (set) Token: 0x06001752 RID: 5970 RVA: 0x00094F32 File Offset: 0x00093132
		public int? max_completion_tokens { get; set; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00094F3B File Offset: 0x0009313B
		// (set) Token: 0x06001754 RID: 5972 RVA: 0x00094F43 File Offset: 0x00093143
		public int? max_tokens { get; set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x00094F4C File Offset: 0x0009314C
		// (set) Token: 0x06001756 RID: 5974 RVA: 0x00094F54 File Offset: 0x00093154
		public int? n { get; set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00094F5D File Offset: 0x0009315D
		// (set) Token: 0x06001758 RID: 5976 RVA: 0x00094F65 File Offset: 0x00093165
		public int? seed { get; set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00094F6E File Offset: 0x0009316E
		// (set) Token: 0x0600175A RID: 5978 RVA: 0x00094F76 File Offset: 0x00093176
		public JArray stop { get; set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00094F7F File Offset: 0x0009317F
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x00094F87 File Offset: 0x00093187
		public double? presence_penalty { get; set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00094F90 File Offset: 0x00093190
		// (set) Token: 0x0600175E RID: 5982 RVA: 0x00094F98 File Offset: 0x00093198
		public double? frequency_penalty { get; set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00094FA1 File Offset: 0x000931A1
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x00094FA9 File Offset: 0x000931A9
		public bool? logprobs { get; set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00094FB2 File Offset: 0x000931B2
		// (set) Token: 0x06001762 RID: 5986 RVA: 0x00094FBA File Offset: 0x000931BA
		public int? top_logprobs { get; set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x00094FC3 File Offset: 0x000931C3
		// (set) Token: 0x06001764 RID: 5988 RVA: 0x00094FCB File Offset: 0x000931CB
		public JObject logit_bias { get; set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x00094FD4 File Offset: 0x000931D4
		// (set) Token: 0x06001766 RID: 5990 RVA: 0x00094FDC File Offset: 0x000931DC
		public string user { get; set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00094FE5 File Offset: 0x000931E5
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x00094FED File Offset: 0x000931ED
		public string tool_choice { get; set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00094FF6 File Offset: 0x000931F6
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x00094FFE File Offset: 0x000931FE
		public bool? parallel_tool_calls { get; set; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x00095007 File Offset: 0x00093207
		// (set) Token: 0x0600176C RID: 5996 RVA: 0x0009500F File Offset: 0x0009320F
		public object response_format
		{
			[CompilerGenerated]
			get
			{
				return this.oo_.OooO.;
			}
			[CompilerGenerated]
			set
			{
				this.oo_.OooO. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x0009501D File Offset: 0x0009321D
		// (set) Token: 0x0600176E RID: 5998 RVA: 0x00095025 File Offset: 0x00093225
		public JObject stream_options { get; set; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600176F RID: 5999 RVA: 0x0009502E File Offset: 0x0009322E
		// (set) Token: 0x06001770 RID: 6000 RVA: 0x00095036 File Offset: 0x00093236
		public string service_tier { get; set; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x0009503F File Offset: 0x0009323F
		// (set) Token: 0x06001772 RID: 6002 RVA: 0x00095047 File Offset: 0x00093247
		public bool? store { get; set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x00095050 File Offset: 0x00093250
		// (set) Token: 0x06001774 RID: 6004 RVA: 0x00095058 File Offset: 0x00093258
		public JObject metadata { get; set; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001775 RID: 6005 RVA: 0x00095061 File Offset: 0x00093261
		// (set) Token: 0x06001776 RID: 6006 RVA: 0x00095069 File Offset: 0x00093269
		public string verbosity { get; set; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x00095072 File Offset: 0x00093272
		// (set) Token: 0x06001778 RID: 6008 RVA: 0x0009507A File Offset: 0x0009327A
		public string reasoning_effort { get; set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x00095083 File Offset: 0x00093283
		public object extra_body
		{
			get
			{
				if (this.OO.__0. == null)
				{
					this.OO.__0. = new ExpandoObject();
				}
				return this.OO.__0.;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600177A RID: 6010 RVA: 0x0009509E File Offset: 0x0009329E
		public string Result
		{
			get
			{
				return this.o_Oo0._o_.;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x000950A6 File Offset: 0x000932A6
		public string Think
		{
			get
			{
				return this.Oo00.0_oO__o0.;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x000950AE File Offset: 0x000932AE
		public string Error
		{
			get
			{
				return this.oO0oOO__0._O_.;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x000950B6 File Offset: 0x000932B6
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x000950C0 File Offset: 0x000932C0
		public JObject ResultJObject
		{
			get
			{
				return this.OooOO.__o_o.;
			}
			private set
			{
				this.OooOO.__o_o. = value;
				JToken jtoken = this.OooOO.__o_o.["usage"]["total_tokens"];
				if (jtoken != null)
				{
					this.o_o.0O_0_O0__O. = (long)jtoken;
					return;
				}
				this.o_o.0O_0_O0__O. = -1L;
			}
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x00095108 File Offset: 0x00093308
		private string <<EMPTY_NAME>>(bool A_0)
		{
			this.OooOO.__o_o. = null;
			this.oO0oOO__0._O_. = null;
			this.o_Oo0._o_. = null;
			this.Oo00.0_oO__o0. = null;
			string result;
			if (string.IsNullOrEmpty(this.BaseUrl))
			{
				result = "BaseUrl 未设置";
			}
			else
			{
				string.IsNullOrEmpty(this.ApiKey);
				if (this.o_o.0O_0_O0__O. != null && this.Tools.Count > 0 && this.ToolExecutor == null)
				{
					result = "Tools 非空但 ToolExecutor 未设置";
				}
				else
				{
					if (A_0)
					{
						if ((this.stream && this.SSEStreamHandler == null) || (!this.stream && this.SSEStreamHandler != null))
						{
							return "stream 和 SSEStreamHandler 需要同时设置才能使用流";
						}
					}
					else if (this.SSEStreamHandler != null || this.stream)
					{
						return "同步方法不支持流模式";
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x000951BE File Offset: 0x000933BE
		// (set) Token: 0x06001781 RID: 6017 RVA: 0x000951C6 File Offset: 0x000933C6
		public bool RunOnServer { get; set; }

		// Token: 0x06001782 RID: 6018 RVA: 0x000951D0 File Offset: 0x000933D0
		[return: TupleElementNames(new string[]
		{
			"bodyJo",
			"workingMsgs",
			"hc"
		})]
		private ValueTuple<JObject, JArray, HttpClient> <<EMPTY_NAME>>(bool A_0, bool A_1)
		{
			JArray jarray;
			if (A_1)
			{
				if (!string.IsNullOrEmpty(this.SystemPrompt))
				{
					bool flag;
					if (this.Messages.Count > 0)
					{
						JToken jtoken = this.Messages[0]["role"];
						flag = string.Equals((jtoken != null) ? jtoken.ToString() : null, "system", StringComparison.OrdinalIgnoreCase);
					}
					else
					{
						flag = false;
					}
					if (flag)
					{
						this.Messages[0]["content"] = this.SystemPrompt;
					}
					else
					{
						JObject jobject = new JObject();
						jobject["role"] = "system";
						jobject["content"] = this.SystemPrompt;
						this.Messages.Insert(0, jobject);
					}
				}
				if (this.UserMessage != null)
				{
					JObject jobject2 = new JObject();
					jobject2["role"] = "user";
					if (this.UserMessage is string)
					{
						jobject2["content"] = Conversions.ToString(this.UserMessage);
					}
					else if (this.UserMessage is JArray)
					{
						jobject2["content"] = (JArray)this.UserMessage;
					}
					this.Messages.Add(jobject2);
				}
				jarray = (JArray)this.Messages.DeepClone();
			}
			else
			{
				jarray = new JArray();
				if (!string.IsNullOrEmpty(this.SystemPrompt))
				{
					JObject jobject3 = new JObject();
					jobject3["role"] = "system";
					jobject3["content"] = this.SystemPrompt;
					jarray.Add(jobject3);
				}
				if (this.UserMessage != null)
				{
					JObject jobject4 = new JObject();
					jobject4["role"] = "user";
					if (this.UserMessage is string)
					{
						jobject4["content"] = Conversions.ToString(this.UserMessage);
					}
					else if (this.UserMessage is JArray)
					{
						jobject4["content"] = (JArray)this.UserMessage;
					}
					jarray.Add(jobject4);
				}
			}
			if (!string.IsNullOrEmpty(this.PrefixContent) && !string.IsNullOrWhiteSpace(this.PrefixContent))
			{
				jarray.Add(new JObject
				{
					{
						"role",
						"assistant"
					},
					{
						"content",
						this.PrefixContent
					},
					{
						this.PrefixKey,
						true
					}
				});
			}
			JObject jobject5 = new JObject();
			jobject5["model"] = this.model;
			if (this.o_o.0O_0_O0__O. != null && (this.Tools.Count > 0 || this.o_o.0O_0_O0__O..JsonTools.Count > 0))
			{
				jobject5["tools"] = this.Tools.Build();
			}
			if (A_0)
			{
				jobject5["stream"] = A_0;
			}
			if (this.temperature != null)
			{
				jobject5["temperature"] = this.temperature.Value;
			}
			if (this.top_p != null)
			{
				jobject5["top_p"] = this.top_p.Value;
			}
			if (this.max_completion_tokens != null)
			{
				jobject5["max_completion_tokens"] = this.max_completion_tokens.Value;
			}
			if (this.max_tokens != null)
			{
				jobject5["max_tokens"] = this.max_tokens.Value;
			}
			if (this.n != null)
			{
				jobject5["n"] = this.n.Value;
			}
			if (this.seed != null)
			{
				jobject5["seed"] = this.seed.Value;
			}
			if (this.stop != null && this.stop.Count > 0)
			{
				jobject5["stop"] = this.stop;
			}
			if (this.presence_penalty != null)
			{
				jobject5["presence_penalty"] = this.presence_penalty.Value;
			}
			if (this.frequency_penalty != null)
			{
				jobject5["frequency_penalty"] = this.frequency_penalty.Value;
			}
			if (this.logprobs != null)
			{
				jobject5["logprobs"] = this.logprobs.Value;
			}
			if (this.top_logprobs != null)
			{
				jobject5["top_logprobs"] = this.top_logprobs.Value;
			}
			if (this.logit_bias != null && this.logit_bias.Count > 0)
			{
				jobject5["logit_bias"] = this.logit_bias;
			}
			if (!string.IsNullOrEmpty(this.user))
			{
				jobject5["user"] = this.user;
			}
			if (!string.IsNullOrEmpty(this.tool_choice))
			{
				jobject5["tool_choice"] = this.tool_choice;
			}
			if (this.parallel_tool_calls != null)
			{
				jobject5["parallel_tool_calls"] = this.parallel_tool_calls.Value;
			}
			if (this.response_format != null)
			{
				if (this.response_format is string)
				{
					jobject5["response_format"] = new JObject
					{
						{
							"type",
							this.response_format.ToString()
						}
					};
				}
				else if (this.response_format is JToken)
				{
					jobject5["response_format"] = (JToken)this.response_format;
				}
			}
			if (this.stream_options != null && this.stream_options.Count > 0)
			{
				jobject5["stream_options"] = this.stream_options;
			}
			if (!string.IsNullOrEmpty(this.service_tier))
			{
				jobject5["service_tier"] = this.service_tier;
			}
			if (this.store != null)
			{
				jobject5["store"] = this.store.Value;
			}
			if (this.metadata != null && this.metadata.Count > 0)
			{
				jobject5["metadata"] = this.metadata;
			}
			if (!string.IsNullOrEmpty(this.verbosity))
			{
				jobject5["verbosity"] = this.verbosity;
			}
			if (!string.IsNullOrEmpty(this.reasoning_effort))
			{
				jobject5["reasoning_effort"] = this.reasoning_effort;
			}
			if (this.OO.__0. != null && ((ICollection<KeyValuePair<string, object>>)((ExpandoObject)this.OO.__0.)).Count > 0)
			{
				JObject jobject6 = JObject.Parse(JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(this.OO.__0.)));
				try
				{
					foreach (JProperty jproperty in jobject6.Properties())
					{
						jobject5[jproperty.Name] = jproperty.Value;
					}
				}
				finally
				{
					IEnumerator<JProperty> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			jobject5["messages"] = jarray;
			HttpClient httpClient = new HttpClient(this.BaseUrl);
			httpClient.SkipError = true;
			httpClient.ContentType = "application/json";
			if (!string.IsNullOrEmpty(this.ApiKey))
			{
				httpClient.Headers.Add("Authorization", this.ApiKey);
			}
			if (this.O0oOoO0.oO_. != null)
			{
				try
				{
					foreach (JProperty jproperty2 in this.O0oOoO0.oO_..Properties())
					{
						httpClient.Headers.Add(jproperty2.Name, jproperty2.Value.ToString());
					}
				}
				finally
				{
					IEnumerator<JProperty> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
			}
			httpClient.Content = JsonConvert.SerializeObject(jobject5);
			httpClient.RunOnServer = this.RunOnServer;
			return new ValueTuple<JObject, JArray, HttpClient>(jobject5, jarray, httpClient);
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x00095A10 File Offset: 0x00093C10
		public Task<bool> GetResultAsync()
		{
			LLMCaller.O0OO_o0 o0OO_o = default(LLMCaller.O0OO_o0);
			o0OO_o.O.O0OOO_. = this;
			o0OO_o.O0.0_0oOO0_. = -1;
			o0OO_o.O0.0_0oOO0_. = AsyncTaskMethodBuilder<bool>.Create();
			o0OO_o.O0.0_0oOO0_..Start<LLMCaller.O0OO_o0>(ref o0OO_o);
			return o0OO_o.O0.0_0oOO0_..Task;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00095A5C File Offset: 0x00093C5C
		private HttpClient <<EMPTY_NAME>>(JObject A_0, JObject A_1, bool A_2, JArray A_3, HttpClient A_4)
		{
			JObject jobject = (JObject)A_1["choices"][0]["message"];
			if (A_2)
			{
				if (jobject.ContainsKey("tool_calls") && ((JArray)jobject["tool_calls"]).Count > 0)
				{
					if (this.KeepToolCallsInHistory != null)
					{
						bool? flag = this.KeepToolCallsInHistory;
						if (((flag != null) ? new bool?(flag.GetValueOrDefault()) : null).GetValueOrDefault())
						{
							JObject jobject2 = new JObject();
							jobject2["role"] = "assistant";
							if (jobject.ContainsKey("content"))
							{
								jobject2["content"] = jobject["content"];
							}
							bool? flag2;
							bool? flag3;
							if (this.KeepReasoningInHistory != null)
							{
								flag2 = this.KeepReasoningInHistory;
								flag3 = ((flag2 != null) ? new bool?(flag2.GetValueOrDefault()) : null);
							}
							else
							{
								flag3 = new bool?(true);
							}
							flag = (flag2 = flag3);
							if (((flag2 != null && !flag.GetValueOrDefault()) ? new bool?(false) : (flag & jobject.ContainsKey("reasoning_content"))).GetValueOrDefault())
							{
								jobject2["reasoning_content"] = jobject["reasoning_content"];
							}
							flag = (flag2 = this.KeepToolCallsInHistory);
							if (((flag2 != null && !flag.GetValueOrDefault()) ? new bool?(false) : (flag & jobject.ContainsKey("tool_calls"))).GetValueOrDefault())
							{
								jobject2["tool_calls"] = jobject["tool_calls"];
							}
							this.Messages.Add(jobject2);
						}
					}
				}
				else
				{
					JObject jobject3 = new JObject();
					jobject3["role"] = "assistant";
					if (jobject.ContainsKey("content"))
					{
						jobject3["content"] = jobject["content"];
					}
					if (jobject.ContainsKey("reasoning_content"))
					{
						if (this.o_o.0O_0_O0__O. != null && this.Tools.Count > 0 && this.ToolExecutor != null)
						{
							if (this.KeepReasoningInHistory != null)
							{
								bool? flag = this.KeepReasoningInHistory;
								if (!((flag != null) ? new bool?(flag.GetValueOrDefault()) : null).GetValueOrDefault())
								{
									goto IL_2F0;
								}
							}
							jobject3["reasoning_content"] = jobject["reasoning_content"];
						}
						else
						{
							bool? flag = this.KeepReasoningInHistory;
							if (((flag != null) ? new bool?(flag.GetValueOrDefault()) : null).GetValueOrDefault())
							{
								jobject3["reasoning_content"] = jobject["reasoning_content"];
							}
						}
					}
					IL_2F0:
					this.Messages.Add(jobject3);
				}
			}
			HttpClient result;
			if (!jobject.ContainsKey("tool_calls") || ((JArray)jobject["tool_calls"]).Count == 0)
			{
				result = null;
			}
			else
			{
				A_3.Add(jobject);
				try
				{
					foreach (JToken jtoken in ((IEnumerable<JToken>)jobject["tool_calls"]))
					{
						JObject jobject4 = (JObject)jtoken;
						string text = jobject4["function"]["name"].ToString();
						string value = jobject4["id"].ToString();
						string json = jobject4["function"]["arguments"].ToString();
						string value2 = "";
						try
						{
							JObject arg = JObject.Parse(json);
							value2 = this.ToolExecutor(text, arg);
						}
						catch (Exception ex)
						{
							value2 = string.Format("工具(Name:{0})执行异常：", text) + ex.Message;
						}
						JObject jobject5 = new JObject();
						jobject5["role"] = "tool";
						jobject5["tool_call_id"] = value;
						jobject5["content"] = value2;
						A_3.Add(jobject5);
						bool? flag2;
						bool? flag = flag2 = this.KeepToolCallsInHistory;
						if (((flag2 != null && !flag.GetValueOrDefault()) ? new bool?(false) : (flag && A_2)).GetValueOrDefault())
						{
							this.Messages.Add(jobject5);
						}
					}
				}
				finally
				{
					IEnumerator<JToken> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				A_4 = A_4.Clone();
				A_0["messages"] = A_3;
				A_4.Content = JsonConvert.SerializeObject(A_0);
				result = A_4;
			}
			return result;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00095F58 File Offset: 0x00094158
		public bool GetResult()
		{
			JObject jobject = new JObject();
			string value = this.O_O_._.(false);
			bool result;
			if (!string.IsNullOrEmpty(value))
			{
				this.oO0oOO__0._O_. = value;
				result = false;
			}
			else
			{
				this.O_O_._.();
				bool flag = this.Messages != null;
				ValueTuple<JObject, JArray, HttpClient> valueTuple = this.O_.ooO0oOoO_O.(false, flag);
				JObject item = valueTuple.Item1;
				JArray item2 = valueTuple.Item2;
				HttpClient httpClient = valueTuple.Item3;
				int num = 0;
				try
				{
					for (;;)
					{
						string data = httpClient.GetData();
						if (httpClient.StatusCode != 200)
						{
							break;
						}
						jobject = (JObject)JsonConvert.DeserializeObject(data);
						if (jobject["choices"][0]["message"]["reasoning_content"] != null)
						{
							if (!string.IsNullOrEmpty(this.Oo00.0_oO__o0.))
							{
								this.Oo00.0_oO__o0. += "\r\n";
							}
							this.Oo00.0_oO__o0. += jobject["choices"][0]["message"]["reasoning_content"].ToString();
						}
						HttpClient httpClient2 = this.Ooo.o_.(item, jobject, flag, item2, httpClient);
						if (httpClient2 == null)
						{
							goto IL_177;
						}
						num++;
						if (num > this.MaxToolSteps)
						{
							goto Block_8;
						}
						httpClient = httpClient2;
					}
					this.oO0oOO__0._O_. = "请求失败，状态码：" + Conversions.ToString(httpClient.StatusCode) + "，状态描述：" + httpClient.StatusDescription;
					return false;
					Block_8:
					this.oO0oOO__0._O_. = "工具调用超过允许的最大步数";
					return false;
					IL_177:;
				}
				catch (Exception ex)
				{
					this.oO0oOO__0._O_. = "请求发生异常：" + ex.Message;
					return false;
				}
				this.ResultJObject = jobject;
				this.o_Oo0._o_. = jobject["choices"][0]["message"]["content"].ToString();
				if (Operators.CompareString(this.Oo00.0_oO__o0., "", true) > 0)
				{
					jobject["choices"][0]["message"]["reasoning_content"] = this.Oo00.0_oO__o0..Trim(new char[]
					{
						'\r',
						'\n',
						' '
					});
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000961C4 File Offset: 0x000943C4
		public string GetRequestBody()
		{
			new JObject();
			string text = this.O_O_._.(true);
			string result;
			if (!string.IsNullOrEmpty(text))
			{
				result = text;
			}
			else
			{
				bool a_;
				if (this.SSEStreamHandler != null && this.stream)
				{
					a_ = true;
				}
				bool a_2 = this.Messages != null;
				JArray jarray = null;
				if (this.Messages != null)
				{
					jarray = (JArray)this.Messages.DeepClone();
				}
				JObject item = this.O_.ooO0oOoO_O.(a_, a_2).Item1;
				if (jarray != null && this.Messages != null)
				{
					this.Messages.Clear();
					try
					{
						foreach (JToken item2 in jarray)
						{
							this.Messages.Add(item2);
						}
					}
					finally
					{
						IEnumerator<JToken> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
				result = item.ToString();
			}
			return result;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000962A0 File Offset: 0x000944A0
		public void Cancel()
		{
			if (this.O0.0_0oOO0_. != null)
			{
				this.O0.0_0oOO0_..Cancel();
				this.O0.0_0oOO0_. = null;
			}
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x000962BC File Offset: 0x000944BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void TrimMessages(int n)
		{
			if (this.Messages != null && this.Messages.Count != 0)
			{
				List<JToken> list = new List<JToken>();
				int num = 0;
				int num2 = 0;
				int count = this.Messages.Count;
				JToken jtoken = null;
				if (Operators.CompareString(this.Messages[0]["role"].ToString(), "system", true) == 0)
				{
					jtoken = this.Messages[0];
					num2 = 1;
				}
				int num3 = count - 1;
				int num4 = num2;
				for (int i = num3; i >= num4; i += -1)
				{
					JToken jtoken2 = this.Messages[i];
					string left = (jtoken2["role"] ?? "").ToString();
					if (num < n)
					{
						list.Add(jtoken2);
					}
					if (Operators.CompareString(left, "user", true) == 0)
					{
						num++;
					}
					if (num >= n)
					{
						break;
					}
				}
				list.Reverse();
				this.Messages.Clear();
				if (jtoken != null)
				{
					this.Messages.Add(jtoken);
				}
				try
				{
					foreach (JToken item in list)
					{
						this.Messages.Add(item);
					}
				}
				finally
				{
					List<JToken>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x00096400 File Offset: 0x00094600
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void TrimReasoning(int n)
		{
			if (this.Messages != null)
			{
				if (n <= 0)
				{
					try
					{
						foreach (JToken jtoken in this.Messages)
						{
							if (jtoken is JObject)
							{
								((JObject)jtoken).Remove("reasoning_content");
							}
						}
						return;
					}
					finally
					{
						IEnumerator<JToken> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
				int num = 0;
				int num2 = -1;
				for (int i = this.Messages.Count - 1; i >= 0; i += -1)
				{
					if (Operators.CompareString((this.Messages[i]["role"] ?? "").ToString(), "user", true) == 0)
					{
						num++;
						if (num == n)
						{
							num2 = i;
							break;
						}
					}
				}
				if (num2 != -1)
				{
					int num3 = num2 - 1;
					for (int j = 0; j <= num3; j++)
					{
						JToken jtoken2 = this.Messages[j];
						if (jtoken2 is JObject)
						{
							((JObject)jtoken2).Remove("reasoning_content");
						}
					}
				}
			}
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0009651C File Offset: 0x0009471C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void TrimToolResults(int n = 5, int maxChars = 500)
		{
			if (this.Messages != null)
			{
				int num = -1;
				if (n > 0)
				{
					int num2 = 0;
					for (int i = this.Messages.Count - 1; i >= 0; i += -1)
					{
						JToken jtoken = this.Messages[i];
						if (jtoken is JObject && string.Equals((jtoken["role"] ?? "").ToString(), "user", StringComparison.OrdinalIgnoreCase))
						{
							num2++;
							if (num2 == n)
							{
								num = i;
								break;
							}
						}
					}
					if (num == -1)
					{
						return;
					}
				}
				int num3 = (n > 0) ? (num - 1) : (this.Messages.Count - 1);
				for (int j = 0; j <= num3; j++)
				{
					JObject jobject = this.Messages[j] as JObject;
					if (jobject != null && string.Equals((jobject["role"] ?? "").ToString(), "tool", StringComparison.OrdinalIgnoreCase))
					{
						string text = (jobject["content"] ?? "").ToString();
						if (text.Length > maxChars)
						{
							jobject["content"] = string.Format("[此工具调用结果因上下文长度管理已被清除（原始长度约 {0} 字符）。", text.Length) + "如需此数据，请重新调用该工具获取，不要基于此占位符推测具体内容。]";
						}
					}
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x00096679 File Offset: 0x00094879
		// (set) Token: 0x0600178C RID: 6028 RVA: 0x00096681 File Offset: 0x00094881
		public int TrimTriggerTokensK
		{
			get
			{
				return this.o0.O_oo00O.;
			}
			set
			{
				this.o0.O_oo00O. = value;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x0009668A File Offset: 0x0009488A
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x00096692 File Offset: 0x00094892
		public double TrimKeepRatio
		{
			get
			{
				return this.o_o.0O_0_O0__O.;
			}
			set
			{
				this.o_o.0O_0_O0__O. = Math.Max(0.1, Math.Min(0.9, value));
			}
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000966B8 File Offset: 0x000948B8
		private void <<EMPTY_NAME>>()
		{
			if (this.TrimTriggerTokensK >= 0 && this.o_o.0O_0_O0__O. > (long)this.TrimTriggerTokensK * 1000L)
			{
				double length = (double)this.GetRequestBody().Length;
				this.TrimReasoning(2);
				this.TrimToolResults(5, 500);
				int num = (int)Math.Round(length * this.TrimKeepRatio);
				int num2 = 50;
				while (this.GetRequestBody().Length > num)
				{
					this.TrimMessages(num2);
					if (num2 == 1)
					{
						if (this.GetRequestBody().Length > num)
						{
							this.TrimReasoning(0);
							this.TrimToolResults(0, 0);
							break;
						}
						break;
					}
					else
					{
						if (num2 > 10)
						{
							num2 = Math.Max(1, num2 - 5);
							if (num2 < 10)
							{
								num2 = 10;
							}
						}
						else
						{
							num2--;
						}
						if (num2 < 5)
						{
							this.TrimToolResults(num2, 500);
							if (num2 < 2)
							{
								this.TrimReasoning(num2);
							}
						}
					}
				}
				this.o_o.0O_0_O0__O. = -1L;
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x00096794 File Offset: 0x00094994
		public int EstimateTokenCount(string text, double cnWeight = 0.6, double enWeight = 0.3)
		{
			int result;
			if (string.IsNullOrEmpty(text))
			{
				result = 0;
			}
			else
			{
				double num = 0.0;
				foreach (char c in text)
				{
					if (this.Ooo.o_.(c))
					{
						num += cnWeight;
					}
					else if (char.IsLetterOrDigit(c))
					{
						num += enWeight;
					}
					else if (char.IsWhiteSpace(c))
					{
						num += enWeight * 0.33;
					}
					else
					{
						num += enWeight;
					}
				}
				result = (int)Math.Ceiling(num);
			}
			return result;
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x00096818 File Offset: 0x00094A18
		private JObject <<EMPTY_NAME>>(JObject A_0, string A_1 = "")
		{
			JObject jobject;
			if (A_0["inputSchema"] != null)
			{
				jobject = (JObject)A_0["inputSchema"].DeepClone();
			}
			else
			{
				jobject = new JObject();
				jobject["type"] = "object";
				jobject["properties"] = new JObject();
			}
			JObject jobject2 = new JObject();
			jobject2["name"] = A_1 + A_0["name"].ToString();
			jobject2["description"] = ((A_0["description"] == null) ? "" : A_0["description"].ToString());
			jobject2["parameters"] = jobject;
			JObject jobject3 = new JObject();
			jobject3["type"] = "function";
			jobject3["function"] = jobject2;
			return jobject3;
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00096908 File Offset: 0x00094B08
		public void AddMCPTools(JArray mcpTools, string prefix = "")
		{
			try
			{
				foreach (JToken jtoken in mcpTools)
				{
					if (jtoken is JObject)
					{
						this.AddJsonTool(this.Ooo.o_.((JObject)jtoken, prefix));
					}
				}
			}
			finally
			{
				IEnumerator<JToken> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x00096964 File Offset: 0x00094B64
		private bool <<EMPTY_NAME>>(char A_0)
		{
			return (A_0 >= '一' && A_0 <= '鿿') || (A_0 >= '㐀' && A_0 <= '䶿') || (A_0 >= '豈' && A_0 <= '﫿') || (A_0 >= '\u3000' && A_0 <= '〿') || (A_0 >= '＀' && A_0 <= '￯') || (A_0 >= '\u2000' && A_0 <= '⁯');
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x000969DA File Offset: 0x00094BDA
		// (set) Token: 0x06001795 RID: 6037 RVA: 0x000969E2 File Offset: 0x00094BE2
		public string PrefixKey { get; set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x000969EB File Offset: 0x00094BEB
		// (set) Token: 0x06001797 RID: 6039 RVA: 0x000969F3 File Offset: 0x00094BF3
		public string PrefixContent { get; set; }

		// Token: 0x0400094C RID: 2380
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400094D RID: 2381
		private string <<EMPTY_NAME>>;

		// Token: 0x0400094E RID: 2382
		[CompilerGenerated]
		private JArray <<EMPTY_NAME>>;

		// Token: 0x0400094F RID: 2383
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;

		// Token: 0x04000950 RID: 2384
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000951 RID: 2385
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x04000952 RID: 2386
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x04000953 RID: 2387
		private AIToolBuilder <<EMPTY_NAME>>;

		// Token: 0x04000954 RID: 2388
		[CompilerGenerated]
		private Func<string, JObject, string> <<EMPTY_NAME>>;

		// Token: 0x04000955 RID: 2389
		[CompilerGenerated]
		private Action<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000956 RID: 2390
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000957 RID: 2391
		private JObject <<EMPTY_NAME>>;

		// Token: 0x04000958 RID: 2392
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000959 RID: 2393
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400095A RID: 2394
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x0400095B RID: 2395
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x0400095C RID: 2396
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x0400095D RID: 2397
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x0400095E RID: 2398
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x0400095F RID: 2399
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x04000960 RID: 2400
		[CompilerGenerated]
		private JArray <<EMPTY_NAME>>;

		// Token: 0x04000961 RID: 2401
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x04000962 RID: 2402
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x04000963 RID: 2403
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x04000964 RID: 2404
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x04000965 RID: 2405
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x04000966 RID: 2406
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000967 RID: 2407
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000968 RID: 2408
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x04000969 RID: 2409
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;

		// Token: 0x0400096A RID: 2410
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x0400096B RID: 2411
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400096C RID: 2412
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x0400096D RID: 2413
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x0400096E RID: 2414
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400096F RID: 2415
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000970 RID: 2416
		private object <<EMPTY_NAME>>;

		// Token: 0x04000971 RID: 2417
		private CancellationTokenSource <<EMPTY_NAME>>;

		// Token: 0x04000972 RID: 2418
		private string <<EMPTY_NAME>>;

		// Token: 0x04000973 RID: 2419
		private string <<EMPTY_NAME>>;

		// Token: 0x04000974 RID: 2420
		private string <<EMPTY_NAME>>;

		// Token: 0x04000975 RID: 2421
		private JObject <<EMPTY_NAME>>;

		// Token: 0x04000976 RID: 2422
		private long <<EMPTY_NAME>>;

		// Token: 0x04000977 RID: 2423
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000978 RID: 2424
		private int <<EMPTY_NAME>>;

		// Token: 0x04000979 RID: 2425
		private double <<EMPTY_NAME>>;

		// Token: 0x0400097A RID: 2426
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400097B RID: 2427
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
