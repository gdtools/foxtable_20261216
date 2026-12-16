using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using C1.C1Excel;
using Foxtable.XLS;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x020001E2 RID: 482
	public class RequestEventArgs
	{
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x00096F42 File Offset: 0x00095142
		// (set) Token: 0x0600179B RID: 6043 RVA: 0x00096F4A File Offset: 0x0009514A
		public bool Cancel { get; set; }

		// Token: 0x0600179C RID: 6044 RVA: 0x00096F54 File Offset: 0x00095154
		internal RequestEventArgs(HttpListenerContext A_0, string A_1, List<string> A_2)
		{
			this.O__OOOO_.OooO. = new Dictionary<string, string>();
			this.O__OOOO_.OooO. = new Dictionary<string, List<string>>();
			this.ooO0o._o_. = new HttpDictionary();
			this.OO0Oo0.0. = new HttpDictionary();
			this.O_O0o.Oo0__oO. = new HttpDictionary();
			this.Oo0Oo_O0o_.O0. = new HttpDictionary();
			this.ooO0o._o_. = "utf-8";
			this.o0o.O00. = "utf-8";
			this.O__OOOO_.OooO. = -1;
			this.O__OOOO_.OooO. = A_0;
			this.ooO0o._o_. = A_0.Request;
			this.ooO0o._o_. = A_0.Response;
			this.o_O0oO.0. = A_1;
			this.O__OOOO_.OooO. = A_2;
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00096FF3 File Offset: 0x000951F3
		public HttpListenerContext Context
		{
			get
			{
				return this.O__OOOO_.OooO.;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x00096FFB File Offset: 0x000951FB
		// (set) Token: 0x0600179F RID: 6047 RVA: 0x00097003 File Offset: 0x00095203
		[o_00__("A278")]
		public bool AsyncExecute
		{
			get
			{
				return this.o0o_O0O.o_o00.;
			}
			set
			{
				this.o0o_O0O.o_o00. = true;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x0009700C File Offset: 0x0009520C
		// (set) Token: 0x060017A1 RID: 6049 RVA: 0x00097014 File Offset: 0x00095214
		[o_00__("A3275")]
		public int CacheTime
		{
			get
			{
				return this.O__OOOO_.OooO.;
			}
			set
			{
				this.O__OOOO_.OooO. = value;
				this.ooO0o._o_..Headers["Cache-Control"] = "max-age=" + Conversions.ToString(value);
			}
		}

		// Token: 0x1700052D RID: 1325
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x00097044 File Offset: 0x00095244
		[o_00__("A278")]
		public bool Handled
		{
			set
			{
				if (value)
				{
					this.ooO0o._o_..Clear();
					this.O__OOOO_.OooO..Clear();
					try
					{
						foreach (string text in this.O__OOOO_.OooO..Keys)
						{
						}
					}
					finally
					{
						Dictionary<string, string>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					this.O__OOOO_.OooO..Clear();
					try
					{
						this.Request.InputStream.Close();
						if (!this.ooO0o._o_.)
						{
							this.Response.OutputStream.Close();
							this.Response.Close();
							this.Response.Abort();
						}
					}
					catch (Exception ex)
					{
					}
				}
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x00097118 File Offset: 0x00095318
		public HttpListenerRequest Request
		{
			get
			{
				return this.ooO0o._o_.;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x00097120 File Offset: 0x00095320
		public HttpListenerResponse Response
		{
			get
			{
				return this.ooO0o._o_.;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x060017A5 RID: 6053 RVA: 0x00097128 File Offset: 0x00095328
		[o_00__("A0113")]
		public HttpDictionary Values
		{
			get
			{
				if (!this.o_.__OO_____.)
				{
					this.O0.OoOO.();
				}
				return this.ooO0o._o_.;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x0009713E File Offset: 0x0009533E
		[o_00__("A0030")]
		public Dictionary<string, List<string>> Files
		{
			get
			{
				return this.O__OOOO_.OooO.;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00097146 File Offset: 0x00095346
		[o_00__("A0042")]
		public HttpDictionary Cookies
		{
			get
			{
				if (!this.o_.__OO_____.)
				{
					this.O0.OoOO.();
				}
				return this.Oo0Oo_O0o_.O0.;
			}
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0009715C File Offset: 0x0009535C
		[o_00__("A0042")]
		public void AppendCookie(string name, string value)
		{
			value = OO_00oOO.Oo.__O_o_0.(value);
			if (value.IndexOf("'") >= 0)
			{
				value = value.Replace("'", "%27");
			}
			Cookie cookie = new Cookie(OO_00oOO.Oo.__O_o_0.(name), value);
			this.Response.AppendCookie(cookie);
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x000971AA File Offset: 0x000953AA
		[o_00__("A0006")]
		public string Host
		{
			get
			{
				return this.Request.Url.Host;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060017AA RID: 6058 RVA: 0x000971BC File Offset: 0x000953BC
		[o_00__("A0006")]
		public int Port
		{
			get
			{
				return this.Request.Url.Port;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x000971D0 File Offset: 0x000953D0
		[o_00__("A0006")]
		public string path
		{
			get
			{
				string text = HttpUtility.UrlDecode(this.Request.RawUrl);
				if (Operators.CompareString(text, "", true) > 0 && text.IndexOf("?") >= 0)
				{
					text = text.Substring(0, text.IndexOf("?"));
				}
				return text.Trim(new char[]
				{
					'/'
				}).Trim(new char[]
				{
					'\\'
				}).Replace("/", "\\");
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x00097250 File Offset: 0x00095450
		// (set) Token: 0x060017AD RID: 6061 RVA: 0x00097258 File Offset: 0x00095458
		public string RequestEncoding
		{
			get
			{
				return this.ooO0o._o_.;
			}
			set
			{
				this.ooO0o._o_. = value;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x00097261 File Offset: 0x00095461
		// (set) Token: 0x060017AF RID: 6063 RVA: 0x00097269 File Offset: 0x00095469
		[o_00__("A0022")]
		public string ResponseEncoding
		{
			get
			{
				return this.o0o.O00.;
			}
			set
			{
				this.o0o.O00. = value;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x00097272 File Offset: 0x00095472
		// (set) Token: 0x060017B1 RID: 6065 RVA: 0x0009727F File Offset: 0x0009547F
		public int StatusCode
		{
			get
			{
				return this.Response.StatusCode;
			}
			set
			{
				this.Response.StatusCode = value;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x0009728D File Offset: 0x0009548D
		[o_00__("A3279")]
		public NameValueCollection Headers
		{
			get
			{
				return this.Request.Headers;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x0009729A File Offset: 0x0009549A
		[o_00__("A3279")]
		public NameValueCollection ResponseHeaders
		{
			get
			{
				return this.Response.Headers;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x000972A7 File Offset: 0x000954A7
		// (set) Token: 0x060017B5 RID: 6069 RVA: 0x000972B4 File Offset: 0x000954B4
		public string StatusDescription
		{
			get
			{
				return this.Response.StatusDescription;
			}
			set
			{
				this.Response.StatusDescription = value;
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000972C4 File Offset: 0x000954C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SaveFile(string ID, int idx, string LocalFileName)
		{
			OO_00oOO.FileSys.GetParentPath(LocalFileName);
			if (this.Files.ContainsKey(ID) && this.Files.Count > idx)
			{
				this.SaveFile(ID, this.Files[ID][idx], LocalFileName);
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00097314 File Offset: 0x00095514
		[o_00__("A0030")]
		public void SaveFile(string Key, string UploadFile, string LocalFile)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(UploadFile, "", true) != 0)
				{
					goto IL_67;
				}
				IL_17:
				num2 = 3;
				if (!OO_00oOO.FileSys.FileExists(this.O__OOOO_.OooO.[Key + "_" + UploadFile]))
				{
					goto IL_110;
				}
				IL_3F:
				num2 = 4;
				OO_00oOO.FileSys.DeleteFile(this.O__OOOO_.OooO.[Key + "_" + UploadFile]);
				goto IL_110;
				IL_67:
				num2 = 6;
				string parentPath = OO_00oOO.FileSys.GetParentPath(LocalFile);
				IL_75:
				num2 = 7;
				if (!this.Files.ContainsKey(Key) || !this.Files[Key].Contains(UploadFile))
				{
					goto IL_110;
				}
				IL_9C:
				num2 = 10;
				if (Operators.CompareString(parentPath, "", true) <= 0)
				{
					goto IL_CC;
				}
				IL_AE:
				num2 = 11;
				if (OO_00oOO.FileSys.DirectoryExists(parentPath))
				{
					goto IL_CC;
				}
				IL_BE:
				num2 = 12;
				OO_00oOO.FileSys.CreateDirectory(parentPath);
				IL_CC:
				num2 = 13;
				if (!OO_00oOO.FileSys.FileExists(LocalFile))
				{
					goto IL_EA;
				}
				IL_DC:
				num2 = 14;
				OO_00oOO.FileSys.DeleteFile(LocalFile);
				IL_EA:
				num2 = 15;
				OO_00oOO.FileSys.MoveFile(this.O__OOOO_.OooO.[Key + "_" + UploadFile], LocalFile, true);
				IL_110:
				goto IL_1A2;
				IL_115:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_163:
				goto IL_197;
				IL_165:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_175:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_165;
			}
			IL_197:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1A2:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000974E8 File Offset: 0x000956E8
		// (set) Token: 0x060017B9 RID: 6073 RVA: 0x000974F0 File Offset: 0x000956F0
		[o_00__("A0108")]
		public string PlainText
		{
			get
			{
				return this.o_oo__.o.;
			}
			internal set
			{
				this.o_oo__.o. = value;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x000974F9 File Offset: 0x000956F9
		[o_00__("A0113")]
		public HttpDictionary PostValues
		{
			get
			{
				return this.O_O0o.Oo0__oO.;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00097501 File Offset: 0x00095701
		[o_00__("A0113")]
		public HttpDictionary GetValues
		{
			get
			{
				if (!this.o_.__OO_____.)
				{
					this.O0.OoOO.();
				}
				return this.OO0Oo0.0.;
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00097518 File Offset: 0x00095718
		[o_00__("A0010")]
		public void WriteString(string value, string ContentType)
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.("");
				this.ResponseHeaders.Add("Development_Tool", "Foxtable 2022");
				this.ooO0o._o_. = true;
				if (value == null)
				{
					value = "";
				}
				Oo_o0OOO_0O_ oo_o0OOO_0O_ = new Oo_o0OOO_0O_(value, this.Response, this.o0o.O00.);
				if (Operators.CompareString(ContentType, "text/html", true) != 0)
				{
					oo_o0OOO_0O_.oO0o0_oo.O0oo0.(ContentType);
				}
				ThreadPool.QueueUserWorkItem(new WaitCallback(oo_o0OOO_0O_.oO0o0_oo.O0oo0.), null);
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00097599 File Offset: 0x00095799
		public void WriteString(string value)
		{
			this.WriteString(value, "text/html");
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000975A7 File Offset: 0x000957A7
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.("");
				this.ooO0o._o_. = true;
				if (A_0 == null)
				{
					A_0 = "";
				}
				new Oo_o0OOO_0O_(A_0, this.Response, this.o0o.O00.).oO0o0_oo.O0oo0.(null);
			}
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x000975E5 File Offset: 0x000957E5
		private void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.("");
				this.ooO0o._o_. = true;
				new o0oOO__O_0(this, A_0, A_1, A_2).O___.O_.(null);
			}
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00097610 File Offset: 0x00095810
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				MemoryStream memoryStream = null;
				bool flag;
				try
				{
					OleDbConnection oleDbConnection = new OleDbConnection(OO_00oOO.Connections[A_1].ConnectionString);
					OleDbCommand oleDbCommand = new OleDbCommand(A_0, oleDbConnection);
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.Read())
					{
						if (!oleDbDataReader.IsDBNull(0))
						{
							memoryStream = new MemoryStream((byte[])oleDbDataReader[0]);
						}
						else
						{
							flag = true;
						}
					}
					oleDbDataReader.Close();
					oleDbConnection.Close();
				}
				catch (Exception ex)
				{
					this.AppendCookie("Error", ex.Message);
					this.O0oo0_._.("");
					return;
				}
				if (memoryStream == null)
				{
					if (flag)
					{
						this.AppendCookie("IsNull", "True");
					}
					else
					{
						this.AppendCookie("Error", "获取文件失败，错误未知");
					}
					this.O0oo0_._.("");
					return;
				}
				memoryStream.Position = 0L;
				new oo_0oOO00(memoryStream, this.Response).oO0o0_oo.O0oo0.(null);
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0009771C File Offset: 0x0009591C
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				OleDbConnection oleDbConnection = new OleDbConnection(OO_00oOO.Connections[A_1].ConnectionString);
				try
				{
					OleDbCommand oleDbCommand = new OleDbCommand(A_0, oleDbConnection);
					try
					{
						Dictionary<string, string>.KeyCollection.Enumerator enumerator = this.O__OOOO_.OooO..Keys.GetEnumerator();
						if (enumerator.MoveNext())
						{
							string key = enumerator.Current;
							MemoryStream memoryStream = new MemoryStream();
							FileStream fileStream = File.Open(this.O__OOOO_.OooO.[key], FileMode.Open);
							byte[] array = new byte[51201];
							for (int i = fileStream.Read(array, 0, array.Length); i > 0; i = fileStream.Read(array, 0, array.Length))
							{
								memoryStream.Write(array, 0, i);
							}
							fileStream.Dispose();
							oleDbCommand.Parameters.Add("@File", OleDbType.Binary, (int)memoryStream.Length).Value = memoryStream.ToArray();
							OO_00oOO.FileSys.DeleteFile(this.O__OOOO_.OooO.[key]);
							memoryStream.Dispose();
						}
					}
					finally
					{
						Dictionary<string, string>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					oleDbConnection.Open();
					this.O0oo0_._.(oleDbCommand.ExecuteNonQuery().ToString());
				}
				catch (Exception ex)
				{
					this.AppendCookie("Error", ex.Message);
					this.O0oo0_._.("");
				}
				finally
				{
					oleDbConnection.Close();
				}
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x000978DC File Offset: 0x00095ADC
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (Operators.CompareString(A_0, ".html", true) == 0 || Operators.CompareString(A_0, ".htm", true) == 0 || Operators.CompareString(A_0, ".css", true) == 0 || Operators.CompareString(A_0, ".js", true) == 0 || Operators.CompareString(A_0, ".txt", true) == 0)
			{
				this.Response.ContentEncoding = HttpFunctions.O_0O.O0_.(this.o0o.O00.);
				if (Operators.CompareString(A_0, ".html", true) == 0 || Operators.CompareString(A_0, ".htm", true) == 0)
				{
					this.Response.ContentType = "text/html; charset=" + this.o0o.O00.;
					return;
				}
				if (Operators.CompareString(A_0, ".css", true) == 0)
				{
					this.Response.ContentType = "text/css; charset=" + this.o0o.O00.;
					return;
				}
				if (Operators.CompareString(A_0, ".js", true) == 0)
				{
					this.Response.ContentType = "application/x-javascript; charset=" + this.o0o.O00.;
					return;
				}
				if (Operators.CompareString(A_0, ".txt", true) == 0)
				{
					this.Response.ContentType = "text/plain; charset=" + this.o0o.O00.;
					return;
				}
			}
			else
			{
				if (Operators.CompareString(A_0, ".xls", true) == 0 || Operators.CompareString(A_0, ".xlsx", true) == 0)
				{
					this.Response.ContentType = "application/vnd.ms-excel";
					return;
				}
				if (Operators.CompareString(A_0, ".doc", true) == 0 || Operators.CompareString(A_0, ".docx", true) == 0)
				{
					this.Response.ContentType = "application/msword";
					return;
				}
				if (Operators.CompareString(A_0, ".mdb", true) == 0)
				{
					this.Response.ContentType = "application/msaccess";
					return;
				}
				if (Operators.CompareString(A_0, ".pdf", true) == 0)
				{
					this.Response.ContentType = "application/pdf";
					return;
				}
				if (Operators.CompareString(A_0, ".zip", true) == 0 || Operators.CompareString(A_0, ".rar", true) == 0)
				{
					this.Response.ContentType = "application/x-zip-compressed";
					return;
				}
				if (Operators.CompareString(A_0, ".gif", true) == 0)
				{
					this.Response.ContentType = "image/gif";
					return;
				}
				if (Operators.CompareString(A_0, ".jpg", true) == 0 || Operators.CompareString(A_0, ".jpeg", true) == 0)
				{
					this.Response.ContentType = "image/jpeg";
					return;
				}
				if (Operators.CompareString(A_0, ".png", true) == 0)
				{
					this.Response.ContentType = "image/png";
					return;
				}
				this.Response.ContentType = "application/octet-stream";
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x00097B48 File Offset: 0x00095D48
		[o_00__("A0291")]
		public void WriteExcelAsHTML(Workbook workbook)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".htm";
			string text2 = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".htm";
			workbook.SaveAs(text, XlFileFormat.xlHtml, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), XlSaveAsAccessMode.xlNoChange, RuntimeHelpers.GetObjectValue(Missing.Value), false, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.Saved = true;
			workbook.Application.Quit();
			OO_00oOO.FileSys.CopyFile(text, text2);
			this.WriteFile(text2, "");
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x00097C10 File Offset: 0x00095E10
		[o_00__("A0291")]
		public void WriteExcelAsPDF(Workbook workbook)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".pdf";
			workbook.ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, text, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
			workbook.Saved = true;
			workbook.Application.Quit();
			this.WriteFile(text, "");
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00097CA0 File Offset: 0x00095EA0
		public void WriteWordAsHTML(Document document)
		{
			object obj = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".htm";
			object obj2 = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".htm";
			object obj3 = WdSaveFormat.wdFormatHTML;
			object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object obj4 = false;
			object objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue4 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue5 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue6 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue7 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue8 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue9 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue10 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue11 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue12 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue13 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue14 = RuntimeHelpers.GetObjectValue(Missing.Value);
			document.SaveAs2(ref obj, ref obj3, ref objectValue, ref objectValue2, ref obj4, ref objectValue3, ref objectValue4, ref objectValue5, ref objectValue6, ref objectValue7, ref objectValue8, ref objectValue9, ref objectValue10, ref objectValue11, ref objectValue12, ref objectValue13, ref objectValue14);
			Microsoft.Office.Interop.Word._Application application = document.Application;
			objectValue14 = RuntimeHelpers.GetObjectValue(Missing.Value);
			objectValue13 = RuntimeHelpers.GetObjectValue(Missing.Value);
			objectValue12 = RuntimeHelpers.GetObjectValue(Missing.Value);
			application.Quit(ref objectValue14, ref objectValue13, ref objectValue12);
			OO_00oOO.FileSys.CopyFile(obj.ToString(), obj2.ToString());
			this.WriteFile(obj2.ToString(), "");
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x00097E14 File Offset: 0x00096014
		public void WriteWordAsPDF(Document document)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(6) + ".pdf";
			string outputFileName = text;
			WdExportFormat exportFormat = WdExportFormat.wdExportFormatPDF;
			bool openAfterExport = false;
			WdExportOptimizeFor optimizeFor = WdExportOptimizeFor.wdExportOptimizeForPrint;
			WdExportRange range = WdExportRange.wdExportAllDocument;
			int from = 1;
			int to = 1;
			WdExportItem item = WdExportItem.wdExportDocumentContent;
			bool includeDocProps = false;
			bool keepIRM = true;
			WdExportCreateBookmarks createBookmarks = WdExportCreateBookmarks.wdExportCreateNoBookmarks;
			bool docStructureTags = true;
			bool bitmapMissingFonts = true;
			bool useISO19005_ = false;
			object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			document.ExportAsFixedFormat(outputFileName, exportFormat, openAfterExport, optimizeFor, range, from, to, item, includeDocProps, keepIRM, createBookmarks, docStructureTags, bitmapMissingFonts, useISO19005_, ref objectValue);
			Microsoft.Office.Interop.Word._Application application = document.Application;
			objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
			object objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
			application.Quit(ref objectValue, ref objectValue2, ref objectValue3);
			this.WriteFile(text, "");
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00097E98 File Offset: 0x00096098
		[o_00__("A0148")]
		public void WriteBook(Book Book, string fileName, bool Inline = true)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				if (Operators.CompareString(this.Request.Headers["Range"], "", true) > 0 && Operators.CompareString(this.Request.Headers["range"].Substring(6).Split(new char[]
				{
					'-'
				})[0].Trim(), "0", true) != 0)
				{
					this.Response.ContentLength64 = 0L;
					this.Response.OutputStream.Close();
					this.Response.Close();
					this.Response.Abort();
					return;
				}
				if (Operators.CompareString(Path.GetExtension(fileName), ".xls", true) == 0)
				{
					Book.o_o_o_._o..CompatibilityMode = CompatibilityMode.Excel2003;
				}
				else if (Operators.CompareString(Path.GetExtension(fileName), ".xlsx", true) == 0)
				{
					Book.o_o_o_._o..CompatibilityMode = CompatibilityMode.Excel2007;
				}
				this.Response.ContentEncoding = HttpFunctions.O_0O.O0_.(this.ResponseEncoding);
				ThreadPool.QueueUserWorkItem(new WaitCallback(new oOO___(this.Response, Book, fileName, Inline).o0oO0__.oo__.), null);
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00097FC4 File Offset: 0x000961C4
		[o_00__("A6051")]
		public void WriteWordCreator(WordCreator Creator, string FileName, bool Inline = true)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				if (Operators.CompareString(this.Request.Headers["Range"], "", true) > 0 && Operators.CompareString(this.Request.Headers["range"].Substring(6).Split(new char[]
				{
					'-'
				})[0].Trim(), "0", true) != 0)
				{
					this.Response.ContentLength64 = 0L;
					this.Response.OutputStream.Close();
					this.Response.Close();
					this.Response.Abort();
					return;
				}
				this.Response.ContentEncoding = HttpFunctions.O_0O.O0_.(this.ResponseEncoding);
				ThreadPool.QueueUserWorkItem(new WaitCallback(new O_0___0(this.Response, Creator, FileName, Inline).o0oO0__.oo__.), null);
			}
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000980B0 File Offset: 0x000962B0
		public void WritePDFCreator(PDFCreator Creator, string FileName, bool Inline = true)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				if (Operators.CompareString(this.Request.Headers["Range"], "", true) > 0 && Operators.CompareString(this.Request.Headers["range"].Substring(6).Split(new char[]
				{
					'-'
				})[0].Trim(), "0", true) != 0)
				{
					this.Response.ContentLength64 = 0L;
					this.Response.OutputStream.Close();
					this.Response.Close();
					this.Response.Abort();
					return;
				}
				this.Response.ContentEncoding = HttpFunctions.O_0O.O0_.(this.ResponseEncoding);
				ThreadPool.QueueUserWorkItem(new WaitCallback(new o00_0(this.Response, Creator, FileName, Inline).o_0Oo0_oo.o0.), null);
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0009819B File Offset: 0x0009639B
		[o_00__("A0288")]
		public void WriteBookAsHTML(Book Book)
		{
			this.WriteBookAsHTML(Book, true);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000981A8 File Offset: 0x000963A8
		[o_00__("A0288")]
		public void WriteBookAsHTML(Book Book, bool Build)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				this.o0o_O0O.o_o00.(".htm");
				ThreadPool.QueueUserWorkItem(new WaitCallback(new oo_o_O(this.Response, Book)
				{
					oO._o_O_. = Build
				}.oO._o_O_.), null);
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000981F4 File Offset: 0x000963F4
		[o_00__("A0288")]
		public void WriteBookAsHTML(Book Book, params int[] Indexes)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				this.o0o_O0O.o_o00.(".htm");
				ThreadPool.QueueUserWorkItem(new WaitCallback(new oo_o_O(this.Response, Book)
				{
					oO._o_O_. = Indexes
				}.oO._o_O_.), null);
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00098240 File Offset: 0x00096440
		[o_00__("0288")]
		public void WriteBookAsPDF(Book Book)
		{
			this.WriteBookAsPDF(Book, true);
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0009824C File Offset: 0x0009644C
		[o_00__("A0288")]
		public void WriteBookAsPDF(Book Book, bool Build)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				this.o0o_O0O.o_o00.(".pdf");
				ThreadPool.QueueUserWorkItem(new WaitCallback(new O__O00o00_(this.Response, Book)
				{
					oO_o0000O.O_0o. = Build
				}.oO_o0000O.O_0o.), null);
			}
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x00098298 File Offset: 0x00096498
		[o_00__("A0288")]
		public void WriteBookAsPDF(Book Book, params int[] Indexes)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				this.o0o_O0O.o_o00.(".pdf");
				ThreadPool.QueueUserWorkItem(new WaitCallback(new O__O00o00_(this.Response, Book)
				{
					oO_o0000O.O_0o. = Indexes
				}.oO_o0000O.O_0o.), null);
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000982E4 File Offset: 0x000964E4
		[o_00__("A0290")]
		public void WriteReportAsPDF(PrintDoc PrintDoc)
		{
			if (!this.ooO0o._o_.)
			{
				this.ooO0o._o_. = true;
				this.o0o_O0O.o_o00.(".pdf");
				ThreadPool.QueueUserWorkItem(new WaitCallback(new Oo_o(PrintDoc, this.Response).oO0o0_oo.O0oo0.), null);
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0009831E File Offset: 0x0009651E
		[o_00__("A0162")]
		public void WriteDataTable(Foxtable.DataTable dt)
		{
			if (!this.ooO0o._o_. && dt != null)
			{
				this.o0OO0o_O0.o.("");
				this.ooO0o._o_. = true;
				ThreadPool.QueueUserWorkItem(new WaitCallback(new o0oOO__O_0(dt.BaseTable, this).oO_o0000O.O_0o.), null);
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0009835B File Offset: 0x0009655B
		public void WriteDataTable(string SelectString, string ConnectionName)
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.("");
				this.ooO0o._o_. = true;
				ThreadPool.QueueUserWorkItem(new WaitCallback(new o0oOO__O_0(this, SelectString, ConnectionName, false).O___.O_.), null);
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00098392 File Offset: 0x00096592
		private void <<EMPTY_NAME>>(System.Data.DataTable A_0)
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.("");
				this.ooO0o._o_. = true;
				new o0oOO__O_0(A_0, this).oO_o0000O.O_0o.(2);
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000983C0 File Offset: 0x000965C0
		[o_00__("A0015")]
		public void WriteFile(string FileName, string ContentType = "")
		{
			if (!this.ooO0o._o_.)
			{
				this.o0OO0o_O0.o.(FileName);
				if (!FileName.StartsWith("//") && FileName.Length > 2 && Operators.CompareString(Conversions.ToString(FileName[1]), ":", true) != 0 && Operators.CompareString(this.o_O0oO.0., "", true) > 0)
				{
					FileName = this.o_O0oO.0..TrimEnd(new char[]
					{
						'/'
					}) + "/" + FileName;
				}
				if (OO_00oOO.FileSys.FileExists(FileName))
				{
					if (Operators.CompareString(ContentType, "", true) == 0)
					{
						string a_ = Path.GetExtension(FileName).ToLower();
						this.o0o_O0O.o_o00.(a_);
					}
					else
					{
						this.Response.ContentType = ContentType;
					}
					this.ooO0o._o_. = true;
					if (Operators.CompareString(this.Request.Headers["Range"], "", true) > 0)
					{
						if (Operators.CompareString(this.Request.Headers["range"].Substring(6).Split(new char[]
						{
							'-'
						})[0].Trim(), "0", true) != 0)
						{
							this.Response.ContentLength64 = 0L;
							this.Response.OutputStream.Close();
							this.Response.Close();
							this.Response.Abort();
							return;
						}
						FileInfo fileInfo = new FileInfo(FileName);
						this.Response.Headers.Add("Content-Range", "bytes 0-" + Conversions.ToString(fileInfo.Length - 1L) + "/" + Conversions.ToString(fileInfo.Length));
					}
					ThreadPool.QueueUserWorkItem(new WaitCallback(new O0O0O_OO0o(FileName, this.Response).o_0Oo0_oo.o0.), null);
				}
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x00098588 File Offset: 0x00096788
		private void <<EMPTY_NAME>>()
		{
			this.o_.__OO_____. = true;
			checked
			{
				if (Operators.CompareString(this.Request.Url.Query, "", true) > 0)
				{
					string[] array = this.Request.Url.Query.TrimStart(new char[]
					{
						'?'
					}).Split(new char[]
					{
						'&'
					});
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[]
						{
							'='
						});
						if (array2.Length == 2)
						{
							array2[0] = OO_00oOO.Oo00Oo.oo00_.(array2[0]);
							array2[1] = OO_00oOO.Oo00Oo.oo00_.(array2[1]);
							if (!this.ooO0o._o_..ContainsKey(array2[0]))
							{
								this.ooO0o._o_..Add(array2[0], array2[1]);
								this.OO0Oo0.0..Add(array2[0], array2[1]);
							}
						}
					}
				}
				try
				{
					foreach (object obj in this.Request.Cookies)
					{
						Cookie cookie = (Cookie)obj;
						this.Cookies.Add(OO_00oOO.Oo00Oo.oo00_.(cookie.Name), OO_00oOO.Oo00Oo.oo00_.(cookie.Value));
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000986D0 File Offset: 0x000968D0
		internal void <<EMPTY_NAME>>()
		{
			bool flag = false;
			try
			{
				bool flag2 = true;
				if (OO_00oOO.HttpServer.UserProcessHosts.Contains("*"))
				{
					flag2 = false;
				}
				else if (OO_00oOO.HttpServer.UserProcessHosts.Count > 0)
				{
					string host = this.Host;
					try
					{
						foreach (string right in OO_00oOO.HttpServer.UserProcessHosts)
						{
							if (Operators.CompareString(host, right, true) == 0)
							{
								flag2 = false;
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				if (!this.Request.HasEntityBody)
				{
					string text = this.path;
					if (Operators.CompareString(this.o_O0oO.0., "", true) > 0)
					{
						text = this.o_O0oO.0..TrimEnd(new char[]
						{
							'\\'
						}) + "\\" + text.Trim(new char[]
						{
							'\\'
						});
						if (OO_00oOO.FileSys.FileExists(text))
						{
							string extension = Path.GetExtension(text);
							if (Operators.CompareString(extension, "", true) > 0 && this.O__OOOO_.OooO..Contains(extension.ToLower()))
							{
								this.Request.InputStream.Close();
								flag = true;
								this.WriteFile(text, "");
							}
						}
					}
				}
				else if (flag2)
				{
					string text2 = this.Request.ContentType.ToLower();
					if (text2.StartsWith("application/json") || text2.StartsWith("text/plain") || text2.StartsWith("text/xml") || text2.StartsWith("text/html"))
					{
						Encoding encoding = this.O0.OoOO.();
						StreamReader streamReader = new StreamReader(this.Request.InputStream, encoding);
						this.o_oo__.o. = streamReader.ReadToEnd();
					}
					else if (text2.StartsWith("application/x-www-form-urlencoded"))
					{
						Encoding encoding2 = this.O0.OoOO.();
						string[] array = new StreamReader(this.Request.InputStream, encoding2).ReadToEnd().Split(new char[]
						{
							'&'
						});
						checked
						{
							for (int i = 0; i < array.Length; i++)
							{
								string[] array2 = array[i].Split(new char[]
								{
									'='
								});
								if (array2.Length >= 2)
								{
									string key = HttpUtility.UrlDecode(array2[0]);
									if (!this.ooO0o._o_..ContainsKey(key))
									{
										this.ooO0o._o_..Add(key, HttpUtility.UrlDecode(array2[1]));
										this.O_O0o.Oo0__oO..Add(key, HttpUtility.UrlDecode(array2[1]));
									}
								}
							}
						}
					}
					else if (text2.StartsWith("multipart/form-data;"))
					{
						Encoding encoding3 = HttpFunctions.O_0O.O0_.(this.ooO0o._o_.);
						HttpFunctions.O_0O.O0_.(this.o0o.O00.);
						BufferedStream bufferedStream = new BufferedStream(this.Request.InputStream);
						string[] array3 = this.Request.ContentType.Split(new char[]
						{
							';'
						});
						string text3 = "";
						foreach (string text4 in array3)
						{
							text4 = text4.Trim();
							if (text4.ToLower().StartsWith("boundary="))
							{
								text3 = text4;
								break;
							}
						}
						text3 = text3.Replace("boundary=", "").Trim();
						byte[] bytes = encoding3.GetBytes("--" + text3 + "\r\n");
						byte[] bytes2 = encoding3.GetBytes("--" + text3 + "--\r\n");
						Stream stream = null;
						bool flag3 = false;
						bool flag4 = false;
						string text5 = "";
						string text6 = "";
						for (;;)
						{
							byte[] array5 = this.O0.OoOO.(bufferedStream);
							if (array5.Length == 0)
							{
								goto IL_73A;
							}
							if (this.O___.O0o_OO0.(bytes, array5))
							{
								if (Operators.CompareString(text6, "", true) > 0 && stream != null && stream.Length > 0L)
								{
									this.O0.OoOO.(stream);
									if (!flag4)
									{
										string text7 = encoding3.GetString(((MemoryStream)stream).ToArray());
										if (text7.StartsWith("%"))
										{
											text7 = HttpUtility.UrlDecode(text7);
										}
										if (!this.ooO0o._o_..ContainsKey(text6))
										{
											this.ooO0o._o_..Add(text6, text7);
											this.O_O0o.Oo0__oO..Add(text6, text7);
										}
									}
									else
									{
										Operators.CompareString(text5, "", true);
									}
								}
								if (stream != null && stream.Length > 0L)
								{
									stream.Close();
									stream.Dispose();
								}
								text5 = "";
								flag4 = false;
								flag3 = true;
								stream = new MemoryStream();
								byte[] bytes3 = this.O0.OoOO.(bufferedStream);
								byte[] bytes4 = this.O0.OoOO.(bufferedStream);
								string @string = encoding3.GetString(bytes3);
								string string2 = encoding3.GetString(bytes4);
								text6 = @string.Substring("Content-Disposition: form-data; name=".Length).Replace("\r\n", "");
								if (text6.IndexOf(";") > 0)
								{
									text6 = text6.Substring(0, text6.IndexOf(";"));
								}
								if (text6.StartsWith("%"))
								{
									text6 = HttpUtility.UrlDecode(text6);
								}
								else
								{
									text6 = text6.Replace("\"", "");
								}
								if (string2.Contains("Content-Type"))
								{
									flag4 = true;
									int num = @string.IndexOf("filename=");
									text5 = Path.GetFileName(@string.Substring(num + 9).Replace("\"", "").Replace("\r\n", ""));
									if (Operators.CompareString(text5, "", true) > 0)
									{
										if (!this.O__OOOO_.OooO..ContainsKey(text6))
										{
											this.O__OOOO_.OooO..Add(text6, new List<string>());
										}
										text5 = this.O0.OoOO.(text6, text5);
										string text8 = OO_00oOO.ProjectPath + "HttpTempFiles\\" + o00O_O.oo0.0o0_0.(12);
										if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "HttpTempFiles\\"))
										{
											OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + "HttpTempFiles\\");
										}
										stream = File.Create(text8);
										this.O__OOOO_.OooO.[text6].Add(text5);
										this.O__OOOO_.OooO..Add(text6 + "_" + text5, text8);
									}
								}
							}
							else
							{
								if (this.O___.O0o_OO0.(bytes2, array5))
								{
									break;
								}
								if (flag3)
								{
									string string3 = encoding3.GetString(array5);
									if (!string3.StartsWith("Content-Transfer-Encoding:", StringComparison.OrdinalIgnoreCase))
									{
										flag3 = false;
										if (Operators.CompareString(string3, "\r\n", true) != 0)
										{
											stream.Write(array5, 0, array5.Length);
										}
									}
								}
								else
								{
									stream.Write(array5, 0, array5.Length);
								}
							}
						}
						if (Operators.CompareString(text6, "", true) > 0 && stream != null && stream.Length > 0L)
						{
							this.O0.OoOO.(stream);
							if (!flag4)
							{
								string text9 = encoding3.GetString(((MemoryStream)stream).ToArray());
								if (text9.StartsWith("%"))
								{
									text9 = HttpUtility.UrlDecode(text9);
								}
								if (!this.ooO0o._o_..ContainsKey(text6))
								{
									this.ooO0o._o_..Add(text6, text9);
									this.O_O0o.Oo0__oO..Add(text6, text9);
								}
							}
						}
						if (stream != null && stream.Length > 0L)
						{
							stream.Close();
							stream.Dispose();
						}
						IL_73A:
						this.Request.InputStream.Close();
						bufferedStream.Close();
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.oo0O.OooOO0.(a_);
			}
			finally
			{
				object o_O_00O_.oO_. = OO_00oOO.HttpServer.o_O_00O_.oO_.;
				lock (o_O_00O_.oO_.)
				{
					OO_00oOO.HttpServer.o_O_00O_.oO_..Remove(this);
					if (!flag)
					{
						OO_00oOO.HttpServer.OO._0O..Enqueue(this);
					}
				}
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00098EF8 File Offset: 0x000970F8
		private Encoding <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.Request.ContentType, "", true) > 0)
			{
				foreach (string text in this.Request.ContentType.ToLower().Split(new char[]
				{
					';'
				}))
				{
					text = text.Trim().ToLower();
					if (text.StartsWith("charset"))
					{
						string[] array2 = text.Split(new char[]
						{
							'='
						});
						if (array2.Length == 2)
						{
							return HttpFunctions.O_0O.O0_.(array2[1].Trim());
						}
					}
				}
			}
			try
			{
				foreach (Oo0OOoO0oo0 oo0OOoO0oo in OO_00oOO.HttpServer.o_O_00O_.oO_.)
				{
					if (Operators.CompareString(oo0OOoO0oo.O.__0_oo_O_., "*", true) == 0 || Operators.CompareString(oo0OOoO0oo.O.__0_oo_O_., this.Host, true) == 0)
					{
						if (Operators.CompareString(oo0OOoO0oo.ooo_.O0O_., "*", true) == 0)
						{
							return HttpFunctions.O_0O.O0_.(oo0OOoO0oo.OOoOo0.ooO_0.);
						}
						if (Operators.CompareString(this.path, oo0OOoO0oo.ooo_.O0O_., true) == 0)
						{
							return HttpFunctions.O_0O.O0_.(oo0OOoO0oo.OOoOo0.ooO_0.);
						}
						if (this.path.IndexOf("/") > 0 && this.path.StartsWith(oo0OOoO0oo.ooo_.O0O_. + "/"))
						{
							return HttpFunctions.O_0O.O0_.(oo0OOoO0oo.OOoOo0.ooO_0.);
						}
					}
				}
			}
			finally
			{
				List<Oo0OOoO0oo0>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return Encoding.UTF8;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000990A4 File Offset: 0x000972A4
		private void <<EMPTY_NAME>>(Stream A_0)
		{
			long length = A_0.Length;
			if (length > 2L)
			{
				A_0.Position = length - 2L;
				if (A_0.ReadByte() == 13 && A_0.ReadByte() == 10)
				{
					A_0.SetLength(length - 2L);
				}
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x000990E8 File Offset: 0x000972E8
		private string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (A_1.StartsWith("image%3A", StringComparison.CurrentCultureIgnoreCase) && A_1.IndexOf(".") == -1)
			{
				A_1 = A_1.Replace("%", "") + ".jpg";
			}
			if (this.O__OOOO_.OooO..ContainsKey(A_0 + "_" + A_1))
			{
				int num = 1;
				int num2 = A_1.LastIndexOf(".");
				string text;
				for (;;)
				{
					text = string.Concat(new string[]
					{
						A_1.Substring(0, num2),
						"(",
						Conversions.ToString(num),
						").",
						A_1.Substring(num2 + 1)
					});
					if (!this.O__OOOO_.OooO..ContainsKey(A_0 + "_" + text))
					{
						break;
					}
					num++;
				}
				A_1 = text;
			}
			return A_1;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x000991B8 File Offset: 0x000973B8
		private byte[] <<EMPTY_NAME>>(Stream A_0)
		{
			MemoryStream memoryStream = new MemoryStream();
			int num;
			do
			{
				num = A_0.ReadByte();
				if (num == -1)
				{
					break;
				}
				memoryStream.WriteByte((byte)num);
			}
			while (num != 10);
			return memoryStream.ToArray();
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x000991EC File Offset: 0x000973EC
		private bool <<EMPTY_NAME>>(byte[] A_0, byte[] A_1)
		{
			int num = A_0.Length;
			bool result;
			if (A_0.Length != A_1.Length)
			{
				result = false;
			}
			else
			{
				int num2 = num - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (A_0[i] != A_1[i])
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00099228 File Offset: 0x00097428
		public void Redirect(string url)
		{
			this.O_O0o.Oo0__oO. = true;
			this.Response.Redirect(url);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00099240 File Offset: 0x00097440
		[o_00__("A283")]
		public void AsDataServer(string ConnectionName)
		{
			if (Operators.CompareString(ConnectionName, "", true) == 0)
			{
				this.AppendCookie("Error", "服务端不能使用内部数据源!");
				return;
			}
			if (O00O0_oo_.oo___O0OO.0.().ContainsKey(ConnectionName))
			{
				this.AppendCookie("Error", "服务端不能使用Web数据源!");
				return;
			}
			if (!O00O0_oo_.O.o0o_.().ContainsKey(ConnectionName))
			{
				this.AppendCookie("Error", "服务端指定的本地数据源不存在！");
				return;
			}
			if (Operators.CompareString(ConnectionName, "", true) > 0 && O__OO0__O.OO_.0oo00Oo0O_.(new OleDbConnection(OO_00oOO.Connections[ConnectionName].ConnectionString)))
			{
				this.AppendCookie("Error", "服务端不能使用Oracle数据源!");
				return;
			}
			if (this.PostValues.ContainsKey("Action"))
			{
				this.AsyncExecute = true;
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.O_OoO.0_o0O.), ConnectionName);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00099310 File Offset: 0x00097510
		[o_00__("A0288")]
		public void AsReportServer(string path)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + this.path.Substring(path.Length);
			if (OO_00oOO.FileSys.FileExists(text))
			{
				this.WriteFile(text, "");
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x00099354 File Offset: 0x00097554
		private void <<EMPTY_NAME>>(object A_0)
		{
			try
			{
				if (this.PostValues.ContainsKey("Select"))
				{
					this.PostValues["Select"] = o__Oo__OOO0_.oo00__O0_._oO.(this.PostValues["Select"], "fox", "table");
				}
				this.O___.O0o_OO0.(RuntimeHelpers.GetObjectValue(A_0));
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.Handled = true;
			}
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x000993F0 File Offset: 0x000975F0
		private void <<EMPTY_NAME>>(object A_0)
		{
			string text = A_0.ToString();
			O0_00o_0 o0_00o_ = (O0_00o_0)Conversions.ToInteger(this.PostValues["Action"]);
			string text2 = this.PostValues["Datatable"];
			switch (o0_00o_)
			{
			case O0_00o_0.o_0oOO_0_._o.:
			case O0_00o_0.oOO0O0._.:
			{
				bool a_ = o0_00o_ == O0_00o_0.o_0oOO_0_._o.;
				string text3;
				if (this.PostValues.ContainsKey("Select"))
				{
					text3 = this.PostValues["Select"];
				}
				else
				{
					if (this.PostValues.ContainsKey("Distinct"))
					{
						text3 = "Select Distinct";
					}
					else
					{
						text3 = "Select";
					}
					if (this.PostValues.ContainsKey("Top"))
					{
						text3 = text3 + " Top " + this.PostValues["Top"];
					}
					if (this.PostValues.ContainsKey("Fields"))
					{
						text3 = string.Concat(new string[]
						{
							text3,
							" ",
							this.PostValues["Fields"],
							" From ",
							text2
						});
					}
					else
					{
						text3 = text3 + " * From " + text2;
					}
					if (this.PostValues.ContainsKey("Where"))
					{
						text3 = text3 + " Where " + this.PostValues["Where"];
					}
					if (this.PostValues.ContainsKey("OrderBy"))
					{
						text3 = text3 + " Order By" + this.PostValues["Where"];
					}
				}
				if (Operators.CompareString(text3, "", true) == 0)
				{
					this.AppendCookie("Error", "未指定表或未定义查询语句!");
					return;
				}
				this.o0OO0o_O0.o.(text3, text, a_);
				break;
			}
			case O0_00o_0.O__o.O__ooo_.:
			case O0_00o_0.OOO0_oOoO.o_.:
			case O0_00o_0.O0O._O0O.:
				this.O0.OoOO.(text, text2);
				return;
			case O0_00o_0.o_00.0O00_o.:
			case O0_00o_0.OO0O0._O_O0.:
				if (this.PostValues.ContainsKey("Select"))
				{
					SQLCommand sqlcommand = new SQLCommand(this.PostValues["Select"], text);
					object obj;
					if (o0_00o_ == O0_00o_0.o_00.0O00_o.)
					{
						obj = RuntimeHelpers.GetObjectValue(sqlcommand.ExecuteScalar());
					}
					else
					{
						obj = sqlcommand.ExecuteNonQuery();
					}
					if (obj != null)
					{
						this.O0oo0_._.(obj.ToString());
						return;
					}
					this.O0oo0_._.("");
					return;
				}
				break;
			case O0_00o_0.oo_0O_o0O.OoOO.:
				break;
			case O0_00o_0.OoO_o0O_.0o.:
			{
				DataServerTypeEnum dataServerTypeEnum;
				if (Operators.CompareString(text, "", true) == 0)
				{
					dataServerTypeEnum = DataServerTypeEnum.Buildin;
				}
				else
				{
					try
					{
						OleDbConnection oleDbConnection = new OleDbConnection(OO_00oOO.Connections[text].ConnectionString);
						if (O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection))
						{
							dataServerTypeEnum = DataServerTypeEnum.Oracle;
						}
						else if (O__OO0__O.oO_OO0.OOoOO.(oleDbConnection))
						{
							dataServerTypeEnum = DataServerTypeEnum.SqlServer;
						}
						else
						{
							dataServerTypeEnum = DataServerTypeEnum.Access;
						}
						if (o0_00o_ == O0_00o_0.OoO_o0O_.0o.)
						{
							oleDbConnection.Open();
							oleDbConnection.Close();
						}
					}
					catch (Exception ex)
					{
						this.AppendCookie("Error", ex.Message);
					}
				}
				int num = (int)dataServerTypeEnum;
				this.O0oo0_._.(num.ToString());
				return;
			}
			case O0_00o_0.O.Ooo_O.:
				this.O0oo0_._.(string.Join("|", ((List<string>)OO_00oOO.Connections[text].GetTableNames()).ToArray()));
				return;
			case O0_00o_0.O.o_0__oo0O0.:
				this.O0oo0_._.(string.Join("|", ((List<string>)OO_00oOO.Connections[text].GetViewNames()).ToArray()));
				return;
			case O0_00o_0.O0_00_oo00._O.:
			{
				string selectCommandText = this.PostValues["Select"];
				OleDbConnection oleDbConnection2 = new OleDbConnection(OO_00oOO.Connections[text].ConnectionString);
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection2);
				DataSet dataSet = new DataSet();
				System.Data.DataTable dataTable = new System.Data.DataTable();
				if (O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection2))
				{
					dataTable.TableName = "Oracle";
				}
				else if (O__OO0__O.oO_OO0.OOoOO.(oleDbConnection2))
				{
					dataTable.TableName = "SQLServer";
				}
				else
				{
					dataTable.TableName = "Access";
				}
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				dataSet.Tables.Add(dataTable);
				MemoryStream memoryStream = new MemoryStream();
				dataSet.WriteXml(memoryStream, XmlWriteMode.WriteSchema);
				memoryStream.Position = 0L;
				new oo_0oOO00(memoryStream, this.Response).oO0o0_oo.O0oo0.(null);
				return;
			}
			case O0_00o_0.o.0_Oooo.:
				if (this.PostValues.ContainsKey("Select"))
				{
					this.O_o_o_o_0_o.0.(this.PostValues["Select"], text);
					return;
				}
				break;
			case O0_00o_0.OO_.o_O.:
				this.Oo.O__.(this.PostValues["Select"], text);
				return;
			case O0_00o_0.o00._O.:
			case O0_00o_0.o000._O.:
				if (this.PostValues.ContainsKey("Select"))
				{
					OleDbConnection oleDbConnection3 = new OleDbConnection(OO_00oOO.Connections[text].ConnectionString);
					OleDbCommand oleDbCommand = new OleDbCommand(this.PostValues["Select"], oleDbConnection3);
					if (this.PostValues.ContainsKey("StoredProcedure"))
					{
						oleDbCommand.CommandType = CommandType.StoredProcedure;
					}
					this.O___.O0o_OO0.(oleDbCommand);
					object obj2;
					try
					{
						oleDbConnection3.Open();
						if (o0_00o_ == O0_00o_0.o00._O.)
						{
							obj2 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						}
						else
						{
							obj2 = oleDbCommand.ExecuteNonQuery();
						}
					}
					catch (Exception ex2)
					{
						this.AppendCookie("Error", ex2.Message);
						this.O0oo0_._.("");
						break;
					}
					finally
					{
						oleDbConnection3.Close();
					}
					System.Data.DataTable dataTable2 = new System.Data.DataTable();
					dataTable2.TableName = "ReturnValue";
					DataRow dataRow = dataTable2.NewRow();
					dataTable2.Rows.Add(dataRow);
					if (obj2 == null || obj2 == DBNull.Value)
					{
						dataTable2.Columns.Add(o00O_O.oo0.0o0_0.(4), typeof(string));
					}
					else
					{
						dataTable2.Columns.Add(o00O_O.oo0.0o0_0.(4), obj2.GetType());
					}
					dataRow[0] = RuntimeHelpers.GetObjectValue(obj2);
					this.O0.OoOO.(oleDbCommand, dataTable2);
					this.o0OO0o_O0.o.(dataTable2);
					return;
				}
				break;
			case O0_00o_0.O.__OO_o.:
			case O0_00o_0.O_O0O00o0O.o0O.:
				if (this.PostValues.ContainsKey("Select"))
				{
					OleDbConnection oleDbConnection4 = new OleDbConnection(OO_00oOO.Connections[text].ConnectionString);
					OleDbCommand oleDbCommand2 = new OleDbCommand(this.PostValues["Select"], oleDbConnection4);
					if (this.PostValues.ContainsKey("StoredProcedure"))
					{
						oleDbCommand2.CommandType = CommandType.StoredProcedure;
					}
					this.O___.O0o_OO0.(oleDbCommand2);
					DataSet dataSet2 = new DataSet();
					System.Data.DataTable dataTable3 = new System.Data.DataTable();
					dataTable3.TableName = "DataTable";
					try
					{
						if (o0_00o_ == O0_00o_0.O.__OO_o. && !this.PostValues.ContainsKey("IgnoreSchema"))
						{
							OooOOoOOo.o._0_0o_.(oleDbCommand2.CommandText);
							new OleDbDataAdapter(oleDbCommand2.CommandText, oleDbConnection4).FillSchema(dataTable3, SchemaType.Source);
						}
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter(oleDbCommand2);
						dataTable3.BeginLoadData();
						dbDataAdapter.Fill(dataTable3);
						dataTable3.EndLoadData();
						dataSet2.Tables.Add(dataTable3);
						System.Data.DataTable dataTable4 = new System.Data.DataTable();
						dataTable4.TableName = "Params";
						dataTable4.Columns.Add("_Columns", typeof(string));
						DataRow dataRow2 = dataTable4.NewRow();
						dataTable4.Rows.Add(dataRow2);
						this.O0.OoOO.(oleDbCommand2, dataTable4);
						dataSet2.Tables.Add(dataTable4);
						if (o0_00o_ == O0_00o_0.O.__OO_o. && !this.PostValues.ContainsKey("IgnoreSchema") && dataTable3.PrimaryKey.Length > 0)
						{
							string str = OooOOoOOo.o._0_0o_.(oleDbCommand2.CommandText);
							List<string> list = new List<string>();
							DbDataAdapter dbDataAdapter2 = new OleDbDataAdapter("Select * From " + str, oleDbConnection4);
							System.Data.DataTable dataTable5 = new System.Data.DataTable();
							dbDataAdapter2.FillSchema(dataTable5, SchemaType.Source);
							try
							{
								foreach (object obj3 in dataTable5.Columns)
								{
									DataColumn dataColumn = (DataColumn)obj3;
									list.Add(dataColumn.ColumnName.ToLower());
								}
							}
							finally
							{
								IEnumerator enumerator;
								if (enumerator is IDisposable)
								{
									(enumerator as IDisposable).Dispose();
								}
							}
							dataRow2["_Columns"] = string.Join("|", list.ToArray());
						}
					}
					catch (Exception ex3)
					{
						this.AppendCookie("Error", ex3.Message);
						this.Response.OutputStream.Close();
						this.Response.Close();
						this.Response.Abort();
						break;
					}
					if (dataSet2.Tables.Count > 0)
					{
						dataSet2.AcceptChanges();
						MemoryStream memoryStream2 = new MemoryStream();
						dataSet2.WriteXml(memoryStream2, XmlWriteMode.WriteSchema);
						dataSet2.Dispose();
						memoryStream2.Position = 0L;
						new oo_0oOO00(memoryStream2, this.Response).oO0o0_oo.O0oo0.(null);
						return;
					}
					this.Response.OutputStream.Close();
					this.Response.Close();
					this.Response.Abort();
					return;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x00099CF0 File Offset: 0x00097EF0
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			string text = "\v\t";
			string text2 = "\t\v";
			string text3 = "";
			OleDbConnection oleDbConnection = new OleDbConnection(O00O0_oo_.O.o0o_.()[A_0].ConnectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("", oleDbConnection);
			if (!A_1.StartsWith("[") && !A_1.EndsWith("]") && !A_1.StartsWith("("))
			{
				A_1 = "[" + A_1 + "]";
			}
			oleDbConnection.Open();
			try
			{
				foreach (string text4 in this.PostValues.Keys)
				{
					if (text4.StartsWith("[[Row") && text4.EndsWith("]]"))
					{
						string text5 = "";
						string text6 = "";
						string[] array = o__Oo__OOO0_.oo00__O0_._oO.(this.PostValues[text4], "fox", "table").Split(new string[]
						{
							text2
						}, StringSplitOptions.None);
						string[] array2 = array[0].Split(new string[]
						{
							text
						}, StringSplitOptions.None);
						string[] array3 = array[1].Split(new string[]
						{
							text
						}, StringSplitOptions.None);
						int num = array2.Length - 1;
						for (int i = 0; i <= num; i += 2)
						{
							text5 = string.Concat(new string[]
							{
								text5,
								Interaction.IIf(Operators.CompareString(text5, "", true) > 0, ",", "Set ").ToString(),
								"[",
								array2[i],
								"] = ?"
							});
							this.O___.O0o_OO0.(oleDbCommand, "@" + array2[i], array2[i + 1]);
						}
						int num2 = array3.Length - 1;
						for (int j = 0; j <= num2; j += 2)
						{
							text6 = string.Concat(new string[]
							{
								text6,
								Interaction.IIf(Operators.CompareString(text6, "", true) > 0, " And ", "").ToString(),
								"[",
								array3[j],
								"] =  ?"
							});
							this.O___.O0o_OO0.(oleDbCommand, "@@" + array3[j], array3[j + 1]);
						}
						oleDbCommand.CommandText = string.Concat(new string[]
						{
							"Update ",
							A_1,
							" ",
							text5,
							" Where ",
							text6
						});
						try
						{
							int value = oleDbCommand.ExecuteNonQuery();
							text3 = text3 + "|" + Conversions.ToString(value);
							oleDbCommand.Parameters.Clear();
						}
						catch (Exception ex)
						{
							text3 = text3 + "|" + ex.Message;
							break;
						}
					}
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			oleDbConnection.Close();
			this.O0oo0_._.(text3.Trim(new char[]
			{
				'|'
			}));
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0009A01C File Offset: 0x0009821C
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			bool flag = this.PostValues.ContainsKey("AutoIncrement");
			string text = "\v\t";
			string text2 = "";
			OleDbConnection oleDbConnection = new OleDbConnection(O00O0_oo_.O.o0o_.()[A_0].ConnectionString);
			bool flag2 = O__OO0__O.oO_OO0.OOoOO.(oleDbConnection);
			OleDbCommand oleDbCommand = new OleDbCommand("", oleDbConnection);
			if (!A_1.StartsWith("[") && !A_1.EndsWith("]") && !A_1.StartsWith("("))
			{
				A_1 = "[" + A_1 + "]";
			}
			oleDbConnection.Open();
			try
			{
				foreach (string text3 in this.PostValues.Keys)
				{
					if (text3.StartsWith("[[Row") && text3.EndsWith("]]"))
					{
						string text4 = null;
						string text5 = null;
						string[] array = o__Oo__OOO0_.oo00__O0_._oO.(this.PostValues[text3], "fox", "table").Split(new string[]
						{
							text
						}, StringSplitOptions.None);
						int num = array.Length - 1;
						for (int i = 0; i <= num; i += 2)
						{
							text4 = string.Concat(new string[]
							{
								text4,
								Interaction.IIf(Operators.CompareString(text4, "", true) > 0, ",", "").ToString(),
								"[",
								array[i],
								"]"
							});
							text5 = text5 + Interaction.IIf(Operators.CompareString(text5, "", true) > 0, ",", "").ToString() + "?";
							this.O___.O0o_OO0.(oleDbCommand, "@" + array[i], array[i + 1]);
						}
						string text6 = string.Concat(new string[]
						{
							"Insert into ",
							A_1,
							" (",
							text4,
							") Values (",
							text5,
							")"
						});
						if (flag && flag2)
						{
							text6 += ";Select @@IDENTITY";
						}
						oleDbCommand.CommandText = text6;
						try
						{
							int num2;
							if (flag)
							{
								if (flag2)
								{
									num2 = Conversions.ToInteger(oleDbCommand.ExecuteScalar());
								}
								else
								{
									num2 = oleDbCommand.ExecuteNonQuery();
									if (num2 == 1)
									{
										oleDbCommand.CommandText = "Select @@IDENTITY";
										oleDbCommand.Parameters.Clear();
										num2 = Conversions.ToInteger(oleDbCommand.ExecuteScalar());
									}
								}
							}
							else
							{
								num2 = oleDbCommand.ExecuteNonQuery();
							}
							oleDbCommand.Parameters.Clear();
							text2 = text2 + "|" + Conversions.ToString(num2);
						}
						catch (Exception ex)
						{
							text2 = text2 + "|" + ex.Message;
							break;
						}
					}
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			oleDbConnection.Close();
			this.O0oo0_._.(text2.Trim(new char[]
			{
				'|'
			}));
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0009A34C File Offset: 0x0009854C
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			string text = "\v\t";
			string text2 = "";
			OleDbConnection oleDbConnection = new OleDbConnection(O00O0_oo_.O.o0o_.()[A_0].ConnectionString);
			O__OO0__O.oO_OO0.OOoOO.(oleDbConnection);
			OleDbCommand oleDbCommand = new OleDbCommand("", oleDbConnection);
			if (!A_1.StartsWith("[") && !A_1.EndsWith("]") && !A_1.StartsWith("("))
			{
				A_1 = "[" + A_1 + "]";
			}
			oleDbConnection.Open();
			try
			{
				foreach (string text3 in this.PostValues.Keys)
				{
					if (text3.StartsWith("[[Row") && text3.EndsWith("]]"))
					{
						string text4 = null;
						string[] array = o__Oo__OOO0_.oo00__O0_._oO.(this.PostValues[text3], "fox", "table").Split(new string[]
						{
							text
						}, StringSplitOptions.None);
						int num = array.Length - 1;
						for (int i = 0; i <= num; i += 2)
						{
							text4 = string.Concat(new string[]
							{
								text4,
								Interaction.IIf(Operators.CompareString(text4, "", true) > 0, " And ", "").ToString(),
								"[",
								array[i],
								"] =  ?"
							});
							this.O___.O0o_OO0.(oleDbCommand, "@@" + array[i], array[i + 1]);
						}
						oleDbCommand.CommandText = "Delete From " + A_1 + " Where " + text4;
						try
						{
							int num2 = oleDbCommand.ExecuteNonQuery();
							oleDbCommand.Parameters.Clear();
							text2 = text2 + "|" + Conversions.ToString(num2);
							if (num2 != 0 && num2 != 1)
							{
								break;
							}
						}
						catch (Exception ex)
						{
							text2 = text2 + "|" + ex.Message;
							break;
						}
					}
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			oleDbConnection.Close();
			this.O0oo0_._.(text2.Trim(new char[]
			{
				'|'
			}));
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0009A5A4 File Offset: 0x000987A4
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			O0_00o_0 o0_00o_ = (O0_00o_0)Conversions.ToInteger(this.PostValues["Action"]);
			if (o0_00o_ == O0_00o_0.O__o.O__ooo_.)
			{
				this.o00_00__ooo.0.(A_0, A_1);
				return;
			}
			if (o0_00o_ == O0_00o_0.OOO0_oOoO.o_.)
			{
				this.Oo_Oo_.o.(A_0, A_1);
				return;
			}
			if (o0_00o_ == O0_00o_0.O0O._O0O.)
			{
				this.O_OoO.0_o0O.(A_0, A_1);
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0009A5F0 File Offset: 0x000987F0
		private void <<EMPTY_NAME>>(OleDbCommand A_0, string A_1, string A_2)
		{
			string text = A_2.Substring(0, 2);
			A_2 = A_2.Substring(2);
			if (Operators.CompareString(A_2, "{{null}}", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, DBNull.Value);
				return;
			}
			string left = text;
			if (Operators.CompareString(left, "sr", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, A_2);
				return;
			}
			if (Operators.CompareString(left, "bl", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToBoolean(A_2));
				return;
			}
			if (Operators.CompareString(left, "dt", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, DateTime.FromBinary(Conversions.ToLong(A_2)));
				return;
			}
			if (Operators.CompareString(left, "bt", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToByte(A_2));
				return;
			}
			if (Operators.CompareString(left, "st", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToShort(A_2));
				return;
			}
			if (Operators.CompareString(left, "in", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToInteger(A_2));
				return;
			}
			if (Operators.CompareString(left, "lg", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToLong(A_2));
				return;
			}
			if (Operators.CompareString(left, "sg", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToSingle(A_2));
				return;
			}
			if (Operators.CompareString(left, "db", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToDouble(A_2));
				return;
			}
			if (Operators.CompareString(left, "dm", true) == 0)
			{
				A_0.Parameters.AddWithValue(A_1, Conversions.ToDecimal(A_2));
				return;
			}
			A_0.Parameters.AddWithValue(A_1, A_2);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0009A7C4 File Offset: 0x000989C4
		private void <<EMPTY_NAME>>(OleDbCommand A_0)
		{
			try
			{
				foreach (string text in this.PostValues.Keys)
				{
					if (text.StartsWith("@{") && text.EndsWith("}"))
					{
						JObject jobject = JObject.Parse(this.PostValues[text]);
						OleDbParameter oleDbParameter = A_0.Parameters.AddWithValue(jobject["Name"].ToString(), RuntimeHelpers.GetObjectValue(o0__O_O_.o___O00._0___o.(jobject)));
						if (jobject["Return"] != null)
						{
							oleDbParameter.Direction = ParameterDirection.ReturnValue;
							oleDbParameter.Size = Conversions.ToInteger(jobject["Return"].ToString());
						}
						else if (jobject["Output"] != null)
						{
							oleDbParameter.Direction = ParameterDirection.InputOutput;
							oleDbParameter.Size = Conversions.ToInteger(jobject["Output"].ToString());
						}
					}
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0009A8D4 File Offset: 0x00098AD4
		private void <<EMPTY_NAME>>(OleDbCommand A_0, System.Data.DataTable A_1)
		{
			DataRow dataRow = A_1.Rows[0];
			try
			{
				foreach (object obj in A_0.Parameters)
				{
					OleDbParameter oleDbParameter = (OleDbParameter)obj;
					if ((oleDbParameter.Direction == ParameterDirection.InputOutput | oleDbParameter.Direction == ParameterDirection.Output) || oleDbParameter.Direction == ParameterDirection.ReturnValue)
					{
						if (oleDbParameter.IsNullable)
						{
							A_1.Columns.Add(oleDbParameter.ParameterName, typeof(string));
						}
						else
						{
							A_1.Columns.Add(oleDbParameter.ParameterName, oleDbParameter.Value.GetType());
							dataRow[oleDbParameter.ParameterName] = RuntimeHelpers.GetObjectValue(oleDbParameter.Value);
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0009A9B4 File Offset: 0x00098BB4
		private void <<EMPTY_NAME>>(string A_0 = "")
		{
			string text = "";
			if (Operators.CompareString(A_0, "", true) > 0)
			{
				text = Path.GetExtension(A_0);
			}
			string left = text.ToLower();
			if (Operators.CompareString(left, ".zip", true) != 0 && Operators.CompareString(left, ".rar", true) != 0 && Operators.CompareString(left, ".png", true) != 0 && Operators.CompareString(left, ".jpg", true) != 0 && Operators.CompareString(left, ".gif", true) != 0 && Operators.CompareString(left, ".xlsx", true) != 0 && Operators.CompareString(left, ".docx", true) != 0 && this.ooO0o._o_..Headers["Accept-Encoding"] != null)
			{
				if (this.ooO0o._o_..Headers["Accept-Encoding"].Contains("gzip"))
				{
					this.ooO0o._o_..AddHeader("Content-Encoding", "gzip");
					return;
				}
				if (this.ooO0o._o_..Headers["Accept-Encoding"].Contains("deflate"))
				{
					this.ooO0o._o_..AddHeader("Content-Encoding", "deflate");
				}
			}
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0009AAE0 File Offset: 0x00098CE0
		public Task<WsConnectResult> GetWebSocketAsync()
		{
			RequestEventArgs.OoOOoOO0 ooOOoOO = default(RequestEventArgs.OoOOoOO0);
			ooOOoOO.O.0_o__o. = this;
			ooOOoOO.O.0_o__o. = -1;
			ooOOoOO.O.0_o__o. = AsyncTaskMethodBuilder<WsConnectResult>.Create();
			ooOOoOO.O.0_o__o..Start<RequestEventArgs.OoOOoOO0>(ref ooOOoOO);
			return ooOOoOO.O.0_o__o..Task;
		}

		// Token: 0x04000987 RID: 2439
		private HttpListenerContext <<EMPTY_NAME>>;

		// Token: 0x04000988 RID: 2440
		private HttpListenerRequest <<EMPTY_NAME>>;

		// Token: 0x04000989 RID: 2441
		private HttpListenerResponse <<EMPTY_NAME>>;

		// Token: 0x0400098A RID: 2442
		internal Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x0400098B RID: 2443
		internal Dictionary<string, List<string>> <<EMPTY_NAME>>;

		// Token: 0x0400098C RID: 2444
		internal HttpDictionary <<EMPTY_NAME>>;

		// Token: 0x0400098D RID: 2445
		private HttpDictionary <<EMPTY_NAME>>;

		// Token: 0x0400098E RID: 2446
		private HttpDictionary <<EMPTY_NAME>>;

		// Token: 0x0400098F RID: 2447
		private HttpDictionary <<EMPTY_NAME>>;

		// Token: 0x04000990 RID: 2448
		private string <<EMPTY_NAME>>;

		// Token: 0x04000991 RID: 2449
		private string <<EMPTY_NAME>>;

		// Token: 0x04000992 RID: 2450
		private string <<EMPTY_NAME>>;

		// Token: 0x04000993 RID: 2451
		private object <<EMPTY_NAME>>;

		// Token: 0x04000994 RID: 2452
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000995 RID: 2453
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000996 RID: 2454
		private string <<EMPTY_NAME>>;

		// Token: 0x04000997 RID: 2455
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000998 RID: 2456
		private int <<EMPTY_NAME>>;

		// Token: 0x04000999 RID: 2457
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400099A RID: 2458
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400099B RID: 2459
		private bool <<EMPTY_NAME>>;
	}
}
