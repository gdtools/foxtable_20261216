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
	// Token: 0x020001ED RID: 493
	public class LLMCaller
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x000ACF70 File Offset: 0x000AB170
		public LLMCaller()
		{
			this.KeepToolCallsInHistory = new bool?(true);
			this.MaxToolSteps = 10;
			this.o_o.0O_0_O0__O. = -1L;
			this.o0.O_oo00O. = -1;
			this.o_o.0O_0_O0__O. = 0.33333333333333331;
			this.PrefixKey = "prefix";
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000ACFC0 File Offset: 0x000AB1C0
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

		// Token: 0x0600187C RID: 6268 RVA: 0x000AD018 File Offset: 0x000AB218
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

		// Token: 0x0600187D RID: 6269 RVA: 0x000AD078 File Offset: 0x000AB278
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

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x000AD0DD File Offset: 0x000AB2DD
		// (set) Token: 0x0600187F RID: 6271 RVA: 0x000AD0E5 File Offset: 0x000AB2E5
		public string BaseUrl { get; set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x000AD0EE File Offset: 0x000AB2EE
		// (set) Token: 0x06001881 RID: 6273 RVA: 0x000AD0F6 File Offset: 0x000AB2F6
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

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x000AD121 File Offset: 0x000AB321
		// (set) Token: 0x06001883 RID: 6275 RVA: 0x000AD129 File Offset: 0x000AB329
		public JArray Messages { get; set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x000AD132 File Offset: 0x000AB332
		// (set) Token: 0x06001885 RID: 6277 RVA: 0x000AD13A File Offset: 0x000AB33A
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

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001886 RID: 6278 RVA: 0x000AD148 File Offset: 0x000AB348
		// (set) Token: 0x06001887 RID: 6279 RVA: 0x000AD150 File Offset: 0x000AB350
		public string SystemPrompt { get; set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x000AD159 File Offset: 0x000AB359
		// (set) Token: 0x06001889 RID: 6281 RVA: 0x000AD161 File Offset: 0x000AB361
		public bool? KeepReasoningInHistory { get; set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x000AD16A File Offset: 0x000AB36A
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x000AD172 File Offset: 0x000AB372
		public bool? KeepToolCallsInHistory { get; set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x000AD17B File Offset: 0x000AB37B
		// (set) Token: 0x0600188D RID: 6285 RVA: 0x000AD196 File Offset: 0x000AB396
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

		// Token: 0x0600188E RID: 6286 RVA: 0x000AD19F File Offset: 0x000AB39F
		public AITool AddTool(string name, string description)
		{
			return this.Tools.AddFunction(name, description);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000AD1B0 File Offset: 0x000AB3B0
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

		// Token: 0x06001890 RID: 6288 RVA: 0x000AD234 File Offset: 0x000AB434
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

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x000AD2C0 File Offset: 0x000AB4C0
		// (set) Token: 0x06001892 RID: 6290 RVA: 0x000AD2C8 File Offset: 0x000AB4C8
		public Func<string, JObject, string> ToolExecutor { get; set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001893 RID: 6291 RVA: 0x000AD2D1 File Offset: 0x000AB4D1
		// (set) Token: 0x06001894 RID: 6292 RVA: 0x000AD2D9 File Offset: 0x000AB4D9
		public Action<string, string> SSEStreamHandler { get; set; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x000AD2E2 File Offset: 0x000AB4E2
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x000AD2EA File Offset: 0x000AB4EA
		public int MaxToolSteps { get; set; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x000AD2F3 File Offset: 0x000AB4F3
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

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x000AD30E File Offset: 0x000AB50E
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x000AD316 File Offset: 0x000AB516
		public string model { get; set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x000AD31F File Offset: 0x000AB51F
		// (set) Token: 0x0600189B RID: 6299 RVA: 0x000AD327 File Offset: 0x000AB527
		public bool stream { get; set; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x000AD330 File Offset: 0x000AB530
		// (set) Token: 0x0600189D RID: 6301 RVA: 0x000AD338 File Offset: 0x000AB538
		public double? temperature { get; set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x000AD341 File Offset: 0x000AB541
		// (set) Token: 0x0600189F RID: 6303 RVA: 0x000AD349 File Offset: 0x000AB549
		public double? top_p { get; set; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x000AD352 File Offset: 0x000AB552
		// (set) Token: 0x060018A1 RID: 6305 RVA: 0x000AD35A File Offset: 0x000AB55A
		public int? max_completion_tokens { get; set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060018A2 RID: 6306 RVA: 0x000AD363 File Offset: 0x000AB563
		// (set) Token: 0x060018A3 RID: 6307 RVA: 0x000AD36B File Offset: 0x000AB56B
		public int? max_tokens { get; set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000AD374 File Offset: 0x000AB574
		// (set) Token: 0x060018A5 RID: 6309 RVA: 0x000AD37C File Offset: 0x000AB57C
		public int? n { get; set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000AD385 File Offset: 0x000AB585
		// (set) Token: 0x060018A7 RID: 6311 RVA: 0x000AD38D File Offset: 0x000AB58D
		public int? seed { get; set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x000AD396 File Offset: 0x000AB596
		// (set) Token: 0x060018A9 RID: 6313 RVA: 0x000AD39E File Offset: 0x000AB59E
		public JArray stop { get; set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x000AD3A7 File Offset: 0x000AB5A7
		// (set) Token: 0x060018AB RID: 6315 RVA: 0x000AD3AF File Offset: 0x000AB5AF
		public double? presence_penalty { get; set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x000AD3B8 File Offset: 0x000AB5B8
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x000AD3C0 File Offset: 0x000AB5C0
		public double? frequency_penalty { get; set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x000AD3C9 File Offset: 0x000AB5C9
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x000AD3D1 File Offset: 0x000AB5D1
		public bool? logprobs { get; set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000AD3DA File Offset: 0x000AB5DA
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x000AD3E2 File Offset: 0x000AB5E2
		public int? top_logprobs { get; set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060018B2 RID: 6322 RVA: 0x000AD3EB File Offset: 0x000AB5EB
		// (set) Token: 0x060018B3 RID: 6323 RVA: 0x000AD3F3 File Offset: 0x000AB5F3
		public JObject logit_bias { get; set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000AD3FC File Offset: 0x000AB5FC
		// (set) Token: 0x060018B5 RID: 6325 RVA: 0x000AD404 File Offset: 0x000AB604
		public string user { get; set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x000AD40D File Offset: 0x000AB60D
		// (set) Token: 0x060018B7 RID: 6327 RVA: 0x000AD415 File Offset: 0x000AB615
		public string tool_choice { get; set; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x000AD41E File Offset: 0x000AB61E
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x000AD426 File Offset: 0x000AB626
		public bool? parallel_tool_calls { get; set; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000AD42F File Offset: 0x000AB62F
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x000AD437 File Offset: 0x000AB637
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

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x000AD445 File Offset: 0x000AB645
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x000AD44D File Offset: 0x000AB64D
		public JObject stream_options { get; set; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x000AD456 File Offset: 0x000AB656
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x000AD45E File Offset: 0x000AB65E
		public string service_tier { get; set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x000AD467 File Offset: 0x000AB667
		// (set) Token: 0x060018C1 RID: 6337 RVA: 0x000AD46F File Offset: 0x000AB66F
		public bool? store { get; set; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000AD478 File Offset: 0x000AB678
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x000AD480 File Offset: 0x000AB680
		public JObject metadata { get; set; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x000AD489 File Offset: 0x000AB689
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x000AD491 File Offset: 0x000AB691
		public string verbosity { get; set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x000AD49A File Offset: 0x000AB69A
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x000AD4A2 File Offset: 0x000AB6A2
		public string reasoning_effort { get; set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x000AD4AB File Offset: 0x000AB6AB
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

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x000AD4C6 File Offset: 0x000AB6C6
		public string Result
		{
			get
			{
				return this.o_Oo0._o_.;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x000AD4CE File Offset: 0x000AB6CE
		public string Think
		{
			get
			{
				return this.Oo00.0_oO__o0.;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x000AD4D6 File Offset: 0x000AB6D6
		public string Error
		{
			get
			{
				return this.oO0oOO__0._O_.;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x000AD4DE File Offset: 0x000AB6DE
		// (set) Token: 0x060018CD RID: 6349 RVA: 0x000AD4E8 File Offset: 0x000AB6E8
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

		// Token: 0x060018CE RID: 6350 RVA: 0x000AD530 File Offset: 0x000AB730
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

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x000AD5E6 File Offset: 0x000AB7E6
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x000AD5EE File Offset: 0x000AB7EE
		public bool RunOnServer { get; set; }

		// Token: 0x060018D1 RID: 6353 RVA: 0x000AD5F8 File Offset: 0x000AB7F8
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

		// Token: 0x060018D2 RID: 6354 RVA: 0x000ADE38 File Offset: 0x000AC038
		public Task<bool> GetResultAsync()
		{
			LLMCaller.O0OO_o0 o0OO_o = default(LLMCaller.O0OO_o0);
			o0OO_o.O.O0OOO_. = this;
			o0OO_o.O0.0_0oOO0_. = -1;
			o0OO_o.O0.0_0oOO0_. = AsyncTaskMethodBuilder<bool>.Create();
			o0OO_o.O0.0_0oOO0_..Start<LLMCaller.O0OO_o0>(ref o0OO_o);
			return o0OO_o.O0.0_0oOO0_..Task;
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000ADE84 File Offset: 0x000AC084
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

		// Token: 0x060018D4 RID: 6356 RVA: 0x000AE380 File Offset: 0x000AC580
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

		// Token: 0x060018D5 RID: 6357 RVA: 0x000AE5EC File Offset: 0x000AC7EC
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

		// Token: 0x060018D6 RID: 6358 RVA: 0x000AE6C8 File Offset: 0x000AC8C8
		public void Cancel()
		{
			if (this.O0.0_0oOO0_. != null)
			{
				this.O0.0_0oOO0_..Cancel();
				this.O0.0_0oOO0_. = null;
			}
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x000AE6E4 File Offset: 0x000AC8E4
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

		// Token: 0x060018D8 RID: 6360 RVA: 0x000AE828 File Offset: 0x000ACA28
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

		// Token: 0x060018D9 RID: 6361 RVA: 0x000AE944 File Offset: 0x000ACB44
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

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x000AEAA1 File Offset: 0x000ACCA1
		// (set) Token: 0x060018DB RID: 6363 RVA: 0x000AEAA9 File Offset: 0x000ACCA9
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

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000AEAB2 File Offset: 0x000ACCB2
		// (set) Token: 0x060018DD RID: 6365 RVA: 0x000AEABA File Offset: 0x000ACCBA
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

		// Token: 0x060018DE RID: 6366 RVA: 0x000AEAE0 File Offset: 0x000ACCE0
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

		// Token: 0x060018DF RID: 6367 RVA: 0x000AEBBC File Offset: 0x000ACDBC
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

		// Token: 0x060018E0 RID: 6368 RVA: 0x000AEC40 File Offset: 0x000ACE40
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

		// Token: 0x060018E1 RID: 6369 RVA: 0x000AED30 File Offset: 0x000ACF30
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

		// Token: 0x060018E2 RID: 6370 RVA: 0x000AED8C File Offset: 0x000ACF8C
		private bool <<EMPTY_NAME>>(char A_0)
		{
			return (A_0 >= '一' && A_0 <= '鿿') || (A_0 >= '㐀' && A_0 <= '䶿') || (A_0 >= '豈' && A_0 <= '﫿') || (A_0 >= '\u3000' && A_0 <= '〿') || (A_0 >= '＀' && A_0 <= '￯') || (A_0 >= '\u2000' && A_0 <= '⁯');
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x000AEE02 File Offset: 0x000AD002
		// (set) Token: 0x060018E4 RID: 6372 RVA: 0x000AEE0A File Offset: 0x000AD00A
		public string PrefixKey { get; set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000AEE13 File Offset: 0x000AD013
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x000AEE1B File Offset: 0x000AD01B
		public string PrefixContent { get; set; }

		// Token: 0x040009D9 RID: 2521
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009DA RID: 2522
		private string <<EMPTY_NAME>>;

		// Token: 0x040009DB RID: 2523
		[CompilerGenerated]
		private JArray <<EMPTY_NAME>>;

		// Token: 0x040009DC RID: 2524
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;

		// Token: 0x040009DD RID: 2525
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009DE RID: 2526
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x040009DF RID: 2527
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x040009E0 RID: 2528
		private AIToolBuilder <<EMPTY_NAME>>;

		// Token: 0x040009E1 RID: 2529
		[CompilerGenerated]
		private Func<string, JObject, string> <<EMPTY_NAME>>;

		// Token: 0x040009E2 RID: 2530
		[CompilerGenerated]
		private Action<string, string> <<EMPTY_NAME>>;

		// Token: 0x040009E3 RID: 2531
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040009E4 RID: 2532
		private JObject <<EMPTY_NAME>>;

		// Token: 0x040009E5 RID: 2533
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009E6 RID: 2534
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009E7 RID: 2535
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x040009E8 RID: 2536
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x040009E9 RID: 2537
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x040009EA RID: 2538
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x040009EB RID: 2539
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x040009EC RID: 2540
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x040009ED RID: 2541
		[CompilerGenerated]
		private JArray <<EMPTY_NAME>>;

		// Token: 0x040009EE RID: 2542
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x040009EF RID: 2543
		[CompilerGenerated]
		private double? <<EMPTY_NAME>>;

		// Token: 0x040009F0 RID: 2544
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x040009F1 RID: 2545
		[CompilerGenerated]
		private int? <<EMPTY_NAME>>;

		// Token: 0x040009F2 RID: 2546
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x040009F3 RID: 2547
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009F4 RID: 2548
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009F5 RID: 2549
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x040009F6 RID: 2550
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;

		// Token: 0x040009F7 RID: 2551
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x040009F8 RID: 2552
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009F9 RID: 2553
		[CompilerGenerated]
		private bool? <<EMPTY_NAME>>;

		// Token: 0x040009FA RID: 2554
		[CompilerGenerated]
		private JObject <<EMPTY_NAME>>;

		// Token: 0x040009FB RID: 2555
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009FC RID: 2556
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009FD RID: 2557
		private object <<EMPTY_NAME>>;

		// Token: 0x040009FE RID: 2558
		private CancellationTokenSource <<EMPTY_NAME>>;

		// Token: 0x040009FF RID: 2559
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A00 RID: 2560
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A01 RID: 2561
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A02 RID: 2562
		private JObject <<EMPTY_NAME>>;

		// Token: 0x04000A03 RID: 2563
		private long <<EMPTY_NAME>>;

		// Token: 0x04000A04 RID: 2564
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A05 RID: 2565
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A06 RID: 2566
		private double <<EMPTY_NAME>>;

		// Token: 0x04000A07 RID: 2567
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A08 RID: 2568
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
