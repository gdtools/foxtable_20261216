using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000197 RID: 407
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o_\u3000 : Form
	{
		// Token: 0x06001368 RID: 4968 RVA: 0x0007D988 File Offset: 0x0007BB88
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O._o_o0o0. != null)
				{
					this.O._o_o0o0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0007D9C8 File Offset: 0x0007BBC8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_oo0OO_O0_.00.(new Label());
			this.O_oo0OO_O0_.00.(new C1ComboBox());
			this.Oo00_000o0O0.O.(new Label());
			this.Oo00_000o0O0.O.(new C1ComboBox());
			this.O0O_0.0.(new C1Button());
			this.o_O_Ooo_.O0.(new C1Button());
			this.Oo00_000o0O0.O.(new C1CheckBox());
			base.SuspendLayout();
			this.O0O_0.0.().AutoSize = true;
			this.O0O_0.0.().Location = new Point(23, 56);
			this.O0O_0.0.().Name = "Label2";
			this.O0O_0.0.().Size = new Size(47, 12);
			this.O0O_0.0.().TabIndex = 1;
			this.O0O_0.0.().Text = "数据源:";
			this.o_O_Ooo_.O0.().DropDownStyle = DropDownStyle.DropDownList;
			this.o_O_Ooo_.O0.().Enabled = false;
			this.o_O_Ooo_.O0.().Location = new Point(25, 77);
			this.o_O_Ooo_.O0.().Name = "cmbDataSource";
			this.o_O_Ooo_.O0.().Size = new Size(262, 20);
			this.o_O_Ooo_.O0.().TabIndex = 2;
			this.o_O_Ooo_.O0.().AutoSize = true;
			this.o_O_Ooo_.O0.().Location = new Point(23, 113);
			this.o_O_Ooo_.O0.().Name = "Label10";
			this.o_O_Ooo_.O0.().Size = new Size(47, 12);
			this.o_O_Ooo_.O0.().TabIndex = 3;
			this.o_O_Ooo_.O0.().Text = "数据表:";
			this.O0O_0.0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O0O_0.0.().Enabled = false;
			this.O0O_0.0.().Location = new Point(25, 134);
			this.O0O_0.0.().Name = "cmbDataTable";
			this.O0O_0.0.().Size = new Size(262, 20);
			this.O0O_0.0.().TabIndex = 4;
			this.O0O_0.0.().Location = new Point(67, 176);
			this.O0O_0.0.().Name = "btnOK";
			this.O0O_0.0.().Size = new Size(75, 23);
			this.O0O_0.0.().TabIndex = 5;
			this.O0O_0.0.().Text = "确定";
			this.O0O_0.0.().UseVisualStyleBackColor = true;
			this.o_O_Ooo_.O0.().Location = new Point(158, 176);
			this.o_O_Ooo_.O0.().Name = "btnCancel";
			this.o_O_Ooo_.O0.().Size = new Size(75, 23);
			this.o_O_Ooo_.O0.().TabIndex = 6;
			this.o_O_Ooo_.O0.().Text = "取消";
			this.o_O_Ooo_.O0.().UseVisualStyleBackColor = true;
			this.O0O_0.0.().AutoSize = true;
			this.O0O_0.0.().Location = new Point(25, 23);
			this.O0O_0.0.().Name = "CheckBox1";
			this.O0O_0.0.().Size = new Size(180, 16);
			this.O0O_0.0.().TabIndex = 0;
			this.O0O_0.0.().Text = "使用外部数据表存储用户信息";
			this.O0O_0.0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(307, 211);
			base.Controls.Add(this.O0O_0.0.());
			base.Controls.Add(this.o_O_Ooo_.O0.());
			base.Controls.Add(this.O0O_0.0.());
			base.Controls.Add(this.O0O_0.0.());
			base.Controls.Add(this.o_O_Ooo_.O0.());
			base.Controls.Add(this.o_O_Ooo_.O0.());
			base.Controls.Add(this.O0O_0.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..00o..";
			this.Text = "选择用户数据表";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0007DDC1 File Offset: 0x0007BFC1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._o_o0o0.;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0007DDC9 File Offset: 0x0007BFC9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._o_o0o0. = A_0;
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0007DDD2 File Offset: 0x0007BFD2
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo00_000o0O0.O.;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0007DDDC File Offset: 0x0007BFDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			EventHandler value = new EventHandler(this.O.Ooo0_o0o000o.);
			C1ComboBox oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..SelectedIndexChanged -= value;
			}
			this.Oo00_000o0O0.O. = A_0;
			oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..SelectedIndexChanged += value;
			}
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0007DE1F File Offset: 0x0007C01F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO_.00O.;
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0007DE27 File Offset: 0x0007C027
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO_.00O. = A_0;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0007DE30 File Offset: 0x0007C030
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.O_oo0OO_O0_.00.;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0007DE38 File Offset: 0x0007C038
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.O_oo0OO_O0_.00. = A_0;
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0007DE41 File Offset: 0x0007C041
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo00_000o0O0.O.;
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0007DE4C File Offset: 0x0007C04C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.oO000_o0O.);
			C1Button oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..Click -= value;
			}
			this.Oo00_000o0O0.O. = A_0;
			oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..Click += value;
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0007DE8F File Offset: 0x0007C08F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_oo0OO_O0_.00.;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0007DE98 File Offset: 0x0007C098
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.oOoO0.);
			C1Button o_oo0OO_O0_.00. = this.O_oo0OO_O0_.00.;
			if (o_oo0OO_O0_.00. != null)
			{
				o_oo0OO_O0_.00..Click -= value;
			}
			this.O_oo0OO_O0_.00. = A_0;
			o_oo0OO_O0_.00. = this.O_oo0OO_O0_.00.;
			if (o_oo0OO_O0_.00. != null)
			{
				o_oo0OO_O0_.00..Click += value;
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0007DEDB File Offset: 0x0007C0DB
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo00_000o0O0.O.;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0007DEE4 File Offset: 0x0007C0E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o0Oo._oOOo.);
			C1CheckBox oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..CheckedChanged -= value;
			}
			this.Oo00_000o0O0.O. = A_0;
			oo00_000o0O0.O. = this.Oo00_000o0O0.O.;
			if (oo00_000o0O0.O. != null)
			{
				oo00_000o0O0.O..CheckedChanged += value;
			}
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0007DF28 File Offset: 0x0007C128
		public o_\u3000()
		{
			base.Load += this.o0_Oo_o_O__.0O.;
			base.FormClosed += this.o0Oo._oOOo.;
			this.O._o_o0o0. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
			this.O0O_0.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0007DF94 File Offset: 0x0007C194
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o_O_Ooo_.O0.().ItemsDataSource = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()];
				IL_28:
				num2 = 3;
				this.o_O_Ooo_.O0.().ItemsDisplayMember = "Name";
				IL_3A:
				num2 = 4;
				this.o_O_Ooo_.O0.().TranslateValue = true;
				IL_48:
				num2 = 5;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o0_0_o00._.
				});
				IL_81:
				num2 = 6;
				if (dataRow == null || Operators.CompareString(dataRow["Config"].ToString(), "1", true) != 0)
				{
					goto IL_234;
				}
				IL_A9:
				num2 = 7;
				this.O0O_0.0.().Checked = true;
				IL_B7:
				num2 = 8;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.Oo_o_0_._.
				});
				IL_F0:
				num2 = 9;
				if (dataRow == null)
				{
					goto IL_17E;
				}
				IL_F9:
				num2 = 10;
				string right = dataRow["Config"].ToString();
				IL_10E:
				num2 = 11;
				int num3 = this.o_O_Ooo_.O0.().Items.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_12A:
					num2 = 12;
					if (Operators.CompareString(((DataRowView)this.o_O_Ooo_.O0.().Items[i])["Name"].ToString(), right, true) == 0)
					{
						IL_15D:
						num2 = 13;
						this.o_O_Ooo_.O0.().SelectedIndex = i;
						break;
					}
					IL_16F:
					num2 = 15;
				}
				IL_17E:
				num2 = 16;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o__0._0o_00.
				});
				IL_1B8:
				num2 = 17;
				if (dataRow == null)
				{
					goto IL_234;
				}
				IL_1BE:
				num2 = 18;
				string right2 = dataRow["Config"].ToString();
				IL_1D3:
				num2 = 19;
				int num4 = this.O0O_0.0.().Items.Count - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_1EF:
					num2 = 20;
					if (Operators.CompareString(this.O0O_0.0.().Items[j].ToString(), right2, true) == 0)
					{
						IL_213:
						num2 = 21;
						this.O0O_0.0.().SelectedIndex = j;
						break;
					}
					IL_225:
					num2 = 23;
				}
				IL_234:
				goto IL_2E6;
				IL_239:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_2A7:
				goto IL_2DB;
				IL_2A9:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2B9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2A9;
			}
			IL_2DB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2E6:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0007E2AC File Offset: 0x0007C4AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_O_Ooo_.O0.().SelectedItem == null)
			{
				this.O0O_0.0.().Items.Clear();
				return;
			}
			DataRow row = ((DataRowView)this.o_O_Ooo_.O0.().SelectedItem).Row;
			this.O0O_0.0.().Items.Clear();
			if (!row.IsNull("ConnectionString"))
			{
				try
				{
					List<string> list = (List<string>)OO_00oOO.Connections[Conversions.ToString(row["Name"])].GetTableNames();
					try
					{
						foreach (string value in list)
						{
							if (!base.Name.StartsWith("~"))
							{
								this.O0O_0.0.().Items.Add(value);
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0007E3BC File Offset: 0x0007C5BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x0007E3C8 File Offset: 0x0007C5C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				if (!this.O0O_0.0.().Checked || (Operators.CompareString(this.o_O_Ooo_.O0.().Text, "", true) != 0 && Operators.CompareString(this.O0O_0.0.().Text, "", true) != 0))
				{
					goto IL_60;
				}
				IL_46:
				num2 = 3;
				MessageBox.Show("请选择数据源和数据表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_6C4;
				IL_60:
				num2 = 5;
				if (!this.O0O_0.0.().Checked)
				{
					goto IL_5B9;
				}
				IL_72:
				num2 = 6;
				DataTable dataTable = new DataTable();
				IL_7A:
				num2 = 7;
				if (!O00O0_oo_.O.o0o_.().ContainsKey(this.o_O_Ooo_.O0.().Text))
				{
					goto IL_15C;
				}
				IL_96:
				num2 = 8;
				this.O._o_o0o0. = O00O0_oo_.O.o0o_.()[this.o_O_Ooo_.O0.().Text];
				IL_B3:
				num2 = 9;
				string text = this.O0O_0.0.().Text;
				IL_C3:
				num2 = 10;
				if (text.StartsWith("[") || text.EndsWith("]"))
				{
					goto IL_101;
				}
				IL_E2:
				num2 = 12;
				text = "[" + this.O0O_0.0.().Text + "]";
				IL_101:
				num2 = 13;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * From " + text, this.O._o_o0o0.);
				IL_11D:
				num2 = 14;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				IL_12A:
				num2 = 15;
				if (Information.Err().Number == 0 && dataTable != null)
				{
					goto IL_1A0;
				}
				IL_13C:
				num2 = 16;
				MessageBox.Show(Information.Err().Description, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_6C4;
				IL_15C:
				num2 = 19;
				if (!O00O0_oo_.oo___O0OO.0.().ContainsKey(this.o_O_Ooo_.O0.().Text))
				{
					goto IL_1A0;
				}
				IL_176:
				num2 = 20;
				dataTable = O00O0_oo_.oo___O0OO.0.()[this.o_O_Ooo_.O0.().Text].o.00_0o.(this.O0O_0.0.().Text, false);
				IL_1A0:
				num2 = 21;
				if (!dataTable.Columns.Contains("Name") || !dataTable.Columns.Contains("Type") || !dataTable.Columns.Contains("Config"))
				{
					goto IL_59E;
				}
				IL_1E2:
				num2 = 22;
				if (dataTable.PrimaryKey.Length != 1 || ((dataTable.PrimaryKey[0].DataType != typeof(string) || Operators.CompareString(dataTable.PrimaryKey[0].ColumnName, "Name", true) != 0) && !dataTable.PrimaryKey[0].AutoIncrement))
				{
					goto IL_59E;
				}
				IL_238:
				num2 = 23;
				if (dataTable.Columns["Type"].DataType != typeof(int) && dataTable.Columns["Type"].DataType != typeof(short) && dataTable.Columns["Type"].DataType != typeof(long))
				{
					goto IL_59E;
				}
				IL_2A1:
				num2 = 24;
				if (dataTable.Columns["Name"].DataType != typeof(string) || dataTable.Columns["Config"].DataType != typeof(string) || (dataTable.Columns["Config"].MaxLength != -1 && dataTable.Columns["Config"].MaxLength <= 255))
				{
					goto IL_59E;
				}
				IL_323:
				num2 = 25;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o0_0_o00._.
				});
				IL_35E:
				num2 = 26;
				if (dataRow != null)
				{
					goto IL_3D0;
				}
				IL_365:
				num2 = 27;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_383:
				num2 = 28;
				dataRow["Name"] = "User";
				IL_397:
				num2 = 29;
				dataRow["Type"] = oooOo.o0_0_o00._.;
				IL_3AD:
				num2 = 30;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_3D0:
				num2 = 31;
				dataRow["Config"] = "1";
				IL_3E4:
				num2 = 32;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.Oo_o_0_._.
				});
				IL_41F:
				num2 = 33;
				if (dataRow != null)
				{
					goto IL_491;
				}
				IL_426:
				num2 = 34;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_444:
				num2 = 35;
				dataRow["Name"] = "User";
				IL_458:
				num2 = 36;
				dataRow["Type"] = oooOo.Oo_o_0_._.;
				IL_46E:
				num2 = 37;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_491:
				num2 = 38;
				dataRow["Config"] = this.o_O_Ooo_.O0.().Text;
				IL_4AB:
				num2 = 39;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o__0._0o_00.
				});
				IL_4E6:
				num2 = 40;
				if (dataRow != null)
				{
					goto IL_558;
				}
				IL_4ED:
				num2 = 41;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_50B:
				num2 = 42;
				dataRow["Name"] = "User";
				IL_51F:
				num2 = 43;
				dataRow["Type"] = oooOo.o__0._0o_00.;
				IL_535:
				num2 = 44;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_558:
				num2 = 45;
				dataRow["Config"] = this.O0O_0.0.().Text;
				IL_572:
				num2 = 46;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_58F:
				num2 = 47;
				base.DialogResult = DialogResult.OK;
				goto IL_6C4;
				IL_59E:
				num2 = 49;
				MessageBox.Show("所有用户表的结构不符合规范！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_6C4;
				IL_5B9:
				num2 = 51;
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o0_0_o00._.
				});
				IL_5F4:
				num2 = 52;
				if (dataRow2 == null)
				{
					goto IL_605;
				}
				IL_5FB:
				num2 = 53;
				dataRow2.Delete();
				IL_605:
				num2 = 54;
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.Oo_o_0_._.
				});
				IL_640:
				num2 = 55;
				if (dataRow2 == null)
				{
					goto IL_651;
				}
				IL_647:
				num2 = 56;
				dataRow2.Delete();
				IL_651:
				num2 = 57;
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o__0._0o_00.
				});
				IL_68C:
				num2 = 58;
				if (dataRow2 == null)
				{
					goto IL_69D;
				}
				IL_693:
				num2 = 59;
				dataRow2.Delete();
				IL_69D:
				num2 = 60;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_6BA:
				num2 = 61;
				base.DialogResult = DialogResult.OK;
				IL_6C4:
				goto IL_80E;
				IL_6C9:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_7CF:
				goto IL_803;
				IL_7D1:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7E1:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_7D1;
			}
			IL_803:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_80E:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x0007EC08 File Offset: 0x0007CE08
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_O_Ooo_.O0.().Enabled = this.O0O_0.0.().Checked;
			this.O0O_0.0.().Enabled = this.O0O_0.0.().Checked;
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0007EC36 File Offset: 0x0007CE36
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040007A5 RID: 1957
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040007A6 RID: 1958
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007A7 RID: 1959
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040007A8 RID: 1960
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040007A9 RID: 1961
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040007AA RID: 1962
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007AB RID: 1963
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040007AC RID: 1964
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040007AD RID: 1965
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040007AE RID: 1966
		private DataTable <<EMPTY_NAME>>;
	}
}
