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
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000268 RID: 616
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x06001D76 RID: 7542 RVA: 0x000CA22C File Offset: 0x000C842C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O__0.0_O00___0. != null)
				{
					this.O__0.0_O00___0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x000CA26C File Offset: 0x000C846C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOo0_.00_O00o.(new Label());
			this.Oo00.0_O__O_O.(new RadioButton());
			this.OOo0_.00_O00o.(new RadioButton());
			this.OOo0_.00_O00o.(new C1Button());
			this.Oo00.0_O__O_O.(new C1Button());
			base.SuspendLayout();
			this.OO__00O.oOO.().AutoSize = true;
			this.OO__00O.oOO.().Location = new Point(12, 29);
			this.OO__00O.oOO.().Name = "Label1";
			this.OO__00O.oOO.().Size = new Size(0, 12);
			this.OO__00O.oOO.().TabIndex = 0;
			this.OOo0_.00_O00o.().AutoSize = true;
			this.OOo0_.00_O00o.().Checked = true;
			this.OOo0_.00_O00o.().Location = new Point(38, 66);
			this.OOo0_.00_O00o.().Name = "rdoNo";
			this.OOo0_.00_O00o.().Size = new Size(131, 16);
			this.OOo0_.00_O00o.().TabIndex = 1;
			this.OOo0_.00_O00o.().TabStop = true;
			this.OOo0_.00_O00o.().Text = "否，我要考虑一下！";
			this.OOo0_.00_O00o.().UseVisualStyleBackColor = true;
			this.Oo00.0_O__O_O.().AutoSize = true;
			this.Oo00.0_O__O_O.().Location = new Point(38, 88);
			this.Oo00.0_O__O_O.().Name = "rdoYes";
			this.Oo00.0_O__O_O.().Size = new Size(131, 16);
			this.Oo00.0_O__O_O.().TabIndex = 2;
			this.Oo00.0_O__O_O.().Text = "是，我确定要转换！";
			this.Oo00.0_O__O_O.().UseVisualStyleBackColor = true;
			this.ooo.oO_.().Location = new Point(63, 138);
			this.ooo.oO_.().Name = "Button1";
			this.ooo.oO_.().Size = new Size(75, 23);
			this.ooo.oO_.().TabIndex = 3;
			this.ooo.oO_.().Text = "确定";
			this.ooo.oO_.().UseVisualStyleBackColor = true;
			this.OO__00O.oOO.().Location = new Point(146, 138);
			this.OO__00O.oOO.().Name = "Button2";
			this.OO__00O.oOO.().Size = new Size(75, 23);
			this.OO__00O.oOO.().TabIndex = 4;
			this.OO__00O.oOO.().Text = "取消";
			this.OO__00O.oOO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(284, 182);
			base.Controls.Add(this.OO__00O.oOO.());
			base.Controls.Add(this.ooo.oO_.());
			base.Controls.Add(this.Oo00.0_O__O_O.());
			base.Controls.Add(this.OOo0_.00_O00o.());
			base.Controls.Add(this.OO__00O.oOO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o.0.O0";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "转换列";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x000CA590 File Offset: 0x000C8790
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O__0.0_O00___0.;
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x000CA598 File Offset: 0x000C8798
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O__0.0_O00___0. = A_0;
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x000CA5A1 File Offset: 0x000C87A1
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O__0.0_O00___0.;
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000CA5A9 File Offset: 0x000C87A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O__0.0_O00___0. = A_0;
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x000CA5B2 File Offset: 0x000C87B2
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo0oOOo._o0.;
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000CA5BA File Offset: 0x000C87BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.Oo0oOOo._o0. = A_0;
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x000CA5C3 File Offset: 0x000C87C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOo0_.00_O00o.;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000CA5CC File Offset: 0x000C87CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooo.oO_.);
			C1Button ooo0_.00_O00o. = this.OOo0_.00_O00o.;
			if (ooo0_.00_O00o. != null)
			{
				ooo0_.00_O00o..Click -= value;
			}
			this.OOo0_.00_O00o. = A_0;
			ooo0_.00_O00o. = this.OOo0_.00_O00o.;
			if (ooo0_.00_O00o. != null)
			{
				ooo0_.00_O00o..Click += value;
			}
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x000CA60F File Offset: 0x000C880F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo00.0_O__O_O.;
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x000CA618 File Offset: 0x000C8818
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__oo0._0.);
			C1Button oo00.0_O__O_O. = this.Oo00.0_O__O_O.;
			if (oo00.0_O__O_O. != null)
			{
				oo00.0_O__O_O..Click -= value;
			}
			this.Oo00.0_O__O_O. = A_0;
			oo00.0_O__O_O. = this.Oo00.0_O__O_O.;
			if (oo00.0_O__O_O. != null)
			{
				oo00.0_O__O_O..Click += value;
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x000CA65B File Offset: 0x000C885B
		public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000()
		{
			base.AutoSizeChanged += this.OO__00O.oOO.;
			this.OOo0_.00_O00o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x000CA690 File Offset: 0x000C8890
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x000CA698 File Offset: 0x000C8898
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
				if (!this.OOo0_.00_O00o.().Checked)
				{
					goto IL_23;
				}
				IL_16:
				num2 = 3;
				base.Close();
				goto IL_41B;
				IL_23:
				num2 = 5;
				if (!this.O__0.0_O00___0.)
				{
					goto IL_22A;
				}
				IL_30:
				num2 = 6;
				ColumnDataTypeEnum columnDataTypeEnum = OooOOoOOo.oooOoo.Oo.(this.O__0.0_O00___0..BaseColumn.DataType, this.O__0.0_O00___0.);
				IL_4E:
				num2 = 7;
				OleDbCommand oleDbCommand = new OleDbCommand();
				IL_57:
				num2 = 8;
				oleDbCommand.Connection = this.O__0.0_O00___0..DataTable.frd_Connection;
				IL_70:
				num2 = 9;
				oleDbCommand.CommandText = string.Concat(new string[]
				{
					"Alter Table [",
					this.O__0.0_O00___0..DataTable.o_oO._..Trim(new char[]
					{
						'[',
						']'
					}),
					"] Drop COLUMN [",
					this.O__0.0_O00___0..Name,
					"]"
				});
				IL_D3:
				num2 = 10;
				oleDbCommand.Connection.Open();
				IL_E2:
				num2 = 11;
				oleDbCommand.ExecuteNonQuery();
				IL_ED:
				num2 = 12;
				oleDbCommand.Connection.Close();
				IL_FC:
				num2 = 13;
				this.O__0.0_O00___0..IsTemporary = true;
				IL_10B:
				num2 = 14;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()];
				IL_124:
				num2 = 15;
				DataRow dataRow = dataTable.NewRow();
				IL_130:
				num2 = 16;
				dataRow["Table"] = this.O__0.0_O00___0..DataTable.Name;
				IL_14F:
				num2 = 17;
				dataRow["Column"] = this.O__0.0_O00___0..Name;
				IL_169:
				num2 = 18;
				dataRow["DataType"] = columnDataTypeEnum;
				IL_17E:
				num2 = 19;
				dataRow["MaxLength"] = this.O__0.0_O00___0..MaxLength;
				IL_19D:
				num2 = 20;
				dataRow["Expression"] = "";
				IL_1B1:
				num2 = 21;
				dataTable.Rows.Add(dataRow);
				IL_1C2:
				dataTable = null;
				IL_1C5:
				num2 = 23;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
				IL_1E2:
				num2 = 24;
				base.Close();
				IL_1EB:
				num2 = 25;
				MessageBox.Show("[" + this.O__0.0_O00___0..Name + "]已经成功转为表达式列，需要重新打开项目才能生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_216:
				num2 = 26;
				Project.Open(OO_00oOO.ProjectFile, new string[0]);
				IL_22A:
				num2 = 27;
				if (!this.Oo0oOOo._o0.)
				{
					goto IL_41B;
				}
				IL_238:
				num2 = 28;
				ADOXBuilder adoxbuilder = null;
				IL_23E:
				num2 = 29;
				string name = "";
				IL_248:
				num2 = 30;
				if (!this.O__0.0_O00___0..DataTable.frd_IsInnerTable)
				{
					goto IL_27E;
				}
				IL_25D:
				num2 = 31;
				adoxbuilder = new ADOXBuilder();
				IL_267:
				num2 = 32;
				name = this.O__0.0_O00___0..DataTable.Name;
				goto IL_2FB;
				IL_27E:
				num2 = 34;
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					IL_29D:
					num2 = 35;
					if (O00O0_oo_.O.o0o_.()[text] == this.O__0.0_O00___0..DataTable.frd_Connection)
					{
						IL_2BE:
						num2 = 36;
						adoxbuilder = new ADOXBuilder(text);
						IL_2CA:
						num2 = 37;
						name = this.O__0.0_O00___0..DataTable.o_oO._.;
					}
					IL_2DF:
					num2 = 38;
				}
				IL_2EB:
				num2 = 39;
				((IDisposable)enumerator).Dispose();
				IL_2FB:
				num2 = 40;
				if (adoxbuilder == null)
				{
					goto IL_41B;
				}
				IL_305:
				num2 = 42;
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
				{
					this.O__0.0_O00___0..DataTable.Name,
					this.O__0.0_O00___0..Name
				});
				IL_34F:
				num2 = 43;
				if (dataRow2 == null)
				{
					goto IL_37D;
				}
				IL_356:
				num2 = 44;
				dataRow2.Delete();
				IL_360:
				num2 = 45;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
				IL_37D:
				num2 = 46;
				adoxbuilder.Open();
				IL_387:
				num2 = 47;
				adoxbuilder.get_Tables(name).AddColumn(this.O__0.0_O00___0..Name, OooOOoOOo.oooOoo.Oo.(this.O__0.0_O00___0..BaseColumn.DataType, this.O__0.0_O00___0.), this.O__0.0_O00___0..MaxLength);
				IL_3C9:
				num2 = 48;
				adoxbuilder.Close();
				IL_3D3:
				num2 = 49;
				base.Close();
				IL_3DC:
				num2 = 50;
				MessageBox.Show("[" + this.O__0.0_O00___0..Name + "]已经成功转为数据列，需要重新打开项目才能生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_407:
				num2 = 51;
				Project.Open(OO_00oOO.ProjectFile, new string[0]);
				IL_41B:
				goto IL_53D;
				IL_420:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_4FE:
				goto IL_532;
				IL_500:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_510:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_500;
			}
			IL_532:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_53D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000CAC08 File Offset: 0x000C8E08
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000C89 RID: 3209
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C8A RID: 3210
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000C8B RID: 3211
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000C8C RID: 3212
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000C8D RID: 3213
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C8E RID: 3214
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000C8F RID: 3215
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000C90 RID: 3216
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000C91 RID: 3217
		internal DataCol <<EMPTY_NAME>>;
	}
}
