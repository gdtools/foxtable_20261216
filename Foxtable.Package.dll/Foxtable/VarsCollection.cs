using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000322 RID: 802
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class VarsCollection
	{
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x00130528 File Offset: 0x0012E728
		// (set) Token: 0x06002B75 RID: 11125 RVA: 0x00130530 File Offset: 0x0012E730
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

		// Token: 0x06002B76 RID: 11126 RVA: 0x00130573 File Offset: 0x0012E773
		public VarsCollection()
		{
			this.VariableTable = new DataTable();
			this.VariableTable.Rows.Add(this.VariableTable.NewRow());
		}

		// Token: 0x17000A4A RID: 2634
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

		// Token: 0x06002B79 RID: 11129 RVA: 0x0013075C File Offset: 0x0012E95C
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

		// Token: 0x06002B7A RID: 11130 RVA: 0x001307C0 File Offset: 0x0012E9C0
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

		// Token: 0x06002B7B RID: 11131 RVA: 0x0013080F File Offset: 0x0012EA0F
		public void Add(string VarName, Type Type)
		{
			this.Add(VarName, Type, null);
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x0013081C File Offset: 0x0012EA1C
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

		// Token: 0x06002B7D RID: 11133 RVA: 0x00130870 File Offset: 0x0012EA70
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
						return;
					}
				}
				else if (this.VariableTable.Columns[A_0].DataType == typeof(DateTime))
				{
					DateTime dateTime;
					if (DateTime.TryParse(A_2.ToString(), out dateTime))
					{
						this.VariableTable.Rows[0][A_0] = dateTime;
						return;
					}
				}
				else if (this.VariableTable.Columns[A_0].DataType == typeof(bool))
				{
					bool flag;
					if (bool.TryParse(A_2.ToString(), out flag))
					{
						this.VariableTable.Rows[0][A_0] = flag;
						return;
					}
				}
				else
				{
					this.VariableTable.Rows[0][A_0] = RuntimeHelpers.GetObjectValue(A_2);
				}
			}
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x00130A0C File Offset: 0x0012EC0C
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

		// Token: 0x040011A2 RID: 4514
		[CompilerGenerated]
		[AccessedThroughProperty("VariableTable")]
		private DataTable <<EMPTY_NAME>>;
	}
}
