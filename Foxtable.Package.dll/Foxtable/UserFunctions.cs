using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200031E RID: 798
	[o_00__("0985")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class UserFunctions
	{
		// Token: 0x06002B4C RID: 11084 RVA: 0x0012EA21 File Offset: 0x0012CC21
		public UserFunctions()
		{
			this.OO00OO_OO0.OO. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.oo__o___.0_. = new Dictionary<string, string>();
			this.OO00OO_OO0.OO. = RuntimeHelpers.GetObjectValue(new object());
			this.ThrowException = false;
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x0012EA5B File Offset: 0x0012CC5B
		// (set) Token: 0x06002B4E RID: 11086 RVA: 0x0012EA63 File Offset: 0x0012CC63
		public bool ThrowException { get; set; }

		// Token: 0x06002B4F RID: 11087 RVA: 0x0012EA6C File Offset: 0x0012CC6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(string Name, string Code)
		{
			if (O__OO0__O.O.__.(Name, "函数名称", 32, false))
			{
				if (this.OO00OO_OO0.OO..ContainsKey(Name))
				{
					this.OO00OO_OO0.OO..Remove(Name);
				}
				this.OO00OO_OO0.OO..Add(Name, Code);
			}
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0012EAA6 File Offset: 0x0012CCA6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Clear()
		{
			this.OO00OO_OO0.OO..Clear();
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0012EAB3 File Offset: 0x0012CCB3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Remove(string Name)
		{
			this.OO00OO_OO0.OO..Remove(Name);
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0012EAC2 File Offset: 0x0012CCC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Complie()
		{
			this.oooOO00O00.000.();
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0012EACC File Offset: 0x0012CCCC
		internal void <<EMPTY_NAME>>()
		{
			string text = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Function.dll";
			if (OO_00oOO.FileSys.FileExists(text))
			{
				byte[] rawAssembly = File.ReadAllBytes(text);
				this.OO00OO_OO0.OO. = Assembly.Load(rawAssembly);
			}
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x0012EB18 File Offset: 0x0012CD18
		internal void <<EMPTY_NAME>>(bool A_0, string A_1 = "")
		{
			int num;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.oo__o___.0_..Clear();
				IL_14:
				num2 = 3;
				if (Operators.CompareString(A_1, "", true) != 0)
				{
					goto IL_47;
				}
				IL_24:
				num2 = 4;
				string text = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Function.dll";
				goto IL_4B;
				IL_47:
				num2 = 6;
				text = A_1;
				IL_4B:
				num2 = 7;
				if (!OO_00oOO.FileSys.FileExists(text) || A_0)
				{
					goto IL_7C;
				}
				IL_5D:
				num2 = 8;
				byte[] rawAssembly = File.ReadAllBytes(text);
				IL_67:
				num2 = 9;
				this.OO00OO_OO0.OO. = Assembly.Load(rawAssembly);
				goto IL_648;
				IL_7C:
				num2 = 11;
				if (!OO_00oOO.FileSys.FileExists(text) || A_0)
				{
					goto IL_AF;
				}
				IL_8F:
				num2 = 12;
				byte[] rawAssembly2 = File.ReadAllBytes(text);
				IL_9A:
				num2 = 13;
				this.OO00OO_OO0.OO. = Assembly.Load(rawAssembly2);
				goto IL_648;
				IL_AF:
				num2 = 15;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()];
				IL_C8:
				num2 = 16;
				O00O0_oo_.O.oO__o.();
				IL_D1:
				num2 = 17;
				this.OO00OO_OO0.OO. = null;
				IL_DB:
				num2 = 18;
				DataView dataView = new DataView(dataTable, "[Type] = " + Conversions.ToString(9), "", DataViewRowState.CurrentRows);
				IL_FF:
				num2 = 19;
				if (dataView.Count == 0)
				{
					goto IL_648;
				}
				IL_10E:
				num2 = 21;
				Ooo_.OOO.___. = true;
				IL_117:
				num2 = 22;
				StringBuilder stringBuilder = new StringBuilder();
				IL_121:
				num2 = 23;
				if (O00O0_oo_.O__o00o0.Ooo..EncriptUserFunction || dataView.Count <= 0)
				{
					goto IL_1ED;
				}
				IL_140:
				num2 = 24;
				O00O0_oo_.O__o00o0.Ooo..EncriptUserFunction = true;
				IL_14E:
				num2 = 25;
				IEnumerator enumerator = dataView.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRowView dataRowView = (DataRowView)obj;
					IL_16A:
					num2 = 26;
					if (!dataRowView.Row.IsNull("Config"))
					{
						IL_180:
						num2 = 27;
						dataRowView["Config"] = o__Oo__OOO0_.o__0__.o0o0O_.(dataRowView["Config"].ToString(), "UserFunction", O00O0_oo_.O.oO__o.());
					}
					IL_1AF:
					num2 = 28;
				}
				IL_1BB:
				num2 = 29;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1D3:
				num2 = 30;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, false);
				IL_1E2:
				num2 = 31;
				OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
				IL_1ED:
				num2 = 32;
				string text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
				IL_20F:
				num2 = 33;
				string text3 = O00O0_oo_.O.oO__o.();
				IL_219:
				num2 = 34;
				string text4 = text3.Substring(text3.Length - 5, 5);
				IL_22F:
				num2 = 35;
				text4 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., text4).Substring(0, 5);
				IL_247:
				num2 = 36;
				IEnumerator enumerator2 = dataView.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRowView dataRowView2 = (DataRowView)obj2;
					IL_266:
					num2 = 37;
					string text5 = dataRowView2["Name"].ToString();
					IL_27C:
					num2 = 38;
					if (text5.StartsWith("![") && text5.EndsWith("]!"))
					{
						IL_29B:
						num2 = 39;
						text5 = text5.Trim(new char[]
						{
							'!'
						}).TrimStart(new char[]
						{
							'['
						}).TrimEnd(new char[]
						{
							']'
						});
					}
					else
					{
						IL_2D4:
						num2 = 41;
						text5 = OooOOo.o_o_.O_.(text5);
					}
					IL_2E0:
					num2 = 42;
					if (!dataRowView2.Row.IsNull("Config"))
					{
						IL_2F9:
						num2 = 43;
						string text6 = dataRowView2["Config"].ToString();
						IL_30F:
						num2 = 44;
						string text7 = text3;
						IL_316:
						num2 = 45;
						string text8 = "";
						IL_320:
						num2 = 46;
						if (text6.StartsWith("![") && text6.EndsWith("]!"))
						{
							IL_33F:
							num2 = 47;
							text7 = text4;
							IL_346:
							num2 = 48;
							text6 = text6.Trim(new char[]
							{
								'!'
							}).TrimStart(new char[]
							{
								'['
							}).TrimEnd(new char[]
							{
								']'
							});
							IL_37D:
							num2 = 49;
							text8 = o__Oo__OOO0_.oo00__O0_._oO.(text6, text7, "UserFunction");
						}
						else
						{
							IL_395:
							num2 = 51;
							if (text6.StartsWith("[") && text6.EndsWith("]"))
							{
								IL_3B4:
								num2 = 52;
								text7 = text2;
								IL_3BB:
								num2 = 53;
								text6 = text6.TrimStart(new char[]
								{
									'['
								}).TrimEnd(new char[]
								{
									']'
								});
							}
							else
							{
								IL_3E4:
								num2 = 55;
								if (text6.StartsWith("{") && text6.EndsWith("}"))
								{
									IL_403:
									num2 = 56;
									text7 = text3.Substring(0, 5);
									IL_411:
									num2 = 57;
									text6 = text6.TrimStart(new char[]
									{
										'{'
									}).TrimEnd(new char[]
									{
										'}'
									});
								}
							}
							IL_438:
							num2 = 58;
							text8 = o__Oo__OOO0_.oo00__O0_._oO.(text6, "UserFunction", text7);
						}
						IL_44B:
						num2 = 59;
						if (Operators.CompareString(text8, "", true) > 0)
						{
							IL_45E:
							num2 = 60;
							text8 = text8.Trim(new char[]
							{
								' ',
								'\n',
								'\r',
								'\t',
								'\u3000'
							});
						}
						IL_47B:
						num2 = 61;
						if (text8.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
						{
							IL_48D:
							num2 = 62;
							stringBuilder.Append("Public Async Function " + text5 + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
						}
						else
						{
							IL_4AB:
							num2 = 64;
							stringBuilder.Append("Public Function " + text5 + "(ByVal Args() As Object) As Object");
						}
						IL_4C7:
						num2 = 65;
						stringBuilder.Append("\r\n");
						IL_4D7:
						num2 = 66;
						stringBuilder.Append(text8);
						IL_4E4:
						num2 = 67;
						stringBuilder.Append("\r\n");
						IL_4F4:
						num2 = 68;
						stringBuilder.Append("End Function");
						IL_504:
						num2 = 69;
						stringBuilder.Append("\r\n");
						IL_514:
						num2 = 70;
						stringBuilder.AppendLine("Public Async Function ____" + text5 + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
						IL_530:
						num2 = 71;
						stringBuilder.AppendLine("Return Await Threading.Tasks.Task.Run(Async Function() ");
						IL_540:
						num2 = 72;
						if (text8.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
						{
							IL_552:
							num2 = 73;
							stringBuilder.AppendLine("Return Await " + text5 + "(Args)");
						}
						else
						{
							IL_570:
							num2 = 75;
							stringBuilder.AppendLine("Return  " + text5 + "(Args)");
						}
						IL_58C:
						num2 = 76;
						stringBuilder.AppendLine("End Function)");
						IL_59C:
						num2 = 77;
						stringBuilder.AppendLine("End Function");
						IL_5AC:
						num2 = 78;
						stringBuilder.Append("\r\n");
					}
					IL_5BC:
					num2 = 79;
				}
				IL_5CB:
				num2 = 80;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_5E3:
				num2 = 81;
				string left = stringBuilder.ToString();
				IL_5EF:
				num2 = 82;
				if (Operators.CompareString(left, "", true) <= 0)
				{
					goto IL_635;
				}
				IL_602:
				num2 = 83;
				this.OO00OO_OO0.OO. = Ooo_.O._00o.(stringBuilder.ToString(), text, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				goto IL_63F;
				IL_635:
				num2 = 85;
				this.OO00OO_OO0.OO. = null;
				IL_63F:
				num2 = 86;
				Ooo_.OOO.___. = false;
				IL_648:
				goto IL_7F6;
				IL_64D:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_7B7:
				goto IL_7EB;
				IL_7B9:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7C9:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_7B9;
			}
			IL_7EB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7F6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0012F340 File Offset: 0x0012D540
		internal void <<EMPTY_NAME>>()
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
				this.oo__o___.0_..Clear();
				IL_14:
				num2 = 3;
				StringBuilder stringBuilder = new StringBuilder();
				IL_1C:
				num2 = 4;
				this.oo._00O__0. = null;
				IL_25:
				num2 = 5;
				if (this.OO00OO_OO0.OO..Count == 0)
				{
					goto IL_22C;
				}
				IL_37:
				num2 = 7;
				Dictionary<string, string>.KeyCollection.Enumerator enumerator = this.OO00OO_OO0.OO..Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					IL_59:
					num2 = 8;
					string str = OooOOo.o_o_.O_.(text);
					IL_64:
					num2 = 9;
					string text2 = this.OO00OO_OO0.OO.[text];
					IL_76:
					num2 = 10;
					if (Operators.CompareString(text2, "", true) > 0)
					{
						IL_89:
						num2 = 11;
						text2 = text2.Trim(new char[]
						{
							' ',
							'\n',
							'\r',
							'\t',
							'\u3000'
						});
					}
					IL_A6:
					num2 = 12;
					if (text2.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
					{
						IL_B8:
						num2 = 13;
						stringBuilder.Append("Public Async Function " + str + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
					}
					else
					{
						IL_D5:
						num2 = 15;
						stringBuilder.Append("Public Function " + str + "(ByVal Args() As Object) As Object");
					}
					IL_F0:
					num2 = 16;
					stringBuilder.Append("\r\n");
					IL_FF:
					num2 = 17;
					stringBuilder.Append(text2);
					IL_10B:
					num2 = 18;
					stringBuilder.Append("\r\n");
					IL_11A:
					num2 = 19;
					stringBuilder.Append("End Function");
					IL_129:
					num2 = 20;
					stringBuilder.Append("\r\n");
					IL_138:
					num2 = 21;
					stringBuilder.AppendLine("Public Async Function ____" + str + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
					IL_153:
					num2 = 22;
					stringBuilder.AppendLine("Return Await Threading.Tasks.Task.Run(Async Function() ");
					IL_162:
					num2 = 23;
					if (text2.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
					{
						IL_174:
						num2 = 24;
						stringBuilder.AppendLine("Return Await " + str + "(Args)");
					}
					else
					{
						IL_191:
						num2 = 26;
						stringBuilder.AppendLine("Return  " + str + "(Args)");
					}
					IL_1AC:
					num2 = 27;
					stringBuilder.AppendLine("End Function)");
					IL_1BB:
					num2 = 28;
					stringBuilder.AppendLine("End Function");
					IL_1CA:
					num2 = 29;
					stringBuilder.Append("\r\n");
					IL_1D9:
					num2 = 30;
				}
				IL_1E8:
				num2 = 31;
				((IDisposable)enumerator).Dispose();
				IL_1F8:
				num2 = 32;
				this.oo._00O__0. = Ooo_.O._00o.(stringBuilder.ToString(), "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				IL_22C:
				goto IL_302;
				IL_231:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2C3:
				goto IL_2F7;
				IL_2C5:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2D5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2C5;
			}
			IL_2F7:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_302:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0012F674 File Offset: 0x0012D874
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Execute(params object[] Args)
		{
			object result;
			if (Args.Length == 0)
			{
				result = null;
			}
			else
			{
				string name = Conversions.ToString(Args[0]);
				if (Args.Length == 1)
				{
					result = this.Execute(name, new object[0]);
				}
				else
				{
					object[] array = new object[Args.Length - 2 + 1];
					int num = Args.Length - 1;
					for (int i = 1; i <= num; i++)
					{
						array[i - 1] = RuntimeHelpers.GetObjectValue(Args[i]);
					}
					result = this.Execute(name, array);
				}
			}
			return result;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0012F6E8 File Offset: 0x0012D8E8
		public object Execute(string Name, params object[] Args)
		{
			string name = this.OO00OO_OO0.OO.(Name);
			MethodInfo methodInfo = null;
			if (this.OO00OO_OO0.OO. != null)
			{
				methodInfo = this.OO00OO_OO0.OO..GetType("UserCode").GetMethod(name);
			}
			if (methodInfo == null)
			{
				if (this.oo._00O__0. != null)
				{
					methodInfo = this.oo._00O__0..GetType("UserCode").GetMethod(name);
				}
				if (methodInfo == null)
				{
					MessageBox.Show("找不到自定义函数\"" + Name + "\"！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return null;
				}
			}
			try
			{
				return methodInfo.Invoke(null, new object[]
				{
					Args
				});
			}
			catch (Exception ex)
			{
				if (this.ThrowException)
				{
					if (ex.InnerException != null)
					{
						throw ex.InnerException;
					}
					throw ex;
				}
				else
				{
					O0_0_O__.o0OOo__._o.(ex, "自定义函数," + Name);
				}
			}
			return null;
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0012F7C8 File Offset: 0x0012D9C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object ExecuteAsync(params object[] Args)
		{
			object result;
			if (Args.Length == 0)
			{
				result = null;
			}
			else
			{
				string a_ = Conversions.ToString(Args[0]);
				if (Args.Length == 1)
				{
					result = this.OO00OO_OO0.OO.(a_, new object[0]);
				}
				else
				{
					object[] array = new object[Args.Length - 2 + 1];
					int num = Args.Length - 1;
					for (int i = 1; i <= num; i++)
					{
						array[i - 1] = RuntimeHelpers.GetObjectValue(Args[i]);
					}
					result = this.OO00OO_OO0.OO.(a_, array);
				}
			}
			return result;
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0012F83C File Offset: 0x0012DA3C
		private Task<object> <<EMPTY_NAME>>(string A_0, params object[] A_1)
		{
			UserFunctions.oOooo_0OOOoo oOooo_0OOOoo = default(UserFunctions.oOooo_0OOOoo);
			oOooo_0OOOoo.O0oOO_O.0O. = this;
			oOooo_0OOOoo.O0oOO_O.0O. = A_0;
			oOooo_0OOOoo.O0oOO_O.0O. = A_1;
			oOooo_0OOOoo.O.0_O00. = -1;
			oOooo_0OOOoo.O.0_O00. = AsyncTaskMethodBuilder<object>.Create();
			oOooo_0OOOoo.O.0_O00..Start<UserFunctions.oOooo_0OOOoo>(ref oOooo_0OOOoo);
			return oOooo_0OOOoo.O.0_O00..Task;
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x0012F898 File Offset: 0x0012DA98
		public bool Contains(string Name)
		{
			string name = this.OO00OO_OO0.OO.(Name);
			MethodInfo methodInfo = null;
			if (this.OO00OO_OO0.OO. != null)
			{
				methodInfo = this.OO00OO_OO0.OO..GetType("UserCode").GetMethod(name);
			}
			if (methodInfo == null && this.oo._00O__0. != null)
			{
				methodInfo = this.oo._00O__0..GetType("UserCode").GetMethod(name);
			}
			return methodInfo != null;
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x0012F8F4 File Offset: 0x0012DAF4
		[o_00__("A3273")]
		public bool AsyncExecute(string Name, params object[] Args)
		{
			return ThreadPool.QueueUserWorkItem(new WaitCallback(new UserFunctions.Oo0OOO____0o(Name, Args).O.0_O00.), null);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x0012F910 File Offset: 0x0012DB10
		[o_00__("A3273")]
		public object SyncExecute(string Name, params object[] Args)
		{
			object result;
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				oO0O00_Oo method = new oO0O00_Oo(this.Execute);
				result = OO_00oOO.BaseMainForm.Invoke(method, new object[]
				{
					Name,
					Args
				});
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x0012F95C File Offset: 0x0012DB5C
		[o_00__("A3273")]
		public void BeginSyncExecute(string Name, params object[] Args)
		{
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				oO0O00_Oo method = new oO0O00_Oo(this.Execute);
				OO_00oOO.BaseMainForm.BeginInvoke(method, new object[]
				{
					Name,
					Args
				});
			}
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0012F9A4 File Offset: 0x0012DBA4
		private string <<EMPTY_NAME>>(string A_0)
		{
			object oo00OO_OO0.OO. = this.OO00OO_OO0.OO.;
			ObjectFlowControl.CheckForSyncLockOnValueType(oo00OO_OO0.OO.);
			string text;
			lock (oo00OO_OO0.OO.)
			{
				if (this.oo__o___.0_..ContainsKey(A_0))
				{
					text = this.oo__o___.0_.[A_0];
				}
				else
				{
					text = OooOOo.o_o_.O_.(A_0);
					this.oo__o___.0_..Add(A_0, text);
				}
			}
			return text;
		}

		// Token: 0x04001192 RID: 4498
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04001193 RID: 4499
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x04001194 RID: 4500
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x04001195 RID: 4501
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04001196 RID: 4502
		private object <<EMPTY_NAME>>;

		// Token: 0x04001197 RID: 4503
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0200031F RID: 799
		internal class Oo0OOO____0o
		{
			// Token: 0x06002B5F RID: 11103 RVA: 0x0012FA18 File Offset: 0x0012DC18
			internal Oo0OOO____0o(string A_0, params object[] A_1)
			{
				this.O.0_O00. = A_0;
				this.O.0_O00. = A_1;
			}

			// Token: 0x06002B60 RID: 11104 RVA: 0x0012FA2E File Offset: 0x0012DC2E
			internal void <<EMPTY_NAME>>()
			{
				OO_00oOO.Functions.Execute(this.O.0_O00., this.O.0_O00.);
			}

			// Token: 0x06002B61 RID: 11105 RVA: 0x0012FA47 File Offset: 0x0012DC47
			internal void <<EMPTY_NAME>>(object A_0)
			{
				OO_00oOO.Functions.Execute(this.O.0_O00., this.O.0_O00.);
			}

			// Token: 0x04001198 RID: 4504
			internal string <<EMPTY_NAME>>;

			// Token: 0x04001199 RID: 4505
			internal object[] <<EMPTY_NAME>>;
		}
	}
}
