using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000364 RID: 868
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3002\u3002\u3000\u3000 : Form
	{
		// Token: 0x06003656 RID: 13910 RVA: 0x00179564 File Offset: 0x00177764
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0o0o.oo0O0. != null)
				{
					this.O0o0o.oo0O0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x001795A4 File Offset: 0x001777A4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_O__.o0O.(new C1Button());
			this.O__O__oOO0.0_o.(new C1Button());
			this.O0o0o.oo0O0.(new CheckedListBox());
			this.O0o0o.oo0O0.(new C1CheckBox());
			base.SuspendLayout();
			this.O__O__oOO0.0_o.().Anchor = AnchorStyles.Bottom;
			this.O__O__oOO0.0_o.().DialogResult = DialogResult.OK;
			this.O__O__oOO0.0_o.().Location = new Point(50, 312);
			this.O__O__oOO0.0_o.().Name = "Button1";
			this.O__O__oOO0.0_o.().Size = new Size(75, 23);
			this.O__O__oOO0.0_o.().TabIndex = 1;
			this.O__O__oOO0.0_o.().Text = "确定";
			this.O__O__oOO0.0_o.().UseVisualStyleBackColor = true;
			this.o_O__.o0O.().Anchor = AnchorStyles.Bottom;
			this.o_O__.o0O.().DialogResult = DialogResult.Cancel;
			this.o_O__.o0O.().Location = new Point(131, 312);
			this.o_O__.o0O.().Name = "Button2";
			this.o_O__.o0O.().Size = new Size(75, 23);
			this.o_O__.o0O.().TabIndex = 2;
			this.o_O__.o0O.().Text = "取消";
			this.o_O__.o0O.().UseVisualStyleBackColor = true;
			this.o_O__.o0O.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.o_O__.o0O.().CheckOnClick = true;
			this.o_O__.o0O.().FormattingEnabled = true;
			this.o_O__.o0O.().Location = new Point(12, 13);
			this.o_O__.o0O.().Name = "CheckedListBox1";
			this.o_O__.o0O.().Size = new Size(233, 260);
			this.o_O__.o0O.().TabIndex = 0;
			this.o_O__.o0O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.o_O__.o0O.().AutoSize = true;
			this.o_O__.o0O.().Location = new Point(13, 280);
			this.o_O__.o0O.().Name = "CheckBox1";
			this.o_O__.o0O.().Size = new Size(84, 16);
			this.o_O__.o0O.().TabIndex = 3;
			this.o_O__.o0O.().Text = "排除所选值";
			this.o_O__.o0O.().UseVisualStyleBackColor = true;
			base.AcceptButton = this.O__O__oOO0.0_o.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.o_O__.o0O.();
			base.ClientSize = new Size(257, 349);
			base.Controls.Add(this.o_O__.o0O.());
			base.Controls.Add(this.o_O__.o0O.());
			base.Controls.Add(this.o_O__.o0O.());
			base.Controls.Add(this.O__O__oOO0.0_o.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO....O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择值";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x00179899 File Offset: 0x00177A99
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o0o.oo0O0.;
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x001798A4 File Offset: 0x00177AA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0o0_o.ooO_O.);
			C1Button o0o0o.oo0O0. = this.O0o0o.oo0O0.;
			if (o0o0o.oo0O0. != null)
			{
				o0o0o.oo0O0..Click -= value;
			}
			this.O0o0o.oo0O0. = A_0;
			o0o0o.oo0O0. = this.O0o0o.oo0O0.;
			if (o0o0o.oo0O0. != null)
			{
				o0o0o.oo0O0..Click += value;
			}
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x001798E7 File Offset: 0x00177AE7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.o_0O.;
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x001798EF File Offset: 0x00177AEF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO.o_0O. = A_0;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x001798F8 File Offset: 0x00177AF8
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.O0o0o.oo0O0.;
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x00179900 File Offset: 0x00177B00
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.o_O__.o0O.);
			CheckedListBox o0o0o.oo0O0. = this.O0o0o.oo0O0.;
			if (o0o0o.oo0O0. != null)
			{
				o0o0o.oo0O0..ItemCheck -= value;
			}
			this.O0o0o.oo0O0. = A_0;
			o0o0o.oo0O0. = this.O0o0o.oo0O0.;
			if (o0o0o.oo0O0. != null)
			{
				o0o0o.oo0O0..ItemCheck += value;
			}
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x00179943 File Offset: 0x00177B43
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0o0o.oo0O0.;
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x0017994B File Offset: 0x00177B4B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0o0o.oo0O0. = A_0;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x00179954 File Offset: 0x00177B54
		public o\u3002\u3002\u3002\u3002\u3002\u3000\u3000(Table A_0, Col A_1)
		{
			base.FormClosed += this.o_O__.o0O.;
			int num2;
			int num4;
			object obj3;
			try
			{
				IL_18:
				int num = 1;
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(A_0);
				IL_21:
				num = 2;
				this.o_O__.o0O.();
				IL_29:
				num = 3;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_40:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_47:
				num = 5;
				this.O0o0o.oo0O0. = A_0;
				IL_50:
				num = 6;
				this.O0o0o.oo0O0. = A_1;
				IL_59:
				num = 7;
				this.o_O__.o0O.().Items.Add("全选", false);
				IL_72:
				num = 8;
				this.o_O__.o0O.().Items.Add("空白", false);
				IL_8B:
				num = 9;
				string name = A_1.Name;
				IL_96:
				num = 10;
				if (flag)
				{
					goto IL_F4;
				}
				IL_9C:
				num = 11;
				DataView dataView = new DataView(O00O0_oo_.o0._OO.().Tables[A_0.DataTable.Name], A_0.View.get_Filter(), A_1.Name, DataViewRowState.CurrentRows);
				IL_D3:
				num = 12;
				DataTable dataTable = dataView.ToTable(true, new string[]
				{
					A_1.Name
				});
				goto IL_19B;
				IL_F4:
				num = 14;
				string str = OooOOoOOo.o._0_0o_.(A_0.DataTable._Adapter.SelectCommand.CommandText);
				IL_113:
				num = 15;
				string text = "Select Distinct [" + name + "] From " + str;
				IL_12B:
				num = 16;
				if (Operators.CompareString(A_0.DataTable.O._0_., "", true) <= 0)
				{
					goto IL_163;
				}
				IL_147:
				num = 17;
				text = text + " Where " + A_0.DataTable.O._0_.;
				IL_163:
				num = 18;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, A_0.DataTable._Adapter.SelectCommand.Connection);
				IL_184:
				num = 19;
				dataTable = new DataTable();
				IL_18E:
				num = 20;
				oleDbDataAdapter.Fill(dataTable);
				IL_19B:
				num = 21;
				if (!A_1.IsDate())
				{
					goto IL_251;
				}
				IL_1A9:
				num = 22;
				string format = A_0.foxGrid.Cols[name].Format;
				IL_1C5:
				num = 23;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_1E6:
					num = 24;
					if (!dataRow.IsNull(name))
					{
						IL_1F4:
						num = 25;
						this.o_O__.o0O.().Items.Add(Strings.Format(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataRow[name])), format), false);
					}
					IL_228:
					num = 26;
				}
				IL_234:
				num = 27;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_2C7;
				}
				goto IL_2C7;
				IL_251:
				num = 29;
				IEnumerator enumerator2 = dataTable.Rows.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRow dataRow2 = (DataRow)obj2;
					IL_272:
					num = 30;
					if (!dataRow2.IsNull(name))
					{
						IL_280:
						num = 31;
						this.o_O__.o0O.().Items.Add(dataRow2[name].ToString(), false);
					}
					IL_2A3:
					num = 32;
				}
				IL_2AF:
				num = 33;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_2C7:
				num = 34;
				this.Text = this.Text + " - " + A_1.Caption;
				IL_2E6:
				goto IL_3C4;
				IL_2EB:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_385:
				goto IL_3B9;
				IL_387:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_397:;
			}
			catch when (endfilter(obj3 is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_387;
			}
			IL_3B9:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3C4:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x00179D4C File Offset: 0x00177F4C
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			if (A_1.Index == 0)
			{
				bool value;
				if (A_1.NewValue == CheckState.Checked)
				{
					value = true;
				}
				int num = this.o_O__.o0O.().Items.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					this.o_O__.o0O.().SetItemChecked(i, value);
				}
			}
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x00179D98 File Offset: 0x00177F98
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int num3 = this.o_O__.o0O.().Items.Count - 1;
				int num4;
				for (int i = 1; i <= num3; i++)
				{
					IL_22:
					num2 = 3;
					if (this.o_O__.o0O.().GetItemChecked(i))
					{
						IL_33:
						num2 = 4;
						num4++;
					}
					IL_39:
					num2 = 5;
				}
				IL_47:
				num2 = 6;
				if (num4 == 0 || num4 == this.o_O__.o0O.().Items.Count - 1)
				{
					goto IL_30E;
				}
				IL_67:
				num2 = 8;
				if (!this.o_O__.o0O.().GetItemChecked(1))
				{
					goto IL_7E;
				}
				IL_77:
				num2 = 9;
				num4--;
				IL_7E:
				num2 = 10;
				string value = "";
				IL_88:
				num2 = 11;
				string text = "";
				IL_92:
				num2 = 12;
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.O0o0o.oo0O0.);
				IL_A2:
				num2 = 13;
				if (!flag)
				{
					goto IL_C6;
				}
				IL_A9:
				num2 = 14;
				string text2 = OooOOoOOo.O0Oo.o_0.(this.O0o0o.oo0O0..Name, this.O0o0o.oo0O0.);
				goto IL_E5;
				IL_C6:
				num2 = 16;
				text2 = "[" + this.O0o0o.oo0O0..Name + "]";
				IL_E5:
				num2 = 17;
				StringBuilder stringBuilder = new StringBuilder();
				IL_EF:
				num2 = 18;
				if (!this.O0o0o.oo0O0..IsDate())
				{
					goto IL_10B;
				}
				IL_FF:
				num2 = 19;
				value = "#";
				goto IL_125;
				IL_10B:
				num2 = 21;
				if (!this.O0o0o.oo0O0..IsString())
				{
					goto IL_125;
				}
				IL_11B:
				num2 = 22;
				value = "'";
				IL_125:
				num2 = 23;
				int num5 = this.o_O__.o0O.().Items.Count - 1;
				for (int j = 2; j <= num5; j++)
				{
					IL_141:
					num2 = 24;
					if (this.o_O__.o0O.().GetItemChecked(j))
					{
						IL_153:
						num2 = 25;
						if (stringBuilder.Length > 0)
						{
							IL_160:
							num2 = 26;
							stringBuilder.Append(",");
						}
						IL_170:
						num2 = 27;
						stringBuilder.Append(value);
						IL_17D:
						num2 = 28;
						stringBuilder.Append(this.o_O__.o0O.().Items[j].ToString());
						IL_19F:
						num2 = 29;
						stringBuilder.Append(value);
					}
					IL_1AC:
					num2 = 30;
				}
				IL_1BB:
				num2 = 31;
				if (!this.o_O__.o0O.().Checked)
				{
					goto IL_280;
				}
				IL_1CE:
				num2 = 32;
				if (Operators.CompareString(stringBuilder.ToString(), "", true) <= 0)
				{
					goto IL_203;
				}
				IL_1E6:
				num2 = 33;
				text = text2 + " Not In (" + stringBuilder.ToString() + ")";
				IL_203:
				num2 = 34;
				if (!this.o_O__.o0O.().GetItemChecked(1))
				{
					goto IL_250;
				}
				IL_214:
				num2 = 35;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_238;
				}
				IL_227:
				num2 = 36;
				text += " And ";
				IL_238:
				num2 = 37;
				text = text + text2 + " Is Not Null";
				goto IL_2FD;
				IL_250:
				num2 = 39;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_2FD;
				}
				IL_266:
				num2 = 40;
				text = text + " Or " + text2 + " Is Null";
				goto IL_2FD;
				IL_280:
				num2 = 42;
				if (Operators.CompareString(stringBuilder.ToString(), "", true) <= 0)
				{
					goto IL_2B5;
				}
				IL_298:
				num2 = 43;
				text = text2 + " In (" + stringBuilder.ToString() + ")";
				IL_2B5:
				num2 = 44;
				if (!this.o_O__.o0O.().GetItemChecked(1))
				{
					goto IL_2FD;
				}
				IL_2C6:
				num2 = 45;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_2EA;
				}
				IL_2D9:
				num2 = 46;
				text += " Or ";
				IL_2EA:
				num2 = 47;
				text = text + text2 + " Is Null";
				IL_2FD:
				num2 = 48;
				Filter.OoO.ooo0Oo_00.(this.O0o0o.oo0O0., text, true);
				IL_30E:
				goto IL_424;
				IL_313:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_3E5:
				goto IL_419;
				IL_3E7:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3F7:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3E7;
			}
			IL_419:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_424:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x0017A1F0 File Offset: 0x001783F0
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001601 RID: 5633
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001602 RID: 5634
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001603 RID: 5635
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001604 RID: 5636
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001605 RID: 5637
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001606 RID: 5638
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001607 RID: 5639
		private Col <<EMPTY_NAME>>;
	}
}
