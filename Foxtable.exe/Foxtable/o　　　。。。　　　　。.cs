using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000394 RID: 916
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002 : Form
	{
		// Token: 0x06003C15 RID: 15381 RVA: 0x001B428C File Offset: 0x001B248C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_Oo0.___Oo. != null)
				{
					this.o_Oo0.___Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x001B42CC File Offset: 0x001B24CC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.0_O_Oo.(new Label());
			this.O._OOo_0ooOo_.(new C1Button());
			this.o_Oo0O0.___oo0.(new C1Button());
			this.o.0_O_Oo.(new C1Button());
			this.O._OOo_0ooOo_.(new Label());
			this.o.0_O_Oo.(new C1ComboBox());
			this.o_Oo0O0.___oo0.(new Label());
			this.o.0_O_Oo.(new O__OO_OOO_());
			((ISupportInitialize)this.oooO.0_00_.()).BeginInit();
			((ISupportInitialize)this.oOO0_o_.0OO.()).BeginInit();
			((ISupportInitialize)this.OoO0O0_.0Ooo.()).BeginInit();
			((ISupportInitialize)this.OoO0O0_.0Ooo.()).BeginInit();
			base.SuspendLayout();
			this.oOO0_o_.0OO.().AutoSize = true;
			this.oOO0_o_.0OO.().Location = new Point(14, 63);
			this.oOO0_o_.0OO.().Name = "Label2";
			this.oOO0_o_.0OO.().Size = new Size(95, 12);
			this.oOO0_o_.0OO.().TabIndex = 3;
			this.oOO0_o_.0OO.().Text = "请输入查询语句:";
			this.oooO.0_00_.().Location = new Point(291, 353);
			this.oooO.0_00_.().Name = "btnOk";
			this.oooO.0_00_.().Size = new Size(75, 23);
			this.oooO.0_00_.().TabIndex = 2;
			this.oooO.0_00_.().Text = "确定";
			this.oooO.0_00_.().UseVisualStyleBackColor = true;
			this.oOO0_o_.0OO.().DialogResult = DialogResult.Cancel;
			this.oOO0_o_.0OO.().Location = new Point(372, 353);
			this.oOO0_o_.0OO.().Name = "btnCancel";
			this.oOO0_o_.0OO.().Size = new Size(75, 23);
			this.oOO0_o_.0OO.().TabIndex = 3;
			this.oOO0_o_.0OO.().Text = "取消";
			this.oOO0_o_.0OO.().UseVisualStyleBackColor = true;
			this.OoO0O0_.0Ooo.().Location = new Point(12, 352);
			this.OoO0O0_.0Ooo.().Name = "btnPreview";
			this.OoO0O0_.0Ooo.().Size = new Size(75, 23);
			this.OoO0O0_.0Ooo.().TabIndex = 4;
			this.OoO0O0_.0Ooo.().Text = "预览";
			this.OoO0O0_.0Ooo.().UseVisualStyleBackColor = true;
			this.OoO0O0_.0Ooo.().AutoSize = true;
			this.OoO0O0_.0Ooo.().Location = new Point(14, 13);
			this.OoO0O0_.0Ooo.().Name = "Label1";
			this.OoO0O0_.0Ooo.().Size = new Size(83, 12);
			this.OoO0O0_.0Ooo.().TabIndex = 1;
			this.OoO0O0_.0Ooo.().Text = "请选择数据源:";
			this.OoO0O0_.0Ooo.().AllowSpinLoop = false;
			this.OoO0O0_.0Ooo.().Cursor = Cursors.Arrow;
			this.OoO0O0_.0Ooo.().DropDownStyle = DropDownStyle.DropDownList;
			this.OoO0O0_.0Ooo.().GapHeight = 0;
			this.OoO0O0_.0Ooo.().ImagePadding = new Padding(0, 0, 0, 0);
			this.OoO0O0_.0Ooo.().ItemsDisplayMember = "";
			this.OoO0O0_.0Ooo.().ItemsValueMember = "";
			this.OoO0O0_.0Ooo.().Location = new Point(14, 34);
			this.OoO0O0_.0Ooo.().Name = "cmbDataSource";
			this.OoO0O0_.0Ooo.().Size = new Size(433, 19);
			this.OoO0O0_.0Ooo.().TabIndex = 5;
			this.OoO0O0_.0Ooo.().Tag = null;
			this.oooO.0_00_.().Location = new Point(12, 326);
			this.oooO.0_00_.().Name = "Label3";
			this.oooO.0_00_.().Size = new Size(410, 23);
			this.oooO.0_00_.().TabIndex = 14;
			this.oooO.0_00_.().Text = "提示：表的名称必须用大括号括起来，例如：Select * From {订单}";
			this.OoO0O0_.0Ooo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.OoO0O0_.0Ooo.().Location = new Point(14, 84);
			this.OoO0O0_.0Ooo.().Name = "txtSQL";
			this.OoO0O0_.0Ooo.().Size = new Size(433, 230);
			this.OoO0O0_.0Ooo.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(463, 387);
			base.Controls.Add(this.OoO0O0_.0Ooo.());
			base.Controls.Add(this.oooO.0_00_.());
			base.Controls.Add(this.OoO0O0_.0Ooo.());
			base.Controls.Add(this.OoO0O0_.0Ooo.());
			base.Controls.Add(this.OoO0O0_.0Ooo.());
			base.Controls.Add(this.oOO0_o_.0OO.());
			base.Controls.Add(this.oooO.0_00_.());
			base.Controls.Add(this.oOO0_o_.0OO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.oO0.O.O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "查询表";
			((ISupportInitialize)this.oooO.0_00_.()).EndInit();
			((ISupportInitialize)this.oOO0_o_.0OO.()).EndInit();
			((ISupportInitialize)this.OoO0O0_.0Ooo.()).EndInit();
			((ISupportInitialize)this.OoO0O0_.0Ooo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x001B47FD File Offset: 0x001B29FD
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_Oo0.___Oo.;
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x001B4805 File Offset: 0x001B2A05
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_Oo0.___Oo. = A_0;
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x001B480E File Offset: 0x001B2A0E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_Oo0.___Oo.;
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x001B4818 File Offset: 0x001B2A18
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o00oOo0_0.O.);
			C1Button c1Button = this.o_Oo0.___Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_Oo0.___Oo. = A_0;
			c1Button = this.o_Oo0.___Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x001B485B File Offset: 0x001B2A5B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_Oo0O0.___oo0.;
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x001B4863 File Offset: 0x001B2A63
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_Oo0O0.___oo0. = A_0;
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x001B486C File Offset: 0x001B2A6C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO_.oO.;
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x001B4874 File Offset: 0x001B2A74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0OO_O0o.0O0_.);
			C1Button c1Button = this.oO_.oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO_.oO. = A_0;
			c1Button = this.oO_.oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x001B48B7 File Offset: 0x001B2AB7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O00_Ooo.O.;
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x001B48BF File Offset: 0x001B2ABF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O00_Ooo.O. = A_0;
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x001B48C8 File Offset: 0x001B2AC8
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o_Oo0.___Oo.;
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x001B48D0 File Offset: 0x001B2AD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o_Oo0.___Oo. = A_0;
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x001B48D9 File Offset: 0x001B2AD9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO_.oO.;
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x001B48E1 File Offset: 0x001B2AE1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO_.oO. = A_0;
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x001B48EA File Offset: 0x001B2AEA
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.o_Oo0.___Oo.;
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x001B48F2 File Offset: 0x001B2AF2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.o_Oo0.___Oo. = A_0;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x001B48FC File Offset: 0x001B2AFC
		public o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002(DataRow A_0)
		{
			base.Load += this.oooO.0_00_.;
			base.FormClosed += this.OoO0O0_.0Ooo.;
			this.o.0_O_Oo.();
			this.OoO0O0_.0Ooo.().O0o_.00_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o_Oo0.___Oo. = A_0;
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x001B4960 File Offset: 0x001B2B60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OoO0O0_.0Ooo.().Items.Add("内部数据源");
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.OoO0O0_.0Ooo.().Items.Add(Conversions.ToString(dataRow["Name"]));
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
			this.OoO0O0_.0Ooo.().SelectedIndex = 0;
			if (this.o_Oo0.___Oo..RowState != DataRowState.Detached)
			{
				if (!this.o_Oo0.___Oo..IsNull("DataSource") && Operators.CompareString(Conversions.ToString(this.o_Oo0.___Oo.["DataSource"]), "", true) > 0)
				{
					int num = this.OoO0O0_.0Ooo.().Items.Count - 1;
					for (int i = 1; i <= num; i++)
					{
						if (Operators.CompareString(Conversions.ToString(this.OoO0O0_.0Ooo.().Items[i]), Conversions.ToString(this.o_Oo0.___Oo.["DataSource"]), true) == 0)
						{
							this.OoO0O0_.0Ooo.().SelectedIndex = i;
						}
					}
				}
				if (!this.o_Oo0.___Oo..IsNull("Property") && Operators.CompareString(Conversions.ToString(this.o_Oo0.___Oo.["Property"]), "", true) > 0)
				{
					this.OoO0O0_.0Ooo.().Text = Conversions.ToString(this.o_Oo0.___Oo.["Property"]);
				}
				this.Text = this.Text + " - " + Conversions.ToString(this.o_Oo0.___Oo.["Name"]);
				return;
			}
			this.Text += " - 新建";
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x001B4B4C File Offset: 0x001B2D4C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.OoO0O0_.0Ooo.().Text.Trim(), "", true) != 0)
			{
				DataTable dataTable = new DataTable();
				string text = this.OoO0O0_.0Ooo.().Text;
				OleDbConnection oleDbConnection = null;
				HttpClient httpClient = null;
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.OoO0O0_.0Ooo.().Text))
				{
					OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[this.OoO0O0_.0Ooo.().Text];
					text = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., text, false);
					dataTable = oo00OOO.o.00_0o.(text, true);
					httpClient = oo00OOO.o_.O0O_O0o0.();
					httpClient.Select = text;
					httpClient.FormData["Action"] = 2.ToString();
				}
				else
				{
					if (this.OoO0O0_.0Ooo.().SelectedIndex == 0)
					{
						oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
					}
					else
					{
						oleDbConnection = O00O0_oo_.O.o0o_.()[this.OoO0O0_.0Ooo.().Text];
					}
					text = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, text, false);
					OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, oleDbConnection);
					try
					{
						oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						return;
					}
				}
				if (dataTable == null && dataTable.Columns.Count == 0)
				{
					MessageBox.Show("语句执行后没有返回数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.o_Oo0.___Oo..RowState == DataRowState.Detached)
				{
					o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002("", "");
					o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
					if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
					{
						string text2 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
						string text3 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
						this.o_Oo0.___Oo.["Name"] = text2;
						if (this.OoO0O0_.0Ooo.().SelectedIndex > 0)
						{
							this.o_Oo0.___Oo.["DataSource"] = this.OoO0O0_.0Ooo.().Text;
						}
						this.o_Oo0.___Oo.["Property"] = this.OoO0O0_.0Ooo.().Text.Trim();
						O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Add(this.o_Oo0.___Oo.);
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						OooOOo.O0o_ooo.o.(oleDbConnection, text, text2, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, "", true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, this.OoO0O0_.0Ooo.().Text, httpClient);
						if (!OO_00oOO.DataTables.Contains(text2))
						{
							return;
						}
						OO_00oOO.DataTables[text2].Oo0O._.();
						OO_00oOO.DataTables[text2].Caption = text3;
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text2]);
						Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_Oo0.___Oo.["Name"]), true, false);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
						if (Operators.CompareString(text3, "", true) > 0 || O00O0_oo_.O__o00o0.Ooo..DevelopByCreater)
						{
							OO_00oOO.DataTables[text2].Developer = OO_00oOO.User.Name;
							OO_00oOO.DataTables[text2].o0O_oO0._.(false);
						}
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
					}
				}
				else
				{
					string text4 = Conversions.ToString(this.o_Oo0.___Oo.["Name"]);
					if (this.OoO0O0_.0Ooo.().SelectedIndex == 0)
					{
						this.o_Oo0.___Oo.["DataSource"] = DBNull.Value;
					}
					else
					{
						this.o_Oo0.___Oo.["DataSource"] = this.OoO0O0_.0Ooo.().Text;
					}
					this.o_Oo0.___Oo.["Property"] = this.OoO0O0_.0Ooo.().Text.Trim();
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					if (OO_00oOO.DataTables.Contains(text4))
					{
						OooOOoOOo.o__o0__O_0O.0_.(this.o_Oo0.___Oo., OO_00oOO.Tables[text4]);
					}
					else
					{
						OooOOo.O0o_ooo.o.(oleDbConnection, text, text4, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, "", true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, this.OoO0O0_.0Ooo.().Text, httpClient);
						if (!OO_00oOO.DataTables.Contains(text4))
						{
							return;
						}
						OO_00oOO.DataTables[text4].Oo0O._.();
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text4]);
						Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(this.o_Oo0.___Oo.["Name"]), true, true);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
					}
				}
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x001B5010 File Offset: 0x001B3210
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.OoO0O0_.0Ooo.().Text.Trim();
			OleDbConnection a_ = null;
			OO00OOO a_2 = null;
			if (this.OoO0O0_.0Ooo.().SelectedIndex == 0)
			{
				a_ = O00O0_oo_.O_._0o_Oo0.();
			}
			else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.OoO0O0_.0Ooo.().Text))
			{
				a_2 = O00O0_oo_.oo___O0OO.0.()[this.OoO0O0_.0Ooo.().Text];
			}
			else
			{
				a_ = O00O0_oo_.O.o0o_.()[this.OoO0O0_.0Ooo.().Text];
			}
			if (Operators.CompareString(text, "", true) != 0)
			{
				new O\u3000\u3002\u3002\u3000\u3000O\u3000O\u3000(a_, text, a_2).ShowDialog();
			}
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x001B50A8 File Offset: 0x001B32A8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018BB RID: 6331
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018BC RID: 6332
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018BD RID: 6333
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018BE RID: 6334
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018BF RID: 6335
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018C0 RID: 6336
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018C1 RID: 6337
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040018C2 RID: 6338
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018C3 RID: 6339
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;

		// Token: 0x040018C4 RID: 6340
		private DataRow <<EMPTY_NAME>>;
	}
}
