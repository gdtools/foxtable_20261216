using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000331 RID: 817
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class VarsCollection
	{
		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002D93 RID: 11667 RVA: 0x0014F9EC File Offset: 0x0014DBEC
		// (set) Token: 0x06002D94 RID: 11668 RVA: 0x0014F9F4 File Offset: 0x0014DBF4
		internal virtual DataTable VariableTable
		{
			[CompilerGenerated]
			get
			{
				return this.o0o.oOOoOO0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataColumnChangeEventHandler value2 = new DataColumnChangeEventHandler(this.O0O__.O_oo__.);
				DataTable dataTable = this.o0o.oOOoOO0.;
				if (dataTable != null)
				{
					dataTable.ColumnChanged -= value2;
				}
				this.o0o.oOOoOO0. = value;
				dataTable = this.o0o.oOOoOO0.;
				if (dataTable != null)
				{
					dataTable.ColumnChanged += value2;
				}
			}
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x0014FA37 File Offset: 0x0014DC37
		public VarsCollection()
		{
			this.VariableTable = new DataTable();
			this.VariableTable.Rows.Add(this.VariableTable.NewRow());
		}

		// Token: 0x17000A4F RID: 2639
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string VarName]
		{
			get
			{
				if (this.VariableTable.Columns.Contains(VarName))
				{
					if (!this.VariableTable.Rows[0].IsNull(VarName))
					{
						return this.VariableTable.Rows[0][VarName];
					}
				}
				else if (O00O0_oo_.O__o00o0.Ooo..DeclareVar)
				{
					MessageBox.Show("未定义变量" + VarName + "！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				return null;
			}
			set
			{
				bool flag;
				if (!this.VariableTable.Columns.Contains(VarName))
				{
					if (O00O0_oo_.O__o00o0.Ooo..DeclareVar)
					{
						MessageBox.Show("未定义变量" + VarName + "！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					flag = true;
					this.Add(VarName, value.GetType());
				}
				if (flag || ((value != null || (this.VariableTable.Rows[0][VarName] != null && !this.VariableTable.Rows[0].IsNull(VarName))) && (value == null || this.VariableTable.Rows[0][VarName] == null || (!value.GetType().IsValueType && !(value is string)) || Operators.CompareString(value.ToString(), this.VariableTable.Rows[0][VarName].ToString(), true) != 0)))
				{
					if (value == null)
					{
						value = DBNull.Value;
					}
					this.VariableTable.Rows[0][VarName] = RuntimeHelpers.GetObjectValue(value);
					this.VariableTable.Rows[0].EndEdit();
				}
			}
		}

		/// <summary>
		/// 清除所有Var变量
		/// </summary>
		// Token: 0x06002D98 RID: 11672 RVA: 0x0014FC20 File Offset: 0x0014DE20
		public void Clear()
		{
			for (int i = this.VariableTable.Columns.Count - 1; i >= 0; i += -1)
			{
				if (!this.VariableTable.Columns[i].ColumnName.ToLower().StartsWith("sys"))
				{
					this.VariableTable.Columns.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x0014FC84 File Offset: 0x0014DE84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(params object[] args)
		{
			if (args.Length >= 2)
			{
				string varName = Conversions.ToString(args[0]);
				Type type = O0_0_O__.oO.oO_o__.(Conversions.ToString(args[1]));
				if (args.Length == 2)
				{
					this.Add(varName, type);
					return;
				}
				if (args.Length == 3)
				{
					this.Add(varName, type, RuntimeHelpers.GetObjectValue(args[2]));
				}
			}
		}

		/// <summary>
		/// 增加Var变量
		/// </summary>
		/// <param name="VarName">变量名</param>
		/// <param name="Type">变量类型</param>
		// Token: 0x06002D9A RID: 11674 RVA: 0x0014FCD3 File Offset: 0x0014DED3
		public void Add(string VarName, Type Type)
		{
			this.Add(VarName, Type, null);
		}

		/// <summary>
		/// 增加Var变量
		/// </summary>
		/// <param name="VarName">变量名</param>
		/// <param name="Type">变量类型</param>
		/// <param name="Value">初始值</param>
		// Token: 0x06002D9B RID: 11675 RVA: 0x0014FCE0 File Offset: 0x0014DEE0
		public void Add(string VarName, Type Type, object Value)
		{
			if (VarName.ToLower().StartsWith("sys"))
			{
				MessageBox.Show("全局变量名不能以sys开头！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (Operators.CompareString(VarName, "", true) > 0 && Type != null)
			{
				this.O0O__.O_oo__.(VarName, Type, RuntimeHelpers.GetObjectValue(Value));
			}
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x0014FD34 File Offset: 0x0014DF34
		internal void <<EMPTY_NAME>>(string A_0, Type A_1, object A_2)
		{
			if (this.VariableTable.Columns.Contains(A_0))
			{
				if (this.VariableTable.Columns[A_0].DataType != A_1)
				{
					this.VariableTable.Columns.Remove(A_0);
					this.VariableTable.Columns.Add(A_0, A_1);
				}
			}
			else
			{
				this.VariableTable.Columns.Add(A_0, A_1);
			}
			if (A_2 != null && Operators.CompareString(A_2.ToString(), "", true) != 0)
			{
				if (O__OO0__O.O_0.Oooo.(this.VariableTable.Columns[A_0].DataType))
				{
					double num;
					if (double.TryParse(A_2.ToString(), out num))
					{
						this.VariableTable.Rows[0][A_0] = num;
					}
				}
				else if (this.VariableTable.Columns[A_0].DataType == typeof(DateTime))
				{
					DateTime dateTime;
					if (DateTime.TryParse(A_2.ToString(), out dateTime))
					{
						this.VariableTable.Rows[0][A_0] = dateTime;
					}
				}
				else if (this.VariableTable.Columns[A_0].DataType == typeof(bool))
				{
					bool flag;
					if (bool.TryParse(A_2.ToString(), out flag))
					{
						this.VariableTable.Rows[0][A_0] = flag;
					}
				}
				else
				{
					this.VariableTable.Rows[0][A_0] = RuntimeHelpers.GetObjectValue(A_2);
				}
			}
			try
			{
				foreach (object obj in Application.OpenForms)
				{
					Form form = (Form)obj;
					if (form is o\u3002\u3000\u3002\u3000\u3002\u3000)
					{
						((o\u3002\u3000\u3002\u3000\u3002\u3000)form).OO0_.0O_oo.().Oo0_oO00.Oo0.();
					}
					else if (form is o\u3000_\u3000\u3000o)
					{
						((o\u3000_\u3000\u3000o)form).O0ooOO._oo.().Oo0_oO00.Oo0.();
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

		// Token: 0x06002D9D RID: 11677 RVA: 0x0014FF54 File Offset: 0x0014E154
		private void <<EMPTY_NAME>>(object A_0, DataColumnChangeEventArgs A_1)
		{
			if (!A_1.Column.ColumnName.ToLower().StartsWith("sys"))
			{
				GlobalVariableChangedEventArgs globalVariableChangedEventArgs = new GlobalVariableChangedEventArgs(A_1.Column.ColumnName);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "GlobalVariableChanged", new object[]
				{
					globalVariableChangedEventArgs
				}, false, "项目", false);
			}
		}

		// Token: 0x04001272 RID: 4722
		[CompilerGenerated]
		[AccessedThroughProperty("VariableTable")]
		private DataTable <<EMPTY_NAME>>;
	}
}
