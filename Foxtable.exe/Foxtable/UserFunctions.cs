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
	// Token: 0x0200032D RID: 813
	[ComVisible(true)]
	[o_00__("0985")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UserFunctions
	{
		// Token: 0x06002D6B RID: 11627 RVA: 0x0014DF91 File Offset: 0x0014C191
		public UserFunctions()
		{
			this.OO00OO_OO0.OO. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.oo__o___.0_. = new Dictionary<string, string>();
			this.OO00OO_OO0.OO. = RuntimeHelpers.GetObjectValue(new object());
			this.ThrowException = false;
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x0014DFCB File Offset: 0x0014C1CB
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x0014DFD3 File Offset: 0x0014C1D3
		public bool ThrowException { get; set; }

		// Token: 0x06002D6E RID: 11630 RVA: 0x0014DFDC File Offset: 0x0014C1DC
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

		// Token: 0x06002D6F RID: 11631 RVA: 0x0014E016 File Offset: 0x0014C216
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Clear()
		{
			this.OO00OO_OO0.OO..Clear();
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x0014E023 File Offset: 0x0014C223
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Remove(string Name)
		{
			this.OO00OO_OO0.OO..Remove(Name);
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x0014E032 File Offset: 0x0014C232
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Complie()
		{
			this.oooOO00O00.000.();
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x0014E03C File Offset: 0x0014C23C
		internal void <<EMPTY_NAME>>()
		{
			string text = OO_00oOO.ProjectPath + "Bin\\" + OooOOo.ooo_O.0.("") + ".Function.dll";
			if (OO_00oOO.FileSys.FileExists(text))
			{
				byte[] rawAssembly = File.ReadAllBytes(text);
				this.OO00OO_OO0.OO. = Assembly.Load(rawAssembly);
			}
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x0014E088 File Offset: 0x0014C288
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
				goto IL_5BC;
				IL_7C:
				num2 = 11;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()];
				IL_95:
				num2 = 12;
				O00O0_oo_.O.oO__o.();
				IL_9E:
				num2 = 13;
				this.OO00OO_OO0.OO. = null;
				IL_A8:
				num2 = 14;
				DataView dataView = new DataView(dataTable, "[Type] = " + Conversions.ToString(9), "", DataViewRowState.CurrentRows);
				IL_CC:
				num2 = 15;
				if (dataView.Count == 0)
				{
					goto IL_5BC;
				}
				IL_DB:
				num2 = 17;
				Ooo_.OOO.___. = true;
				IL_E4:
				num2 = 18;
				StringBuilder stringBuilder = new StringBuilder();
				IL_EE:
				num2 = 19;
				if (O00O0_oo_.O__o00o0.Ooo..EncriptUserFunction || dataView.Count <= 0)
				{
					goto IL_1BA;
				}
				IL_10D:
				num2 = 20;
				O00O0_oo_.O__o00o0.Ooo..EncriptUserFunction = true;
				IL_11B:
				num2 = 21;
				IEnumerator enumerator = dataView.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRowView dataRowView = (DataRowView)obj;
					IL_137:
					num2 = 22;
					if (!dataRowView.Row.IsNull("Config"))
					{
						IL_14D:
						num2 = 23;
						dataRowView["Config"] = o__Oo__OOO0_.o__0__.o0o0O_.(dataRowView["Config"].ToString(), "UserFunction", O00O0_oo_.O.oO__o.());
					}
					IL_17C:
					num2 = 24;
				}
				IL_188:
				num2 = 25;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1A0:
				num2 = 26;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, false);
				IL_1AF:
				num2 = 27;
				OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
				IL_1BA:
				num2 = 28;
				string text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
				IL_1DC:
				num2 = 29;
				string text3 = O00O0_oo_.O.oO__o.();
				IL_1E6:
				num2 = 30;
				string text4 = text3.Substring(text3.Length - 5, 5);
				IL_1FC:
				num2 = 31;
				text4 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., text4).Substring(0, 5);
				IL_214:
				num2 = 32;
				IEnumerator enumerator2 = dataView.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRowView dataRowView2 = (DataRowView)obj2;
					IL_233:
					num2 = 33;
					string text5 = dataRowView2["Name"].ToString();
					IL_249:
					num2 = 34;
					if (text5.StartsWith("![") && text5.EndsWith("]!"))
					{
						IL_268:
						num2 = 35;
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
						IL_2A1:
						num2 = 37;
						text5 = OooOOo.o_o_.O_.(text5);
					}
					IL_2AD:
					num2 = 38;
					if (!dataRowView2.Row.IsNull("Config"))
					{
						IL_2C6:
						num2 = 39;
						string text6 = dataRowView2["Config"].ToString();
						IL_2DC:
						num2 = 40;
						string text7 = text3;
						IL_2E3:
						num2 = 41;
						string text8 = "";
						IL_2ED:
						num2 = 42;
						if (text6.StartsWith("![") && text6.EndsWith("]!"))
						{
							IL_30C:
							num2 = 43;
							text7 = text4;
							IL_313:
							num2 = 44;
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
							IL_34A:
							num2 = 45;
							text8 = o__Oo__OOO0_.oo00__O0_._oO.(text6, text7, "UserFunction");
						}
						else
						{
							IL_35F:
							num2 = 47;
							if (text6.StartsWith("[") && text6.EndsWith("]"))
							{
								IL_37E:
								num2 = 48;
								text7 = text2;
								IL_385:
								num2 = 49;
								text6 = text6.TrimStart(new char[]
								{
									'['
								}).TrimEnd(new char[]
								{
									']'
								});
							}
							IL_3AC:
							num2 = 50;
							text8 = o__Oo__OOO0_.oo00__O0_._oO.(text6, "UserFunction", text7);
						}
						IL_3BF:
						num2 = 51;
						if (Operators.CompareString(text8, "", true) > 0)
						{
							IL_3D2:
							num2 = 52;
							text8 = text8.Trim(new char[]
							{
								' ',
								'\n',
								'\r',
								'\t',
								'\u3000'
							});
						}
						IL_3EF:
						num2 = 53;
						if (text8.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
						{
							IL_401:
							num2 = 54;
							stringBuilder.Append("Public Async Function " + text5 + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
						}
						else
						{
							IL_41F:
							num2 = 56;
							stringBuilder.Append("Public Function " + text5 + "(ByVal Args() As Object) As Object");
						}
						IL_43B:
						num2 = 57;
						stringBuilder.Append("\r\n");
						IL_44B:
						num2 = 58;
						stringBuilder.Append(text8);
						IL_458:
						num2 = 59;
						stringBuilder.Append("\r\n");
						IL_468:
						num2 = 60;
						stringBuilder.Append("End Function");
						IL_478:
						num2 = 61;
						stringBuilder.Append("\r\n");
						IL_488:
						num2 = 62;
						stringBuilder.AppendLine("Public Async Function ____" + text5 + "(ByVal Args() As Object) As Threading.Tasks.Task(Of Object)");
						IL_4A4:
						num2 = 63;
						stringBuilder.AppendLine("Return Await Threading.Tasks.Task.Run(Async Function() ");
						IL_4B4:
						num2 = 64;
						if (text8.StartsWith("'''Async", StringComparison.OrdinalIgnoreCase))
						{
							IL_4C6:
							num2 = 65;
							stringBuilder.AppendLine("Return Await " + text5 + "(Args)");
						}
						else
						{
							IL_4E4:
							num2 = 67;
							stringBuilder.AppendLine("Return  " + text5 + "(Args)");
						}
						IL_500:
						num2 = 68;
						stringBuilder.AppendLine("End Function)");
						IL_510:
						num2 = 69;
						stringBuilder.AppendLine("End Function");
						IL_520:
						num2 = 70;
						stringBuilder.Append("\r\n");
					}
					IL_530:
					num2 = 71;
				}
				IL_53F:
				num2 = 72;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_557:
				num2 = 73;
				string left = stringBuilder.ToString();
				IL_563:
				num2 = 74;
				if (Operators.CompareString(left, "", true) <= 0)
				{
					goto IL_5A9;
				}
				IL_576:
				num2 = 75;
				this.OO00OO_OO0.OO. = Ooo_.O._00o.(stringBuilder.ToString(), text, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				goto IL_5B3;
				IL_5A9:
				num2 = 77;
				this.OO00OO_OO0.OO. = null;
				IL_5B3:
				num2 = 78;
				Ooo_.OOO.___. = false;
				IL_5BC:
				goto IL_74A;
				IL_5C1:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_70B:
				goto IL_73F;
				IL_70D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_71D:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_70D;
			}
			IL_73F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_74A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x0014E804 File Offset: 0x0014CA04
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

		// Token: 0x06002D75 RID: 11637 RVA: 0x0014EB38 File Offset: 0x0014CD38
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

		/// <summary>
		/// 执行函数
		/// </summary>
		/// <param name="Name">函数名</param>
		/// <param name="Args">参数</param>
		// Token: 0x06002D76 RID: 11638 RVA: 0x0014EBAC File Offset: 0x0014CDAC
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

		// Token: 0x06002D77 RID: 11639 RVA: 0x0014EC8C File Offset: 0x0014CE8C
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

		// Token: 0x06002D78 RID: 11640 RVA: 0x0014ED00 File Offset: 0x0014CF00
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

		/// <summary>
		/// 判断是否存在指定名称的函数
		/// </summary>
		/// <param name="Name">函数名</param>
		// Token: 0x06002D79 RID: 11641 RVA: 0x0014ED5C File Offset: 0x0014CF5C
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

		/// <summary>
		/// 异步执行函数
		/// </summary>
		/// <param name="Name">函数名</param>
		/// <param name="Args">参数</param>
		// Token: 0x06002D7A RID: 11642 RVA: 0x0014EDB8 File Offset: 0x0014CFB8
		[o_00__("A3273")]
		public bool AsyncExecute(string Name, params object[] Args)
		{
			return ThreadPool.QueueUserWorkItem(new WaitCallback(new UserFunctions.Oo0OOO____0o(Name, Args).O.0_O00.), null);
		}

		/// <summary>
		/// 同步执行函数，等待函数执行完毕，并获取执行结果
		/// </summary>
		/// <param name="Name">函数名</param>
		/// <param name="Args">参数</param>
		// Token: 0x06002D7B RID: 11643 RVA: 0x0014EDD4 File Offset: 0x0014CFD4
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

		/// <summary>
		/// 同步执行函数，不等待函数执行完毕，所以无法获取执行结果
		/// </summary>
		/// <param name="Name">函数名</param>
		/// <param name="Args">参数</param>
		// Token: 0x06002D7C RID: 11644 RVA: 0x0014EE20 File Offset: 0x0014D020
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

		// Token: 0x06002D7D RID: 11645 RVA: 0x0014EE68 File Offset: 0x0014D068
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

		// Token: 0x04001262 RID: 4706
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04001263 RID: 4707
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x04001264 RID: 4708
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x04001265 RID: 4709
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04001266 RID: 4710
		private object <<EMPTY_NAME>>;

		// Token: 0x04001267 RID: 4711
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0200032E RID: 814
		internal class Oo0OOO____0o
		{
			// Token: 0x06002D7E RID: 11646 RVA: 0x0014EEDC File Offset: 0x0014D0DC
			internal Oo0OOO____0o(string A_0, params object[] A_1)
			{
				this.O.0_O00. = A_0;
				this.O.0_O00. = A_1;
			}

			// Token: 0x06002D7F RID: 11647 RVA: 0x0014EEF2 File Offset: 0x0014D0F2
			internal void <<EMPTY_NAME>>()
			{
				OO_00oOO.Functions.Execute(this.O.0_O00., this.O.0_O00.);
			}

			// Token: 0x06002D80 RID: 11648 RVA: 0x0014EF0B File Offset: 0x0014D10B
			internal void <<EMPTY_NAME>>(object A_0)
			{
				OO_00oOO.Functions.Execute(this.O.0_O00., this.O.0_O00.);
			}

			// Token: 0x04001268 RID: 4712
			internal string <<EMPTY_NAME>>;

			// Token: 0x04001269 RID: 4713
			internal object[] <<EMPTY_NAME>>;
		}
	}
}
